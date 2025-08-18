using Microsoft.AspNetCore.Mvc;
using homework.application.Common;
using MediatR;
using homework.application.Features.User;

namespace homework.application.Features.User;

[Route("api/[controller]")]
public partial class UserController : ApiControllerBase<UserController>
{
    private readonly IMediator _mediator;

    public UserController(ILogger<UserController> logger, IMediator mediator) : base(logger)
    {
        _mediator = mediator;
    }

    // POST: api/User/login-line
    [HttpPost("login-line")]
    public async Task<ActionResult<LoginLineResponse>> LoginLine([FromBody] LoginLineRequest request)
    {
        var result = await _mediator.Send(request);

        if (result == null)
        {
            return NotFound("User not found");
        }

        return Ok(result);
    }

    // POST: api/User/submit-form
    [HttpPost("submit-form")]
    public async Task<ActionResult<SubmitFormResponse>> SubmitForm([FromBody] SubmitFormRequest request)
    {
        var result = await _mediator.Send(request);
        return Ok(result);
    }

    // GET: api/User/info/{lineUserId}
    [HttpGet("info/{lineUserId}")]
    public async Task<ActionResult<GetUserInfoResponse>> GetUserInfo(string lineUserId)
    {
        var request = new GetUserInfoRequest(lineUserId);
        var result = await _mediator.Send(request);

        if (result == null)
        {
            return NotFound("User not found");
        }

        return Ok(result);
    }
}