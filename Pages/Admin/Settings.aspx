<%@ Page Title="Settings - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="pg_findar.AdminPages.AdminSettings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="page-head">
        <div>
            <h1>Settings</h1>
            <p>Update your admin profile and password, and see how the application is running.</p>
        </div>
    </div>

    <div class="settings-grid">
        <section class="panel settings-card">
            <h2>Admin profile</h2>
            <p class="sub">Your name and phone are shown across the admin panel.</p>
            <asp:Label ID="lblProfileError" runat="server" CssClass="form-alert" Visible="false" />
            <div class="form-grid">
                <div class="form-field full"><label>Full name</label><asp:TextBox ID="txtName" runat="server" MaxLength="100" /></div>
                <div class="form-field"><label>Email (sign-in)</label><asp:TextBox ID="txtEmail" runat="server" ReadOnly="true" /></div>
                <div class="form-field"><label>Phone</label><asp:TextBox ID="txtPhone" runat="server" MaxLength="20" /></div>
            </div>
            <div class="modal-actions">
                <asp:Button ID="btnSaveProfile" runat="server" Text="Save Profile" CssClass="btn btn-primary" OnClick="btnSaveProfile_Click" />
            </div>
        </section>

        <section class="panel settings-card">
            <h2>Change password</h2>
            <p class="sub">Use at least 6 characters.</p>
            <asp:Label ID="lblPasswordError" runat="server" CssClass="form-alert" Visible="false" />
            <div class="form-grid">
                <div class="form-field full"><label>Current password</label><asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" /></div>
                <div class="form-field"><label>New password</label><asp:TextBox ID="txtNew" runat="server" TextMode="Password" /></div>
                <div class="form-field"><label>Confirm new password</label><asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" /></div>
            </div>
            <div class="modal-actions">
                <asp:Button ID="btnChangePassword" runat="server" Text="Update Password" CssClass="btn btn-primary" OnClick="btnChangePassword_Click" />
            </div>
        </section>

        <section class="panel settings-card" style="grid-column: 1 / -1;">
            <h2>Application status</h2>
            <p class="sub">Live values kept in ASP.NET Session and Application state.</p>
            <div class="info-row"><span>Signed in as (Session)</span><b><asp:Literal ID="litSessionUser" runat="server" /></b></div>
            <div class="info-row"><span>Session id</span><b><asp:Literal ID="litSessionId" runat="server" /></b></div>
            <div class="info-row"><span>Active sessions (Application)</span><b><asp:Literal ID="litSessions" runat="server" /></b></div>
            <div class="info-row"><span>Admin page views since start (Application)</span><b><asp:Literal ID="litViews" runat="server" /></b></div>
            <div class="info-row"><span>Application started</span><b><asp:Literal ID="litStarted" runat="server" /></b></div>
        </section>
    </div>
</asp:Content>
