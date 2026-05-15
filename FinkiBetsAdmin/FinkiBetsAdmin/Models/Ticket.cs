using System.ComponentModel.DataAnnotations;

namespace FinkiBetsAdmin.Models
{
    public class Ticket : BaseEntity
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public GamblingUser User { get; set; }
        public double stake { get; set; }
        public double totalOdds { get; set; }
        public bool isClosed { get; set; }
        public virtual ICollection<Bet> bets { get; set; }
    }
}
