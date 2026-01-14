
using System;
using Upgrade.Provider.Utility;


namespace Upgrade.Provider.Modules
{
    public class ProviderModule
    {

        // Provider scenario: select a few providers
        public void RunSelectProviders()
        {
            var sql = "SELECT TOP 5 PROVID, fullNAME FROM QNXT_PLANDATA_UNV.dbo.Provider ORDER BY PROVID;";
            try
            {
                DbExecutor.ExecuteReader(sql, rdr =>
                {
                    while (rdr.Read())
                    {
                        var provid = rdr[0];
                        var name = rdr[1];
                        Logs.Info($"Provider: {provid}, Name: {name}");
                    }
                });
            }
            catch (Exception ex)
            {
                Logs.Error("RunSelectProviders failed: " + ex.Message);
            }
        }

        // License scenario: attempt to insert duplicate license rows to provoke PK violation
        public void RunInsertLicense()
        {
            var sql = "INSERT INTO QNXT_PLANDATA_UNV.dbo.LICENSE (PROVID, LICENSEID, EFFDATE, BOARDID) SELECT PROVID, LICENSEID, EFFDATE, NULL FROM QNXT_REPORTDB_UNV.dbo.[License-Update] WHERE ERRORCODE = '';";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"RunInsertDuplicateLicense executed, rows affected: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("RunInsertDuplicateLicense failed (expected on PK violation): " + ex.Message);
            }
        }

        // qruleprogtype scenario: select (will fail if table dropped)
        public void RunSelectQRuleProgType()
        {
            var sql = "SELECT TOP 5 * FROM QNXT_PLANDATA_UNV.dbo.qruleprogtype;";
            try
            {
                DbExecutor.ExecuteReader(sql, rdr =>
                {
                    while (rdr.Read())
                    {
                        Logs.Info("qruleprogtype row read");
                    }
                });
            }
            catch (Exception ex)
            {
                Logs.Error("RunSelectQRuleProgType failed (expected if table dropped): " + ex.Message);
            }
        }
    }
}
