using IntroSE.Kanban.Backend.ExceptionsMoodle;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskController
    {
        private readonly string _connectionString;
        private readonly string _tableName = "Task";
        private readonly string TaskIdColumnName = "ID";
        private readonly string TaskBoardIDColumnName = "BoardID";
        private readonly string TaskTitleColumnName = "Title";
        private readonly string TaskDescriptionColumnName = "Description";
        private readonly string TaskCreationDateColumnName = "CreationDate";
        private readonly string TaskDueDateColumnName = "DueDate";
        private readonly string TaskStateColumnName = "State";
        private readonly string TaskAssigneeColumnName = "Assignee";

        public TaskController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
        }

        public bool Insert(TaskDAO taskDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string insert = $"INSERT INTO {_tableName} ({TaskIdColumnName},{TaskBoardIDColumnName},{TaskTitleColumnName}, {TaskDescriptionColumnName}, {TaskCreationDateColumnName},{TaskDueDateColumnName},{TaskStateColumnName},{TaskAssigneeColumnName}) Values (@ID,@BoardId,@Title,@Description,@CreationDate,@DueDate,@State,@AssigneeEmail);";
                SQLiteParameter idParam = new SQLiteParameter(@"ID",taskDAO.ID);
                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardId",taskDAO.BoardId);
                SQLiteParameter titleParam = new SQLiteParameter(@"Title",taskDAO.Title);
                SQLiteParameter descriptionParam = new SQLiteParameter(@"Description",taskDAO.Description);
                SQLiteParameter creationDateParam = new SQLiteParameter(@"CreationDate",taskDAO.CreationDate);
                SQLiteParameter dueDateParam = new SQLiteParameter(@"DueDate",taskDAO.DueDate);
                SQLiteParameter stateParam = new SQLiteParameter(@"State",taskDAO.State);
                SQLiteParameter assigneeParam = new SQLiteParameter(@"AssigneeEmail",taskDAO.AssigneeEmail);

                command.CommandText = insert;
                command.Parameters.Add(idParam);
                command.Parameters.Add(boardIdParam);
                command.Parameters.Add(titleParam);
                command.Parameters.Add(descriptionParam);
                command.Parameters.Add(creationDateParam);
                command.Parameters.Add(dueDateParam);
                command.Parameters.Add(stateParam);
                command.Parameters.Add(assigneeParam);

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

        public bool Update(TaskDAO taskDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string update = $"UPDATE {_tableName} " +
                $"SET {TaskTitleColumnName} = @Title ,{TaskDescriptionColumnName} = @Description,{TaskDueDateColumnName} = @DueDate,{TaskStateColumnName} = @State,{TaskAssigneeColumnName} = @AssigneeEmail " +
                $"WHERE ({TaskIdColumnName} == @ID AND {TaskBoardIDColumnName} == @BoardId);";

                SQLiteParameter idParam = new SQLiteParameter(@"ID", taskDAO.ID);
                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardId", taskDAO.BoardId);
                SQLiteParameter titleParam = new SQLiteParameter(@"Title", taskDAO.Title);
                SQLiteParameter descriptionParam = new SQLiteParameter(@"Description", taskDAO.Description);
                SQLiteParameter dueDateParam = new SQLiteParameter(@"DueDate", taskDAO.DueDate);
                SQLiteParameter stateParam = new SQLiteParameter(@"State", taskDAO.State);
                SQLiteParameter assigneeParam = new SQLiteParameter(@"AssigneeEmail", taskDAO.AssigneeEmail);

                command.CommandText = update;
                command.Parameters.Add(idParam);
                command.Parameters.Add(boardIdParam);
                command.Parameters.Add(titleParam);
                command.Parameters.Add(descriptionParam);
                command.Parameters.Add(dueDateParam);
                command.Parameters.Add(stateParam);
                command.Parameters.Add(assigneeParam);

                try
                {
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new IllegalInputException("Something went wrong, failed to update");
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

        public bool DeleteByBoardId(int boardId)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string deleteByBoardId = $"DELETE FROM {_tableName} WHERE {TaskBoardIDColumnName} == @BoardID;";
                SQLiteParameter BoardId = new SQLiteParameter(@"BoardID", boardId);
                command.CommandText = deleteByBoardId;
                command.Parameters.Add(BoardId);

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
        
        public TaskDAO SelectTaskById(int id, int boardId)
        {
            TaskDAO taskDAO = null;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                SQLiteDataReader dataReader = null;
                string selectTaskById = $"SELECT * FROM {_tableName} WHERE ({TaskIdColumnName} == @Id AND {TaskBoardIDColumnName} == @BoardId);";

                SQLiteParameter idParam = new SQLiteParameter(@"Id", id);
                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardId", boardId);
                command.CommandText= selectTaskById;
                command.Parameters.Add(idParam);
                command.Parameters.Add(boardIdParam);
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    dataReader.Read();
                    taskDAO = ConvertReaderToObject(dataReader);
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
                return taskDAO;
            }
        }
        public List<TaskDAO> SelectAllBoardTasks(int boardId)
        {
            List<TaskDAO> result = new List<TaskDAO>();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                SQLiteDataReader dataReader = null;
                string selectAllBoardTasks = $"SELECT * FROM {_tableName} WHERE {TaskBoardIDColumnName} == @BoardId;";

                SQLiteParameter boardIdParam = new SQLiteParameter(@"BoardId", boardId);
                command.CommandText = selectAllBoardTasks;
                command.Parameters.Add(boardIdParam);
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        result.Add(ConvertReaderToObject(dataReader));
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
                return result;
            }
        }

        private TaskDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            if(reader.IsDBNull(7))
            {
                return new TaskDAO(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetString(3),
                DateTime.Parse(reader.GetString(4)), DateTime.Parse(reader.GetString(5)), reader.GetInt32(6),null);
            }
            return new TaskDAO(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetString(3),
            DateTime.Parse(reader.GetString(4)), DateTime.Parse(reader.GetString(5)), reader.GetInt32(6),reader.GetString(7));
        }
    }
}
