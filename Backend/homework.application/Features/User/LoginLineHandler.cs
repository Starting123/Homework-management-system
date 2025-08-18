using MediatR;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.User;

public record LoginLineRequest(string LineUserId) : IRequest<LoginLineResponse?>;

public record LoginLineResponse(
    Guid UserId,
    string? FirstName,
    string? LastName,
    string? Nickname,
    string LineUserId,
    string? LineId,
    string? LinePictureUrl,
    string? Role);

public class LoginLineHandler : IRequestHandler<LoginLineRequest, LoginLineResponse?>
{
    private readonly ApplicationDbContext _context;

    public LoginLineHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LoginLineResponse?> Handle(LoginLineRequest request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.LineUserId == request.LineUserId, cancellationToken);

        if (user == null)
        {
            return null;
        }

        return new LoginLineResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Nickname,
            user.LineUserId,
            user.LineId,
            user.LinePictureUrl,
            user.Role
        );
    }
}
