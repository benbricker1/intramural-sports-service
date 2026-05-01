using IntramuralSportsService.Data;
using IntramuralSportsService.Dtos;
using IntramuralSportsService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntramuralSportsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GamesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Game>>> GetGames()
        {
            return await _context.Games
                .Include(g => g.HomeTeam)
                .Include(g => g.AwayTeam)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Game>> GetGame(int id)
        {
            var game = await _context.Games
                .Include(g => g.HomeTeam)
                .Include(g => g.AwayTeam)
                .FirstOrDefaultAsync(g => g.GameId == id);

            if (game == null)
            {
                return NotFound();
            }

            return game;
        }

        [HttpGet("by-sport/{sportId}")]
        public async Task<ActionResult<IEnumerable<Game>>> GetGamesBySport(int sportId)
        {
            var sportExists = await _context.Sports.AnyAsync(s => s.SportId == sportId);

            if (!sportExists)
            {
                return NotFound("Sport not found.");
            }

            return await _context.Games
                .Include(g => g.HomeTeam)
                .Include(g => g.AwayTeam)
                .Where(g => g.HomeTeam!.SportId == sportId || g.AwayTeam!.SportId == sportId)
                .OrderBy(g => g.GameDate)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Game>> CreateGame(Game game)
        {
            var homeTeamExists = await _context.Teams.AnyAsync(t => t.TeamId == game.HomeTeamId);
            var awayTeamExists = await _context.Teams.AnyAsync(t => t.TeamId == game.AwayTeamId);

            if (!homeTeamExists)
            {
                return BadRequest("The HomeTeamId does not exist.");
            }

            if (!awayTeamExists)
            {
                return BadRequest("The AwayTeamId does not exist.");
            }

            if (game.HomeTeamId == game.AwayTeamId)
            {
                return BadRequest("A team cannot play against itself.");
            }

            _context.Games.Add(game);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGame), new { id = game.GameId }, game);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGame(int id, Game game)
        {
            if (id != game.GameId)
            {
                return BadRequest();
            }

            var homeTeamExists = await _context.Teams.AnyAsync(t => t.TeamId == game.HomeTeamId);
            var awayTeamExists = await _context.Teams.AnyAsync(t => t.TeamId == game.AwayTeamId);

            if (!homeTeamExists)
            {
                return BadRequest("The HomeTeamId does not exist.");
            }

            if (!awayTeamExists)
            {
                return BadRequest("The AwayTeamId does not exist.");
            }

            if (game.HomeTeamId == game.AwayTeamId)
            {
                return BadRequest("A team cannot play against itself.");
            }

            _context.Entry(game).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/score")]
        public async Task<IActionResult> UpdateGameScore(int id, GameScoreUpdateDto scoreDto)
        {
            var game = await _context.Games.FindAsync(id);

            if (game == null)
            {
                return NotFound();
            }

            if (game.IsCompleted)
            {
                return BadRequest("This game has already been completed.");
            }

            var homeStanding = await _context.Standings
                .FirstOrDefaultAsync(s => s.TeamId == game.HomeTeamId);

            var awayStanding = await _context.Standings
                .FirstOrDefaultAsync(s => s.TeamId == game.AwayTeamId);

            if (homeStanding == null || awayStanding == null)
            {
                return BadRequest("Both teams must have standings records before entering a score.");
            }

            game.HomeScore = scoreDto.HomeScore;
            game.AwayScore = scoreDto.AwayScore;
            game.IsCompleted = true;

            homeStanding.PointsFor += scoreDto.HomeScore;
            homeStanding.PointsAgainst += scoreDto.AwayScore;

            awayStanding.PointsFor += scoreDto.AwayScore;
            awayStanding.PointsAgainst += scoreDto.HomeScore;

            if (scoreDto.HomeScore > scoreDto.AwayScore)
            {
                homeStanding.Wins++;
                awayStanding.Losses++;
            }
            else if (scoreDto.AwayScore > scoreDto.HomeScore)
            {
                awayStanding.Wins++;
                homeStanding.Losses++;
            }
            else
            {
                return BadRequest("Ties are not supported.");
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<Game>>> GetUpcomingGames()
        {
            return await _context.Games
                .Include(g => g.HomeTeam)
                .Include(g => g.AwayTeam)
                .Where(g => !g.IsCompleted)
                .OrderBy(g => g.GameDate)
                .ToListAsync();
        }

        [HttpGet("completed")]
        public async Task<ActionResult<IEnumerable<Game>>> GetCompletedGames()
        {
            return await _context.Games
                .Include(g => g.HomeTeam)
                .Include(g => g.AwayTeam)
                .Where(g => g.IsCompleted)
                .OrderByDescending(g => g.GameDate)
                .ToListAsync();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGame(int id)
        {
            var game = await _context.Games.FindAsync(id);

            if (game == null)
            {
                return NotFound();
            }

            _context.Games.Remove(game);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}