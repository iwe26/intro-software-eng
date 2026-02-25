using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.AuthenticatorModule;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.ExceptionsMoodle;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    public class UserFacade
    {
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //fields
        internal Dictionary<string, UserBL> _users;

        //properties
        internal Dictionary<string, UserBL> Users { get { return _users; } }
        //method

        //ctor
        public UserFacade()
        {
            _users = new Dictionary<string, UserBL>();
        }

        /*
        * Preconditions: user is not sign in
        * Postconditions: user is logged in
        * Exceptions: InvaliddArgumentExceptions, IncorrectCredentionlsException (email is in use already).
        * Input: email and password - in order to create the user
        * Output: Json representation of response object
        */
        internal void SignIn(string email, string password)
        {
            Authenticator au = new Authenticator(this);
            au.CorrectEmailInput(email);
            au.CorrectPasswordInput(password);
            if (_users.ContainsKey(email))
            {
                if (_users[email].Password == password)
                {
                    if(!au.IsLoggedIn(email))
                    {
                        log.Info($"User {email} successfully logged in.");
                        _users[email].LoggedIn = true;
                        return;
                    }
                    else
                    {
                        log.Error($"User {email} failed to log in. User {email} already logged in.");
                        throw new UserIsAlreadyLoggedInException();
                    }

                }
                else
                {
                    log.Error($"User {email} failed to log in. Wrong password provided.");
                    throw new InvaildEmailOrPasswordException("Your email or password are incorrect!");
                }
            }
            log.Error($"User {email} failed to log in. User {email} did not register to the system.");
            throw new InvaildEmailOrPasswordException("Your email or password are incorrect!");
        }

        /*
         * Preconditions: User is not signed in
         * Postconditions: User in logged in
         * Exceptions: IncorrectCredentionlsException(email or password are wrong)
         * Input: email and password in order to identify the user
         * Output: Json representation of response object
         */
        internal void Register(string email, string password) 
        {
            Authenticator au = new Authenticator(this);
            au.CorrectEmailInput(email);
            au.CorrectPasswordInput(password);
            if(!_users.ContainsKey(email.ToLower()))
            {
                UserBL newUser = new UserBL(email.ToLower(), password, true);
                _users.Add(email.ToLower(), newUser);
                log.Info($"User {email} successfully registerd to the system.");
                return;
            }
            else
            {
                log.Error($"User {email} failed to register. An account with emai: {email} exists.");
                throw new InvaildEmailOrPasswordException("There is already an account with this email!");
            }
        }

        /// <summary>
        /// This functions gets email and if possible preform log out on the user account
        /// </summary>
        /// <param name="email"></param>
        /// <exception cref="UserIsntLoggedInException"></exception>
        /// <exception cref="InvaildEmailOrPasswordException"></exception>
        internal void LogOut(string email)
        {
            Authenticator au = new Authenticator(this);
            au.CorrectEmailInput(email);
            if (_users.ContainsKey(email))
            {
                if(_users[email].LoggedIn)
                {
                    log.Info($"User {email} successfully logged out.");
                    _users[email].LoggedIn = false;
                    return;
                }
                else
                {
                    log.Error($"User {email} failed to log out. User {email} already logged out.");
                    throw new UserIsntLoggedInException();
                }
            }
            else
            {
                log.Error($"User {email} failed to log out. There isnt user with this username.");
                throw new InvaildEmailOrPasswordException("There isnt an account with that email!");
            }
        }

        internal void loadAll()
        {
            UserController userController = new UserController();
            List<UserDAO> userDAOs = userController.SelectAllUsers();

            foreach (UserDAO userDAO in userDAOs)
            {
                UserBL userBL = new UserBL(userDAO);
                _users.Add(userBL.Email, userBL);
            }
        }
    }
}
