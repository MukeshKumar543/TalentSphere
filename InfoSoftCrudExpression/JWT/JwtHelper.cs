using InfoSoftModel;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace InfoSoftCrudExpression
{
    public static class JwtHelper
    {
        public static string GenerateJwtToken(LogInModel user, string secretKey, int expireMinutes = 60)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.Name, user.UserName ?? user.UserEmail),
            new Claim(ClaimTypes.Email, user.UserEmail),
            new Claim("ProfileImage", string.IsNullOrEmpty(user.ProfileImage) ? "/images/default-profile.png" : user.ProfileImage),
            new Claim("RoleId", user.RoleId.ToString() ?? "0"),
            new Claim("EmpCode", user.EmpCode ?? string.Empty),
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "https://localhost:7123/",
                audience: "https://localhost:7123/",
                claims: claims,
                expires: DateTime.Now.AddMinutes(expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

