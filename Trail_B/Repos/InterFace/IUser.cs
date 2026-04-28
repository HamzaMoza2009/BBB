using Trail_B.Models;

namespace Trail_B.Repos.InterFace
{
    public interface IUser
    {
        List<User> GetAllUsers();
        User GetById(int id);
        void Update(User user);
        void Add(User user);
        void Delete(int id);
        public List<User> Search(string Name);
    }
}
