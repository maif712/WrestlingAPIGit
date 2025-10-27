namespace WrestlingAPIGit.Models
{
    public class CreateMatchDto
    {
        public required string PlayerOneName { get; set; }
        public required string PlayerTwoName { get; set; }
        public required string PlayerOneCountry { get; set; }
        public required string PlayerTwoCountry { get; set; }
        public required int MatchWeight { get; set; }
        public required DateTime DueDate { get; set; }
    }
}
