namespace IntramuralSportsService.Models
{
    public class Player
    {
        public int PlayerId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int TeamId { get; set; }

        public Team? Team { get; set; }
    }
}
