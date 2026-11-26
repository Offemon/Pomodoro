using Pomodoro.Domain.Entities;

namespace Pomodoro.Application.Features.Tasks.Common;

public static class TaskExtensions
{
    public static TaskDto ToDto(this ToDoTask entity, int completedPomodoros)
    {
        return new TaskDto(
            Id: entity.Id,
            Title: entity.Title,
            Description: entity.Description,
            CreatedAt: entity.CreatedAt,
            CurrentState: (int)entity.CurrentState,
            EstimatedPomodoros: entity.EstimatedPomodoros,
            CompletedPomodoros: completedPomodoros,
            DueDate: entity.DueDate,
            UpdatedAt: entity.UpdatedAt,
            IsPriority: entity.IsPriority,
            EnergyLevel: (int)entity.EnergyLevel,
            ModifyCount: entity.ModifyCount
        );
    }
}