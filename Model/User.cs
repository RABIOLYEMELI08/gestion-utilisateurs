using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestion_utilisateurs.Model
{
    public class User
    {
        private long _Id;
        private string _FirstName;
        private string _LastName;
        private string _Email;
        
        public long Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        public string FirstName 
        {
            get { return _FirstName; }
            set { _FirstName = value; }
        }
        public string LastName
        {
            get { return _LastName; }
            set { _LastName = value; }
        }
        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        public override string ToString()
        {
            return $" Id: {Id}\n Nom: {FirstName}\n Prénom: {LastName}\n Email: {Email}\n";
        }

        public User(long id, string firstName, string lastName, string email)
        {
            _Id = id;
            _FirstName = firstName;
            _LastName = lastName;
            _Email = email;
        }
        public User()
        {

        }
    }
}
