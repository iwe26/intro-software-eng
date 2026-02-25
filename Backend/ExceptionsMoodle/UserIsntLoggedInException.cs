using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class UserIsntLoggedInException : Exception
    {
        //ctor
        public UserIsntLoggedInException(string message = "User is not logged in! log in to procced") : base(message) { }
    }
}
