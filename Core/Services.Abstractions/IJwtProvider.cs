using Shared.DTOs.Auth;

namespace Services.Abstractions;
public interface IJwtProvider
{
    (string token, int expiresIn) GenerateToken(TokenUserDto tokenUser, IEnumerable<string> roles);
    string? ValidateToken(string token);
}
