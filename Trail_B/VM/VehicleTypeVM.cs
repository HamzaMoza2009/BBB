using System.ComponentModel.DataAnnotations.Schema;
using Trail_B.Models;

namespace Trail_B.VM
{
    public class VehicleTypeVM
    {
        public int VehicleTypeId { get; set; }
        public string? Name { get; set; }
        public int BaseFare { get; set; }
        public int UserId { get; set; }
        public List<User> users { get; set; } = new List<User>();
    }
}
