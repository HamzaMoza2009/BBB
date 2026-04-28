using Trail_B.Context;
using Trail_B.Models;
using Trail_B.Repos.InterFace;

namespace Trail_B.Repos.Implement
{
    public class RideRepo : IRide
    {
        private readonly My_Context _c;
        public RideRepo(My_Context c)
        {
            _c = c;
        }
        public void Add(Ride ride)
        {
            _c.rides.Add(ride);
            _c.SaveChanges();
        }

        public List<Ride> GetRides()
        {
            return _c.rides.ToList();
        }
    }
}
