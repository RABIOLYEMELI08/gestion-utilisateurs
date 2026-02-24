using gestion_utilisateurs.Controller;
using gestion_utilisateurs.Model;
using gestion_utilisateurs.Repository;
using gestion_utilisateurs.Service;
using System;
namespace gestion_utilisateurs
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IUserRepository  repository = new UserRepository();
            IUserService service = new UserService(repository);
            UserController controller = new UserController(service);

            bool continuer = true;
            do
            {
                Console.WriteLine("\n===== GESTION DES UTILISATEURS =====");
                Console.WriteLine("1. Ajouter un utilisateur");
                Console.WriteLine("2. Afficher tous les utilisateurs");
                Console.WriteLine("3. Rechercher un utilisateur par ID");
                Console.WriteLine("4. Mettre à jour un utilisateur");
                Console.WriteLine("5. Supprimer un utilisateur");
                Console.WriteLine("6. Quitter");

                Console.Write("Choisissez une option: ");
                string choix = Console.ReadLine();

                switch(choix)
                {
                    case "1": // ici on reupère les inormation de l'utilsateur et on les envoie au controller pour créer un nouvel utilisateur
                        Console.Write("Entrez l'ID de l'utilisateur:");
                        long id = long.Parse(Console.ReadLine());

                        Console.Write("Entrez le nom de l'utilisateur:");
                        string firstName = Console.ReadLine();

                        Console.Write("Entrez le prénom de l'utilisateur:");
                        string lastName = Console.ReadLine();

                        Console.Write("Entrez l'email de l'utilisateur:");
                        string email = Console.ReadLine();
                        controller.CreateUser(id, firstName, lastName, email); //création de l'utilisateur en appelant la méthode du controller
                        break;
                    case "2":
                        controller.AfficherUtilisateurs(); //affichage de tous les utilisateurs en appelant la méthode du controller
                        break;
                    case "3": //on recupère l'id de l'utilisateur à rechercher et on appelle la méthode du controller pour afficher les informations de cet utilisateur
                        Console.Write("Entrez l'id de l'utiliateur à rechercher :");
                        long searchId = long.Parse(Console.ReadLine());
                        controller.GetUserById(searchId);
                        break;
                    case "4": //on recupère les nouvelles informations de l'utilisateur à mettre à jour et on appelle la méthode du controller pour mettre à jour cet utilisateur
                        Console.Write("Entrez l'id de l'utilisateur à mettre à jour :");
                        long updateId = long.Parse(Console.ReadLine());

                        Console.Write("Entrez le nouveau nom de l'utilisateur:");
                        string newFirstName = Console.ReadLine();

                        Console.Write("Entrez le nouveau prénom de l'utilisateur:");
                        string newLastName = Console.ReadLine();

                        Console.Write("Entrez le nouvel email de l'utilisateur:");
                        string newEmail = Console.ReadLine();

                        User userUpdate = new User(updateId, newFirstName, newLastName, newEmail);
                        controller.UpdateUser(userUpdate); //Mise à jour de l'utilisateur en appelant la méthode du controller
                        break;
                    case "5": //on recupère l'id de l'utilisateur à supprimer et on appelle la méthode du controller pour supprimer cet utilisateur
                        Console.Write("Entrez l'id de l'utilisateur à supprimer");
                        long deleteId = long.Parse(Console.ReadLine());
                        controller.DeleteUser(deleteId); //Suppression de l'utilisateur en appelant la méthode du controller
                        break;
                    case "6":
                        continuer = false; //Quitter le programme
                        Console.Write("Au revoir!");
                        break;
                    default:
                        Console.Write("Choix non disponible.");
                        break;
                }

            } while (continuer);
        }
    }
}
