using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.ExceptionsMoodle;
using System.Text.Json;
using Microsoft.VisualBasic;
using IntroSE.Kanban.Backend.DataAccessLayer;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class TaskService
    {
        //fields
        private BoardFacade _bf;

        //method
        public TaskService(BoardFacade bf)
        {
            _bf = bf;
        }

        /// <summary>
        /// This function gets email, board name, title, description and dueDate. The function create new task in the board that was provided
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="title"></param>
        /// <param name="descreption"></param>
        /// <param name="dueDate"></param>
        /// <returns>Json - empty if succeded, with error msg if error occurred</returns>
        public string CreateTask(string email, string boardName, string title, string descreption, DateTime dueDate)
        {
            try
            {
                if (email == null || boardName == null || title == null || descreption == null)
                    throw new IllegalInputException("Cannot recive null!");
                _bf.CreateTask(email.ToLower(), boardName, title, descreption, dueDate);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message, null);
                return JsonSerializer.Serialize(response);

            }
        }

        /// <summary>
        /// This function gets email,board name, taskId, column number and title. The function updates the task title.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="taskId"></param>
        /// <param name="columnNumber"></param>
        /// <param name="title"></param>
        /// <returns>Json - empty if succeded, with error msg if error occurred</returns>
        public string UpdateTitle(string email, string boardName, int taskId, int columnNumber, string title)
        {
            try
            {
                if (email == null || boardName == null || title == null)
                    throw new IllegalInputException("Cannot recive null!");
                _bf.UpdateTitle(email.ToLower(), boardName, taskId, title, columnNumber);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return JsonSerializer.Serialize(response);
            }
        }
        /// <summary>
        /// The function gets email, boardName, taskId, columnNumber and description. The function updates the description of the task
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="taskId"></param>
        /// <param name="columnNumber"></param>
        /// <param name="description"></param>
        /// <returns>Json - empty if succeded, errorMsg - if error occurred</returns>
        public string UpdateDescription(string email, string boardName, int taskId, int columnNumber, string description)
        {
            try
            {
                if (email == null || boardName == null || description == null)
                    throw new IllegalInputException("Cannot recive null!");
                _bf.UpdateDescription(email.ToLower(), boardName, taskId, description, columnNumber);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets the email, boardName, taskId, columnNumber and dueDate
        /// The function updates the dueDate if the new one is valid
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="taskId"></param>
        /// <param name="columnNumber"></param>
        /// <param name="dueDate"></param>
        /// <returns>Json - empty if succeded, if error occurred - with the error msg</returns>
        public string UpdateDueDate(string email, string boardName, int taskId, int columnNumber, DateTime dueDate)
        {
            try
            {
                if (email == null || boardName == null)
                    throw new IllegalInputException("Cannot recive null!");
                _bf.UpdateDueDate(email.ToLower(), boardName, taskId, dueDate, columnNumber);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets email, board name, task id and columnNUmber. The function advance the task to the next column
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="taskId"></param>
        /// <param name="columnNumber"></param>
        /// <returns>Json - empty if succeded , with error msg if error occurred</returns>
        public string MoveColumn(string email, string boardName, int taskId, int columnNumber)
        {
            try
            {
                if (email == null || boardName == null)
                    throw new IllegalInputException("Cannot recive null!");
                _bf.MoveColumn(email.ToLower(), boardName, taskId, columnNumber);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function Assign task to user
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnOrdinal"></param>
        /// <param name="taskID"></param>
        /// <param name="emailAssignee"></param>
        /// <returns>Json, empty response or with error message if an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            try
            {
                if (email == null || boardName == null || emailAssignee == null)
                {
                    throw new IllegalInputException("Cannot recive null");
                }
                _bf.AssignTask(email.ToLower(), boardName, columnOrdinal, taskID, emailAssignee);
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message, null);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }
    }
}
