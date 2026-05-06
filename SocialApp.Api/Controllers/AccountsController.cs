using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialApp.Api.Data;
using SocialApp.Api.DTOs;
using SocialApp.Api.Interfaces;
using SocialApp.Api.Models.Auth;
using System.Security.Cryptography;
using System.Text;

namespace SocialApp.Api.Controllers;


public class AccountsController(ApplicationDbContext context,
                                ITokenService tokenService) : BaseApiController
{
    [HttpPost]
    [Route("register")]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterDto registerDto)
    {
        if (await UserExists(registerDto.Username))
            return BadRequest("Username is already exists.");

        using var hmac = new HMACSHA512();

        var user = new AppUser
        {
            UserName = registerDto.Username.ToLower(),
            PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password)),
            PasswordSalt = hmac.Key
        };

        await context.AppUsers.AddAsync(user);
        await context.SaveChangesAsync();

        return new UserDto
        {
            Username = user.UserName,
            Token = tokenService.CreateTokenAsync(user),
        };
    }

    [HttpPost]
    [Route("login")]
    public async Task<ActionResult<UserDto>> Login([FromBody] LoginDto loginDto)
    {
        var user = await context.AppUsers.SingleOrDefaultAsync(
                       x => x.UserName.ToLower().Equals(loginDto.Username.ToLower()));

        if (user is null)
            return Unauthorized("Invalid username or password");

        using var hmac = new HMACSHA512(user.PasswordSalt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

        for (int i = 0; i < computedHash.Length; i++)
        {
            if (computedHash[i] != user.PasswordHash[i])
                return Unauthorized("Invalid username or password");
        }

        return new UserDto
        {
            Username = user.UserName,
            Token = tokenService.CreateTokenAsync(user),
        };
    }

    private async Task<bool> UserExists(string username)
    {
        return await context
                     .AppUsers
                     .AnyAsync(x => x.UserName.ToLower().Equals(username.ToLower()));
    }
}
