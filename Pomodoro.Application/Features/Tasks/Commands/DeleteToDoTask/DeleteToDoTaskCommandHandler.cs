using Mediator;
using Dapper;
using Pomodoro.Application.Common.Interfaces;
using Pomodoro.Application.Features.Tasks.Queries;
using Pomodoro.Domain.Entities;

namespace Pomodoro.Application.Features.Tasks.Commands.DeleteToDoTask;

public class DeleteToDoTaskCommandHandler : IRequestHandler<DeleteToDoTaskCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteToDoTaskCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(DeleteToDoTaskCommand request, CancellationToken cancellationToken = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("TaskId",request.TaskId);
        parameters.Add("UserId",request.UserId);
        var task = await _context.Connection.QuerySingleOrDefaultAsync<ToDoTask>(TaskQueries.GetTaskById, param: parameters);
        if (task is null)
            throw new KeyNotFoundException($"Task with ID '{request.TaskId}' was not found.");
        _context.RemoveEntity(task);
        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}