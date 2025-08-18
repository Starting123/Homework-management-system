using MediatR;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.User;

public record SubmitFormRequest(
    string LineUserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineId) : IRequest<SubmitFormResponse>;

public record SubmitFormResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineUserId,
    string LineId,
    string? LinePictureUrl,
    string Role);

public class SubmitFormHandler : IRequestHandler<SubmitFormRequest, SubmitFormResponse>
{
    private readonly ApplicationDbContext _context;

    public SubmitFormHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SubmitFormResponse> Handle(SubmitFormRequest request, CancellationToken cancellationToken)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.LineUserId == request.LineUserId, cancellationToken);

        if (existingUser != null)
        {
            // Update existing user
            existingUser.FirstName = request.FirstName;
            existingUser.LastName = request.LastName;
            existingUser.Nickname = request.Nickname;
            existingUser.LineId = request.LineId;
            existingUser.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return new SubmitFormResponse(
                existingUser.Id,
                existingUser.FirstName!,
                existingUser.LastName!,
                existingUser.Nickname!,
                existingUser.LineUserId,
                existingUser.LineId!,
                existingUser.LinePictureUrl,
                existingUser.Role
            );
        }
        else
        {
            // Create new user
            var newUser = new User(
                Guid.NewGuid(),
                request.LineUserId,
                "", // LineDisplayName - will be updated
                "", // LinePictureUrl - will be updated
                request.LineId,
                request.FirstName,
                request.LastName,
                "Student" // Default role
            )
            {
                Nickname = request.Nickname
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync(cancellationToken);

            return new SubmitFormResponse(
                newUser.Id,
                newUser.FirstName!,
                newUser.LastName!,
                newUser.Nickname!,
                newUser.LineUserId,
                newUser.LineId!,
                newUser.LinePictureUrl,
                newUser.Role
            );
        }
    }
}
