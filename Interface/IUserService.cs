using Shopcart.DTO;

namespace Shopcart.Interface
{
    public interface IUserService
    {
        Task<AuthResponse?> RegisterAsync(RegisterRequest req);
        Task<AuthResponse?> LoginAsync(LoginRequest req);
    }
}
