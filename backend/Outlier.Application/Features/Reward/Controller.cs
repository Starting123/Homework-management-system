

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Outlier.Application.Common;
using Outlier.Application.Common.Constants;

namespace Outlier.Application.Features.Reward;

[Route("api/reward")]
[Authorize(AuthenticationSchemes = AuthenticationSchemes.Admin)]
public partial class RewardController : ApiControllerBase<RewardController>
{

}