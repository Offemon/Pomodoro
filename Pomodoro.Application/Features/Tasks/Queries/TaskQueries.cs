

namespace Pomodoro.Application.Features.Tasks.Queries;

public static class TaskQueries
{
    public const string GetActiveTasks = """
            SELECT
               t."Id",
               t."UserId",
               t."Title",
               t."Description",
               t."CreatedAt",
               t."UpdatedAt",
               t."OriginalEstimatedPomodoros",
               t."EstimatedPomodoros",
               t."OriginalDueDate",
               t."DueDate",
               t."DueDateDelayCount",
               t."CurrentState",
               t."IsPriority",
               t."EnergyLevel",
               t."ModifyCount",
            COUNT(s."Id")::int AS "CompletedPomodoros"
            FROM todo_tasks t
            LEFT JOIN pomodoro_sessions s ON s."ToDoTaskId" = t."Id"
            WHERE t."UserId" = @UserId AND t."CurrentState" = @ActiveState;
        """;
    public const string GetAllTasks = """
            SELECT
               t."Id",
               t."UserId",
               t."Title",
               t."Description",
               t."CreatedAt",
               t."UpdatedAt",
               t."OriginalEstimatedPomodoros",
               t."EstimatedPomodoros",
               t."OriginalDueDate",
               t."DueDate",
               t."DueDateDelayCount",
               t."CurrentState",
               t."IsPriority",
               t."EnergyLevel",
               t."ModifyCount",
            COUNT(s."Id")::int AS "CompletedPomodoros"
            FROM todo_tasks t
            LEFT JOIN pomodoro_sessions s ON s."ToDoTaskId" = t."Id"
            WHERE t."UserId" = @UserId;
        """;

    public const string GetTaskById = """
              SELECT
                 t."Id",
                 t."UserId",
                 t."Title",
                 t."Description",
                 t."CreatedAt",
                 t."UpdatedAt",
                 t."OriginalEstimatedPomodoros",
                 t."EstimatedPomodoros",
                 t."OriginalDueDate",
                 t."DueDate",
                 t."DueDateDelayCount",
                 t."CurrentState",
                 t."IsPriority",
                 t."EnergyLevel",
                 t."ModifyCount",
              COUNT(s."Id")::int AS "CompletedPomodoros"
              FROM todo_tasks t
              LEFT JOIN pomodoro_sessions s ON s."ToDoTaskId" = t."Id"
              WHERE t."UserId" = @UserId AND t."Id" = @TaskId;
          """;

    public const string GetActiveTasksPaged = """
                SELECT
                   t."Id",
                   t."UserId",
                   t."Title",
                   t."Description",
                   t."CreatedAt",
                   t."UpdatedAt",
                   t."OriginalEstimatedPomodoros",
                   t."EstimatedPomodoros",
                   t."OriginalDueDate",
                   t."DueDate",
                   t."DueDateDelayCount",
                   t."CurrentState",
                   t."IsPriority",
                   t."EnergyLevel",
                   t."ModifyCount",
                COUNT(s."Id")::int AS "CompletedPomodoros"
                FROM todo_tasks t
                LEFT JOIN pomodoro_sessions s ON s."ToDoTaskId" = t."Id"
                WHERE t."UserId" = @UserId AND t."CurrentState" = @ActiveState
                GROUP BY t."Id"
                ORDER BY t."CreatedAt" DESC
                LIMIT @Take OFFSET @Skip;

                SELECT COUNT(*)
                FROM todo_tasks t
                WHERE t."UserId" = @UserId;
            """;
    public const string GetAllTasksPaged = """
                SELECT
                   t."Id",
                   t."UserId",
                   t."Title",
                   t."Description",
                   t."CreatedAt",
                   t."UpdatedAt",
                   t."OriginalEstimatedPomodoros",
                   t."EstimatedPomodoros",
                   t."OriginalDueDate",
                   t."DueDate",
                   t."DueDateDelayCount",
                   t."CurrentState",
                   t."IsPriority",
                   t."EnergyLevel",
                   t."ModifyCount",
                COUNT(s."Id")::int AS "CompletedPomodoros"
                FROM todo_tasks t
                LEFT JOIN pomodoro_sessions s ON s."ToDoTaskId" = t."Id"
                WHERE t."UserId" = @UserId
                GROUP BY t."Id"
                ORDER BY t."CreatedAt" DESC
                LIMIT @Take OFFSET @Skip;

                SELECT COUNT(*)
                FROM todo_tasks t
                WHERE t."UserId" = @UserId;
            """;
    
}