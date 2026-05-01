namespace IntramuralSportsService.Models
{
    public class Sport
    {
        public int SportId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Season { get; set; } = string.Empty;

        public List<Team> Teams { get; set; } = new();
    }
}
