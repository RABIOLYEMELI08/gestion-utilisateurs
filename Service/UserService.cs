using gestion_utilisateurs.Model;
using gestion_utilisateurs.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Service
{
    public class UserService : IUserService
    {
        // on utilise une objet de type IUserRepository et non de type repository pour une meilleur flexibilité du programme
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public void Create(User user)
        {
            if (string.IsNullOrWhiteSpace(user.FirstName)) //on verifie que le prénom n'est pas null ou vide ou composé uniquement d'espaces
                throw new Exception("Le prénom est obligatoire"); 

            if (string.IsNullOrWhiteSpace(user.Email)) //on verifie que l'email n'est pas null ou vide ou composé uniquement d'espaces
                throw new Exception("Email obligatoire");

            if (_userRepository.GetAllUsers().Any(u => u.Email == user.Email)) //on verifie que l'email n'est pas déjà utilisé par un autre utilisateur
                throw new Exception("Email déjà utilisé");

            _userRepository.Save(user); //on enregistre l'utilisateur dans la base de données 
        }

        public void DeleteUser(long id)
        {
            User user = _userRepository.GetUserById(id); //on verifie que l'utilisateur existe avant de le supprimer
            if (user == null)
                throw new Exception("Utilisateur non trouvé"); //si l'utilisateur n'existe pas on lance une exception
            _userRepository.DeleteUser(id); //si l'utilisateur existe on le supprime de la base de données
        }

        public User GetUserById(long id)
        {
            User user = _userRepository.GetUserById(id);
            if (user == null)
                throw new Exception("Utilisateur non trouvé");
            return user;
        }

        public List<User> GetAllUsers()
        {
            List<User> users = _userRepository.GetAllUsers(); //on récupère tous les utilisateurs de la liste (notre fausse base de données
            if (users == null || !users.Any()) //on verifie que la liste n'est pas null ou vide, si c'est le cas on lance une exception
                throw new Exception("Aucun utilisateur trouvé");
            return users;
        }

        public void UpdateUser(User user)
        {
            User u = _userRepository.GetUserById(user.Id);
            if (u == null)
                throw new Exception("Utilisateur non trouvé");
            _userRepository.UpdateUser(user);
        }

    }
}
