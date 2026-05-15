using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FinkiBetsAdmin.Models
{
    public class GamblingUser : IdentityUser
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public double accountBalance { get; set; }
        public ICollection<Ticket> tickets;
    }
}
