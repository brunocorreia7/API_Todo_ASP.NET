namespace TodoApi.Services;

public sealed record AuthSettings(string Username, string Password, string Key, string Issuer, string Audience);
