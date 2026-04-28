using Trail_B.Models;

namespace Trail_B.Repos.InterFace
{
    public interface IVehicleType
    {
        List<VehicleType> GetVehicleTypes();
        void Add(VehicleType vehicle);
    }
}
