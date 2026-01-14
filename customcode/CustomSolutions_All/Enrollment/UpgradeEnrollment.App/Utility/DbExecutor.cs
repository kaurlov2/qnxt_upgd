using System;
using System.Data;
using Microsoft.Data.SqlClient;
using UpgradeEnrollment.App.DataAccess;

namespace UpgradeEnrollment.App.Utility
{
    public static class DbExecutor
    {
        public static int ExecuteNonQuery(string sql)
        {
            using (var conn = new SqlConnection(DBConstants.DefaultConnection))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static void ExecuteReader(string sql, Action<IDataReader> readAction)
        {
            using (var conn = new SqlConnection(DBConstants.DefaultConnection))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    readAction?.Invoke(rdr);
                }
            }
        }
    }
}
