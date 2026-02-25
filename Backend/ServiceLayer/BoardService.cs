using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.ExceptionsMoodle;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class BoardService
    {
        //fields 
        private BoardFacade _bf; //instance of BoardFacade object

        //methods
        //ctor
        public BoardService(BoardFacade bf)
        {
            _bf = bf;
        }

        /// <summary>
        /// This function gets user email and board name. The function creates a new board
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <returns>Json - empty if succeded, with error msg if error occurred</returns>
        public string CreateBoard(string email, string boardName)
        {
            try
            {
                if (email == null || boardName == null)
                    throw new IllegalInputException("Cannot recive null");
                _bf.CreateBoard(email.ToLower(), boardName);
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }


        /// <summary>
        /// This function gets email and board name. The function delete the board that was provided
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <returns>Json - empty if succeded, with error msg if error occurred</returns>
        public string DeleteBoard(string email, string boardName)
        {
            try
            {
                if (email == null || boardName == null)
                    throw new IllegalInputException("Cannot recive null");
                _bf.DeleteBoard(email.ToLower(), boardName);
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets email, board name, column number and new limit. The function set the limit of the colum number of tasks. 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnNumber"></param>
        /// <param name="newLimit"></param>
        /// <returns>Json - empty if succeded , with error msg if error occurred</returns>
        public string SetLimit(string email, string boardName, int columnNumber, int newLimit)
        {
            try
            {
                if (email == null || boardName == null)
                    throw new IllegalInputException("Cannot recive null");
                _bf.SetLimit(email.ToLower(), boardName, columnNumber, newLimit);
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets email, boardName and column number and return the limit of this column
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnNumber"></param>
        /// <returns>Json - with the limit of the column, if error occurred- with the error msg</returns>
        public string GetColumnLimit(string email, string boardName, int columnNumber)
        {
            try
            {
                if (email == null || boardName == null)
                    throw new IllegalInputException("Cannot recive null");
                int limit = _bf.GetColumnLimit(email.ToLower(), boardName, columnNumber);
                Response response = new Response(null, limit);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets email, board name and column number and returns the column name
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnNumber"></param>
        /// <returns>Json - with the column name, if error occurred with the error msg</returns>
        public string GetColumnName(string email, string boardName, int columnNumber)
        {
            try
            {
                if (email == null || boardName == null)
                    throw new IllegalInputException("Cannot recive null");
                string name = _bf.GetColumnName(email.ToLower(), boardName, columnNumber);
                Response response = new Response(null, name);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This fucntion gets email, board name, title, description, dueDate and create a new task
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="dueDate"></param>
        /// <returns>Json - empty if went well, error msg if error did occurred</returns>
        public string AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            try
            {
                if (email == null || boardName == null || title == null || description == null)
                    throw new IllegalInputException("Cannot recive null");
                _bf.CreateTask(email.ToLower(), boardName, title, description, dueDate);
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function get email, board name, and column number and if the input is valid return the tasks in that column
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnNumber"></param>
        /// <returns>Json that represent the list of tasks or the error the occurred</returns>
        public string GetColumn(string email, string boardName, int columnNumber)
        {
            try
            {
                if (email == null || boardName == null)
                    throw new IllegalInputException("Cannot recive null");
                List<TaskBL> tasks = _bf.GetColumn(email.ToLower(), boardName, columnNumber);
                List<TaskSL> taskSLList = new List<TaskSL>();
                foreach (var taskBL in tasks)
                {
                    TaskSL taskSL = new TaskSL(taskBL.Id, taskBL.Title, taskBL.Description, taskBL.CreationDate, taskBL.DueDate);
                    taskSLList.Add(taskSL);
                }
                Response response = new Response(null, taskSLList);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }
        /// <summary>
        /// This function gets email and return all the in progress tasks that the user has
        /// </summary>
        /// <param name="email"></param>
        /// <returns>Json that represent the list of tasks or the error the occurred</returns>
        public string GetAllInProgressTasks(string email)
        {
            try
            {
                if (email == null)
                    throw new IllegalInputException("Cannot recive null");
                List<TaskBL> tasks = _bf.GetAllInProgressTasks(email.ToLower());
                List<TaskSL> taskSLList = new List<TaskSL>();
                foreach (var taskBL in tasks)
                {
                    TaskSL taskSL = new TaskSL(taskBL.Id, taskBL.Title, taskBL.Description, taskBL.CreationDate, taskBL.DueDate);
                    taskSLList.Add(taskSL);
                }
                Response response = new Response(null, taskSLList);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets user email and board id and suppose to add the user to the board
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardId"></param>
        /// <returns>Json with empty respone or the error if an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string JoinBoard(string email, int boardId)
        {
            try
            {
                if (email == null)
                {
                    throw new IllegalInputException("Cannot recive null");
                }
                _bf.JoinBoard(email.ToLower(), boardId);
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message, null);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }

        }

        /// <summary>
        /// This function gets user email and board id and suppose to remove the user from the board
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardId"></param>
        /// <returns>Json with empty respone or the error if an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string LeaveBoard(string email, int boardId)
        {
            try
            {
                if (email == null)
                {
                    throw new IllegalInputException("Cannot recive null");
                }
                _bf.LeaveBoard(email.ToLower(), boardId);
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message, null);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets board id and return the name of the board
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Json with the board name, or with error message if an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string GetBoardName(int id)
        {
            try
            {
                string name = _bf.GetBoardName(id);
                Response response = new Response(null, name);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message, null);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets user's email and return all the boards that he is a member in
        /// </summary>
        /// <param name="email"></param>
        /// <returns>Json with list of boards, or an error message if an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string GetUserBoards(string email)
        {
            try
            {
                if (email == null)
                {
                    throw new IllegalInputException("Cannot recive null");
                }
                List<int> boardsInt = _bf.GetUserBoards(email.ToLower());
                Response response = new Response(null, boardsInt);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message, null);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        /// <summary>
        /// This function gets the current owner email and new owner email and the board name and transfer the 
        /// ownership of the board the the new owner email
        /// </summary>
        /// <param name="currentOwnerEmail"></param>
        /// <param name="newOwnerEmail"></param>
        /// <param name="boardName"></param>
        /// <returns>Json , an empty response or with an error message if an error occurred</returns>
        /// <exception cref="NotImplementedException"></exception>
        public string TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
        {
            try
            {
                if (currentOwnerEmail == null || newOwnerEmail == null || boardName == null)
                {
                    throw new IllegalInputException("Cannot recive null");
                }
                _bf.TransferOwnership(currentOwnerEmail.ToLower(), newOwnerEmail.ToLower(), boardName);
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message, null);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        public string deleteData()
        {
            try
            {
                _bf.deleteData();
                Response response = new Response();
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
            catch (Exception e)
            {
                Response response = new Response(e.Message, null);
                return System.Text.Json.JsonSerializer.Serialize(response);
            }
        }

        public string loadData()
        {
            try
            {
                _bf.loadData();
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
