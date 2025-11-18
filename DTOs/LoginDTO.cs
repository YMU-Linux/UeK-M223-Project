namespace MyApp.Dto.Login
{
    public class LoginSessionReadDto
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string JwtToken { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}

public class LoginRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class TokenRequestDto
{
    public string AccessToken { get; set; } = string.Empty;
}

}

