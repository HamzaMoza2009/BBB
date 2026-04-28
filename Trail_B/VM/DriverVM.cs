using System.ComponentModel.DataAnnotations.Schema;
using Trail_B.Models;

namespace Trail_B.VM
{
    public class DriverVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? LicenseNumber { get; set; }
        public int Phone { get; set; }
        public string? Status { get; set; }
        public int UserId { get; set; }
        public List <User> users { get; set; } = new List<User> ();
    }
}
