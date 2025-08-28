using Inventorymanagement.Common;
using Inventorymanagement.Helper;
using Inventorymanagement.Model;
using Microsoft.Data.SqlClient;

namespace Inventorymanagement.Repository
{
    public class AuthRepository
    {
        // LOGIN METHOD
        public ApiResponse<User> Authenticate(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return new ApiResponse<User>(false, "Username or password cannot be empty", null);

            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("Authentication", conn)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@Username", username);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string storedHash = reader.GetString(reader.GetOrdinal("PasswordHash"));

                    if (PasswordHelper.VerifyPassword(password, storedHash))
                    {
                        var user = new User
                        {
                            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                            Username = reader.GetString(reader.GetOrdinal("Username")),
                            Role = reader.GetString(reader.GetOrdinal("Role"))
                        };

                        return new ApiResponse<User>(true, "Login successful", user);
                    }
                    else
                    {
                        return new ApiResponse<User>(false, "Invalid password", null);
                    }
                }

                return new ApiResponse<User>(false, "User not found", null);
            }
            catch (Exception ex)
            {
                return new ApiResponse<User>(false, "Error during authentication", null, ex.Message);
            }
        }
    }
}

