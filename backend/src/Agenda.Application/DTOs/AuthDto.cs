namespace Agenda.Application.DTOs;

public record RegisterRequestDto(string Username, string Email, string Password);

public record LoginRequestDto(string Email, string Password);

public record AuthResponseDto(string Token, string Username, string Email, DateTime ExpiresAt);

public record ForgotPasswordRequestDto(string Email);

public record ResetPasswordRequestDto(string Token, string NewPassword);

public record SocialLoginRequestDto(string Provider, string Token);
