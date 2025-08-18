using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using homework.application.Common;

namespace homework.application.Features.User;

[Route("api/user")]
[Consumes("application/json")]
[AllowAnonymous]
public partial class UserController : ApiControllerBase<UserController>
{
}