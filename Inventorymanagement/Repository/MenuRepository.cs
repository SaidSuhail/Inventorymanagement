using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Inventorymanagement.Model;
using Inventorymanagement.Helper;
using Inventorymanagement.Common;

namespace Inventorymanagement.Repository
{
    public static class MenuRepository
    {
        //LOADING MENUS
        public static ApiResponse<List<MenuItemModel>> GetMenus()
        {
            List<MenuItemModel> menus = new List<MenuItemModel>();

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("MenuMaster", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                menus.Add(new MenuItemModel
                                {
                                    MenuId = reader.GetInt32(reader.GetOrdinal("MenuId")),
                                    MenuName = reader.GetString(reader.GetOrdinal("MenuName")),
                                    ParentId = reader.IsDBNull(reader.GetOrdinal("ParentId"))
                                        ? null
                                        : (int?)reader.GetInt32(reader.GetOrdinal("ParentId")),
                                    FormName = reader.IsDBNull(reader.GetOrdinal("FormName"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("FormName")),
                                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder"))
                                });
                            }
                        }
                    }
                }

                return new ApiResponse<List<MenuItemModel>>(true, "Menus loaded successfully", menus);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<MenuItemModel>>(false, "Error loading menus", null, ex.Message);
            }
        }
    }
}
