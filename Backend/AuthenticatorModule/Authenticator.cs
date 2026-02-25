using IntroSE.Kanban.Backend.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using IntroSE.Kanban.Backend.ExceptionsMoodle;
using log4net;

namespace IntroSE.Kanban.Backend.AuthenticatorModule
{
    internal class Authenticator
    {
        private const int MAX_TITLE_LENGTH = 50;
        private const int MAX_DESCRIPTION_LENGTH = 300;
        //fields
        private UserFacade _uf;

        //ctor
        public Authenticator(UserFacade uf)
        {
            _uf = uf;
        }

        /// <summary>
        /// This function gets email and return if the user is logged in or not
        /// </summary>
        /// <param name="email"></param>
        /// <returns>true - the user is connected, false - user is not connected</returns>
        /// <exception cref="InvaildEmailOrPasswordException"></exception>
        public bool IsLoggedIn(string email)
        {
            try
            {
                return _uf.Users[email].LoggedIn;
            }
            catch (Exception e)
            {
                throw new InvaildEmailOrPasswordException(e.Message);
            }
        }

        /// <summary>
        /// This function gets email and checks if its valid, if not throw exception
        /// </summary>
        /// <param name="email"></param>
        /// <exception cref="InvaildEmailOrPasswordException"></exception>
        public void CorrectEmailInput(string email)
        {
            if (email == null || email == "")
                throw new InvaildEmailOrPasswordException("Email cannot be empty!");
            if (!Regex.IsMatch(email, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$"))
                throw new InvaildEmailOrPasswordException();
        }

        /// <summary>
        /// This funciton gets password and checks if its valid, if not throw execption
        /// </summary>
        /// <param name="password"></param>
        /// <exception cref="InvaildEmailOrPasswordException"></exception>
        public void CorrectPasswordInput(string password)
        {
            if (password == null || password == "")
                throw new InvaildEmailOrPasswordException("Password cannot be empty!");
            if (password.Length < 6)
                throw new InvaildEmailOrPasswordException("Password is too short");
            if (password.Length > 20)
                throw new InvaildEmailOrPasswordException("Password is too long");
            if (!Regex.IsMatch(password, @"[a-z]"))
                throw new InvaildEmailOrPasswordException("Password must contain at least one small letter");
            if (!Regex.IsMatch(password, @"[A-Z]"))
                throw new InvaildEmailOrPasswordException("Password must contain at least one capital letter");
            if (!Regex.IsMatch(password, @"[0-9]"))
                throw new InvaildEmailOrPasswordException("Password must contain at least one digit");
        }

        /// <summary>
        /// This function gets board name and check if its valid, if not throw exception
        /// </summary>
        /// <param name="boardName"></param>
        /// <exception cref="InvalidBoardNameException"></exception>
        public void CorrectBoardInput(string boardName)
        {
            if (boardName == null || boardName == "")
                throw new InvalidBoardNameException("Board name is empty");
            if (!Regex.IsMatch(boardName, @"^[a-zA-Z0-9]"))
                throw new InvalidBoardNameException("Board name is illegal");
        }

        /// <summary>
        /// This funciton gets title and check if its valid. if not throw exception
        /// </summary>
        /// <param name="title"></param>
        /// <exception cref="InvalidTitleOrDescriptionException"></exception>
        public void CorrectTitleInput(string title)
        {
            if (title == null || title == "")
                throw new InvalidTitleOrDescriptionException("Title is empty");
            if (title.Length > MAX_TITLE_LENGTH)
                throw new InvalidTitleOrDescriptionException("Title is too long");
        }

        /// <summary>
        /// This function gets description and checks if its valid. if not throw exception
        /// </summary>
        /// <param name="description"></param>
        /// <exception cref="InvalidTitleOrDescriptionException"></exception>
        public void CorrectDescriptionInput(string description)
        {
            if (description.Length > MAX_DESCRIPTION_LENGTH)
                throw new InvalidTitleOrDescriptionException("Description is too long");
        }
        
        /// <summary>
        /// The function gets dueDate and check if its valid. if not throw exception
        /// </summary>
        /// <param name="dueDate"></param>
        /// <param name="creationDate"></param>
        /// <exception cref="IllegalDueDateException"></exception>
        public void CorrectDueDateInput(DateTime dueDate, DateTime creationDate)
        {
            if (dueDate.CompareTo(creationDate) < 0)
                throw new IllegalDueDateException("Due date is before creation date");
        }
    }
}
