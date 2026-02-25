using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class InvalidLimitException : Exception
    {
        //ctor
        public InvalidLimitException(string message = "Illegal limit was provided!") : base(message)
        { }
    }
}
