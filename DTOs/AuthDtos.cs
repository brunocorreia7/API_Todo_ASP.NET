using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public record LoginRequest(
    [Required, StringLength(100, MinimumLength = 1)] string Username,
    [Required, StringLength(256, MinimumLength = 1)] string Password);

public record LoginResponse(string AccessToken, string TokenType, int ExpiresIn);
