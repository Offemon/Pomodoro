namespace Pomodoro.Application.Features.Sessions.Queries;

public static class SessionQueries
{
    public const string GetAllSessions = """
        SELECT
            s."Id",
            s."UserId",
            s."ToDoTaskId",
            s."DurationMinutes",
            s."CreatedAt",
            s."CompletedAt"
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId;
        """;
    public const string GetAllSessionsPaged ="""
        SELECT
            s."Id",
            s."UserId",
            s."ToDoTaskId",
            s."DurationMinutes",
            s."CreatedAt",
            s."CompletedAt"
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId
        ORDER BY s."CompletedAt" DESC
        LIMIT @Take OFFSET @Skip;

        SELECT COUNT(*)
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId;
        """;
    public const string GetTaskSessions = """
        SELECT
            s."Id",
            s."UserId",
            s."ToDoTaskId",
            s."DurationMinutes",
            s."CreatedAt",
            s."CompletedAt"
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId AND s."ToDoTaskId" = @TaskId;
        """;
    public const string GetTaskSessionsPaged ="""
        SELECT
            s."Id",
            s."UserId",
            s."ToDoTaskId",
            s."DurationMinutes",
            s."CreatedAt",
            s."CompletedAt"
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId AND s."ToDoTaskId" = @TaskId
        ORDER BY s."CompletedAt" DESC
        LIMIT @Take OFFSET @Skip;

        SELECT COUNT(*)
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId AND s."ToDoTaskId" = @TaskId;
        """;
    public const string GetQuickSessions = """
        SELECT
            s."Id",
            s."UserId",
            s."ToDoTaskId",
            s."DurationMinutes",
            s."CreatedAt",
            s."CompletedAt"
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId AND s."ToDoTaskId" IS NULL;
        """;

    public const string GetQuickSessionsPaged = """
        SELECT
            s."Id",
            s."UserId",
            s."ToDoTaskId",
            s."DurationMinutes",
            s."CreatedAt",
            s."CompletedAt"
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId AND s."ToDoTaskId" IS NULL
        ORDER BY s."CompletedAt" DESC
        LIMIT @Take OFFSET @Skip;

        SELECT COUNT(*)
        FROM pomodoro_sessions s
        WHERE s."UserId" = @UserId AND s."ToDoTaskId" IS NULL;

        """;
}