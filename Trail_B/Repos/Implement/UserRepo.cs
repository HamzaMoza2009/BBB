using Trail_B.Context;
using Trail_B.Models;
using Trail_B.Repos.InterFace;

namespace Trail_B.Repos.Implement
{
    public class UserRepo : IUser
    {
        private readonly My_Context _c;
        public UserRepo(My_Context c)
        {
            _c = c;
        }
        public List<User> GetAllUsers()
        {
            return _c.users.ToList();
        }
        public User GetById(int id)
        {
            return _c.users.Find(id);
        }
        public void Add(User user)
        {
            _c.users.Add(user);
            _c.SaveChanges();
        }
        public void Update(User user)
        {
            _c.users.Update(user);
            _c.SaveChanges();
        }
        public void Delete(int id)
        {
            var res = _c.users.Find(id);
            if (res != null)
            {
                _c.users.Remove(res);
                _c.SaveChanges();
            }
        }

        public List<User> Search(string Name)
        {
            var t = _c.users.AsQueryable();
            if (!string.IsNullOrEmpty(Name))
            {
                t = t.Where(a => a.Name.Contains(Name));

            }
            return t.ToList();
        }
    }
}
