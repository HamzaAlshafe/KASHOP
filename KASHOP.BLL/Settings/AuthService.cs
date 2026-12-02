using KASHOP.BLL.Common;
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
        public async Task<Result<bool>> RegisterAsync(RegisterRequest request)
        {
            var user = request.Adapt<ApplicationUser>();
            var result = await _userManager.CreateAsync(user,request.Password);

            if (!result.Succeeded)
            {
                return Result<bool>.Validation(result.Errors.Select(e => e.Description).ToList());
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);

            var link = $"https://localhost:7000/api/auth/confirm-email?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailAsync(user.Email,"Confirm Your Email",$"Click here to confirm your email : <a href={link}>Confirm Email</a>");
            return Result<bool>.Success(true);
        }

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
            return Result<LoginResponse>.UnAuthorized(["invalid Email or Passsword"]);

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);
            if (result.IsNotAllowed)
                 return Result<LoginResponse>.UnAuthorized(["Confirm Your Email"]);
            if (result.IsLockedOut)
                 return Result<LoginResponse>.UnAuthorized(["Account is locked out, try again later"]);

            if (!result.Succeeded)
                return Result<LoginResponse>.UnAuthorized(["invalid Email or Passsword"]);

            var token = await _tokenService.GenerateJwtAsync(user);
            return Result<LoginResponse>.Success(new LoginResponse { Token = token.Data });

        }

        public async Task<Result<bool>> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if(user is null)
                return Result<bool>.Validation(["Invalid Confirmation Link"]);

            if (user.EmailConfirmed)
                return Result<bool>.Success(true);

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded ? Result<bool>.Success(true) : Result<bool>.Validation(["Email confirmation failed"]);
        }
        
    }
    
}
