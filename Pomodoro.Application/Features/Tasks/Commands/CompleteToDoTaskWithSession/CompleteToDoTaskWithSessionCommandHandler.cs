using Mediator;
using Dapper;
using Pomodoro.Domain.Entities;
using Pomodoro.Application.Common.Interfaces;
using Pomodoro.Application.Features.Sessions.Commands.LogPomodoroSession;
using Pomodoro.Application.Features.Tasks.Commands.IncrementTaskPomodoro;
using Pomodoro.Application.Features.Tasks.Queries;
using Pomodoro.Domain.Enums;

namespace Pomodoro.Application.Features.Tasks.Commands.CompleteToDoTaskWithSession;

public sealed class CompleteToDoTaskWithSessionCommandHandler : IRequestHandler<CompleteToDoTaskWithSessionCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ISender _mediator;

    public CompleteToDoTaskWithSessionCommandHandler(IApplicationDbContext context, ISender mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public async ValueTask<Unit> Handle(CompleteToDoTaskWithSessionCommand command, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.BeginTransactionAsync(cancellationToken);
        try
        {
            var parameters = new DynamicParameters();
            parameters.Add("UserId",command.UserId);
            parameters.Add("TaskId",command.ToDoTaskId);
            var task = await _context.Connection.QuerySingleOrDefaultAsync<ToDoTask>(TaskQueries.GetTaskById, param: parameters);
            if (task is null)
                throw new KeyNotFoundException($"Task with ID '{command.ToDoTaskId} was not found");
            if (task.CurrentState != TaskState.Active)
                throw new InvalidOperationException("Only active tasks can be completed.");
            task.Complete();
            _context.UpdateEntity(task);
            await _context.SaveChangesAsync(cancellationToken);
            await _mediator.Send(new LogPomodoroSessionCommand(command.ToDoTaskId, command.DurationMinutes){VerifiedUserId = command.UserId}, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        return Unit.Value;
    }
}