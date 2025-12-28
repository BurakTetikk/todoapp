using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ToDoTask>>> GetMembers()
        {
            var members = await context.Tasks.ToListAsync();
            return members;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ToDoTask>> GetMember(string id)
        {
            var member = await context.Tasks.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return member;
        }
    }
}
