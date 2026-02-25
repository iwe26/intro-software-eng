using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Data.SqlClient;
using IntroSE.Kanban.Backend.ExceptionsMoodle;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class UserController
    {
        private readonly string _connectionString;
        private readonly string _tableName = "User";
        private string UserEmailColumnName = "Email";
        private string UserPasswordColumnName = "Password";

        public UserController()
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(),"kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
        }

        public bool Insert(UserDAO userDAO)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                string insert = $"INSERT INTO {_tableName} ({UserEmailColumnName},{UserPasswordColumnName}) Values (@Email,@Password);";

                SQLiteParameter emailParam = new SQLiteParameter(@"Email", userDAO.Email);
                SQLiteParameter passwordParam = new SQLiteParameter(@"Password", userDAO.Password);

                command.CommandText = insert;
                command.Parameters.Add(emailParam);
                command.Parameters.Add(passwordParam);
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

        public UserDAO SelectByEmail(string email)
        {
            UserDAO user = null;
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                SQLiteDataReader dataReader = null;
                string selectById = $"SELECT *  FROM {_tableName} WHERE {UserEmailColumnName} == @Email;";
                SQLiteParameter emailParam = new SQLiteParameter(@"Email", email);
                command.CommandText = selectById;
                command.Parameters.Add(emailParam);
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    dataReader.Read();
                    user = ConvertReaderToObject(dataReader);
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
                return user;
            }
        }

        public List<UserDAO> SelectAllUsers()
        {
            List<UserDAO> result = new List<UserDAO>();
            using (var connection = new SQLiteConnection(this._connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                SQLiteDataReader dataReader = null;
                string selectAll = $"SELECT *  FROM {_tableName};";
                command.CommandText = selectAll;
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

        public UserDAO ConvertReaderToObject(SQLiteDataReader reader)
        {
            return new UserDAO(reader.GetString(0), reader.GetString(1));
        }
    }
}
