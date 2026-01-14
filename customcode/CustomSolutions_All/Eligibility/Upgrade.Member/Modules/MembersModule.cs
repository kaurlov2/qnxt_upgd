using System;
using Upgrade.Member.Utility;

namespace Upgrade.Member.Modules
{
    public class MembersModule
    {
        // Member scenario: select Ethnicid (will fail if column dropped)
        public void RunFailSelectMemberEthnicid()
        {
            var sql = "SELECT TOP 5 memid, Ethnicid FROM QNXT_PLANDATA_UNV.dbo.Member ORDER BY memid;";
            try
            {
                DbExecutor.ExecuteReader(sql, rdr =>
                {
                    while (rdr.Read())
                    {
                        Logs.Info($"Member: {rdr[0]} Ethnicid: {rdr[1]}");
                    }
                });
            }
            catch (Exception ex)
            {
                Logs.Error("RunFailSelectMemberEthnicid failed (expected if Ethnicid dropped): " + ex.Message);
            }
        }

        // Update status to 'ACTIVE' where entityid in entity table
        public void RunUpdateStatusActiveForEntities()
        {
            var sql = @"UPDATE QNXT_PLANDATA_UNV.dbo.Member SET status = 'ACTIVE' WHERE entityid IN (SELECT entid FROM QNXT_PLANDATA_UNV.dbo.Entity);";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"RunUpdateStatusActiveForEntities updated rows: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("RunUpdateStatusActiveForEntities failed: " + ex.Message);
            }
        }

        // Update ethnicid using join with Ethnicity table
        public void RunUpdateEthnicidFromEthnicity()
        {
            var sql = @"UPDATE M
SET M.ethnicid = ag.ethnicid
FROM QNXT_PLANDATA_UNV.dbo.MEMBER M
INNER JOIN QNXT_PLANDATA_UNV.dbo.Ethnicity ag ON ag.description = 'Other'";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"RunUpdateEthnicidFromEthnicity updated rows: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("RunUpdateEthnicidFromEthnicity failed: " + ex.Message);
            }
        }
    }
}
