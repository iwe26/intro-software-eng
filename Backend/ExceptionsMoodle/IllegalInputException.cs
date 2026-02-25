using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class IllegalInputException :Exception
    {
        //ctor
        public IllegalInputException(string message) : base(message) { }
    }
}
