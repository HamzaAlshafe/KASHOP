using KASHOP.BLL.Common;
using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace KASHOP.BLL
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configration;
        private readonly UserManager<ApplicationUser> _userManager;

        public TokenService(IConfiguration configration, UserManager<ApplicationUser> userManager)
        {
            _configration = configration;
            _userManager = userManager;
        }
        public async Task<Result<string>> GenerateJwtAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var userClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Role,string.Join(",",roles))

            };
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configration["Jwt:SecretKey"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configration["Jwt:Issuer"],
                audience: _configration["Jwt:Audience"],
                claims: userClaims,
                expires: DateTime.Now.AddDays(5),
                 signingCredentials: credentials
        );
            return Result<string>.Success(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}
