using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using homework.application.Common;

namespace homework.application.Features.Admin;

[Route("api/admin")]
[Consumes("application/json")]
[Authorize]
public partial class AdminController : ApiControllerBase<AdminController>
{
}
