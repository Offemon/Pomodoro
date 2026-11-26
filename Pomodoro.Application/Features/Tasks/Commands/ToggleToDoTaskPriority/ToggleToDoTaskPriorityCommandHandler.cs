using Mediator;
using Dapper;
using Pomodoro.Application.Common.Interfaces;
using Pomodoro.Application.Features.Tasks.Queries;
using Pomodoro.Domain.Entities;

namespace Pomodoro.Application.Features.Tasks.Commands.ToggleToDoTaskPriority;

public sealed class ToggleToDoTaskPriorityCommandHandler : IRequestHandler<ToggleToDoTaskPriorityCommand>
{
    private readonly IApplicationDbContext _context;

    public ToggleToDoTaskPriorityCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(ToggleToDoTaskPriorityCommand command,
        CancellationToken cancellationToken = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("TaskId", command.TaskId);
        parameters.Add("UserId", command.UserId);
        var task = await _context.Connection.QuerySingleOrDefaultAsync<ToDoTask>(TaskQueries.GetTaskById, param: parameters);
        if (task is null)
            throw new KeyNotFoundException($"Task with ID: {command.TaskId} was not found.");
        task.TogglePriority();
        _context.UpdateEntity(task);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}