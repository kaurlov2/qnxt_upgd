create      PROCEDURE [dbo].[SP_ValidateClaimDetailInQNXT]      
AS  
BEGIN  
  
select * from QNXT_PLANDATA_UNV.dbo.Claimdetail (nolock) where claimid in ( select claimid from QNXT_PLANDATA_UNV.dbo.Claim where status='OPEN')  
  
END