using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PersonalExpenseManager.Core.Entities;
using PersonalExpenseManager.Infrastructure.Data;
using PersonalExpenseManager.Shared.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PersonalExpenseManager.Services
{
   
    
      
        public class AuthService : IAuthService
        {
            private readonly IPasswordHasher<User> _passwordHasher;
            private readonly IConfiguration _configuration;
            private readonly ApplicationDbContext _context;

            public AuthService(IPasswordHasher<User> passwordHasher, IConfiguration configuration, ApplicationDbContext context)
            {
                _passwordHasher = passwordHasher;
                _configuration = configuration;
                _context = context;
            }

            public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDTO)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDTO.Email);

                if (user == null || !user.IsActive)
                    throw new UnauthorizedAccessException("Invalid credentials");

                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDTO.Password);

                if (result == PasswordVerificationResult.Failed)
                    throw new UnauthorizedAccessException("Invalid credentials");

                var token = await GenerateJwtTokenAsync(user);

                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return new AuthResponseDTO
                {
                    Token = token,
                    Expiration = DateTime.UtcNow.AddDays(7),
                    User = new UserDTO
                    {
                        UserId = user.UserId,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName
                    }
                };
            }

            public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDTO)
            {
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == registerDTO.Email);
                if (existingUser != null)
                    throw new InvalidOperationException("User already exists");

                var user = new User
                {
                    Email = registerDTO.Email,
                    FirstName = registerDTO.FirstName,
                    LastName = registerDTO.LastName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                user.PasswordHash = _passwordHasher.HashPassword(user, registerDTO.Password);

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var token = await GenerateJwtTokenAsync(user);

                return new AuthResponseDTO
                {
                    Token = token,
                    Expiration = DateTime.UtcNow.AddDays(7),
                    User = new UserDTO
                    {
                        UserId = user.UserId,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName
                    }
                };
            }

            public async Task<string> GenerateJwtTokenAsync(User user)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"]);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
                }),
                    Expires = DateTime.UtcNow.AddDays(7),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                    Issuer = _configuration["Jwt:Issuer"],
                    Audience = _configuration["Jwt:Audience"]
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }

      
    }
    }

