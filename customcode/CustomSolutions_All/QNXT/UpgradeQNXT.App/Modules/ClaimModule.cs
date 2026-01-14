using System;
using UpgradeQNXT.App.Utility;

namespace UpgradeQNXT.App.Modules
{
    public class ClaimModule
    {
        // Update claim status to PEND for claims with cleandate in past 30 days and OPEN status
        public void UpdateClaimStatusToPend()
        {
            var sql = @"UPDATE QNXT_PLANDATA_UNV.dbo.Claim SET status = 'PEND' WHERE status = 'OPEN' AND cleandate >= DATEADD(day, -30, GETDATE());";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"UpdateClaimStatusToPend updated rows: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("UpdateClaimStatusToPend failed: " + ex.Message);
            }
        }

        // Update claimEdit status to PEND for same claims
        public void UpdateClaimEditStatusToPend()
        {
            var sql = @"UPDATE QNXT_PLANDATA_UNV.dbo.ClaimEdit SET status = 'PEND' WHERE claimid IN (SELECT claimid FROM QNXT_PLANDATA_UNV.dbo.Claim WHERE status = 'PEND' AND cleandate >= DATEADD(day, -30, GETDATE()));";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"UpdateClaimEditStatusToPend updated rows: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("UpdateClaimEditStatusToPend failed: " + ex.Message);
            }
        }
    }
}
