using Outlier.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Outlier.Application.Common.Constants;

namespace Outlier.Application.Features.User;

[Authorize(AuthenticationSchemes = AuthenticationSchemes.User)]
[Route("api/user")]
public partial class UserController : ApiControllerBase<UserController>
{
}