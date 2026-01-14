using System;
using UpgradeEnrollment.App.Utility;

namespace UpgradeEnrollment.App.Modules
{
    public class EnrollmentModule
    {
        // Delete from enrollrestriction using join/condition (corrected to match schema)
        public void DeleteEnrollRestrictionByJoin()
        {
            var sql = @"DELETE QST FROM DBO.ENROLLRESTRICTION QST
JOIN DBO.enrollkeys QSS WITH (NOLOCK) ON QSS.enrollid = QST.enrollid
WHERE QSS.SEGType  = 'DEL' and QST.effdate = QSS.effdate";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"DeleteEnrollRestrictionByJoin deleted rows: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("DeleteEnrollRestrictionByJoin failed: " + ex.Message);
            }
        }

        // Insert into enrollrestriction (use unique PK values)
        public void InsertEnrollRestriction()
        {
            var rand = new Random();
            var enrollid = $"CBR{rand.Next(100000,999999)}";
            var restrictionid = $"C{rand.Next(1000000,9999999)}";
            var sql = $@"INSERT INTO DBO.ENROLLRESTRICTION (enrollid, restrictionid, effdate, termdate, status, override, overrideid, description, createid, createdate, updateid, lastupdate)
VALUES ('{enrollid}', '{restrictionid}', GETDATE(), DATEADD(day,30,GETDATE()), 'ACTIVE', 0, 0, 'Test Restriction', 'dotnet', GETDATE(), 'dotnet', GETDATE());";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"InsertEnrollRestriction inserted rows: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("InsertEnrollRestriction failed: " + ex.Message);
            }
        }

        // Update enrollkeys (example: set planid to a new value for a specific enrollid)
        public void UpdateEnrollKeys()
        {
            var sql = @"UPDATE DBO.enrollkeys SET planid = 99999 WHERE enrollid = (SELECT TOP 1 enrollid FROM DBO.enrollkeys);";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"UpdateEnrollKeys updated rows: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("UpdateEnrollKeys failed: " + ex.Message);
            }
        }

        // Select from enrollkeys, enrollrestriction, enrollstatus
        public void SelectEnrollmentData()
        {
            // Select and log data from each table separately
            try
            {
                DbExecutor.ExecuteReader("SELECT TOP 5 * FROM DBO.enrollkeys;", rdr =>
                {
                    while (rdr.Read())
                    {
                        Logs.Info($"enrollkeys row: {rdr[0]}, {rdr[1]}, ...");
                    }
                });
                DbExecutor.ExecuteReader("SELECT TOP 5 * FROM DBO.enrollrestriction;", rdr =>
                {
                    while (rdr.Read())
                    {
                        Logs.Info($"enrollrestriction row: {rdr[0]}, {rdr[1]}, ...");
                    }
                });
                DbExecutor.ExecuteReader("SELECT TOP 5 * FROM DBO.enrollstatus;", rdr =>
                {
                    while (rdr.Read())
                    {
                        Logs.Info($"enrollstatus row: {rdr[0]}, {rdr[1]}, ...");
                    }
                });
            }
            catch (Exception ex)
            {
                Logs.Error("SelectEnrollmentData failed: " + ex.Message);
            }
        }
    }
}
