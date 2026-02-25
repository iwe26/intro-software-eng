using IntroSE.Kanban.Backend.ExceptionsMoodle;
using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class BoardBL
    {
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //constants
        private const int NO_LIMIT = -1;
        private const int BACKLOG_COLUMN = 0;
        private const int INPROGRESS_COLUMN = 1;
        private const int DONE_COLUMN = 2;
        private static int currentBoardId = 0;

        //fields
        private int _id;
        private string _name;
        private List<UserBL> _members;
        private UserBL _owner;
        private List<TaskBL> _backlogTasks;
        private List<TaskBL> _inProgresskTasks;
        private List<TaskBL> _doneTasks;
        private int _backlogLimit = NO_LIMIT;
        private int _inProgresskLimit = NO_LIMIT;
        private int _doneLimit = NO_LIMIT;
        private int currentId = 0;
        private BoardDAO _boardDAO;



        //properties
        public int Id { get { return _id; } }
        public string Name { get { return _name; } set { _name = value; } }
        public List<UserBL> Members {  get { return _members; } set { _members = value; } }
        public UserBL Owner { get { return _owner; } set { _owner = value; } }
        public List<TaskBL> BackLogTasks { get { return _backlogTasks; } set { _backlogTasks = value; } }
        public List<TaskBL> InProgressTasks { get { return _inProgresskTasks; } set { _inProgresskTasks = value; } }
        public List<TaskBL> DoneTasks { get { return _doneTasks; } set { _doneTasks = value; } }
        public int BackLogLimit { get { return _backlogLimit; } set { _backlogLimit = value; } }
        public int InProgressLimit { get { return _inProgresskLimit; } set { _inProgresskLimit = value; } }
        public int DoneLimit { get { return _doneLimit; } set { _doneLimit = value; } }
        public int CurrentBoardId { get { return currentBoardId; } set { currentBoardId = value; } }
        public int CurrentId { get { return currentId; } set { currentId = value; } }
        public BoardDAO BoardDao { get { return _boardDAO; } }

        //ctor
        public BoardBL(string name, UserBL owner)
        {
            _id = GenerateBoardId();
            _name = name; 
            _owner = owner;
            _members = new List<UserBL>();
            _members.Add(owner);
            _backlogTasks = new List<TaskBL>();
            _inProgresskTasks = new List<TaskBL>();
            _doneTasks = new List<TaskBL>();
            _boardDAO = new BoardDAO(this._id, _name, _backlogLimit, _inProgresskLimit, _doneLimit, _owner.Email);
            _boardDAO.persist();
        }

        public BoardBL(BoardDAO boardDAO)
        {
            _id = boardDAO.ID;
            _name = boardDAO.Name;
            _owner = null;
            _members = new List<UserBL>();
            _backlogLimit = boardDAO.BackLogLimit;
            _inProgresskLimit = boardDAO.InProgressLimit;
            _doneLimit = boardDAO.DoneLimit;
            _backlogTasks = new List<TaskBL>();
            _doneTasks = new List<TaskBL>();
            _inProgresskTasks = new List<TaskBL>();
            _boardDAO = boardDAO;
            _boardDAO._isPersistent = true;
        }

        /// <summary>
        /// The method return Id for new task
        /// </summary>
        /// <returns>int - new unique id</returns>
        internal int GetId()
        {
            int ret = currentId;
            currentId++;
            return ret;
        }

        /// <summary>
        /// The function gets id and column number and returns the task that match
        /// if there no task that match the method throws exception
        /// </summary>
        /// <param name="id"></param>
        /// <param name="columnNumber"></param>
        /// <returns>task object of the task we wanted to get</returns>
        /// <exception cref="IllegalInputException"></exception>
        internal TaskBL GetTaskById(int id, int columnNumber)
        {
            if(columnNumber == BACKLOG_COLUMN) //search in backlog column
            {
                foreach (TaskBL task in _backlogTasks)
                {
                    if (task.Id == id)
                        return task;
                }
                log.Error($"Failed to retrieve task with ID {id} from column {columnNumber}. No task with that ID exists in the column.");
                throw new IllegalInputException("There is no task with that Id in this column number");
            }
            if (columnNumber == INPROGRESS_COLUMN)//search in in progress column
            {
                foreach (TaskBL task in _inProgresskTasks)
                {
                    if (task.Id == id)
                        return task;
                }
                log.Error($"Failed to retrieve task with ID {id} from column {columnNumber}. No task with that ID exists in the column.");
                throw new IllegalInputException("There is no task with that Id in this column number");
            }
            if(columnNumber == DONE_COLUMN) //search in done column
            {
                foreach (TaskBL task in _doneTasks)
                {

                    if (task.Id == id)
                        return task;
                }
                log.Error($"Failed to retrieve task with ID {id} from column {columnNumber}. No task with that ID exists in the column.");
                throw new IllegalInputException("There is no task with that Id in this column number");
            }
            log.Error($"Failed to retrieve task with ID {id} from column {columnNumber}. Illegal column number was provided.");
            throw new IllegalInputException("Illegal column number!");
        }

        /// <summary>
        /// This function adds task to the board if the limits wasnt reached
        /// </summary>
        /// <param name="task"></param>
        /// <returns>Task object represents the task that was created</returns>
        /// <exception cref="LimitReachedException"></exception>
        internal TaskBL AddTask(TaskBL task)
        {
            if (_backlogTasks.Count < _backlogLimit || _backlogLimit == NO_LIMIT) //if we can add the task
            {
                _backlogTasks.Add(task);
                return task;
            }
            else
            {
                log.Error($"Failed to add task to the board. Backlog column limit ({_backlogLimit}) was reached.");
                throw new LimitReachedException();
            }
        }

        internal void AddTask(TaskDAO taskDAO,UserBL userBL)
        {
            TaskBL taskBL = new TaskBL(taskDAO);
            taskBL.Board = this;
            taskBL.Assignee = userBL;
            if(taskBL.State == BACKLOG_COLUMN)
            {
                _backlogTasks.Add(taskBL);
            }
            else if(taskBL.State == INPROGRESS_COLUMN)
            {
                _inProgresskTasks.Add(taskBL);
            }
            else
            {
                _doneTasks.Add(taskBL);
            }
        }

        /// <summary>
        /// This method gets id and column number and if possiable advance the task to the next column
        /// </summary>
        /// <param name="id"></param>
        /// <param name="columnNumber"></param>
        /// <returns>the task that we moved</returns>
        /// <exception cref="LimitReachedException"></exception>
        /// <exception cref="ReachedMaxColumnException"></exception>
        internal TaskBL MoveColumn(int id,int columnNumber,string email)
        {
            TaskBL task = this.GetTaskById(id,columnNumber);
            if (task.Assignee == null || task.Assignee.Email != email)
            {
                log.Error($"User {email} failed to move column. The task is not  assigned to user {email}.");
                throw new InvaildEmailOrPasswordException($"User {email} does not assigned to task in this board with ID {id}.");
            }
            switch (task.State)
            {
                case 0: //task is currently in backlog
                    if (task.Board._inProgresskTasks.Count < task.Board.InProgressLimit || task.Board.InProgressLimit == NO_LIMIT)
                    {
                        task.State = INPROGRESS_COLUMN;
                        task.Board._backlogTasks.Remove(task);
                        task.Board._inProgresskTasks.Add(task);
                        task.TaskDAO.State = INPROGRESS_COLUMN;
                        task.TaskDAO.presist();
                        log.Info($"User {email} successfully advanced task with ID {task.Id} in board {this.Name}.");
                        return task;
                    }
                    else
                    {
                        log.Error($"Failed to advance task with ID {id} from column {columnNumber}. In progress column limit was reached.");
                        throw new LimitReachedException();
                    }
                case 1: //task is currently in progress
                    if (task.Board._doneTasks.Count < task.Board.DoneLimit || task.Board._doneLimit == NO_LIMIT)
                    {
                        task.State = DONE_COLUMN;
                        task.Board._doneTasks.Add(task);
                        task.Board._inProgresskTasks.Remove(task);
                        task.TaskDAO.State= DONE_COLUMN;
                        task.TaskDAO.presist();
                        log.Info($"User {email} successfully advanced task with ID {task.Id} in board {this.Name}.");
                        return task;
                    }
                    else
                    {
                        log.Error($"Failed to advance task with ID {id} from column {columnNumber}. Done column limit was reached.");
                        throw new LimitReachedException();
                    }
                default: //else 
                    log.Error($"Failed to advance task with ID {id} from column {columnNumber}. Cannot advance task in done column.");
                    throw new ReachedMaxColumnException();
            }
        }

        private static int GenerateBoardId()
        {
            int ret = currentBoardId;
            currentBoardId++;
            return ret;
        }
    }
}
