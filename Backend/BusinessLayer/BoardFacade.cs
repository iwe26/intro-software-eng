using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.AuthenticatorModule;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.ExceptionsMoodle;
using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    public class BoardFacade
    {
        //const
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const int BACKLOG_COLUMN = 0;
        private const int INPROGRESS_COLUMN = 1;
        private const int DONE_COLUMN = 2;
        //fields
        internal Dictionary<string, Dictionary<string, BoardBL>> _boards;
        internal Dictionary<int, BoardBL> _boardsById;
        internal UserFacade _users;

        //methods

        public BoardFacade(UserFacade us)
        {
            _boards = new Dictionary<string, Dictionary<string, BoardBL>>();
            _boardsById = new Dictionary<int, BoardBL>();
            _users = us;
        }

        /* Preconditions: The function can only be called after login
         * Postconditions: After the function call the user will have another board but the state will remain the same state
         * Exceptions: BoardNameAlreadyExistsException, NameWasNotProvivedException(null or empty string)
         * Input: email - to identify user, boardName - name for the new board
         * Output - Json presentation of response object
         */
        internal BoardBL CreateBoard(string email, string boardName)
        {
            Authenticator au = new Authenticator(_users);
            AddUserToBoardDict(email);
            au.CorrectBoardInput(boardName);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName)) //if board with the same name alrady exists
                {
                    log.Error($"User {email} failed to create board named {boardName}. Board name already exists.");
                    throw new InvalidBoardNameException("Board name already exists!");
                }
                else
                {
                    BoardBL newBoard = new BoardBL(boardName, _users.Users[email]);
                    _boards[email][boardName] = newBoard;
                    _boardsById[newBoard.Id] = newBoard;
                    log.Info($"User {email} created board named {boardName} successfully.");
                    return newBoard;
                }
            }
            log.Error($"User {email} failed to create board named {boardName}. User is not logged in.");
            throw new UserIsntLoggedInException();
        }

        /* Preconditions: The function can only be called after login
        * Postconditions: After the function call the user will have one less board but the state will remain the same state
        * Exceptions: BoardNameDoesntExistsException, NameWasNotProvivedException(null or empty string)
        * Input: email - to identify user, boardName - name for the board we want to delete
        * Output - Json presentation of response object
        */
        internal BoardBL DeleteBoard(string email, string boardName)
        {
            Authenticator au = new Authenticator(_users);
            AddUserToBoardDict(email);
            au.CorrectBoardInput(boardName);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName)) //if board with the same name alrady exists
                {
                    BoardBL board = _boards[email][boardName];
                    if (board.Owner.Email == email)
                    {
                        board.BoardDao.DeleteBoardById(board.Id);
                        foreach (UserBL member in board.Members)
                        {
                            _boards[member.Email].Remove(boardName);
                        }
                        _boardsById.Remove(board.Id);
                        log.Info($"User {email} deleted board named {boardName} successfully.");
                        return board;
                    }
                    else
                    {
                        log.Error($"User {email} failed to delete board named {boardName}. User {email} is not the board owner.");
                        throw new InvalidBoardNameException("Cannot delete board if you not the owner!");
                    }
                }
                else
                {
                    log.Error($"User {email} failed to delete board named {boardName}. Board name doesnt exists.");
                    throw new InvalidBoardNameException("Board name doesnt exists!");
                }
            }
            log.Error($"User {email} failed to delete board named {boardName}. User {email} is not logged in.");
            throw new UserIsntLoggedInException();

        }


        /// <summary>
        /// The funciton gets email, boardName, column number and new limit and if possiable 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnNumber"></param>
        /// <param name="newLimit"></param>
        /// <returns>Board with the updated limit</returns>
        /// <exception cref="InvalidLimitException"></exception>
        /// <exception cref="IllegalInputException"></exception>
        /// <exception cref="InvalidBoardNameException"></exception>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal BoardBL SetLimit(string email, string boardName, int columnNumber, int newLimit)
        {
            if (newLimit <= 0)
            {
                log.Error($"User {email} failed to set limit to column. Illegal limit was provided.");
                throw new InvalidLimitException();
            }
            Authenticator authenticator = new Authenticator(_users);
            AddUserToBoardDict(email);
            if (authenticator.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    switch (columnNumber)
                    {
                        case BACKLOG_COLUMN:
                            if (_boards[email][boardName].BackLogTasks.Count <= newLimit)
                            {
                                _boards[email][boardName].BackLogLimit = newLimit;
                                _boards[email][boardName].BoardDao.BackLogLimit = newLimit;
                                _boards[email][boardName].BoardDao.persist();
                                log.Info($"User {email} successfully set new limit ({newLimit}) to backlog column in board named {boardName}");
                            }
                            else
                            {
                                log.Error($"User {email} failed to limit column backlog in board named {boardName}. New limit is lower than current amount of tasks");
                                throw new InvalidLimitException();
                            }
                            break;
                        case INPROGRESS_COLUMN:
                            if (_boards[email][boardName].InProgressTasks.Count <= newLimit)
                            {
                                _boards[email][boardName].InProgressLimit = newLimit;
                                _boards[email][boardName].BoardDao.InProgressLimit = newLimit;
                                _boards[email][boardName].BoardDao.persist();
                                log.Info($"User {email} successfully set new limit ({newLimit}) to in progress column in board named {boardName}");
                            }
                            else
                            {
                                log.Error($"User {email} failed to limit column in progress in board named {boardName}. New limit is lower than current amount of tasks");
                                throw new InvalidLimitException();
                            }
                            break;
                        case DONE_COLUMN:
                            if (_boards[email][boardName].DoneTasks.Count <= newLimit)
                            {
                                _boards[email][boardName].DoneLimit = newLimit;
                                _boards[email][boardName].BoardDao.DoneLimit = newLimit;
                                _boards[email][boardName].BoardDao.persist();
                                log.Info($"User {email} successfully set new limit ({newLimit}) to done column in board named {boardName}");
                            }
                            else
                            {
                                log.Error($"User {email} failed to limit column done in board named {boardName}. New limit is lower than current amount of tasks");
                                throw new InvalidLimitException();
                            }
                            break;
                        default:
                            log.Error($"User {email} failed to set limit to column. Illegal column was provided.");
                            throw new IllegalInputException("Column number is illegal!");
                    }
                    return _boards[email][boardName];
                }
                else
                {
                    log.Error($"User {email} failed to set limit to column. User {email} doesn't have a board named {boardName}");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to set limit to column. User {email} is not logged in.");
                throw new UserIsntLoggedInException();
            }

        }

        /// <summary>
        /// this method create new task in the user provided board if the input in valid
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="title"></param>
        /// <param name="descreption"></param>
        /// <param name="dueDate"></param>
        /// <exception cref="InvalidBoardNameException"></exception>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal void CreateTask(string email, string boardName, string title, string descreption, DateTime dueDate)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            au.CorrectTitleInput(title);
            au.CorrectDescriptionInput(descreption);
            au.CorrectDueDateInput(dueDate, DateTime.Now);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    TaskBL taskToAdd = new TaskBL(_boards[email][boardName].GetId(), _boards[email][boardName], title, descreption, DateTime.Now, dueDate, 0);
                    _boards[email][boardName].AddTask(taskToAdd);
                    log.Info($"User {email} created task successfully in board named {boardName}.");
                }
                else
                {
                    log.Error($"User {email} failed to create task. User {email} doesn't have a board named {boardName}.");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to create task. User {email} is not logged in.");
                throw new UserIsntLoggedInException();
            }
        }

        /// <summary>
        /// This function gets user board , task id, column and new title and if possiable update the title to the new one if its legal
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="taskId"></param>
        /// <param name="title"></param>
        /// <param name="coulmnNumber"></param>
        /// <exception cref="ReachedMaxColumnException"></exception>
        /// <exception cref="InvalidBoardNameException"></exception>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal void UpdateTitle(string email, string boardName, int taskId, string title, int coulmnNumber)
        {
            if (coulmnNumber == DONE_COLUMN)
            {
                log.Error($"User {email} failed to update title. Cannot change task the is done.");
                throw new ReachedMaxColumnException();
            }

            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            au.CorrectTitleInput(title);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    TaskBL taskToUpdate = _boards[email][boardName].GetTaskById(taskId, coulmnNumber);
                    if (taskToUpdate.Assignee != null && taskToUpdate.Assignee.Email == email)
                    {
                        taskToUpdate.Title = title;
                        taskToUpdate.TaskDAO.Title = title;
                        taskToUpdate.TaskDAO.presist();
                        log.Info($"User {email} updated task title with ID {taskId} in board {boardName} successfully");
                    }
                    else
                    {
                        log.Error($"User {email} failed to update title. The task is not  assigned to user {email}.");
                        throw new InvaildEmailOrPasswordException($"User {email} does not assigned to task in board {boardName} with ID {taskId}.");
                    }
                }
                else
                {
                    log.Error($"User {email} failed to update title. User {email} doesnt have board named {boardName}.");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to update title. User {email} is not logged in.");
                throw new UserIsntLoggedInException();
            }
        }

        /// <summary>
        /// The function gets user board name , task id, column and description and if possiable update the description
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="taskId"></param>
        /// <param name="description"></param>
        /// <param name="coulmnNumber"></param>
        /// <exception cref="ReachedMaxColumnException"></exception>
        /// <exception cref="InvalidBoardNameException"></exception>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal void UpdateDescription(string email, string boardName, int taskId, string description, int coulmnNumber)
        {
            if (coulmnNumber == DONE_COLUMN)
            {
                log.Error($"User {email} failed to update description. Cannot change task the is done.");
                throw new ReachedMaxColumnException();
            }
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            au.CorrectDescriptionInput(description);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    TaskBL taskToUpdate = _boards[email][boardName].GetTaskById(taskId, coulmnNumber);
                    if (taskToUpdate.Assignee != null && taskToUpdate.Assignee.Email == email)
                    {
                        taskToUpdate.Description = description;
                        taskToUpdate.TaskDAO.Description = description;
                        taskToUpdate.TaskDAO.presist();
                        log.Info($"User {email} updated task description with ID {taskId} in board {boardName} successfully");
                    }
                    else
                    {
                        log.Error($"User {email} failed to update description. The task is not  assigned to user {email}.");
                        throw new InvaildEmailOrPasswordException($"User {email} does not assigned to task in board {boardName} with ID {taskId}.");
                    }
                }
                else
                {
                    log.Error($"User {email} failed to update description. User {email} doesnt have board named {boardName}.");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to update description. User {email} is not logged in.");
                throw new UserIsntLoggedInException();
            }
        }

        /// <summary>
        /// The function gets the users board, task id, column name and new dueDate and if possiable update the dueDate
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="taskId"></param>
        /// <param name="dueDate"></param>
        /// <param name="coulmnNumber"></param>
        /// <exception cref="ReachedMaxColumnException"></exception>
        /// <exception cref="InvalidBoardNameException"></exception>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal void UpdateDueDate(string email, string boardName, int taskId, DateTime dueDate, int coulmnNumber)
        {
            if (coulmnNumber == DONE_COLUMN)
            {
                log.Error($"User {email} failed to update dueDate. Cannot change task the is done.");
                throw new ReachedMaxColumnException();
            }
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            au.CorrectBoardInput(boardName);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    TaskBL taskToUpdate = _boards[email][boardName].GetTaskById(taskId, coulmnNumber);
                    if (taskToUpdate.Assignee != null && taskToUpdate.Assignee.Email == email)
                    {
                        au.CorrectDueDateInput(dueDate, taskToUpdate.CreationDate);
                        taskToUpdate.DueDate = dueDate;
                        taskToUpdate.TaskDAO.DueDate = taskToUpdate.DueDate;
                        taskToUpdate.TaskDAO.presist();
                        log.Info($"User {email} updated task dueDate with ID {taskId} in board {boardName} successfully");
                    }
                    else
                    {
                        log.Error($"User {email} failed to update due date. The task is not assigned to user {email}.");
                        throw new InvaildEmailOrPasswordException($"User {email} does not assigned to task in board {boardName} with ID {taskId}.");
                    }
                }
                else
                {
                    log.Error($"User {email} failed to update dueDate. User {email} doesnt have board named {boardName}.");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to update dueDate. User {email} is not logged in.");
                throw new UserIsntLoggedInException();
            }
        }

        /// <summary>
        /// This fucntion gets email, boardName , task id and column number and if possible advance the task to the next column
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="taskId"></param>
        /// <param name="columnNumber"></param>
        /// <returns>The task after being advanced to the next column</returns>
        /// <exception cref="InvalidBoardNameException"></exception>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal TaskBL MoveColumn(string email, string boardName, int taskId, int columnNumber)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            au.CorrectBoardInput(boardName);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    return _boards[email][boardName].MoveColumn(taskId, columnNumber, email);
                }
                else
                {
                    log.Error($"User {email} failed to update dueDate. User {email} is not logged in.");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to move column. User {email} is not logged in.");
                throw new UserIsntLoggedInException();
            }
        }

        /// <summary>
        /// This function gets email, board and column number and if possible return the column
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnNumber"></param>
        /// <returns>List of tasks that represent the tasks in the column</returns>
        /// <exception cref="IllegalInputException"></exception>
        /// <exception cref="InvalidBoardNameException"></exception>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal List<TaskBL> GetColumn(string email, string boardName, int columnNumber)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            au.CorrectBoardInput(boardName);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    if (columnNumber >= BACKLOG_COLUMN && columnNumber <= DONE_COLUMN)
                    {
                        if (columnNumber == BACKLOG_COLUMN)
                        {
                            log.Info($"User {email} successfully got all the backlog task in board {boardName}.");
                            return _boards[email][boardName].BackLogTasks;

                        }
                        if (columnNumber == INPROGRESS_COLUMN)
                        {
                            log.Info($"User {email} successfully got all the tasks in progress in board {boardName}.");
                            return _boards[email][boardName].InProgressTasks;

                        }
                        if (columnNumber == DONE_COLUMN)
                        {
                            log.Info($"User {email} successfully got all the tasks that is done in board {boardName}.");
                            return _boards[email][boardName].DoneTasks;
                        }
                        return null;//will never reach that, here so all code path has return value
                    }
                    else
                    {
                        log.Error($"User {email} failed to get column from board {boardName}. Illegal column number was provided.");
                        throw new IllegalInputException("Column number is illegal!");
                    }
                }
                else
                {
                    log.Error($"User {email} failed to get column. User {email} doesnt have board named {boardName}.");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to get column. User is not logged in");
                throw new UserIsntLoggedInException();
            }
        }

        internal int GetColumnLimit(string email, string boardName, int columnNumber)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            au.CorrectBoardInput(boardName);

            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    if (columnNumber >= BACKLOG_COLUMN && columnNumber <= DONE_COLUMN)
                    {
                        if (columnNumber == BACKLOG_COLUMN)
                        {
                            log.Info($"User {email} successfully got the backlog tasks limit from board {boardName}.");
                            return _boards[email][boardName].BackLogLimit;
                        }
                        if (columnNumber == INPROGRESS_COLUMN)
                        {
                            log.Info($"User {email} successfully got the in progress tasks limit from board {boardName}.");
                            return _boards[email][boardName].InProgressLimit;
                        }
                        if (columnNumber == DONE_COLUMN)
                        {
                            log.Info($"User {email} successfully got the done tasks limit from board {boardName}.");
                            return _boards[email][boardName].DoneLimit;
                        }
                        return -1;//will never reach that, here so all code path has return value
                    }
                    else
                    {
                        log.Error($"User {email} failed to get the column limit. Column number illegal.");
                        throw new IllegalInputException("Column number is illegal!");
                    }
                }
                else
                {
                    log.Error($"User {email} failed to get the column limit. User {email} doesnt have board named {boardName}.");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to get the column limit. User is not logged in.");
                throw new UserIsntLoggedInException();
            }
        }

        /// <summary>
        /// This function gets email, boardName and column number and return the name of the column
        /// </summary>
        /// <param name="email"></param>
        /// <param name="boardName"></param>
        /// <param name="columnNumber"></param>
        /// <returns>the name of the column</returns>
        /// <exception cref="IllegalInputException"></exception>
        /// <exception cref="InvalidBoardNameException"></exception>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal string GetColumnName(string email, string boardName, int columnNumber)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            au.CorrectBoardInput(boardName);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName))
                {
                    if (columnNumber >= BACKLOG_COLUMN && columnNumber <= DONE_COLUMN)
                    {
                        if (columnNumber == BACKLOG_COLUMN)
                        {
                            log.Info($"User {email} successfully got the name of column {columnNumber} in board {boardName}.");
                            return "Backlog";
                        }
                        if (columnNumber == INPROGRESS_COLUMN)
                        {
                            log.Info($"User {email} successfully got the name of column {columnNumber} in board {boardName}.");
                            return "In Progress";
                        }
                        if (columnNumber == DONE_COLUMN)
                        {
                            log.Info($"User {email} successfully got the name of column {columnNumber} in board {boardName}.");
                            return "Done";
                        }
                        return null;//will never reach that, here so all code path has return value
                    }
                    else
                    {
                        log.Error($"User {email} failed to get column name. Illegal column number was provided.");
                        throw new IllegalInputException("Column number is illegal!");
                    }
                }
                else
                {
                    log.Error($"User {email} failed to get column name. User {email} doesnt have board named {boardName}.");
                    throw new InvalidBoardNameException("There is no board with that name!");
                }
            }
            else
            {
                log.Error($"User {email} failed to get column name. User {email} isnt logged in.");
                throw new UserIsntLoggedInException();
            }
        }

        /// <summary>
        /// This function gets user and return all his tasks that are in progress
        /// </summary>
        /// <param name="email"></param>
        /// <returns>List of all of the tasks that are in progress</returns>
        /// <exception cref="UserIsntLoggedInException"></exception>
        internal List<TaskBL> GetAllInProgressTasks(string email)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            if (au.IsLoggedIn(email))
            {
                List<TaskBL> tasksInProgress = new List<TaskBL>();
                foreach (KeyValuePair<string, BoardBL> entry in _boards[email])
                {
                    foreach (TaskBL task in entry.Value.InProgressTasks)
                    {
                        if (task.Assignee.Email == email)
                        {
                            tasksInProgress.Add(task);
                        }
                    }
                }
                log.Info($"User {email} successfully got all tasks that in progress.");
                return tasksInProgress;
            }
            log.Error($"User {email} failed to get all tasks in progress. User isnt logged in.");
            throw new UserIsntLoggedInException();
        }

        /// <summary>
        /// This function is used to add user to the board dictionary, that way when user that is logged in will perform any actions 
        /// if he doesnt already are in the dictionary
        /// </summary>
        /// <param name="email"></param>
        /// <exception cref="InvaildEmailOrPasswordException"></exception>
        internal void AddUserToBoardDict(string email)
        {
            if (_users.Users.ContainsKey(email))
            {
                if (!_boards.ContainsKey(email))
                {
                    _boards[email] = new Dictionary<string, BoardBL>();
                    return;
                }
            }
            else
            {
                throw new InvaildEmailOrPasswordException();
            }
        }

        internal bool JoinBoard(string email, int boardId)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            if (au.IsLoggedIn(email))
            {
                if (!_boards[email].ContainsKey(_boardsById[boardId].Name))
                {
                    _boardsById[boardId].BoardDao.AddUserToBoard(email);
                    _boardsById[boardId].Members.Add(_users.Users[email]);
                    _boards[email].Add(_boardsById[boardId].Name, _boardsById[boardId]);
                    log.Info($"User {email} successfully join board with id {boardId}.");
                    return true;
                }
                else
                {
                    log.Error($"User {email} failed to join board. User {email} have board with the same name as the board with ID {boardId}.");
                    throw new InvalidBoardNameException("Board name already taken!");
                }
            }
            log.Error($"User {email} failed to join in progress. User isnt logged in.");
            throw new UserIsntLoggedInException();
        }

        private void JoinBoard(BoardUserDAO boardUserDAO)
        {
            _boardsById[boardUserDAO.BoardId].Members.Add(_users.Users[boardUserDAO.Email]);
            _boards[boardUserDAO.Email].Add(_boardsById[boardUserDAO.BoardId].Name, _boardsById[boardUserDAO.BoardId]);
        }

        internal string GetBoardName(int boardId)
        {
            if (_boardsById.ContainsKey(boardId))
            {
                log.Info($"Successfilly retrived  the name of the board with id {boardId}.");
                return _boardsById[boardId].Name;
            }
            log.Error($"Failed to get board name.There is no board with id {boardId}.");
            throw new IllegalInputException("There is no board with that id");
        }

        internal bool LeaveBoard(string email, int boardId)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            if (au.IsLoggedIn(email))
            {
                if (_boardsById.ContainsKey(boardId))
                {
                    if (_boardsById[boardId].Members.Contains(_users.Users[email]) && !_users.Users[email].Equals(_boardsById[boardId].Owner))
                    {
                        _boardsById[boardId].BoardDao.RemoveUserFromBoard(email);
                        _boards[email].Remove(GetBoardName(boardId));
                        _boardsById[boardId].Members.Remove(_users.Users[email]);
                        foreach (TaskBL task in _boardsById[boardId].BackLogTasks)
                        {
                            if (task.Assignee != null && task.Assignee.Email == email)
                            {
                                task.Assignee = null;
                                task.TaskDAO.AssigneeEmail = null;
                                task.TaskDAO.presist();
                            }
                        }
                        foreach (TaskBL task in _boardsById[boardId].InProgressTasks)
                        {
                            if (task.Assignee.Email == email)
                            {
                                task.Assignee = null;
                                task.TaskDAO.AssigneeEmail = null;
                                task.TaskDAO.presist();
                            }
                        }
                        log.Info($"User {email} successfully left board with id {boardId}.");
                        return true;
                    }
                    else
                    {
                        log.Error($"User {email} failed to leave board. User {email} is not a member or the owner of the board.");
                        throw new InvalidBoardNameException("Board does not exists , or you are the owenr");
                    }    
                }
                else
                {
                    log.Error($"User {email} failed to leave board. Board does not exists.");
                    throw new InvalidBoardNameException("Board does not exists!");
                }
            }
            log.Error($"User {email} failed to leave board. User isnt logged in.");
            throw new UserIsntLoggedInException();
        }

        internal List<int> GetUserBoards(string email)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            if (au.IsLoggedIn(email))
            {
                if (_boards.ContainsKey(email))
                {
                    List<int> boards = new List<int>();
                    foreach (KeyValuePair<string, BoardBL> entry in _boards[email])
                    {
                        boards.Add(entry.Value.Id);
                    }
                    log.Info($"User {email} successfully retrived all his boards.");
                    return boards;
                }
                log.Error($"User {email} failed to get user boards. User is not exists.");
                throw new InvaildEmailOrPasswordException();
            }
            log.Error($"User {email} failed to get user boards. User isnt logged in.");
            throw new UserIsntLoggedInException();
        }

        internal bool TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
        {
            AddUserToBoardDict(currentOwnerEmail);
            Authenticator au = new Authenticator(_users);
            if (au.IsLoggedIn(currentOwnerEmail))
            {
                if (_boards[currentOwnerEmail].ContainsKey(boardName) && _boards[currentOwnerEmail][boardName].Members.Contains(_users.Users[newOwnerEmail]))
                {
                    if (_boards[currentOwnerEmail][boardName].Owner.Email == currentOwnerEmail)
                    {
                        _boards[currentOwnerEmail][boardName].BoardDao.Owner = _users.Users[newOwnerEmail].Email;
                        _boards[currentOwnerEmail][boardName].BoardDao.persist();
                        _boards[currentOwnerEmail][boardName].Owner = _users.Users[newOwnerEmail];
                        log.Info($"User {currentOwnerEmail} successfully transfered the ownership of board {boardName} to User {newOwnerEmail}.");
                        return true;
                    }
                    else
                    {
                        log.Error($"User {currentOwnerEmail} failed to transfer ownership. User is not the owner.");
                        throw new InvalidBoardNameException("You are not the owner of the board!");
                    }
                }
                else
                {
                    log.Error($"User {currentOwnerEmail} failed to transfer ownership. One of the users provided is not a member of this board.");
                    throw new InvalidBoardNameException();
                }
            }
            log.Error($"User {currentOwnerEmail} failed to transfer ownership. User isnt logged in.");
            throw new UserIsntLoggedInException();
        }

        internal bool AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            AddUserToBoardDict(email);
            Authenticator au = new Authenticator(_users);
            if (au.IsLoggedIn(email))
            {
                if (_boards[email].ContainsKey(boardName) && _boards[email][boardName].Members.Contains(_users.Users[emailAssignee]))
                {
                    TaskBL task = _boards[email][boardName].GetTaskById(taskID,columnOrdinal);
                    if(task.Assignee == null || task.Assignee.Email == email)
                    {
                        task.Assignee = _users.Users[emailAssignee];
                        task.TaskDAO.AssigneeEmail = emailAssignee;
                        task.TaskDAO.presist();
                        log.Info($"User {email} assigned task with id {task.Id} in board named {boardName} to {emailAssignee}.");
                        return true;
                    }
                    else
                    {
                        throw new IllegalInputException("Only the current assignee can change the assignee!");
                    }  
                }
                throw new InvalidBoardNameException();
            }
            throw new UserIsntLoggedInException();
        }
        public void deleteData()
        {
            TaskController taskController = new TaskController();
            taskController.DeleteAll();

            BoardController boardController = new BoardController();
            boardController.DeleteAll();

            UserController userController = new UserController();
            userController.DeleteAll();
            _boards.Clear();
            _boardsById.Clear();
            _users.Users.Clear();
            log.Info($"Successfully deleted all the data.");
        }
        public void loadData()
        {
            _users.loadAll();
            BoardController boardController = new BoardController();
            foreach (KeyValuePair<string, UserBL> entry in _users.Users)
            {
                _boards[entry.Key] = new Dictionary<string, BoardBL>();
            }

            List<BoardDAO> boardsBLs = boardController.SelectAllBoards();
            int maxId = -1;

            foreach(BoardDAO board in boardsBLs)
            {
                BoardBL boardBL = new BoardBL(board);
                boardBL.Owner = _users.Users[board.Owner];
                boardBL.Members.Add(boardBL.Owner);
                _boards[board.Owner].Add(boardBL.Name, boardBL);
                _boardsById[boardBL.Id] = boardBL;
                if(maxId < boardBL.Id)
                    {
                    maxId = boardBL.Id;
                }
            }
            _boardsById[maxId].CurrentBoardId = maxId+1;
            List<BoardUserDAO> boardUserDAOs = boardController.SelectAllBoardUser();

            foreach(BoardUserDAO boardUser in  boardUserDAOs)
            {
                if (_boardsById[boardUser.BoardId].Owner.Email != boardUser.Email)
                    this.JoinBoard(boardUser);
            }
            TaskController taskController = new TaskController();
            
            foreach (KeyValuePair<int, BoardBL> entry in _boardsById)
            {
                List<TaskDAO> taskDAOs = taskController.SelectAllBoardTasks(entry.Key);
                maxId = -1;
                foreach(TaskDAO taskDAO in taskDAOs)
                {
                    if(taskDAO.AssigneeEmail != null)
                    {
                        entry.Value.AddTask(taskDAO, _users.Users[taskDAO.AssigneeEmail]);
                    }
                    else
                    {
                        entry.Value.AddTask(taskDAO, null);
                    }
                    if (maxId < taskDAO.ID)
                    {
                        maxId = taskDAO.ID;
                    }
                }
                entry.Value.CurrentId = maxId + 1;
            }
            log.Info($"Successfully loaded all the data.");
        }
    }
}