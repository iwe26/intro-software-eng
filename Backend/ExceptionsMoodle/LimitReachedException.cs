using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class LimitReachedException : Exception
    {
        //ctor
        public LimitReachedException(string message = "Illegal operation, column limit was reached!") : base(message)
        { }
    }
}
