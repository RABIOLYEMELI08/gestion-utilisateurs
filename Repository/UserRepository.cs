using gestion_utilisateurs.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Repository
{
    public class UserRepository : IUserRepository
    {

        private List<User> users = new List<User>();

        public void Save(User user)
        {
            users.Add(user); //Ajouter le user passé en paramètre à la liste de users
        }
        public List<User> GetAllUsers()
        {
            //Retourner une nouvelle liste de users contenant les éléments de la liste de users existante pour éviter les modifications externes à la liste  originale
            return new List<User>(users);
        }

        public User GetUserById(long id)
        {
            //Dans la liste de user on recupère le user dont l'id correspond à celui passer en paramètre 
            User user = users.FirstOrDefault(x =>  x.Id == id);
            return user; //Retourner le user trouvé et null si aucun user n'est trouvé
        }

        public void UpdateUser(User user)
        {
            User userExits = users.FirstOrDefault(x => x.Id == user.Id); //Dans la liste de users on recupère le user dont l'id correspond à celui du user passé en paramètre
            if (userExits != null)
            {
                userExits.FirstName = user.FirstName;
                userExits.LastName = user.LastName;
                userExits.Email = user.Email;
            }
        }
        public void DeleteUser(long id)
        {
            User user = users.FirstOrDefault(x => x.Id == id);
            if (user != null)
                users.Remove(user); //Dans la liste de users on recupère le user dont l'id correspond à celui passer en paramètre et si le user existe on le supprime de la liste

        }
    }
}
