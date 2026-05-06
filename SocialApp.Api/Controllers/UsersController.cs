using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialApp.Api.Data;
using SocialApp.Api.Models.Auth;

namespace SocialApp.Api.Controllers;

public class UsersController(ApplicationDbContext context) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppUser>>> GetUsers()
    {
        return await context.AppUsers.ToListAsync();
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<AppUser>> GetUser(int id)
    {
        var user = await context.AppUsers.FindAsync(id);

        if (user is null)
            return NotFound();

        return user;
    }
}
