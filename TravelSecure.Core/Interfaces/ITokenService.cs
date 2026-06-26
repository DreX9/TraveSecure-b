using TravelSecure.Core.Entities;

namespace TravelSecure.Core.Interfaces;

public interface ITokenService
{
    string GenerateToken(UserEntity user);
    string GenerateRefreshToken();
}
