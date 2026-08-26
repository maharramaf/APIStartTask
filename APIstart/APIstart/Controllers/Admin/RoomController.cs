using APIstart.Data;
using APIstart.Helpers.DTOs.Groups;
using APIstart.Helpers.DTOs.Rooms;
using APIstart.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Drawing.Printing;

namespace APIstart.Controllers.Admin
{
    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly AppDbContext _context;
        public RoomController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task <IActionResult> Create([FromBody]RoomCreateDto request)
        {
            await _context.Rooms.AddAsync(new Room
            {
                Name = request.Name,
                Capacity = request.Capacity
            });
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
       public async Task<IActionResult> GetAll()
        {
            var rooms = await _context.Rooms.Select(m => new RoomDto
            {
                Name = m.Name,
                Capacity = m.Capacity
            }).ToListAsync();
            return Ok(rooms);
        }


        [HttpDelete("{id}")]

        public async Task <IActionResult>Delete([FromRoute] int id)
        {
            var rooms = await _context.Rooms.FindAsync(id);
            if (rooms == null) return NotFound();
            _context.Rooms.Remove(rooms);
            await _context.SaveChangesAsync();
            return Ok();
         
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromBody] RoomEditDto request)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return NotFound();
            room.Name = request.Name;
            room.Capacity = request.Capacity;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> SearchByName([FromQuery] string searchText)
        {
            var room = await _context.Rooms.Where(m => m.Name.Contains(searchText))
                                             .Select(m => new RoomDto
                                             {
                                                 Id = m.Id,
                                                 Name = m.Name,
                                                 Capacity = m.Capacity
                                             }).ToListAsync();
            return Ok(room);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return NotFound();

            var roomDto = new RoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Capacity = room.Capacity
            };
            return Ok(roomDto);


        }   
    }
}
