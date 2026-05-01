namespace IntramuralSportsService.Models
{
    public class Game
    {
        public int GameId { get; set; }

        public DateTime GameDate { get; set; }

        public string Location { get; set; } = string.Empty;

        public int HomeTeamId { get; set; }

        public Team? HomeTeam { get; set; }

        public int AwayTeamId { get; set; }

        public Team? AwayTeam { get; set; }

        public int? HomeScore { get; set; }

        public int? AwayScore { get; set; }

        public bool IsCompleted { get; set; }
    }
}
