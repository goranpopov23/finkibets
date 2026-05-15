using System.ComponentModel.DataAnnotations;

namespace FinkiBetsAdmin.Models
{
    public class OddSelection : BaseEntity
    {
        public Guid Id { get; set; }
        public Guid MatchId { get; set; }
        public Match Match { get; set; }
        public string Label { get; set; } 
        public double Odds { get; set; } 
    }
}
