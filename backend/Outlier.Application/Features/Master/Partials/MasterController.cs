using Outlier.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Outlier.Application.Common.Constants;

namespace Outlier.Application.Features.Master;

[Authorize(AuthenticationSchemes = AuthenticationSchemes.All)]
[Route("api/master")]
public partial class MasterController : ApiControllerBase<MasterController>
{
}