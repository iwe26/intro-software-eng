using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class Response
    {
        //fields
        public string ErrorMessage { get; set; }
        public Object ReturnValue { get; set; }

        //methods
        public Response() //empty constructor
        {
            ErrorMessage = null;
            ReturnValue = null;
        }
        public Response(string errorMessage)//only msg constructor
        {
            ErrorMessage = errorMessage;
            ReturnValue = null;
        }
        public Response(string errorMessage, object returnValue)//full constructor
        {
            ErrorMessage = errorMessage;
            ReturnValue = returnValue;
        }

    }
}
