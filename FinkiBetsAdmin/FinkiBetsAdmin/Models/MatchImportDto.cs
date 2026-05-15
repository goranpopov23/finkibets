namespace FinkiBetsAdmin.Models
{
    public class MatchImportDto
    {
        public string Name { get; set; }
        public DateTime StartTime { get; set; }
        public SportType MatchType { get; set; }
        public List<OddDto> Odds { get; set; }
    }
}
