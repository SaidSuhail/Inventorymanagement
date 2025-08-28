using System;
using System.Collections.Generic;
using System.Data;
using Inventorymanagement.Common;
using Inventorymanagement.Helper;
using Inventorymanagement.Model;
using Microsoft.Data.SqlClient;

namespace Inventorymanagement.Repository
{
    public class ItemRepository
    {
        //ADD ITEMS
        public ApiResponse<bool> AddItem(ItemModel item)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("ItemMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 3);
                        cmd.Parameters.AddWithValue("@Name", item.Name);
                        cmd.Parameters.AddWithValue("@Department", item.Department);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@Cost", item.Cost);
                        cmd.Parameters.AddWithValue("@Number", item.Number);
                        cmd.ExecuteNonQuery();
                    }
                }
                return new ApiResponse<bool>(true, "Item added successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to add item", false, ex.Message);
            }
        }
        //GET ITEM BY PRICE

        public decimal GetItemPriceByName(string name)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("ItemMaster", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FLAG", 1); 
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader.GetString(1).Equals(name, StringComparison.OrdinalIgnoreCase))
                                return reader.GetDecimal(3); 
                        }
                    }
                }
            }
            return 0;
        }
             // GET ALL ITEMS
        public ApiResponse<List<ItemModel>> GetAllItems()
        {
            try
            {
                List<ItemModel> items = new List<ItemModel>();
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("ItemMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 1);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new ItemModel
                                {
                                    ItemId = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Department = reader.GetString(2),
                                    Price = reader.GetDecimal(3),
                                    Cost = reader.GetDecimal(4),
                                    Number = reader.GetInt32(5)
                                });
                            }
                        }
                    }
                }
                return new ApiResponse<List<ItemModel>>(true, "Items fetched successfully", items);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ItemModel>>(false, "Failed to fetch items", null, ex.Message);
            }
        }
        //GET QTY OF ITEMS
        public int GetItemQuantity(int itemId)
        {
            var response = GetItemById(itemId); 
            if (response.Success && response.Data != null)
            {
                return response.Data.Number; 
            }
            return 0; 
        }

       //DECREASE QTY
        public void ReduceQuantity(int itemId, int quantity)
        {
            var response = GetItemById(itemId);
            if (response.Success && response.Data != null)
            {
                ItemModel item = response.Data;
                item.Number -= quantity;
                UpdateItem(item);
            }
        }

       //GET ITEM BY ID
        private ApiResponse<ItemModel> GetItemById(int itemId)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("ItemMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 2); 
                        cmd.Parameters.AddWithValue("@ItemId", itemId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var item = new ItemModel
                                {
                                    ItemId = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Department = reader.GetString(2),
                                    Price = reader.GetDecimal(3),
                                    Cost = reader.GetDecimal(4),
                                    Number = reader.GetInt32(5)
                                };
                                return new ApiResponse<ItemModel>(true, "Item found", item);
                            }
                        }
                    }
                }
                return new ApiResponse<ItemModel>(false, "Item not found", null);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ItemModel>(false, "Failed to fetch item", null, ex.Message);
            }
        }

     //UPDATE ITEM
        public ApiResponse<bool> UpdateItem(ItemModel item)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("ItemMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 4);
                        cmd.Parameters.AddWithValue("@ItemId", item.ItemId);
                        cmd.Parameters.AddWithValue("@Name", item.Name);
                        cmd.Parameters.AddWithValue("@Department", item.Department);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@Cost", item.Cost);
                        cmd.Parameters.AddWithValue("@Number", item.Number);
                        cmd.ExecuteNonQuery();
                    }
                }
                return new ApiResponse<bool>(true, "Item updated successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to update item", false, ex.Message);
            }
        }

        //GET BY PRICE
        public decimal GetItemPrice(int itemId)
        {
            var response = GetItemById(itemId); 
            if (response.Success && response.Data != null)
            {
                return response.Data.Cost;
            }
            return 0; 
        }

       //DELETE ITEM
        public ApiResponse<bool> DeleteItem(int itemId)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("ItemMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 5);
                        cmd.Parameters.AddWithValue("@ItemId", itemId);
                        cmd.ExecuteNonQuery();
                    }
                }
                return new ApiResponse<bool>(true, "Item deleted successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to delete item", false, ex.Message);
            }
        }

    }
}
