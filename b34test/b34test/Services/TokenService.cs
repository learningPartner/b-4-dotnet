using b34test.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace b34test.Services
{
    public class TokenService
    {

        private readonly IConfiguration _config;
        private readonly EmployeeDbContext _context;
        public TokenService(IConfiguration config, EmployeeDbContext context)
        {
            _config = config;
            _context = context;
        }

        public string GenerateToken(string userId, string email, string role)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            // include role claim so [Authorize(Roles = "...")] works
            new Claim(ClaimTypes.Role, role ?? string.Empty)
        };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpireMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshTokenString()
        {
            var randomBytes = new byte[64];
            RandomNumberGenerator.Fill(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        // Issues a new refresh token, stores it on the user row, overwriting any previous one
        public async Task<string> IssueRefreshTokenAsync(UserModel user)
        {
            var refreshToken = GenerateRefreshTokenString();
            var days = double.Parse(_config["Jwt:RefreshTokenExpireDays"]);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(days);

            await _context.SaveChangesAsync();
            return refreshToken;
        }

        public async Task<UserModel?> GetUserByValidRefreshTokenAsync(string refreshToken)
        {
            var user = await _context.UserModels // your DbSet<UserModel>
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

            if (user == null) return null;
            if (user.RefreshTokenExpiryTime == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
                return null;

            return user;
        }

        public async Task RevokeRefreshTokenAsync(UserModel user)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _context.SaveChangesAsync();
        }
    }
}
