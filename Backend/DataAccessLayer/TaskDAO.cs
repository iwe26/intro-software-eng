using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskDAO
    {
        private int _id;
        private int _boardId;
        private string _title;
        private string _description;
        private DateTime _creationDate;
        private DateTime _dueDate;
        private int _state;
        private string _assigneEmail;

        public int ID { get { return _id; } }
        public int BoardId { get { return _boardId; } }
        public string Title { get { return _title; } set { _title = value; } }
        public string Description { get { return _description; } set { _description = value; } }
        public DateTime CreationDate { get { return _creationDate; } }
        public DateTime DueDate { get { return _dueDate; } set { _dueDate = value;} }
        public int State { get { return _state; } set { _state = value; } }
        public string AssigneeEmail { get { return _assigneEmail; } set { _assigneEmail = value; } }
        public bool _isPersistent = false;

        private TaskController TaskController { get; set; }

        public TaskDAO(int id,int boardId,string title,string description, DateTime creationDate,DateTime dueDate,int state,string assigneeEmail)
        {
            _id = id;
            _boardId = boardId;
            _title = title;
            _description = description;
            _creationDate = creationDate;
            _dueDate = dueDate;
            _state = state;
            _assigneEmail = assigneeEmail;
            TaskController = new TaskController();
        }

        internal void presist()
        {
            if(!_isPersistent)
            {
                TaskController.Insert(this);
                _isPersistent = true;
            }
            else
            {
                TaskController.Update(this);
            }
        }
    }
}
