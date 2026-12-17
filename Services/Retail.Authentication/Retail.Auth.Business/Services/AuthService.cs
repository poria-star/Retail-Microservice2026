using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Retail.Auth.Business.Exceptions;
using Retail.Auth.Business.IServices;
using Retail.Auth.DataAccess.IRepository;
using Retail.Auth.Models.DTOs;
using Retail.Auth.Models.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Retail.Auth.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<AuthUser> _passwordHasher;
        private readonly int _defaultRoleId;

        public AuthService(
            IAuthRepository authRepository,
            IConfiguration configuration)
        {
            _authRepository = authRepository;
            _configuration = configuration;

            _passwordHasher = new PasswordHasher<AuthUser>();
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            // 1. Get user from database
            var user = await _authRepository.GetUserForLoginAsync(
                request.TenantId,
                request.Email);

            // 2. Validate user
            if (user == null || !user.IsActive)
                return null;

            // 3. Validate roles
            if (user.Roles.Count == 0)
                return null;

            // 4. Verify password
            var passwordResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
                return null;

            // 5. Generate JWT
            var token = GenerateJwtToken(user);

            // 6. Return response
            return new LoginResponse
            {
                UserId = user.UserId,
                TenantId = user.TenantId,
                FullName = user.FullName,
                Email = user.Email,
                BranchId = user.BranchId,
                Roles = user.Roles.Select(x => x.RoleName).ToList(),
                Token = token
            };
        }

        private string GenerateJwtToken(AuthUser user)
        {
            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT key missing.");

            var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.UserId.ToString()),

            new Claim(
                ClaimTypes.Name,
                user.FullName),

            new Claim(
                ClaimTypes.Email,
                user.Email),

            new Claim(
                "TenantId",
                user.TenantId.ToString())
        };

            if (user.BranchId.HasValue)
            {
                claims.Add(new Claim(
                    "BranchId",
                    user.BranchId.Value.ToString()));
            }

            // Add all assigned roles
            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(
                    ClaimTypes.Role,
                    role.RoleName));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }


        public async Task<SignUpResponse> SignUpAsync(
        SignUpRequest request)
        {
            // 1. Validate input
            if (request.TenantId <= 0)
                throw new ConflictException("Invalid TenantId.");

            if (string.IsNullOrWhiteSpace(request.FullName))
                throw new ConflictException("Full name is required.");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ConflictException("Email is required.");

            if (string.IsNullOrWhiteSpace(request.Password) ||
                request.Password.Length < 8)
            {
                throw new ConflictException(
                    "Password must contain at least 8 characters.");
            }

            if (request.BranchId.HasValue &&
                request.BranchId.Value <= 0)
            {
                throw new ConflictException("Invalid BranchId.");
            }

            // 2. Normalize values
            string email = request.Email.Trim().ToLowerInvariant();
            string fullName = request.FullName.Trim();

            // 3. Create user entity for password hashing
            var user = new AuthUser
            {
                TenantId = request.TenantId,


                FullName = fullName,
                Email = email,
                BranchId = request.BranchId,
                IsActive = true,

                Roles = new List<AuthRole>
    {
        new AuthRole
        {
            RoleId = request.RoleId
        }
    }
            };
            int roleId = user.Roles.FirstOrDefault()?.RoleId ?? 0;

            // 4. Generate password hash
            string passwordHash = _passwordHasher.HashPassword(
                user,
                request.Password);

            // 5. Call repository
            var result = await _authRepository.SignUpAsync(
                user.TenantId,
                user.FullName,
                user.Email,
                passwordHash,
               roleId,
                user.BranchId);

            // 6. Handle repository result
            if (result.Status == 2)
            {
                throw new ConflictException(
                    "Email is already registered for this tenant.");
            }

            if (result.Status != 1 || result.userid <= 0)
            {
                throw new Exception("User registration failed.");
            }

            // 7. Return response
            return new SignUpResponse
            {
                UserId = result.userid,
                Message = "User registered successfully."
            };
        }

        public Task<SignUpResponse> Dev2(SignUpRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<SignUpResponse> Dev3(SignUpRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
