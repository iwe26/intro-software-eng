using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;
using IntroSE.Kanban.Backend.BusinessLayer;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserService
    {
        //fields
        private UserFacade _uf;//instance of UserFacade object

        //methods
        public UserService(UserFacade uf)
        {
            _uf = uf;
        }

        /// <summary>
        /// This function gets email and password. The function try to perform log in with email and password
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns>Json - empty if succeded, with error msg if error occurred</returns>
        public string Login(string email, string password)
        {
            try
            {
                _uf.SignIn(email.ToLower(), password);
                Response response = new Response(null, email);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This fucntion gets email and password. The fucntion create new user and add him to the system
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns>Json - empty if succeded, with error msg if error occurred</returns>
        public string Register(string email, string password)
        {
            try
            {
                Response response = null;
                if (email != null)
                {
                    _uf.Register(email.ToLower(), password);
                    response = new Response();
                }
                else
                {
                    response = new Response("Cannot recive null",null);
                }    
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets email. The function perform logout on the user.
        /// </summary>
        /// <param name="email"></param>
        /// <returns>Json - empty if succeded, with error msg if error occurred</returns>
        public string Logout(string email)
        {
            try
            {
                _uf.LogOut(email.ToLower());
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return JsonSerializer.Serialize(response);
            }
        }
    }
}
