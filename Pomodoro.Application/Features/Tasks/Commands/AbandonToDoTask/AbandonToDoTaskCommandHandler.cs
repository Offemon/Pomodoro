using Mediator;
using Pomodoro.Application.Common.Interfaces;
using Dapper;
using Pomodoro.Application.Features.Tasks.Queries;
using Pomodoro.Domain.Entities;
using Pomodoro.Domain.Enums;

namespace Pomodoro.Application.Features.Tasks.Commands.AbandonToDoTask;

public sealed class AbandonToDoTaskCommandHandler : IRequestHandler<AbandonToDoTaskCommand>
{
    private readonly IApplicationDbContext _context;

    public AbandonToDoTaskCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(AbandonToDoTaskCommand command, CancellationToken cancellationToken = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("UserId", command.UserId);
        parameters.Add("TaskId", command.TaskId);
        var task = await _context.Connection.QuerySingleOrDefaultAsync<ToDoTask>(TaskQueries.GetTaskById, param: parameters);
        if (task is null)
            throw new KeyNotFoundException($"Task with ID:{command.TaskId} was not found.");
        if (task.CurrentState != TaskState.Active)
            throw new InvalidOperationException("Inactive tasks cannot be abandoned.");
        task.Abandon();
        _context.UpdateEntity(task);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}