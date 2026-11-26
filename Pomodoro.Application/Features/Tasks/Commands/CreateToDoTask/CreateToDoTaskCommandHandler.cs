using Mediator;
using Dapper;
using Pomodoro.Application.Common.Interfaces;
using Pomodoro.Application.Features.Authentication.Queries;
using Pomodoro.Domain.Entities;

namespace Pomodoro.Application.Features.Tasks.Commands.CreateToDoTask;

public sealed class CreateToDoTaskCommandHandler : IRequestHandler<CreateToDoTaskCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateToDoTaskCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Guid> Handle(CreateToDoTaskCommand request, CancellationToken cancellationToken = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("UserId", request.UserId);
        var userExists = await _context.Connection.ExecuteScalarAsync<bool>(AuthQueries.UserExists, param: parameters);
        if (!userExists)
        {
            throw new KeyNotFoundException($"User with ID '{request.UserId}' not found.'");
        }

        var task = new ToDoTask(
            Guid.NewGuid(),
            request.UserId,
            request.Title,
            request.Description,
            request.EstimatedPomodoros,
            request.DueDate,
            request.IsPriority,
            request.EnergyLevel
            );
        _context.AddEntity(task);
        await _context.SaveChangesAsync(cancellationToken);
        return task.Id;
    }
}