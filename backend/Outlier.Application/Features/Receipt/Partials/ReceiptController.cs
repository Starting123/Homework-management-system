using Outlier.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Outlier.Application.Common.Constants;

namespace Outlier.Application.Features.Receipt;

[Authorize(AuthenticationSchemes = AuthenticationSchemes.User)]
[Route("api/receipt")]
public partial class ReceiptController : ApiControllerBase<ReceiptController>
{
}