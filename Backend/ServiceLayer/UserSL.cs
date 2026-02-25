using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class UserSL
    {
        //fields
        private string _email;

        //Property for accessing the field
        public string Email { get { return _email; } set { _email = value; } }
        //ctor
        public UserSL(string email)
        {
            _email = email;
        }
    }
}
