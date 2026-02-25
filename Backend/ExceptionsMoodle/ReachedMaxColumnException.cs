using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class ReachedMaxColumnException : Exception
    {
        //ctor
        public ReachedMaxColumnException(string message = "Cant change task in Done status!"): base(message) { }
    }
}
