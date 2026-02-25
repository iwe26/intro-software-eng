using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class TaskSL
    {
        //fields
        private int _id;
        private DateTime _creationTime;
        private string _title;
        private string _description;
        private DateTime _dueDate;

        //Properties for accessing the fields
        public int ID { get { return _id; } set { _id = value; } }
        public string Title { get { return _title; } set { _title = value; } }
        public string Description { get { return _description; } set { _description = value; } }
        public DateTime CreationTime { get { return _creationTime; } set { _creationTime = value; } }
        public DateTime DueDate { get { return _dueDate; } set { _dueDate = value; } }

        //ctor
        public TaskSL(int id, string title, string description, DateTime creationTime, DateTime dueDate)
        {
            _id = id;
            _title = title;
            _description = description;
            _creationTime = creationTime;
            _dueDate = dueDate;
        }
    }
}
