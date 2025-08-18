using Outlier.Application.Common;
using Outlier.Application.Common.Configurations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Outlier.Application.Features.AuthorizationManagement;

[Route("api/admin/authorization")]
public partial class AuthorizationManagementController : ApiControllerBase<AuthorizationManagementController>
{
    private readonly JwtConfiguration jwtConfiguration;

    public AuthorizationManagementController(
        IOptions<JwtConfiguration> jwtConfiguration)
    {
        this.jwtConfiguration = jwtConfiguration.Value;
    }
}