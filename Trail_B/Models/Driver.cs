using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Trail_B.Models
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }
        public string? Name { get; set; }
        public string? LicenseNumber { get; set; }
        public int Phone { get;set; }
        public string? Status { get;set; }
        public User User { get; set; }
        [ForeignKey ("User")]
        public int UserId { get;set; }
        public List <Ride> rides { get; set; } = new List<Ride> ();
    }
}
