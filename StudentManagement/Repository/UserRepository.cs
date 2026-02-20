using ClassLibraryADOConnectiion;
using Microsoft.Data.SqlClient;
using StudentManagement.Models;
using System.Data;

namespace StudentManagement.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnStringMVC");
        }
        public TblUser AuthenticateUser(string username, string password)
        {
            using (SqlConnection connection = ConnectionManager.OpenConnection(_connectionString))
            {
                if (connection != null)
                {
                    var query = @"SELECT u.UserId,
         u.Username,
         u.Passwords,
         u.RoleId,
         u.IsActive,
         r.RoleName
  FROM Users u
  INNER JOIN Role r ON u.RoleId = r.RoleId
  WHERE u.Username = @UserName
  AND u.Passwords = @UserPassword
  AND u.IsActive = 1";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", username);
                        command.Parameters.AddWithValue("@UserPassword", password);


                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new TblUser
                                {
                                    UserId = reader.GetInt32(0),
                                    UserName = reader.GetString(1),
                                    UserPassword = reader.GetString(2),
                                    RoleId = reader.GetInt32(3),
                                    IsActive = reader.GetBoolean(4),
                                    Role = new Role
                                    {
                                        RoleId = reader.GetInt32(3),
                                        RoleName = reader.GetString(5),

                                    }
                                };
                            }
                        }

                    }
                }
                return null;
            }
        }
    }
}
