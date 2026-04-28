using System.ComponentModel.DataAnnotations.Schema;
using Trail_B.Models;

namespace Trail_B.VM
{
    public class RIdeVM
    {
        public int RideId { get; set; }
        public string? PickupLocation { get; set; }
        public string? DropoffLocation { get; set; }
        public DateTime RideDateTime { get; set; }
        public int Fare { get; set; }
        public string? Status { get; set; }        
        public int DriverId { get; set; }        
        public int VehicleTypeId { get; set; }       
        public int UserId { get; set; }
        public List<Driver> drivers { get; set; } = new List<Driver>();
        public List<VehicleType> vehicleTypes { get; set; } = new List<VehicleType>();
        public List<User> users { get; set; } = new List<User>();
    }
}
