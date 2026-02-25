using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class InvaildEmailOrPasswordException : Exception
    {
        //ctor
        public InvaildEmailOrPasswordException(string message = "Invalid email or password was provided") : base(message)
        {
        }
    }
}
