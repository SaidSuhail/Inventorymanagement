using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Inventorymanagement.Model;
using Inventorymanagement.Helper;
using Inventorymanagement.Common;

namespace Inventorymanagement.Repository
{
    public class PurchaseRepository
    {
        // GET ALL PURCHASES
        public ApiResponse<List<Purchase>> GetAllPurchases()
        {
            try
            {
                List<Purchase> purchases = new List<Purchase>();

                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("PurchaseMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 1);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                purchases.Add(new Purchase
                                {
                                    PurchaseId = reader.GetInt32(reader.GetOrdinal("PurchaseId")),
                                    ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                    ItemName = reader.GetString(reader.GetOrdinal("ItemName")),
                                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                    PurchasePrice = reader.GetDecimal(reader.GetOrdinal("PurchasePrice")),
                                    Supplier = reader.GetString(reader.GetOrdinal("Supplier")),
                                    PurchaseDate = reader.GetDateTime(reader.GetOrdinal("PurchaseDate"))
                                });
                            }
                        }
                    }
                }

                return new ApiResponse<List<Purchase>>(true, "Purchases fetched successfully", purchases);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<Purchase>>(false, "Failed to fetch purchases", null, ex.Message);
            }
        }

        // GET PURCHASE BY ID
        public ApiResponse<Purchase> GetPurchaseById(int purchaseId)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("PurchaseMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 2);
                        cmd.Parameters.AddWithValue("@PurchaseId", purchaseId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var purchase = new Purchase
                                {
                                    PurchaseId = reader.GetInt32(reader.GetOrdinal("PurchaseId")),
                                    ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                                    ItemName = reader.GetString(reader.GetOrdinal("ItemName")),
                                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                    PurchasePrice = reader.GetDecimal(reader.GetOrdinal("PurchasePrice")),
                                    Supplier = reader.GetString(reader.GetOrdinal("Supplier")),
                                    PurchaseDate = reader.GetDateTime(reader.GetOrdinal("PurchaseDate"))
                                };
                                return new ApiResponse<Purchase>(true, "Purchase found", purchase);
                            }
                        }
                    }
                }

                return new ApiResponse<Purchase>(false, "Purchase not found", null);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Purchase>(false, "Failed to fetch purchase", null, ex.Message);
            }
        }

        // ADD NEW PURCHASE
        public ApiResponse<bool> AddPurchase(Purchase purchase)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("PurchaseMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 3);
                        cmd.Parameters.AddWithValue("@ItemId", purchase.ItemId);
                        cmd.Parameters.AddWithValue("@Quantity", purchase.Quantity);
                        cmd.Parameters.AddWithValue("@PurchasePrice", purchase.PurchasePrice);
                        cmd.Parameters.AddWithValue("@Supplier", purchase.Supplier);
                        cmd.Parameters.AddWithValue("@PurchaseDate", purchase.PurchaseDate);

                        cmd.ExecuteNonQuery();
                    }
                }
                return new ApiResponse<bool>(true, "Purchase added successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to add purchase", false, ex.Message);
            }
        }

        // UPDATE PURCHASE
        public ApiResponse<bool> UpdatePurchase(Purchase purchase)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("PurchaseMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 4);
                        cmd.Parameters.AddWithValue("@PurchaseId", purchase.PurchaseId);
                        cmd.Parameters.AddWithValue("@ItemId", purchase.ItemId);
                        cmd.Parameters.AddWithValue("@Quantity", purchase.Quantity);
                        cmd.Parameters.AddWithValue("@PurchasePrice", purchase.PurchasePrice);
                        cmd.Parameters.AddWithValue("@Supplier", purchase.Supplier);
                        cmd.Parameters.AddWithValue("@PurchaseDate", purchase.PurchaseDate);

                        cmd.ExecuteNonQuery();
                    }
                }
                return new ApiResponse<bool>(true, "Purchase updated successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to update purchase", false, ex.Message);
            }
        }

        // DELETE PURCHASE
        public ApiResponse<bool> DeletePurchase(int purchaseId)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("PurchaseMaster", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FLAG", 5);
                        cmd.Parameters.AddWithValue("@PurchaseId", purchaseId);

                        cmd.ExecuteNonQuery();
                    }
                }
                return new ApiResponse<bool>(true, "Purchase deleted successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, "Failed to delete purchase", false, ex.Message);
            }
        }
    }
}
