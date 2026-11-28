<%@ Page Title="Settings - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="pg_findar.AdminPages.AdminSettings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="page-head">
        <div>
            <h1>Settings</h1>
            <p>Update your admin profile, password, and theme preferences.</p>
        </div>
    </div>

    <div class="settings-grid">
        <section class="panel settings-card">
            <h2>Admin profile</h2>
            <p class="sub">Your name and phone are shown across the admin panel.</p>
            <asp:Label ID="lblProfileError" runat="server" CssClass="form-alert" Visible="false" />
            <div class="form-grid">
                <div class="form-field full">
                    <label for="<%= txtName.ClientID %>">Full name</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-input" placeholder="Admin full name" />
                </div>
                <div class="form-field">
                    <label for="<%= txtEmail.ClientID %>">Email (sign-in)</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input" ReadOnly="true" />
                </div>
                <div class="form-field">
                    <label for="<%= txtPhone.ClientID %>">Phone</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-input" placeholder="+91 98765 00000" />
                </div>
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
                <div class="form-field full">
                    <label for="<%= txtCurrent.ClientID %>">Current password</label>
                    <asp:TextBox ID="txtCurrent" runat="server" TextMode="Password" CssClass="form-input" placeholder="Enter current password" />
                </div>
                <div class="form-field">
                    <label for="<%= txtNew.ClientID %>">New password</label>
                    <asp:TextBox ID="txtNew" runat="server" TextMode="Password" CssClass="form-input" placeholder="New password" />
                </div>
                <div class="form-field">
                    <label for="<%= txtConfirm.ClientID %>">Confirm new password</label>
                    <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" CssClass="form-input" placeholder="Confirm new password" />
                </div>
            </div>
            <div class="modal-actions">
                <asp:Button ID="btnChangePassword" runat="server" Text="Update Password" CssClass="btn btn-primary" OnClick="btnChangePassword_Click" />
            </div>
        </section>

        <section class="panel settings-card theme-mode-card" style="grid-column: 1 / -1;">
            <div class="theme-mode-header">
                <div>
                    <h2>Theme Mode</h2>
                    <p class="sub">Choose between Light Mode and Dark Mode across the admin panel and website.</p>
                </div>
                <span id="adminThemeBadge" class="theme-status-badge">Light Mode</span>
            </div>

            <div class="theme-toggle-row">
                <div class="theme-toggle-info">
                    <div class="theme-icon-box">
                        <i id="adminThemeIcon" class="bi bi-sun-fill"></i>
                    </div>
                    <div>
                        <strong id="adminThemeTitle" class="theme-option-title">Dark Mode Appearance</strong>
                        <p class="theme-option-sub">Your preference is saved automatically in your browser.</p>
                    </div>
                </div>

                <label class="admin-switch" aria-label="Toggle Dark Mode">
                    <input type="checkbox" id="chkAdminDarkMode" onchange="toggleAdminTheme(this.checked)" />
                    <span class="admin-switch-slider"></span>
                </label>
            </div>
        </section>
    </div>

    <script type="text/javascript">
        function syncAdminThemeUI(isDark) {
            var chk = document.getElementById('chkAdminDarkMode');
            var badge = document.getElementById('adminThemeBadge');
            var icon = document.getElementById('adminThemeIcon');
            if (chk) chk.checked = isDark;
            if (badge) {
                badge.textContent = isDark ? 'Dark Mode Active' : 'Light Mode Active';
                badge.classList.toggle('dark', isDark);
            }
            if (icon) {
                icon.className = isDark ? 'bi bi-moon-stars-fill' : 'bi bi-sun-fill';
            }
        }

        function toggleAdminTheme(isDark) {
            var root = document.documentElement;
            if (isDark) {
                root.classList.remove('light-theme');
                root.classList.add('dark-theme');
                localStorage.setItem('pg_theme', 'dark');
            } else {
                root.classList.remove('dark-theme');
                root.classList.add('light-theme');
                localStorage.setItem('pg_theme', 'light');
            }
            syncAdminThemeUI(isDark);
        }

        document.addEventListener('DOMContentLoaded', function () {
            syncAdminThemeUI(localStorage.getItem('pg_theme') === 'dark');
        });
    </script>
</asp:Content>
