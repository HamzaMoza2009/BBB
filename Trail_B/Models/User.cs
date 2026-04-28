using System.ComponentModel.DataAnnotations;

namespace Trail_B.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(9, ErrorMessage = "The Password Must Be More Than 8")]
        public int Password { get;set; }
        [Required]
        [StringLength(11)]
        public string Phone { get; set; }
        public string Role { get;set; }
        public List <Driver> drivers { get; set; } = new List<Driver> ();
        public List <VehicleType> vehicleTypes { get; set; } = new List<VehicleType> ();
        public List <Ride> rides { get; set; }= new List<Ride> ();
    }
}
