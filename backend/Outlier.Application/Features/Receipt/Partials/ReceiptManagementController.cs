using Outlier.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Outlier.Application.Common.Constants;

namespace Outlier.Application.Features.Receipt;

[Authorize(AuthenticationSchemes = AuthenticationSchemes.Admin)]
[Route("api/admin/receipt")]
public partial class ReceiptManagementController : ApiControllerBase<ReceiptManagementController>
{
}