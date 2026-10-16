using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Unitra.Application.Features.Auth.DTOs;
using Unitra.Application.Features.Auth.Login;
using Unitra.Application.Features.Auth.Register;

namespace Unitra.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(ISender sender , IMapper mapper) : ControllerBase
{
    private readonly ISender _sender = sender;
    private readonly IMapper _mapper = mapper;

    [HttpPost("register")]
    public async Task<IActionResult> Register(  RegisterRequestDto request,CancellationToken cancellationToken)
    {

        var command = _mapper.Map<RegisterCommand>(request);
        var result = await _sender.Send(command, cancellationToken);
        
        if (result.IsFailure) return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request, CancellationToken cancellationToken)
    {
        var command = _mapper.Map<LoginCommand>(request);
        var result = await _sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return Unauthorized(result.Error);

        return Ok(result.Value);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok();
    }
}