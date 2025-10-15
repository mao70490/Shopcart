using Shopcart.Models;

namespace Shopcart.Interface
{
    public interface ITokenService
    {
        string GenerateToken(User user, out DateTime expiresAt);
    }
}
