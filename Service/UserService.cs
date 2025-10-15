using Microsoft.AspNetCore.Identity;
using Shopcart.DTO;
using Shopcart.Interface;
using Shopcart.Models;

namespace Shopcart.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly ITokenService _tokenService;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserService(IUserRepository repo, ITokenService tokenService)
        {
            _repo = repo;
            _tokenService = tokenService;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest req)
        {
            var existing = await _repo.GetByEmailAsync(req.Email);
            if (existing != null) return null; // already exists

            var user = new User
            {
                Username = req.Username,
                Email = req.Email,
                CreatedAt = DateTime.Now
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, req.Password);

            await _repo.CreateAsync(user);

            var token = _tokenService.GenerateToken(user, out var expiresAt);
            return new AuthResponse { Token = token, ExpiresAt = expiresAt };
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest req)
        {
            var user = await _repo.GetByEmailAsync(req.Email);
            if (user == null) return null;

            var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
            if (verify == PasswordVerificationResult.Failed) return null;

            var token = _tokenService.GenerateToken(user, out var expiresAt);
            return new AuthResponse { Token = token, ExpiresAt = expiresAt };
        }
    }
}
