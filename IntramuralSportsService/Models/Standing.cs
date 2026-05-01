namespace IntramuralSportsService.Models
{
    public class Standing
    {
        public int StandingId { get; set; }

        public int TeamId { get; set; }

        public Team? Team { get; set; }

        public int Wins { get; set; }

        public int Losses { get; set; }

        public int PointsFor { get; set; }

        public int PointsAgainst { get; set; }
    }
}
