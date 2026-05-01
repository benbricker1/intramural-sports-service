using IntramuralSportsService.Data;
using IntramuralSportsService.Dtos;
using IntramuralSportsService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntramuralSportsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StandingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StandingsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Standing>>> GetStandings()
        {
            return await _context.Standings
                .Include(s => s.Team)
                .OrderByDescending(s => s.Wins)
                .ThenBy(s => s.Losses)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Standing>> GetStanding(int id)
        {
            var standing = await _context.Standings
                .Include(s => s.Team)
                .FirstOrDefaultAsync(s => s.StandingId == id);

            if (standing == null)
            {
                return NotFound();
            }

            return standing;
        }

        [HttpPost]
        public async Task<ActionResult<Standing>> CreateStanding(Standing standing)
        {
            var teamExists = await _context.Teams.AnyAsync(t => t.TeamId == standing.TeamId);

            if (!teamExists)
            {
                return BadRequest("The TeamId does not exist.");
            }

            var standingExists = await _context.Standings.AnyAsync(s => s.TeamId == standing.TeamId);

            if (standingExists)
            {
                return BadRequest("This team already has a standings record.");
            }

            _context.Standings.Add(standing);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStanding), new { id = standing.StandingId }, standing);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStanding(int id, Standing standing)
        {
            if (id != standing.StandingId)
            {
                return BadRequest();
            }

            var teamExists = await _context.Teams.AnyAsync(t => t.TeamId == standing.TeamId);

            if (!teamExists)
            {
                return BadRequest("The TeamId does not exist.");
            }

            _context.Entry(standing).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStanding(int id)
        {
            var standing = await _context.Standings.FindAsync(id);

            if (standing == null)
            {
                return NotFound();
            }

            _context.Standings.Remove(standing);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}