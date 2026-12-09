using Domain;
using MySql;
using MySql.Data.MySqlClient;
using System.Data;
using System.Data.Common;
namespace Infrastructure.Mysql
{
    public class MysqlTodoRepository : ITodoRepository
    {
        MySqlConnectionStringBuilder _builder = new MySqlConnectionStringBuilder();
        readonly string _connectionString;
        public MysqlTodoRepository(string server, string database, string user, string password) {

            _builder.Server = server;
            _builder.Database = database;
            _builder.UserID = user;
            _builder.Password = password;
            _connectionString = _builder.ToString();
        }

        public async Task<Todo?> GetTodoById(uint id)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT * FROM todo WHERE todo_id = @todo_id;";
            command.Parameters.AddWithValue("@todo_id", id);

            using DbDataReader reader = await command.ExecuteReaderAsync();

            while (reader.Read())
            {
                return new Todo(
                    Convert.ToUInt32(reader["todo_id"]),
                    reader["name"].ToString()!,
                    reader["text"].ToString()!,
                    reader.GetDateTime("created_at"),
                    Convert.ToUInt32(reader["user_id"])
                    );
            }

            return null;
        }


        public async Task<List<Todo>> GetTodosByUserId(uint id)
        {
            List<Todo> todoList = new List<Todo>();
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT * FROM todo WHERE user_id = @user_id;";
            command.Parameters.AddWithValue("@user_id", id);

            using DbDataReader reader = await command.ExecuteReaderAsync();

            while (reader.Read())
            {
                todoList.Add( new Todo(
                    Convert.ToUInt32(reader["todo_id"]),
                    reader["name"].ToString()!,
                    reader["text"].ToString()!,
                    reader.GetDateTime("created_at"),
                    Convert.ToUInt32(reader["user_id"])
                    ));
            }

            return todoList;
        }




        public async Task<int> CreateTodo(Todo todo)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "INSERT INTO todo (name, text, created_at, user_id) VALUES (@name, @text, @created_at, @user_id);";
            command.Parameters.AddWithValue("@name", todo.name);
            command.Parameters.AddWithValue("@text", todo.text);
            command.Parameters.AddWithValue("@created_at", todo.created_at);
            command.Parameters.AddWithValue("@user_id", todo.user_id);

            int result = await command.ExecuteNonQueryAsync();
            return result;
        }

        public async Task<int> UpdateTodo(Todo todo)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "UPDATE todo SET name = @name, text = @text, created_at = @created_at, user_id = @user_id WHERE todo_id = @todo_id;";
            command.Parameters.AddWithValue("@name", todo.name);
            command.Parameters.AddWithValue("@text", todo.text);
            command.Parameters.AddWithValue("@created_at", todo.created_at);
            command.Parameters.AddWithValue("@user_id", todo.user_id);
            command.Parameters.AddWithValue("@todo_id", todo.todo_id);

            int result = await command.ExecuteNonQueryAsync();


            return result;
        }

        public async Task<int> DeleteTodo(Todo todo)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "DELETE FROM todo WHERE todo_id = @todo_id;";
            command.Parameters.AddWithValue("@todo_id", todo.todo_id);

            int result = await command.ExecuteNonQueryAsync();
            return result;
        }
    }
}
