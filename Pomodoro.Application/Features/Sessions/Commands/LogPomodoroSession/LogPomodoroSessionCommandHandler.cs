using Mediator;
using Pomodoro.Application.Common.Interfaces;
using Dapper;
using Pomodoro.Application.Features.Tasks.Queries;
using Pomodoro.Domain.Entities;

namespace Pomodoro.Application.Features.Sessions.Commands.LogPomodoroSession;

public sealed class LogPomodoroSessionCommandHandler : IRequestHandler<LogPomodoroSessionCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _mediator;
    public LogPomodoroSessionCommandHandler(IApplicationDbContext context, ISender mediator)
    {
        _context = context;
        _mediator = mediator;
    }
    public async ValueTask<Guid> Handle(LogPomodoroSessionCommand request, CancellationToken cancellationToken)
    {
        var userExists = await _context.UserExistsAsync(request.VerifiedUserId, cancellationToken);
        if (!userExists)
        {
            throw new KeyNotFoundException($"User with ID '{request.VerifiedUserId}' not found.");
        }
        
        var session = new PomodoroSession(
            id: Guid.CreateVersion7(),
            userId: request.VerifiedUserId,
            request.ToDoTaskId,
            request.DurationMinutes
        );
        
        await using var transaction = await _context.BeginTransactionAsync(cancellationToken);
        try
        {
            _context.AddEntity(session);
            if (request.ToDoTaskId.HasValue)
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("TaskId", request.ToDoTaskId);
                parameters.Add("UserId", request.VerifiedUserId);
                    
                var task = await _context.Connection.QuerySingleOrDefaultAsync<ToDoTask>(TaskQueries.GetTaskById, parameters);
                if (task is null)
                    throw new KeyNotFoundException($"Task with ID '{request.ToDoTaskId.Value} was not found");
                task.IncrementCompletedPomodoros();
                _context.UpdateEntity(task);
            }
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return session.Id;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}