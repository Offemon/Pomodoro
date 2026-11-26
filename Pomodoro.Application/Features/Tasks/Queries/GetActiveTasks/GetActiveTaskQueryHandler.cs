using System.Data;
using Dapper;
using Mediator;
using Pomodoro.Application.Common.Interfaces;
using Pomodoro.Application.Common.Models;
using Pomodoro.Application.Features.Tasks.Common;
using Pomodoro.Domain.Entities;
using Pomodoro.Domain.Enums;

namespace Pomodoro.Application.Features.Tasks.Queries.GetActiveTasks;

public sealed class GetActiveTaskQueryHandler : IRequestHandler<GetActiveTaskQuery, PagedResult<TaskDto>>
{
    private readonly IApplicationDbContext _context;

    public GetActiveTaskQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PagedResult<TaskDto>> Handle(GetActiveTaskQuery request, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("UserId", request.UserId);
        parameters.Add("Take", request.Take);
        parameters.Add("Skip", request.Skip);
        parameters.Add("ActiveState", TaskState.Active);
        await using SqlMapper.GridReader multiReader = await _context.Connection.QueryMultipleAsync(TaskQueries.GetActiveTasksPaged, param: parameters);
        var rows = multiReader.Read<ToDoTask, int, (ToDoTask task, int completedPomodoros)>(
                func: (task, completedPomodoros) => (task, completedPomodoros),
                splitOn: "CompletedPomodoros"
            ).ToList();
        int totalCount = await multiReader.ReadSingleAsync<int>();
        var activeTaskDtos = new List<TaskDto>();
        foreach (var (task, completedPomodoros) in rows)
        {
            var previousState = task.CurrentState;
            task.SyncState(completedPomodoros);
            if (task.CurrentState != previousState)
            {
                _context.UpdateEntity(task);
            }
            if (task.CurrentState == TaskState.Active)
                activeTaskDtos.Add(task.ToDto(completedPomodoros));
        }

        if (_context.HasActiveChanges)
            await _context.SaveChangesAsync(cancellationToken);
        
        return new PagedResult<TaskDto>(
                items: activeTaskDtos,
                totalCount: totalCount,
                pageNumber: request.PageNumber,
                pageSize: request.PageSize
            );
    }
}