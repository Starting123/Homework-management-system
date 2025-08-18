using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace homework.application.Common;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase<T> : ControllerBase
{
    protected readonly ILogger<T> _logger;

    protected ApiControllerBase(ILogger<T> logger)
    {
        _logger = logger;
    }
}