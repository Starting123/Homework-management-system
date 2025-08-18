using MediatR;
using Microsoft.EntityFrameworkCore;
using homework.application.Infrastructure;
using homework.application.Entities;

namespace homework.application.Features.User;

public record GetUserInfoRequest(string LineUserId);

public record GetUserInfoResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Nickname,
    string LineUserId,
    string LineId,
    string? LinePictureUrl,
    string Role);

public class GetUserInfoHandler : IRequestHandler<GetUserInfoRequest, GetUserInfoResponse?>
{
    private readonly ApplicationDbContext _context;

    public GetUserInfoHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetUserInfoResponse?> Handle(GetUserInfoRequest request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.LineUserId == request.LineUserId, cancellationToken);

        if (user == null)
        {
            return null;
        }

        return new GetUserInfoResponse(
            user.Id,
            user.FirstName ?? "",
            user.LastName ?? "",
            user.Nickname ?? "",
            user.LineUserId,
            user.LineId ?? "",
            user.LinePictureUrl,
            user.Role ?? "Student"
        );
    }
}
