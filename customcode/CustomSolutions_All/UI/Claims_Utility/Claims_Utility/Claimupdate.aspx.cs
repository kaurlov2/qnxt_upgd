using System;

namespace ClaimsUtility
{
    public partial class Claimupdate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnClaimStatusUpdate_Click(object sender, EventArgs e)
        {
            string claimId = txtClaimId.Text.Trim();
            string newStatus = txtNewStatus.Text.Trim();
            // TODO: Add DB update logic here
            lblClaimResult.Text = $"[Claim] Status updated to '{newStatus}' for ClaimID: {claimId}";
        }

        protected void btnClaimEditUpdate_Click(object sender, EventArgs e)
        {
            string claimId = txtClaimEditClaimId.Text.Trim();
            string columnName = txtEditColumnName.Text.Trim();
            string value = txtEditValue.Text.Trim();
            // TODO: Add DB update logic here
            lblClaimResult.Text = $"[ClaimEdit] Updated column '{columnName}' to '{value}' for ClaimID: {claimId}";
        }
    }
}
