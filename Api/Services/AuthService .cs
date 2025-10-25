using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Api.Services
{
    public interface IAuthService
    {
        AuthResponse Authenticate(AuthRequest model);
        Users GetById(Guid id);
    }

    // ✅ DTO for SQL result (User + RoleId)
    public class UserWithRoleDto
    {
        public Guid UserId { get; set; }
        public string FName { get; set; }
        public string MName { get; set; }
        public string LName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public Guid RoleId { get; set; }
    }

    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthService(AppDbContext context, IOptions<JwtSettings> jwtSettings)
        {
            _context = context;
            _jwtSettings = jwtSettings.Value;
        }

        public AuthResponse Authenticate(AuthRequest model)
        {
            // ✅ Use DTO instead of Users entity
            var userWithRole = _context.Set<UserWithRoleDto>()
                .FromSqlRaw(@"
                    SELECT fm.UserId, fm.FName, fm.MName, fm.LName, fm.Email, fm.Address, 
                           fm.UserName, fm.Password, ms.RoleId
                    FROM UserRole ms
                    INNER JOIN Users fm ON fm.UserId = ms.UserId
                    INNER JOIN Roles md ON ms.RoleId = md.RoleId
                    WHERE fm.UserName = @Username",
                    new Microsoft.Data.SqlClient.SqlParameter("@Username", model.UserName ?? ""))
                .AsNoTracking()
                .FirstOrDefault();

            if (userWithRole == null)
                return null;

            // ✅ Verify password
            if (!BCrypt.Net.BCrypt.Verify(model.Password, userWithRole.Password))
                return null;

            // ✅ Generate JWT token including RoleId
            var token = GenerateJwtToken(userWithRole.UserId, userWithRole.UserName, userWithRole.RoleId);

            // ✅ Return response with token and role info
            return new AuthResponse
            {
                UserId = userWithRole.UserId,
                UserName = userWithRole.UserName,
                Roleid = userWithRole.RoleId,
                Token = token
            };
        }

        public Users GetById(Guid id)
        {
            return _context.Users.Find(id);
        }

        private string GenerateJwtToken(Guid userId, string username, Guid roleId)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Key);

            // ✅ Add claims including RoleId
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim("roleId", roleId.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    // ✅ JWT Settings model
    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpireMinutes { get; set; }
    }
}
