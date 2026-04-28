using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Trail_B.Models
{
    public class VehicleType
    {
        [Key]
        public int VehicleTypeId { get; set; }
        public string? Name { get; set; }
        public int BaseFare { get; set; }
        public User? User { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        public List <Ride> rides { get; set; } = new List<Ride>();
    }
}
