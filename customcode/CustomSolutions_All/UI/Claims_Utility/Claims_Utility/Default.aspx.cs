using System;

namespace ClaimsUtility
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void tabClaims_Click(object sender, EventArgs e)
        {
            mvTabs.ActiveViewIndex = 0;
        }
        protected void tabMember_Click(object sender, EventArgs e)
        {
            mvTabs.ActiveViewIndex = 1;
        }
        protected void tabClaimAttribute_Click(object sender, EventArgs e)
        {
            mvTabs.ActiveViewIndex = 2;
        }
        // Claims tab: update status for given ClaimId
        protected void btnClaimStatusUpdate_Click(object sender, EventArgs e)
        {
            string claimId = txtClaimId.Text.Trim();
            string newStatus = txtNewStatus.Text.Trim();
            // TODO: Add DB update logic here
            lblResult.Text = $"[Claim] Status updated to '{newStatus}' for ClaimID: {claimId}";
        }

        // Member tab: lookup by full name
        protected void btnMemberLookup_Click(object sender, EventArgs e)
        {
            string memberName = txtMemberName.Text.Trim();
            // TODO: Add DB lookup logic here
            lblResult.Text = $"[Member] Data for '{memberName}' displayed here.";
        }

        // ClaimAttribute tab: update column for given ClaimId
        protected void btnClaimAttributeUpdate_Click(object sender, EventArgs e)
        {
            string claimId = txtClaimAttrClaimId.Text.Trim();
            string columnName = txtAttrColumnName.Text.Trim();
            string value = txtAttrValue.Text.Trim();
            // TODO: Add DB update logic here
            lblResult.Text = $"[ClaimAttribute] Updated column '{columnName}' to '{value}' for ClaimID: {claimId}";
        }
    }
}
