using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class TaskBL
    {
        //fields
        private int _id;
        private UserBL _assignee;
        private BoardBL _board;
        private string _title;
        private string _description;
        private DateTime _creationDate;
        private DateTime _dueDate;
        private int _state;
        private TaskDAO _taskDAO;

        //methods
        public int Id { get { return _id; } set { _id = value; } }
        public UserBL Assignee { get { return _assignee; } set { _assignee = value; } }
        public BoardBL Board { get { return _board; } set { _board = value; } }
        public string Title { get { return _title; } set { _title = value; } }
        public string Description { get { return _description; } set { _description = value; } }
        public DateTime CreationDate { get { return _creationDate; } set { _creationDate = value; } }
        public DateTime DueDate { get { return _dueDate; } set { _dueDate = value; } }
        public int State { get { return _state; } set { _state = value; } }
        public TaskDAO TaskDAO { get { return _taskDAO; } set { _taskDAO = value; } }

        //ctor
        public TaskBL(int id, BoardBL board, string title, string description, DateTime creationDate, DateTime dueDate, int state)
        {
            _id = id;
            _assignee = null;
            _board = board;
            _title = title;
            _description = description;
            _creationDate = creationDate;
            _dueDate = dueDate;
            _state = state;
            _taskDAO = new TaskDAO(_id, _board.Id, _title, _description, _creationDate, _dueDate, _state, null);
            _taskDAO.presist();
        }

        public TaskBL(TaskDAO taskDAO)
        {
            _id = taskDAO.ID;
            _board = null;
            _assignee = null;
            _title = taskDAO.Title;
            _description = taskDAO.Description;
            _creationDate = taskDAO.CreationDate;
            _dueDate = taskDAO.DueDate;
            _state = taskDAO.State;
            _taskDAO = taskDAO;
            _taskDAO._isPersistent = true;
        }
    }
}
