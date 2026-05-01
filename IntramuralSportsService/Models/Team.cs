using System.Numerics;

namespace IntramuralSportsService.Models
{
    public class Team
    {
        public int TeamId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int SportId { get; set; }

        public Sport? Sport { get; set; }

        public List<Player> Players { get; set; } = new();

        public List<Game> HomeGames { get; set; } = new();

        public List<Game> AwayGames { get; set; } = new();

        public Standing? Standing { get; set; }
    }
}
