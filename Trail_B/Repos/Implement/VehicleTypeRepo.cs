using Trail_B.Context;
using Trail_B.Models;
using Trail_B.Repos.InterFace;

namespace Trail_B.Repos.Implement
{
    public class VehicleTypeRepo : IVehicleType
    {
        private readonly My_Context _c;
        public VehicleTypeRepo(My_Context c)
        {
            _c = c;
        }
        public void Add(VehicleType vehicle)
        {
            _c.vehicleTypes.Add(vehicle);
            _c.SaveChanges();
        }

        public List<VehicleType> GetVehicleTypes()
        {
            return _c.vehicleTypes.ToList();
        }
    }
}
