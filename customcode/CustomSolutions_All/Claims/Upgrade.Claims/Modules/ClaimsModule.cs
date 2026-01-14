using System;
using Upgrade.Claims.Utility;

namespace Upgrade.Claims.Modules
{
    public class ClaimsModule
    {
        // DualClaims scenario: insert dual claims using provided script
        public void RunDualClaims()
        {
            var sql = @"
                SELECT ltrim(rtrim(clm.claimid))+'M' as claimid,clm.referralid ,enk.enrollid ,Clm.affiliationid,Clm.facilitycode ,Clm.memid ,
                Clm.billclasscode,Clm.frequencycode ,Clm.startdate ,Clm.enddate ,Clm.controlnmb ,Clm.admitdate ,
                Clm.admithour ,Clm.medrecnmb ,Clm.payer,Clm.relinfo ,Clm.admittype ,Clm.asgben ,Clm.admitsource ,isnull(Clm.priorpay,0.00) as priorpay,
                Clm.patientstatus ,isnull(Clm.estamtdue,0.00) as estamtdue ,Clm.esc,Clm.reason,Clm.plancrn ,Clm.plansubdate ,
                isnull(Clm.eligibleamt,0.00) as eligibleamt ,isnull(Clm.totaldeduct,0.00) as totaldeduct ,Clm.remitno ,
                NULL as adjuddate ,GETDATE() as logdate,
                Clm.cleandate,'' as orgclaimid ,Clm.attendphyid ,'' as resubclaimid ,Clm.formtype ,Clm.plansubmit ,Clm.otherphyid1,
                GETDATE() AS 'lastupdate',Clm.otherphyid2 ,Clm.provrep ,'IT_DUAL' as 'updateid','IT_DUAL' as 'createid',
                Clm.provrepdate ,isnull(Clm.totalamt,0.00) as totalamt , GETDATE() AS 'createdate',Clm.attendphyname ,'OPEN' as status,enk.planid ,
                isnull(Clm.eobamt,0.00) as  eobamt,
                convert(numeric(18,2),0.00) as eobeligibleamt,
                0.00 as totalpaid,
                Clm.emergency,Clm.contractid , NULL as paiddate ,Clm.drg, 'IT_DUAL' as userinitials,
                NULL as Okpaydate,
                clm.provid,Clm.okpayby,Clm.claimbypcp,isnull(Clm.shareofcost,0.00) as shareofcost,Clm.dischargehour ,Clm.haspool,Clm.ffspoolid ,
                0.00 as ffspoolamt,Clm.outofarea ,Clm.covereddays,Clm.noncovereddays,
                Clm.coinsurancedays,Clm.lifereservedays,Clm.isencounter ,Clm.serviceaffilid ,Clm.dischargedate ,Clm.isemployment ,Clm.isautoaccident ,
                Clm.isotheraccident ,Clm.dateonset ,Clm.similarillnessdate ,Clm.accidentstate ,Clm.manualencounter ,
                Clm.isepsdt,Clm.initialprothesis ,Clm.priorprothesisdate ,Clm.isorthodontics ,Clm.orthoappldate ,Clm.orthomosrem,
                '0.00'  as totalreimburseamt,
                Clm.hasdocuments ,Clm.referfrom,Clm.isstoploss ,
                '0.00' as totalrefundamt  ,
                Clm.planresub ,Clm.planresubdate ,Clm.hascareplan ,Clm.reimbursemember ,isnull(Clm.totalsubmitdiscount,0.00) as totalsubmitdiscount, isnull(Clm.totaladdlmemamt,0.00) as totaladdlmemamt ,isnull(Clm.totalmemamt,0.00) as totalmemamt  ,Clm.importfinal ,
                Clm.payeeid,Clm.claimsourceid,Clm.carryoverintdays ,
                Clm.enrollid  as externalenrollid,
                'Y' as paycobbyline  ,
                convert(numeric(18,2),0.00) as totextdeductamt ,
                CONVERT(numeric(18,2),0.00) as totextcopayamt ,
                CONVERT(numeric(18,2),0.00) as totextcoinsuranceamt ,
                isnull(Clm.totalpaid - clm.ffspoolamt,0) as totextpaidamt ,
                0 as interestdays ,isnull(Clm.cobsavings,0) as cobsavings,Clm.isitsclaim ,Clm.forcedbeneprefid,Clm.adjudbeneprefid ,Clm.determiningclaimid ,
                Clm.eobreceived ,Clm.isbasesupplemental ,Clm.privacypayeeid ,Clm.suppresseob ,isnull(Clm.cobsavingsapplied,0) as cobsavingsapplied ,
                'C' as calccobbyline,      Clm.haslien ,Clm.hasrefundrequest ,Clm.mspclaim,Clm.msppayeeid ,
                isnull(Clm.reimbursemedicareamt,0) as reimbursemedicareamt ,Clm.reject ,isnull(Clm.reimbursecopayamt,0)as reimbursecopayamt ,Clm.mempaidamt
                ,Clm.exportdate837 ,Clm.externalpricing ,Clm.importdate837 ,Clm.externaldcn ,Clm.networkaffilid ,
                Clm.doshragrporgpolid,Clm.currhragrporgpolid,
                clm.claimid as Primaryclaimid,
                Clm.outlierid ,Clm.nonmember ,Clm.mhbstatus ,Clm.isrepricingclaim ,isnull(Clm.rebilltotalamt,0) as rebilltotalamt ,Clm.rebillreleasedate ,
                Clm.otherphyid1name ,Clm.otherphyid2name ,Clm.voidreasonid ,Clm.missinginformation ,Clm.contractnetworkid
                ,Clm.formcreationdate ,isnull(Clm.billtypeprefix,0) as billtypeprefix,
                Clm.isltc,Clm.BenefitsAssignment ,Clm.ProviderTaxonomyCode ,Clm.DeceasedDate ,Clm.NoWorkFromDate ,Clm.NoWorkToDate ,Clm.SignatureOnFile ,
                Clm.SpecialProgramCode ,
                Clm.EOBRequested,NULL as COBPaidDate,
                Clm.copcid ,Clm.ProviderParStatus ,isnull(Clm.CobLessorAmtMethodApplied,0) as CobLessorAmtMethodApplied,Clm.MedicareCrossoverIndicator,
                Clm.Dcn,Clm.ExternalFinancialStatus ,Clm.MergeFromEnrollId,
                Clm.TotMemSpendDown,
                Clm.IsNxPbaClaim,
                Clm.NxPbaPatientEventId,
                Clm.ExternalClaimId,
                Clm.MedicareCrossoverOccurred,
                Clm.MedicareRemittanceDate,
                Clm.IsDualEligPaymentReady,
                Clm.ExternalContractId,
                Clm.CobComputationRuleApplied,
                Clm.ArchiveReady,
                Clm.PriorICUDays,
                Clm.ThirdPartyContract,
                Clm.IsNSA INTO #claim from qnxt_plandata_UNV.dbo.claim clm inner join QNXT_PLANDATA_UNV.dbo.enrollkeys enk with (nolock)on enk.memid= Clm.memid and enk.segtype ='INT' where status='PEND';
                INSERT INTO QNXT_PLANDATA_UNV.dbo.claim select DISTINCT * from #claim;";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"RunDualClaims executed, rows affected: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("RunDualClaims failed: " + ex.Message);
            }
        }

        // Claim scenario: select a few claims
        public void RunSelectClaims()
        {
            var sql = "SELECT TOP 5 claimid,  status FROM QNXT_PLANDATA_UNV.dbo.Claim ORDER BY claimid;";
            try
            {
                DbExecutor.ExecuteReader(sql, rdr =>
                {
                    while (rdr.Read())
                    {
                        Logs.Info($"Claim: {rdr[0]} Status: {rdr[1]}");
                    }
                });
            }
            catch (Exception ex)
            {
                Logs.Error("RunSelectClaims failed: " + ex.Message);
            }
        }

        // ClaimAttribute scenario: insert long value to provoke truncation/length errors
        public static void RunInsertLongClaimAttribute()
        {
            var sql = "INSERT INTO QNXT_PLANDATA_UNV.dbo.ClaimAttribute (claimid, attributeid, thevalue, effdate, termdate, createid, createdate, updateid, lastupdate) SELECT TOP 1 claimid, 'C999' as attributeid, REPLICATE('X',200) as thevalue, GETDATE(), '2099-12-31', 'dotnet', GETDATE(), 'dotnet', GETDATE() FROM QNXT_PLANDATA_UNV.dbo.Claim;";
            try
            {
                var rows = DbExecutor.ExecuteNonQuery(sql);
                Logs.Info($"RunInsertLongClaimAttribute inserted rows: {rows}");
            }
            catch (Exception ex)
            {
                Logs.Error("RunInsertLongClaimAttribute failed (expected if thevalue reduced): " + ex.Message);
            }
        }
    }
}
