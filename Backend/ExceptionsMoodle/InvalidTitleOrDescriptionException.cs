using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class InvalidTitleOrDescriptionException : Exception
    {
        //ctor
        public InvalidTitleOrDescriptionException(string message = "Invalid title or description provided!"): base(message) { }
    }
}
