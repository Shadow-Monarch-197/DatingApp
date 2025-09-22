using DatingApp.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DatingApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace DatingApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(DataContext context) : ControllerBase
    {
        [HttpGet]

        public async Task<ActionResult<IEnumerable<AppUser>>> GetUsers()
        {   
            var users = await context.Users.ToListAsync(); //async version of ToList()

            return Ok(users);
        }

        [HttpGet("{id:int}")]

        public async Task<ActionResult<AppUser>> GetUser(int id)
        {
            var user = await context.Users.FindAsync(id); //async version of Find()

            if (user == null) return NotFound();

            return Ok(user);
        }

    }
}
