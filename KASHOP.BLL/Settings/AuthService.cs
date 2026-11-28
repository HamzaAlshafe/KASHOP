using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace KASHOP.BLL.Settings
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AuthService(UserManager<ApplicationUser> userManger, ITokenService tokenService,SignInManager<ApplicationUser> signInManager, IEmailService emailService)
        {
            _userManager = userManger;
            _tokenService = tokenService;
            _signInManager = signInManager;
            _emailService = emailService;
        }
        public async Task<(bool Success, List<string> Errors)> RegisterAsync(RegisterRequest request)
        {
            var user = request.Adapt<ApplicationUser>();
            var result = await _userManager.CreateAsync(user,request.Password);

            if (!result.Succeeded)
            {
                return (false, result.Errors.Select(e => e.Description).ToList());
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);

            var link = $"https://localhost:7000/api/auth/confirm-email?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailAsync(user.Email,"Confirm Your Email",$"Click here to confirm your email : <a href={link}>Confirm Email</a>");
            return (true, []);
        }

        public async Task<(bool Success, List<string> Errors, LoginResponse response)> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return (false, ["invalid Email or Passsword"], null);

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);
            if (result.IsNotAllowed)
                return (false, ["Confirm Your Email"], null);
            if (result.IsLockedOut)
                return (false, ["Account is locked out, try again later"], null);
            
            if(!result.Succeeded)
                return (false, ["invalid Email or Passsword"], null);

            var token = await _tokenService.GenerateJwtAsync(user);
            var response = new LoginResponse()
            {
                Token = token
            };
            return (true, [], response);

        }

        public async Task<(bool Success,string Error)> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if(user is null)
                return (false, "Invalid Confirmation Link");

            if(user.EmailConfirmed)
                return (false, "Email is already confirmed");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded ? (true, null) : (false, "Email confirmation failed");
        }
        
    }
}
