using Microsoft.Data.SqlClient;
using AutenticadorJWT.Models;
using Microsoft.AspNetCore.SignalR;

namespace AutenticadorJWT.Repositories
{
    public class UserRepository
    {
        private readonly IConfiguration _configuration;

        public UserRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public User? GetUser(string username, string password)
        {
            using var conn = new SqlConnection(
                _configuration.GetConnectionString("SqlServerDb"));

            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                                SELECT USERID, USERNAME, PASS, ACCESSLEVEL, NAME, ACTIVE
                                FROM MSH_USERS
                                WHERE USERNAME = @username
                                AND PASS = @password
                                AND ACTIVE = 1";

            cmd.Parameters.AddWithValue("username", username);
            cmd.Parameters.AddWithValue("password", password);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    UserId = Convert.ToInt32(reader["USERID"]),
                    Username = reader["USERNAME"].ToString(),
                    Pass = reader["PASS"].ToString(),
                    AccessLevel = Convert.ToInt32(reader["ACCESSLEVEL"]),
                    Name = reader["NAME"].ToString(),
                    Active = Convert.ToBoolean(reader["ACTIVE"])
                };
            }
            return null;
        }
    }
}
