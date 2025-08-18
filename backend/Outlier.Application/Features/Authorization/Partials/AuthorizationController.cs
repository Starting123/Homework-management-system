using Outlier.Application.Common;
using Outlier.Application.Common.Configurations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Outlier.Application.Features.Authorization.Customer;

[Route("api/authorization")]
public partial class AuthorizationController : ApiControllerBase<AuthorizationController>
{
    private readonly JwtConfiguration jwtConfiguration;
    public AuthorizationController(
        IOptions<JwtConfiguration> jwtConfiguration)
    {
        this.jwtConfiguration = jwtConfiguration.Value;
    }
}