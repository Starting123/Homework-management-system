using Microsoft.AspNetCore.Mvc;

namespace homework.application.Features.User;

public record LoginLineRequest(string LineUserId);

public record LoginLineResponse(
    Guid UserId,
    string? FirstName,
    string? LastName,
    string? Nickname,
    string LineUserId,
    string? LineId,
    string? LinePictureUrl,
    string? Role);

public record LoginLineResult
{
    public record Success(LoginLineResponse Response);
    public record Failure(string Error);
}