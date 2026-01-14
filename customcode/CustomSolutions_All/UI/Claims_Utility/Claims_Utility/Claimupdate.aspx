<%@ Page Title="Claim Update" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Claimupdate.aspx.cs" Inherits="ClaimsUtility.Claimupdate" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Claim/ClaimEdit Status Update</h2>
    <p>Update claim status and claim edit columns for QNXT upgrades.</p>
    <div>
        <h3>Claim Status Update</h3>
        <asp:TextBox ID="txtClaimId" runat="server" placeholder="ClaimID" />
        <asp:TextBox ID="txtNewStatus" runat="server" placeholder="New Status" />
        <asp:Button ID="btnClaimStatusUpdate" runat="server" Text="Update Status" CssClass="button" OnClick="btnClaimStatusUpdate_Click" />
    </div>
    <div>
        <h3>ClaimEdit Update</h3>
        <asp:TextBox ID="txtClaimEditClaimId" runat="server" placeholder="ClaimID" />
        <asp:TextBox ID="txtEditColumnName" runat="server" placeholder="Column Name" />
        <asp:TextBox ID="txtEditValue" runat="server" placeholder="Value" />
        <asp:Button ID="btnClaimEditUpdate" runat="server" Text="Update" CssClass="button" OnClick="btnClaimEditUpdate_Click" />
    </div>
    <asp:Label ID="lblClaimResult" runat="server" CssClass="content" />
</asp:Content>
