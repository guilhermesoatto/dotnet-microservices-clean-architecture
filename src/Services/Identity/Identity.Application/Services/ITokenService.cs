namespace Identity.Application.Services;

public interface ITokenService
{
    string GenerateAccessToken(Guid userId, string email);
    string GenerateRefreshToken();
    Guid? ValidateToken(string token);
}
