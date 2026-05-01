using IntramuralSportsService.Data;
using IntramuralSportsService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntramuralSportsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TeamsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams()
        {
            return await _context.Teams
                .Include(t => t.Sport)
                .Include(t => t.Players)
                .Include(t => t.Standing)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Team>> GetTeam(int id)
        {
            var team = await _context.Teams
                .Include(t => t.Sport)
                .Include(t => t.Players)
                .Include(t => t.Standing)
                .FirstOrDefaultAsync(t => t.TeamId == id);

            if (team == null)
            {
                return NotFound();
            }

            return team;
        }

        [HttpPost]
        public async Task<ActionResult<Team>> CreateTeam(Team team)
        {
            var sportExists = await _context.Sports.AnyAsync(s => s.SportId == team.SportId);

            if (!sportExists)
            {
                return BadRequest("The SportId does not exist.");
            }

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTeam), new { id = team.TeamId }, team);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeam(int id, Team team)
        {
            if (id != team.TeamId)
            {
                return BadRequest();
            }

            var sportExists = await _context.Sports.AnyAsync(s => s.SportId == team.SportId);

            if (!sportExists)
            {
                return BadRequest("The SportId does not exist.");
            }

            _context.Entry(team).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("{id}/roster")]
        public async Task<IActionResult> GetTeamRoster(int id)
        {
            var team = await _context.Teams
                .Include(t => t.Players)
                .FirstOrDefaultAsync(t => t.TeamId == id);

            if (team == null)
            {
                return NotFound("Team not found.");
            }

            var roster = new
            {
                team.TeamId,
                TeamName = team.Name,
                Players = team.Players.Select(p => new
                {
                    p.PlayerId,
                    p.FirstName,
                    p.LastName,
                    p.Email
                })
            };

            return Ok(roster);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team == null)
            {
                return NotFound();
            }

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}