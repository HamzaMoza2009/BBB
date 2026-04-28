using Trail_B.Models;

namespace Trail_B.Repos.InterFace
{
    public interface IRide
    {
        List<Ride> GetRides();
        void Add(Ride ride);
    }
}
