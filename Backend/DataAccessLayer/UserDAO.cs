using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class UserDAO
    {
        private string _email;
        private string _password;

        public string Email { get { return _email; } set { _email = value; } }
        public string Password { get { return _password; } set { _password = value; } }

        public UserController userController { get; set; }
        public bool _isPersistent = false;
        

        public UserDAO(string email, string password)
        {
            _email = email;
            _password = password;
            userController = new UserController();
        }

        internal void persist()
        {
            if (!_isPersistent)
            {
                userController.Insert(this);
                _isPersistent = true;
            }
            return;
        }
    }
}
