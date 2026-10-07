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
            <div class="form-grid">
                <div class="form-field full"><label>Full name</label><input type="text" value="Admin User" /></div>
                <div class="form-field"><label>Email (sign-in)</label><input type="text" value="admin@pgfinder.com" readonly="readonly" /></div>
                <div class="form-field"><label>Phone</label><input type="text" value="+91 98765 00000" /></div>
            </div>
            <div class="modal-actions">
                <button type="button" class="btn btn-primary">Save Profile</button>
            </div>
        </section>

        <section class="panel settings-card">
            <h2>Change password</h2>
            <p class="sub">Use at least 6 characters.</p>
            <div class="form-grid">
                <div class="form-field full"><label>Current password</label><input type="password" /></div>
                <div class="form-field"><label>New password</label><input type="password" /></div>
                <div class="form-field"><label>Confirm new password</label><input type="password" /></div>
            </div>
            <div class="modal-actions">
                <button type="button" class="btn btn-primary">Update Password</button>
            </div>
        </section>

        <section class="panel settings-card" style="grid-column: 1 / -1;">
            <h2>Application status</h2>
            <p class="sub">Live status and active system properties.</p>
            <div class="info-row"><span>Signed in as (Session)</span><b>Admin User (admin@pgfinder.com)</b></div>
            <div class="info-row"><span>Session id</span><b>demo_session_8923471</b></div>
            <div class="info-row"><span>Active sessions (Application)</span><b>1</b></div>
            <div class="info-row"><span>Admin page views since start (Application)</span><b>42</b></div>
            <div class="info-row"><span>Application status</span><b style="color:var(--green-tx);">Operational</b></div>
        </section>
    </div>
</asp:Content>
