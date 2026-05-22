using Agenda.Application.Commands.Auth;
using Agenda.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Registra um novo usuário</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(new RegisterCommand(dto.Username, dto.Email, dto.Password), ct);
        return Created(string.Empty, result);
    }

    /// <summary>Autentica um usuário e retorna o JWT</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(new LoginCommand(dto.Email, dto.Password), ct);
        return Ok(result);
    }

    /// <summary>Solicita redefinição de senha — envia e-mail com link</summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto dto, CancellationToken ct)
    {
        await _mediator.Send(new ForgotPasswordCommand(dto.Email), ct);
        return NoContent();
    }

    /// <summary>Redefine a senha usando o token recebido por e-mail</summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto dto, CancellationToken ct)
    {
        await _mediator.Send(new ResetPasswordCommand(dto.Token, dto.NewPassword), ct);
        return NoContent();
    }

    /// <summary>Login social via Google ou Facebook</summary>
    [HttpPost("social")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SocialLogin([FromBody] SocialLoginRequestDto dto, CancellationToken ct)
    {
        var result = await _mediator.Send(new SocialLoginCommand(dto.Provider, dto.Token), ct);
        return Ok(result);
    }
}
