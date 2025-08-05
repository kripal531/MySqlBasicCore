using Microsoft.Extensions.Options;
using MySqlBasicCore.Models;
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MySqlBasicCore.Utility
{
    public class DbfunctionUtility
    {
        private SqlConnection connection; // ✅ Use SqlConnection instead of MySqlConnection
        private readonly IOptions<Appsettings> _appSettings;

        public DbfunctionUtility(IOptions<Appsettings> appSettings)
        {
            _appSettings = appSettings;
            connection = new SqlConnection(appSettings.Value.ConnectionString_HEANDB);
        }

        public DataSet GetDataset(string query)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlDataAdapter da = new SqlDataAdapter(query, connection))
                {
                    da.Fill(ds);
                }
            }
            catch (Exception ex)
            {
                // Optional: Add logging here
                throw; // rethrow to handle it outside
            }

            return ds;
        }
    }
}
