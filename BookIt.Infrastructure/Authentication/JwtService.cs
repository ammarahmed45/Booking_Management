using BookIt.Application.Interface;
using BookIt.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BookIt.Infrastructure.Authentication
{
    public class JwtService: IJwtService
        {
        private readonly JwtSettings _jwtSettings;
        private readonly UserManager<ApplicationUser> _userManager;

        public JwtService(JwtSettings jwtSettings, UserManager<ApplicationUser> userManager)
        {
            _jwtSettings = jwtSettings;
            _userManager = userManager;
        }
        public async Task<string> GenerateTokenAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId) ??
                throw new InvalidOperationException("User not found");

            if(!user.IsActive)
                throw new InvalidOperationException("User is not active");
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim> { 
            
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(ClaimTypes.Email,user.Email??string.Empty),
                new(ClaimTypes.NameIdentifier,user.Id),
                new(ClaimTypes.Name,$"{user.FirstName} {user.LastName}"),
                new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())

            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var keyBytes = Encoding.UTF8.GetBytes(_jwtSettings.Key);
            if(keyBytes.Length<32)
                throw new InvalidOperationException("JWT Key is too short. It must be at least 32 characters long");
            var key = new SymmetricSecurityKey(keyBytes);
            var credintials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: credintials

                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
