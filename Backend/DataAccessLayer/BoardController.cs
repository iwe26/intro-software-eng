using IntroSE.Kanban.Backend.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ExceptionsMoodle;
namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardController
    {
        private readonly string _connectionString;
        private readonly string _tableName = "Board";
        private readonly string _table2Name = "BoardUser";
        private readonly string BoardUserEmailColumnName = "Email";
        private readonly string BoardIdColumnName = "BoardID";
        private readonly string BoardNameColumnName = "Name";
        private readonly string BoardBackLogLimitColumnName = "BackLogLimit";
        private readonly string BoardInProgressLimitColumnName = "InProgressLimit";
        private readonly string BoardDoneLimitColumnName = "DoneLimit";
        private readonly string BoardOwnerColumnName = "Owner";

        public BoardController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
        }

        public bool Insert(BoardDAO boardDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string insert = $"INSERT INTO {_tableName} ({BoardIdColumnName},{BoardNameColumnName},{BoardBackLogLimitColumnName}, {BoardInProgressLimitColumnName}, {BoardDoneLimitColumnName},{BoardOwnerColumnName}) Values (@BoardID,@Name,@BackLogLimit,@InProgressLimit,@DoneLimit,@OwnerEmail);";

                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardID", boardDAO.ID);
                SQLiteParameter nameParam = new SQLiteParameter(@"Name", boardDAO.Name);
                SQLiteParameter backLogLimitParam = new SQLiteParameter(@"BackLogLimit", boardDAO.BackLogLimit);
                SQLiteParameter inProgressLimitParam = new SQLiteParameter(@"InProgressLimit", boardDAO.InProgressLimit);
                SQLiteParameter doneLimitParam = new SQLiteParameter(@"DoneLimit", boardDAO.DoneLimit);
                SQLiteParameter ownerParam = new SQLiteParameter(@"OwnerEmail", boardDAO.Owner);


                command.CommandText = insert;
                command.Parameters.Add(boardIdParam);
                command.Parameters.Add(nameParam);
                command.Parameters.Add(backLogLimitParam);
                command.Parameters.Add(inProgressLimitParam);
                command.Parameters.Add(doneLimitParam);
                command.Parameters.Add(ownerParam);

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to insert");
                }
                finally
                {
                    connection.Close();
                }
                if (res > 0)
                    InsertBoardUser(boardDAO.ID, boardDAO.Owner);
                return res > 0 ;
            }
        }

        public bool Update(BoardDAO boardDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string update = $"UPDATE {_tableName} " +
                    $"SET {BoardOwnerColumnName} = @OwnerEmail, {BoardBackLogLimitColumnName} = @BackLogLimit, {BoardInProgressLimitColumnName} = @InProgressLimit,{BoardDoneLimitColumnName}= @DoneLimit" +
                    $" WHERE {BoardIdColumnName} = @BoardId;";
                
                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardId", boardDAO.ID);
                SQLiteParameter backLogLimitParam = new SQLiteParameter(@"BackLogLimit", boardDAO.BackLogLimit);
                SQLiteParameter inProgressLimitParam = new SQLiteParameter(@"InProgressLimit", boardDAO.InProgressLimit);
                SQLiteParameter doneLimitParam = new SQLiteParameter(@"DoneLimit", boardDAO.DoneLimit);
                SQLiteParameter ownerParam = new SQLiteParameter(@"OwnerEmail", boardDAO.Owner);

                command.CommandText = update;
                command.Parameters.Add(boardIdParam);
                command.Parameters.Add(backLogLimitParam);
                command.Parameters.Add(inProgressLimitParam);
                command.Parameters.Add(doneLimitParam);
                command.Parameters.Add(ownerParam);

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to insert");
                }
                finally
                {
                    connection.Close();
                }
                return res > 0;
            }
        }

        public bool DeleteBoardById(int boardId)
        {
            TaskController taskController = new TaskController();
            int res = -1;
            taskController.DeleteByBoardId(boardId);
            DeleteByBoardInBoardUser(boardId);
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string deleteBoardById = $"DELETE FROM {_tableName} WHERE {BoardIdColumnName} == @BoardId;";
                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardId", boardId);
                
                command.CommandText = deleteBoardById;
                command.Parameters.Add(boardIdParam);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to delete");
                }
                finally 
                { 
                    connection.Close();
                }
                return res > 0;

            }
        }

        public bool DeleteAll()
        {
            int res = -1;
            BoardUserDeleteAll();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string deleteAll = $"DELETE FROM {_tableName};";
                command.CommandText = deleteAll;

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to delete");
                }
                finally
                {
                    connection.Close();
                }
                return res > 0;
            }
        }

        public BoardDAO SelectBoardById(int boardId)
        {
            BoardDAO boardDAO = null;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                SQLiteDataReader dataReader = null;
                string selectBoardById = $"SELECT * FROM {_tableName} WHERE {BoardIdColumnName} == @BoardId;";

                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardId", boardId);
                command.CommandText=selectBoardById ;
                command.Parameters.Add(boardIdParam);

                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    dataReader.Read();
                    boardDAO = ConvertReaderToObject(dataReader);
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to retrive data");
                }
                finally
                {
                    if(dataReader != null)
                    {
                        dataReader.Close();
                    }
                    connection.Close();
                }
                return boardDAO;
            }
        }

        public List<BoardDAO> SelectAllBoards()
        {
            List<BoardDAO> listBoardDAO = new List<BoardDAO>();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                SQLiteDataReader dataReader = null;
                string selectBoardById = $"SELECT * FROM {_tableName};";

                command.CommandText = selectBoardById;

                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        listBoardDAO.Add(ConvertReaderToObject(dataReader));

                    }
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to retrive data");
                }
                finally
                {
                    if (dataReader != null)
                    {
                        dataReader.Close();
                    }
                    connection.Close();
                }
                return listBoardDAO;
            }
        }

        public List<BoardUserDAO> SelectAllBoardUser()
        {
            List<BoardUserDAO> listBoardUserDAO = new List<BoardUserDAO>();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                SQLiteDataReader dataReader = null;
                string selectBoardById = $"SELECT * FROM {_table2Name};";

                command.CommandText = selectBoardById;

                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        listBoardUserDAO.Add(ConvertReaderToBoardUserObject(dataReader));
                    }
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to retrive data");
                }
                finally
                {
                    if (dataReader != null)
                    {
                        dataReader.Close();
                    }
                    connection.Close();
                }
                return listBoardUserDAO;
            }
        }

        public bool InsertBoardUser(int boardId,string email)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string insertBoardUser = $"INSERT INTO {_table2Name} ({BoardIdColumnName},{BoardUserEmailColumnName}) VALUES (@BoardID,@Email);";

                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardID",boardId);
                SQLiteParameter emailParam = new SQLiteParameter(@"Email",email);

                command.CommandText=insertBoardUser;
                command.Parameters.Add(boardIdParam);
                command.Parameters.Add(emailParam);

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to insert");
                }
                finally
                {
                    connection.Close();
                }

                return res > 0;
            }
        }

        public bool DeleteBoardUser(int boardId, string email)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string deleteBoardUser = $"DELETE FROM {_table2Name} WHERE ({BoardIdColumnName} = @BoardId AND {BoardUserEmailColumnName} == @Email);";

                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardId", boardId);
                SQLiteParameter emailParam = new SQLiteParameter(@"Email", email);

                command.CommandText = deleteBoardUser;
                command.Parameters.Add(boardIdParam);
                command.Parameters.Add(emailParam);

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to delete");
                }
                finally
                {
                    connection.Close();
                }

                return res > 0;
            }
        }

        public bool DeleteByBoardInBoardUser(int boardId)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string deleteQuery = $"DELETE FROM {_table2Name} WHERE {BoardIdColumnName} == @BoardID;";
                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardID",boardId);
                command.CommandText=deleteQuery;
                command.Parameters.Add(boardIdParam);
                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch(Exception ex) 
                {
                    throw new IllegalInputException("Something went wrong, failed to delete");
                }
                finally
                {
                    connection.Close();
                }
                return res > 0;
            }
        }

        public bool BoardUserDeleteAll()
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string deleteAll = $"DELETE FROM {_table2Name};";
                command.CommandText = deleteAll;

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to delete");
                }
                finally
                {
                    connection.Close();
                }
                return res > 0;
            }
        }

        public BoardDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            return new BoardDAO(reader.GetInt32(0), reader.GetString(1),reader.GetInt32(2), reader.GetInt32(3), reader.GetInt32(4),reader.GetString(5));
        }

        public BoardUserDAO ConvertReaderToBoardUserObject(SQLiteDataReader reader)
        {
            return new BoardUserDAO(reader.GetString(1), reader.GetInt32(0));
        }
    }
}
