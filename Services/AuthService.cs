
using Microsoft.AspNetCore.Identity;
using TaskManagementApi.Models;

namespace TaskManagementApi.Services
{
    public class AuthService
    {
        private readonly List<AppUser> _users = new();
        private readonly PasswordHasher<AppUser> _passwordHasher = new();

        private int _nextId = 1;

        public AppUser? Register(RegisterRequest request)
        {
            if (_users.Any(u => u.Email == request.Email))
            {
                return null;
            }

            var user = new AppUser
            {
                Id = _nextId++,
                Username = request.Username,
                Email = request.Email,
                Role = "User"
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password
            );

            _users.Add(user);

            return user;
        }

        public AppUser? Login(LoginRequest request)
        {
            var user = _users.FirstOrDefault(
                u => u.Email == request.Email
            );

            if (user == null)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return user;
        }

        // Assign Admin Role
        public bool MakeAdmin(string email)
        {
            var user = _users.FirstOrDefault(
                u => u.Email == email
            );

            if (user == null)
            {
                return false;
            }

            user.Role = "Admin";

            return true;
        }
    }
}
