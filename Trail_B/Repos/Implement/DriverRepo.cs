using Trail_B.Context;
using Trail_B.Models;
using Trail_B.Repos.InterFace;

namespace Trail_B.Repos.Implement
{
    public class DriverRepo : IDriver
    {
        private readonly My_Context _c;
        public DriverRepo(My_Context c)
        {
            _c = c;
        }
        public void Add(Driver driver)
        {
            _c.drivers.Add(driver);
            _c.SaveChanges();
        }

        public List<Driver> GetDrivers()
        {
            return _c.drivers.ToList();
        }
    }
}
