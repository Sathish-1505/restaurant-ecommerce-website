using System.ComponentModel.DataAnnotations;

namespace Website.Models
{
    public class Reservation
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required,EmailAddress]
        public string EmailId { get; set; }
        [Required]
        public DateTime Datetime { get; set; }
        [Required]
        public int NumberofPeople { get; set; }
        public string SpecialRequest { get; set; }
    }
}
