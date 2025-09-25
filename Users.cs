using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vova1
{
    public class Users
    {
        public class User
        {
            public string Login { get; set; }
            public string Password { get; set; }
        }

        public class UserRepository
        {
            public List<User> _users = new List<User>();

            public UserRepository()
            {
                _users.Add(new User { Login = "1", Password = "1" });
                _users.Add(new User { Login = "login2", Password = "password2" });
            }

            public bool ValidateCredentials(string login, string password)
            {
                return _users.Any(u => u.Login == login && u.Password == password);
            }
        }
    }
}
