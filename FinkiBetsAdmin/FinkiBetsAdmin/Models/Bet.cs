namespace FinkiBetsAdmin.Models
{
    public class Bet : BaseEntity
    {
        public Guid Id { get; set; }
        public Guid? TicketId { get; set; }
        public Ticket? Ticket { get; set; }
        public Guid? OddSelectionId { get; set; }
        public OddSelection? OddSelection { get; set; }
    }
}
