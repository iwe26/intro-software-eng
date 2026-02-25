using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardDAO
    {
        private int _id;
        private string _name;
        private int _backlogLimit;
        private int _inProgressLimit;
        private int _doneLimit;
        private string _owner;
        private List<TaskDAO> _tasks;
        public bool _isPersistent = false;

        public int ID { get { return _id; } }
        public string Name { get { return _name; } }
        public int BackLogLimit { get { return _backlogLimit; } set { _backlogLimit = value; } }
        public int InProgressLimit { get { return _inProgressLimit; } set { _inProgressLimit = value; } }
        public int DoneLimit { get { return _doneLimit; } set { _doneLimit = value; } }
        public string Owner { get { return _owner; } set { _owner = value; } }

        public BoardController BoardController { get; set; }

        public BoardDAO(int id, string name, int backLogLimit ,  int inProgressLimit, int doneLimit, string owner)
        {
            _id = id;
            _name = name;
            _backlogLimit = backLogLimit;
            _inProgressLimit = inProgressLimit;
            _doneLimit = doneLimit;
            _owner = owner;
            BoardController = new BoardController();
        }

        public bool DeleteBoardById(int boardId)
        {
            return BoardController.DeleteBoardById(boardId);
        }

        public bool AddUserToBoard(string Email)
        {
            return BoardController.InsertBoardUser(this.ID,Email);
        }

        public bool RemoveUserFromBoard(string Email)
        {
            return BoardController.DeleteBoardUser(this.ID,Email);
        }

        internal void persist()
        {
            if(!_isPersistent)
            {
                BoardController.Insert(this);
                _isPersistent = true;
            }
            else
            {
                BoardController.Update(this);
            }
        }
    }
}
