using gestion_utilisateurs.Model;
using gestion_utilisateurs.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Controller
{
    public class UserController
    {
        // on utilise une objet de type IUserService et non de type UserService pour une meilleur flexibilité du programme
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        public void CreateUser(long id, string firstName, string lastName, string email)
        {
            try
            {
                User user = new User(id, firstName, lastName, email);
                _userService.Create(user);
                //si la création de l'utilisateur est réussie, on affiche un message de succès
                Console.WriteLine("*** Utilisateur créé avec succès ***");
            }
            catch (Exception ex)
            {
                //on capture l'exception lancé depuis le service et on affiche un message d'erreur
                Console.WriteLine($"Erreur lors de la création de l'utilisateur: {ex.Message}");

            }
        }
        public void GetUserById(long id)
        {
            try
            {
                User user = _userService.GetUserById(id);
                Console.WriteLine(user);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération de l'utilisateur: {ex.Message}");
            }
        }
        public void AfficherUtilisateurs()
        {
            try
            {
                List<User> users = _userService.GetAllUsers();
                if (!users.Any())
                {
                    Console.WriteLine("\nListe d'utilisateurs vide.");
                    return;
                }
                users.ForEach(user => Console.WriteLine(user));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'affichage des utilisateurs: {ex.Message}");
            }
        }
        public void UpdateUser(User user)
        {
            try
            {
                _userService.UpdateUser(user);
                Console.WriteLine("*** Utilisateur mis à jour avec succès ***");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour de l'utilisateur: {ex.Message}");
            }
        }
        public void DeleteUser(long id)
        {
            try
            {
                _userService.DeleteUser(id);
                Console.WriteLine("*** Utilisateur supprimé avec succès ***");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression de l'utilisateur: {ex.Message}");
            }
        }
    }
}
