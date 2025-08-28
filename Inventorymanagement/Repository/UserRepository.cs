using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Inventorymanagement.Model;
using Inventorymanagement.Helper;
using Inventorymanagement.Common;

namespace Inventorymanagement.Repository
{
    public class UserRepository
    {
        // GET ALL USERS
        public ApiResponse<List<User>> GetAllUsers()
        {
            try
            {
                List<User> users = new List<User>();

                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UserManagement", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 1); // Get all users

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                users.Add(new User
                                {
                                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                                    Username = reader.GetString(reader.GetOrdinal("Username")),
                                    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    Role = reader.GetString(reader.GetOrdinal("Role"))
                                });
                            }
                        }
                    }
                }

                return new ApiResponse<List<User>>(true, "Users fetched successfully", users);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<User>>(false, "Failed to fetch users", null, ex.Message);
            }
        }

        // ADD USER
        public ApiResponse<bool> AddUser(User user)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UserManagement", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 3);
                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                        cmd.Parameters.AddWithValue("@Role", user.Role);

                        int affectedRows = Convert.ToInt32(cmd.ExecuteScalar());
                        return new ApiResponse<bool>(affectedRows > 0, affectedRows > 0 ? "User added successfully" : "Failed to add user", affectedRows > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to add user", false, ex.Message);
            }
        }

        // UPDATE PASSWORD
        public ApiResponse<bool> UpdatePassword(int userId, string newPasswordHash)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UserManagement", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 4);
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@PasswordHash", newPasswordHash);

                        int affectedRows = Convert.ToInt32(cmd.ExecuteScalar());
                        return new ApiResponse<bool>(affectedRows > 0, affectedRows > 0 ? "Password updated successfully" : "Failed to update password", affectedRows > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to update password", false, ex.Message);
            }
        }

        // DELETE USER
        public ApiResponse<bool> DeleteUser(int userId)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UserManagement", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 5);
                        cmd.Parameters.AddWithValue("@UserId", userId);

                        int affectedRows = Convert.ToInt32(cmd.ExecuteScalar());
                        return new ApiResponse<bool>(affectedRows > 0, affectedRows > 0 ? "User deleted successfully" : "Failed to delete user", affectedRows > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to delete user", false, ex.Message);
            }
        }

        // GET USER BY ID
        public ApiResponse<User> GetUserById(int userId)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UserManagement", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 2); // Get by ID
                        cmd.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var user = new User
                                {
                                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                                    Username = reader.GetString(reader.GetOrdinal("Username")),
                                    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                                    Role = reader.GetString(reader.GetOrdinal("Role"))
                                };
                                return new ApiResponse<User>(true, "User fetched successfully", user);
                            }
                        }
                    }
                }

                return new ApiResponse<User>(false, "User not found", null);
            }
            catch (Exception ex)
            {
                return new ApiResponse<User>(false, "Failed to fetch user", null, ex.Message);
            }
        }
    }
}
