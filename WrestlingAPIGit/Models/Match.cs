namespace WrestlingAPIGit.Models
{
    public class Match
    {
        public Guid Id { get; set; }
        public required string PlayerOneName { get; set; }
        public required string PlayerTwoName { get; set; }

        public required string PlayerOneCountry { get; set; }
        public required string PlayerTwoCountry { get; set; }

        public int PlayerOneScore { get; set; }
        public int PlayerTwoScore { get; set; }

        public string? WinnerName { get; set; }
        public required int MatchWeight { get; set; }
        public bool IsFinished { get; set; }
        public DateTime DueDate { get; set; }
    }
}
