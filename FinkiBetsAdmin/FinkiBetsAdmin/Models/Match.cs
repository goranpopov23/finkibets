using System.ComponentModel.DataAnnotations;

namespace FinkiBetsAdmin.Models
{
    public enum SportType
    {
        Football,
        Basketball
    }
    public class Match : BaseEntity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public DateTime startTime { get; set; }
        public SportType? matchType { get; set; }
        public virtual ICollection<OddSelection> odds { get; set; } = new List<OddSelection>();
    }
}
