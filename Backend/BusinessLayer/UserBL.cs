using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class UserBL
    {
        //fields
        private string _email;
        private string _password;
        private bool _loggedIn;
        private UserDAO _userDAO;

        //properties
        public string Email { get { return _email; } set { _email = value; } }
        public string Password { get { return _password; } set { _password = value; } }
        public bool LoggedIn { get { return _loggedIn; } set { _loggedIn = value; } }

        //ctor
        public UserBL(string email, string password, bool loggedIn) 
        {
            _email = email;
            _password = password;
            _loggedIn = loggedIn;
            _userDAO = new UserDAO(this._email, this._password);
            _userDAO.persist();
        }

        public UserBL(UserDAO userDAO)
        {
            _email=userDAO.Email;
            _password=userDAO.Password;
            _loggedIn = false;
            _userDAO = userDAO;
            _userDAO._isPersistent = true;
        }
    }
}
