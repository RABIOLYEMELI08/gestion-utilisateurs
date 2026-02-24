using gestion_utilisateurs.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Service
{
    public interface IUserService
    {
        public void Create(User user);
        public List<User> GetAllUsers();
        public User GetUserById(long id);
        public void UpdateUser(User user);
        public void DeleteUser(long id);

    }
}
