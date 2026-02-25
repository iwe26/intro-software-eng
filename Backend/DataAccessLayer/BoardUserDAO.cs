using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardUserDAO
    {
        private string _email;
        private int _BoardId;

        public string Email { get { return _email; } set { _email = value; } }
        public int BoardId {  get { return _BoardId; } set {_BoardId = value; } }

        public BoardController BoardController { get; set; }
        public BoardUserDAO(string email, int boardId) 
        {
            _email = email;
            _BoardId = boardId;
            BoardController = new BoardController();
        }

        internal void persist()
        {
            throw new NotImplementedException();
        }
    }
}
