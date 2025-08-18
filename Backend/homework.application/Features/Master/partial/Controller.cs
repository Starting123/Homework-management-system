using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using homework.application.Common;

namespace homework.application.Features.Master;

[Route("api/master")]
[Consumes("application/json")]
[AllowAnonymous]
public partial class MasterController : ApiControllerBase<MasterController>
{
}
