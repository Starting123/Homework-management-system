namespace Outlier.Application.Features.Csv;

public record UploadLuckyDrawnReq(
    Guid UserId);

public record UploadLuckyDrawnResult
{
    public record Success(List<GetLuckyDrawnRes> Data) : UploadLuckyDrawnResult;
    public record NotFound() : UploadLuckyDrawnResult;
    public record BadRequest(string Message) : UploadLuckyDrawnResult;
}

