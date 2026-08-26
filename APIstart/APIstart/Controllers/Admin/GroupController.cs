

using APIstart.Data;
using APIstart.Helpers.DTOs.Groups;
using APIstart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIstart.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly AppDbContext _context;
        public GroupController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task <IActionResult> Create([FromBody] GroupCreateDto request)
        {
            await _context.Groups.AddAsync(new Group
            {
                Name = request.Name,
                RoomId = request.RoomId
            });
            await _context.SaveChangesAsync();
            return Ok();

        }

        [HttpGet]
        public async Task <IActionResult> GetAll()
        {
        var groups = await _context.Groups.Select(m => new GroupDto
            {
                Id = m.Id,
                Name = m.Name,
                RoomId = m.RoomId
            }).ToListAsync();
            return Ok(groups);
        }

      
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();
            _context.Groups.Remove(group);
            await _context.SaveChangesAsync();
            return Ok();
          
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromBody] GroupEditDto request)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();
            group.Name = request.Name;
            group.RoomId = request.RoomId;
            await _context.SaveChangesAsync();
            return Ok();

           
        }

        [HttpGet]
        public async Task<IActionResult> SearchByName([FromQuery] string searchText)
        {
            var group = await _context.Groups.Where(m => m.Name.Contains(searchText))
                                             .Select(m => new GroupDto
                                             {
                                                 Id = m.Id,
                                                 Name = m.Name,
                                                 RoomId = m.RoomId
                                             }).ToListAsync();
            return Ok(group);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group == null) return NotFound();

            var groupDto = new GroupDto
            {
                Id = group.Id,
                Name = group.Name,
                RoomId = group.RoomId
            };
            return Ok(groupDto);

        }

    }
}
