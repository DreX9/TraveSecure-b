namespace TravelSecure.Aplication.Auth.Comands.DTOs;

public class AuthResponse
{
    public string Message { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public string? Token { get; set; }
}
