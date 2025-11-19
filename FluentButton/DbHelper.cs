using System;
using System.Collections.Generic;
using System.Configuration;
using  Microsoft.Data.SqlClient;

namespace FluentButton
{
    public static class DbHelper
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public static List<MenuModel> GetMenuList()
        {
            List<MenuModel> list = [];
            string query = @"
                SELECT MenuID, ParentID, MenuName, FormName, MenuOrder, UseYN, Description, CreateUser, CreateDate
                FROM MenuMaster
                WHERE UseYN = 'Y'
                ORDER BY ParentID, MenuOrder";

            using (SqlConnection conn = new(connectionString))
            using (SqlCommand cmd = new(query, conn))
            {
                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new MenuModel
                    {
                        MenuID = Convert.ToInt32(reader["MenuID"]),
                        ParentID = reader["ParentID"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["ParentID"]),
                        MenuName = reader["MenuName"].ToString(),
                        FormName = reader["FormName"].ToString(),
                        MenuOrder = Convert.ToInt32(reader["MenuOrder"]),
                        UseYN = reader["UseYN"].ToString(),
                        Description = reader["Description"].ToString(),
                        CreateUser = reader["CreateUser"].ToString(),
                        CreateDate = Convert.ToDateTime(reader["CreateDate"])
                    });
                }
            }
            return list;
        }
    }
}
