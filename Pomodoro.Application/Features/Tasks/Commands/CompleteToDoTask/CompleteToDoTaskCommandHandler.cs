using Dapper;
using Mediator;
using Pomodoro.Application.Common.Interfaces;
using Pomodoro.Application.Features.Tasks.Queries;
using Pomodoro.Domain.Entities;
using Pomodoro.Domain.Enums;

namespace Pomodoro.Application.Features.Tasks.Commands.CompleteToDoTask;

public class CompleteToDoTaskCommandHandler : IRequestHandler<CompleteToDoTaskCommand>
{
    private readonly IApplicationDbContext _context;

    public CompleteToDoTaskCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(CompleteToDoTaskCommand request, CancellationToken cancellationToken = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("UserId", request.UserId);
        parameters.Add("TaskId", request.TaskId);
        var task = await _context.Connection.QuerySingleOrDefaultAsync<ToDoTask>(TaskQueries.GetTaskById, param: parameters);
        if (task is null)
            throw new KeyNotFoundException($"Task with ID '{request.TaskId}' was not found.");
        if (task.CurrentState != TaskState.Active)
            throw new InvalidOperationException("Only active tasks can be completed.");
        task.Complete();
        _context.UpdateEntity(task);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}