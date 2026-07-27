using System.ComponentModel.DataAnnotations;

namespace Website.Models
{
    public class Loging
    {
        [Key]
        public Guid Id { get; set; }
        [Required, EmailAddress]
        public string EmailId { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
