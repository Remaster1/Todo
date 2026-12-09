using Domain;
using MySql;
using MySql.Data.MySqlClient;
using System.Data.Common;
namespace Infrastructure.Mysql
{
    public class MysqlUserRepository : IUserRepository
    {
        MySqlConnectionStringBuilder _builder = new MySqlConnectionStringBuilder();
        readonly string _connectionString;
        public MysqlUserRepository(string server, string database, string user, string password) {

            _builder.Server = server;
            _builder.Database = database;
            _builder.UserID = user;
            _builder.Password = password;
            _connectionString = _builder.ToString();
        }

        public async Task<int> CreateUser(User user)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "INSERT INTO user (username, password_hash, is_admin) VALUES (@username, @password_hash, @id_admin);";
            command.Parameters.AddWithValue("@username", user.username);
            command.Parameters.AddWithValue("@password_hash", user.password_hash);
            command.Parameters.AddWithValue("@id_admin", user.is_admin);

            int result = await command.ExecuteNonQueryAsync();
            return result;
        }

        public async Task<int> DeleteUser(User user)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "DELETE FROM user WHERE user_id = @user_id;";
            command.Parameters.AddWithValue("@user_id", user.user_id);

            int result = await command.ExecuteNonQueryAsync();
            return result;
        }

        public async Task<User?> GetUserById(uint id)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT * FROM user WHERE user_id = @user_id;";
            command.Parameters.AddWithValue("@user_id", id);

            using DbDataReader reader = await command.ExecuteReaderAsync();

            while (reader.Read()) {
                return new User(
                    Convert.ToUInt32(reader["user_id"]),
                    reader["username"].ToString()!,
                    reader["password_hash"].ToString()!,
                    Convert.ToBoolean(reader["is_admin"])
                    );
            }

            return null;
        }

        public async Task<List<User>> GetAllUsers()
        {
            List<User> users = new List<User>();
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT user_id, username, password_hash, is_admin FROM user;";

            using DbDataReader reader = await command.ExecuteReaderAsync();

            while (reader.Read())
            {
                users.Add(new User(
                    Convert.ToUInt32(reader["user_id"]),
                    reader["username"].ToString()!,
                    reader["password_hash"].ToString()!,
                    Convert.ToBoolean(reader["is_admin"])
                    ));
            }

            return users;
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "SELECT * FROM user WHERE username = @username;";
            command.Parameters.AddWithValue("@username", username);

            using DbDataReader reader = await command.ExecuteReaderAsync();

            while (reader.Read())
            {
                return new User(
                    Convert.ToUInt32(reader["user_id"]),
                    reader["username"].ToString()!,
                    reader["password_hash"].ToString()!,
                    Convert.ToBoolean(reader["is_admin"])
                    );
            }

            return null;
        }

        public async Task<int> UpdateUser(User user)
        {
            using MySqlConnection mySqlConnection = new MySqlConnection(_connectionString);
            await mySqlConnection.OpenAsync();

            using MySqlCommand command = mySqlConnection.CreateCommand();

            command.CommandText = "UPDATE user SET username = @username, password_hash = @password_hash, is_admin = @is_admin WHERE user_id = @user_id;";
            command.Parameters.AddWithValue("@user_id", user.user_id);
            command.Parameters.AddWithValue("@username", user.username);
            command.Parameters.AddWithValue("@password_hash", user.password_hash);
            command.Parameters.AddWithValue("@is_admin", user.is_admin);

            int result = await command.ExecuteNonQueryAsync();

           
            return result;
        }
    }
}
