<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ClaimsUtility._Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Claims Utility - Scenario Tester</h2>
    <p>Select a scenario tab below to test upgrade scenarios for Claims, Member, ClaimAttribute.</p>
    <div id="tabs">
        <asp:Button ID="tabClaims" runat="server" Text="Claims" CssClass="button" OnClick="tabClaims_Click" />
        <asp:Button ID="tabMember" runat="server" Text="Member" CssClass="button" OnClick="tabMember_Click" />
        <asp:Button ID="tabClaimAttribute" runat="server" Text="ClaimAttribute" CssClass="button" OnClick="tabClaimAttribute_Click" />
    </div>
    <div id="tabContent">
        <asp:MultiView ID="mvTabs" runat="server" ActiveViewIndex="0">
            <asp:View ID="viewClaims" runat="server">
                <h3>Claims Status Update</h3>
                <asp:TextBox ID="txtClaimId" runat="server" placeholder="ClaimID" />
                <asp:TextBox ID="txtNewStatus" runat="server" placeholder="New Status" />
                <asp:Button ID="btnClaimStatusUpdate" runat="server" Text="Update Status" CssClass="button" OnClick="btnClaimStatusUpdate_Click" />
            </asp:View>
            <asp:View ID="viewMember" runat="server">
                <h3>Member Lookup</h3>
                <asp:TextBox ID="txtMemberName" runat="server" placeholder="Member Name" />
                <asp:Button ID="btnMemberLookup" runat="server" Text="Lookup" CssClass="button" OnClick="btnMemberLookup_Click" />
            </asp:View>
            <asp:View ID="viewClaimAttribute" runat="server">
                <h3>ClaimAttribute Update</h3>
                <asp:TextBox ID="txtClaimAttrClaimId" runat="server" placeholder="ClaimID" />
                <asp:TextBox ID="txtAttrColumnName" runat="server" placeholder="Column Name" />
                <asp:TextBox ID="txtAttrValue" runat="server" placeholder="Value" />
                <asp:Button ID="btnClaimAttributeUpdate" runat="server" Text="Update" CssClass="button" OnClick="btnClaimAttributeUpdate_Click" />
            </asp:View>
        </asp:MultiView>
    </div>
    <asp:Label ID="lblResult" runat="server" CssClass="content" />
</asp:Content>
