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
    private ISender? mediator;
    private ILogger<T>? logger;
    private Claim? claim;

    protected ISender Mediator =>
        this.mediator ??= this.HttpContext.RequestServices.GetRequiredService<ISender>();

    protected ILogger<T> Logger =>
        this.logger ??= this.HttpContext.RequestServices.GetRequiredService<ILogger<T>>();

    protected Claim? Claim =>
        this.claim ??= this.User.FindFirst(u => u.Type == ClaimTypes.NameIdentifier);

    public Claim? Email =>
        this.claim ??= this.User.FindFirst(u => u.Type == ClaimTypes.Email);
}