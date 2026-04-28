using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Trail_B.Models
{
    public class Ride
    {
        [Key]
        public int RideId { get; set; }
        public string? PickupLocation { get; set; }
        public string? DropoffLocation { get; set; }
        public DateTime RideDateTime { get; set; }
        public int Fare { get; set; }
        public string? Status { get; set; }
        public Driver? Driver { get; set; }
        [ForeignKey("Driver")]
        public int DriverId { get; set; }
        public VehicleType? VehicleType { get; set; }
        [ForeignKey ("VehicleType")]
        public int VehicleTypeId { get; set; }
        public User? User { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
    }
}
