using Mediator;
using Dapper;
using Pomodoro.Application.Common.Interfaces;
using Pomodoro.Application.Features.Tasks.Common;
using Pomodoro.Domain.Entities;

namespace Pomodoro.Application.Features.Tasks.Queries.GetTask;

public sealed class GetTaskQueryHandler : IRequestHandler<GetTaskQuery, TaskDto>
{
    private readonly IApplicationDbContext _context;

    public GetTaskQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<TaskDto> Handle(GetTaskQuery query, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("UserId",query.UserId);
        parameters.Add("TaskId", query.Id);
        var row = await _context.Connection.QueryAsync<ToDoTask, int, (ToDoTask Task, int completedPomodoros)>(
                sql: TaskQueries.GetTaskById,
                map: (task, completedPomodoros) => (task, completedPomodoros),
                param: parameters,
                splitOn: "CompletedPomodoros"
            );
        var (task, completedPomodoros) = row.SingleOrDefault();
        if (task is null)
            throw new KeyNotFoundException($"Task of id:{query.Id} was not found.");
        var previousState = task.CurrentState;
        task.SyncState(completedPomodoros);
        if (task.CurrentState != previousState)
        {
            _context.UpdateEntity(task);
            await _context.SaveChangesAsync(cancellationToken);
        }
        var taskDto = task.ToDto(completedPomodoros);
        return taskDto;
    }
}