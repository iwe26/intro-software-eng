using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class UserIsAlreadyLoggedInException : Exception
    {
        //ctor
        public UserIsAlreadyLoggedInException(string message = "User is already logged in!") : base(message) 
        { }
    }
}
