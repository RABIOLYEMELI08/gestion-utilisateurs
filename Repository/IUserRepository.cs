using gestion_utilisateurs.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Repository
{
    public interface IUserRepository
    {
        public void Save(User user);  //Enregistrer un utilisateur
        public List<User> GetAllUsers(); // Récupérer la liste des utilisateurs

        public User GetUserById(long id); // Récupérer un utilisateur par son ID
        public void DeleteUser(long id); // Supprimer un utilisateur par son ID
        public void UpdateUser(User user); // Mettre à jour les informations d'un utilisateur
    }
}
