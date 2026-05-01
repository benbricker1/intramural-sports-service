using IntramuralSportsService.Data;
using IntramuralSportsService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntramuralSportsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sport>>> GetSports()
        {
            return await _context.Sports
                .Include(s => s.Teams)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Sport>> GetSport(int id)
        {
            var sport = await _context.Sports
                .Include(s => s.Teams)
                .FirstOrDefaultAsync(s => s.SportId == id);

            if (sport == null)
            {
                return NotFound();
            }

            return sport;
        }

        [HttpPost]
        public async Task<ActionResult<Sport>> CreateSport(Sport sport)
        {
            _context.Sports.Add(sport);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSport), new { id = sport.SportId }, sport);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSport(int id, Sport sport)
        {
            if (id != sport.SportId)
            {
                return BadRequest();
            }

            _context.Entry(sport).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSport(int id)
        {
            var sport = await _context.Sports.FindAsync(id);

            if (sport == null)
            {
                return NotFound();
            }

            _context.Sports.Remove(sport);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}