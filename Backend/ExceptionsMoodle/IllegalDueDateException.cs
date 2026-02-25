using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ExceptionsMoodle
{
    internal class IllegalDueDateException : Exception
    {
        //ctor
        public IllegalDueDateException(string message = "This due date is illegal!") : base(message) { }
    }
}
