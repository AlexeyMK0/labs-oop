using Lab5.Application.Contracts.Sessions;
using Lab5.Application.Contracts.Sessions.Model;
using Lab5.Application.Contracts.Sessions.Operations;
using Lab5.Presentation.Http.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Lab5.Presentation.Http.Controllers;

[Route("api/session")]
[ApiController]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("create/user")]
    public ActionResult<UserSessionDto> CreateUser([FromBody] CreateUserSessionRequest httpRequest)
    {
        var request = new CreateUserSession.Request(httpRequest.AccountId, httpRequest.PinCode);
        CreateUserSession.Response response = _sessionService.CreateUserSession(request);
        return response switch
        {
            CreateUserSession.Response.Success success => Ok(success.UserSessionDto),
            CreateUserSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("create/admin")]
    public ActionResult<AdminSessionDto> CreateAdmin([FromBody] CreateAdminRequest httpRequest)
    {
        var request = new CreateAdminSession.Request(httpRequest.SystemPassword);
        CreateAdminSession.Response response = _sessionService.CreateAdminSession(request);
        return response switch
        {
            CreateAdminSession.Response.Success success => Ok(success.AdminSession),
            CreateAdminSession.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}