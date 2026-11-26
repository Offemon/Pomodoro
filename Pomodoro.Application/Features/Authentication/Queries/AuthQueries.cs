namespace Pomodoro.Application.Features.Authentication.Queries;

public static class AuthQueries
{
    public const string UserExists = """
                          SELECT EXISTS(
                            SELECT 1
                            FROM users
                            WHERE "Id" = @UserId
                          )
                          """;

    public const string GetUserByEmail = """
                         SELECT
                            u."Id",
                            u."Email",
                            u."PasswordHash",
                            u."CreatedAt"
                         FROM users u
                         WHERE u."Email" = @Email;
                         """;

    public const string GetUserById = """
                          SELECT
                             u."Id",
                             u."Email",
                             u."PasswordHash",
                             u."CreatedAt"
                          FROM users u
                          WHERE u."Id" = @UserId;
                          """;

    public const string EmailExists = """
                          SELECT EXISTS(
                            SELECT 1
                            FROM users
                            WHERE "Email" = @Email
                          )
                          """;
}