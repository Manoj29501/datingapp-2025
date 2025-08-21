using API.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;


namespace API.Controllers
{
    public class MembersController(AppDbContext context) : BaseApiController
    {
        [HttpGet]
          public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
        {
            var members = await context.Users.ToListAsync();
            return members;
        }

        [Authorize]
        [Authorize]
        [HttpGet("{id}")] //localhost:5008/api/members/manoj-id
       public async Task<ActionResult<AppUser>> GetMember(string id)
       {
            var member = await context.Users.FindAsync(id);
            if (member == null) return NotFound();

            return Ok(member);  // Wrap member in Ok()
        }   


    }
}
