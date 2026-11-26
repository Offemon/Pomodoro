using Mediator;
using Pomodoro.Application.Common.Interfaces;
using Dapper;
using Pomodoro.Application.Features.Tasks.Queries;
using Pomodoro.Domain.Entities;
using Pomodoro.Domain.Enums;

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

        if (request.ToDoTaskId.HasValue)
        {
            var parameters = new DynamicParameters();
            parameters.Add("UserId", request.VerifiedUserId);
            parameters.Add("TaskId", request.ToDoTaskId);

            var task = await _context.Connection.QuerySingleOrDefaultAsync<ToDoTask>(TaskQueries.GetTaskById,parameters);
            if (task is null)
                throw new KeyNotFoundException($"Task with ID '{request.ToDoTaskId}' not found.");
            if (task.CurrentState is TaskState.Completed or TaskState.Abandoned or TaskState.Missed)
                throw new InvalidOperationException("Cannot log session on a completed, abandoned, or missed state.");
        }
        var session = new PomodoroSession(
            id: Guid.CreateVersion7(),
            userId: request.VerifiedUserId,
            request.ToDoTaskId,
            request.DurationMinutes
        );
        _context.AddEntity(session);
        await _context.SaveChangesAsync(cancellationToken);
        return session.Id;
    }
}