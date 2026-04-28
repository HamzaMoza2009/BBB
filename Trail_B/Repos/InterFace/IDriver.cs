using Trail_B.Models;

namespace Trail_B.Repos.InterFace
{
    public interface IDriver
    {
        List<Driver> GetDrivers();
        void Add(Driver driver);
    }
}
