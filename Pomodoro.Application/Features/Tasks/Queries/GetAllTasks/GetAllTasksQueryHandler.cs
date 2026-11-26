using Dapper;
using Mediator;
using Pomodoro.Application.Common.Interfaces;
using Pomodoro.Application.Common.Models;
using Pomodoro.Application.Features.Tasks.Common;
using Pomodoro.Domain.Entities;

namespace Pomodoro.Application.Features.Tasks.Queries.GetAllTasks;

public sealed class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, PagedResult<TaskDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllTasksQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PagedResult<TaskDto>> Handle(GetAllTasksQuery query, CancellationToken cancellationToken)
    {
        await using var multiReader = await _context.Connection.QueryMultipleAsync(TaskQueries.GetAllTasksPaged, new
        {
            UserId = query.UserId,
            Skip = query.Skip,
            Take = query.Take
        });
        var rows = multiReader.Read<ToDoTask, int, (ToDoTask Task, int CompletedPomodoros)>(
            func: (task, completedPomodoros) => (task, completedPomodoros),
            splitOn: "CompletedPomodoros"
            ).ToList();
        var totalCount = await multiReader.ReadSingleAsync<int>();
        var taskDtos = new List<TaskDto>(rows.Count);
        foreach (var (task, completedPomodoros) in rows)
        {
            var previousState = task.CurrentState;
            task.SyncState(completedPomodoros);
            if (task.CurrentState != previousState)
            {
                _context.UpdateEntity(task);
            }
            taskDtos.Add(task.ToDto(completedPomodoros: completedPomodoros));
        }

        if (_context.HasActiveChanges)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        return new PagedResult<TaskDto>(
            items: taskDtos,
            totalCount: totalCount,
            pageNumber: query.PageNumber,
            pageSize: query.PageSize
        );
    }
}