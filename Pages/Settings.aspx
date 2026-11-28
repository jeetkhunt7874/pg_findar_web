<%@ Page Title="Settings - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="pg_findar.Pages.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/settings.css?v=1") %>" />
    <script type="text/javascript">
        // -------------------------------------------------------------
        // Theme Toggle: switches between .light-theme and .dark-theme
        // Applies to <html> and <body> and saves choice in localStorage
        // -------------------------------------------------------------
        function toggleDarkMode(checkbox) {
            var statusText = document.getElementById("lblDarkStatus");
            if (checkbox.checked) {
                // Switch to Dark Theme
                document.documentElement.classList.remove("light-theme");
                document.documentElement.classList.add("dark-theme");
                document.body.classList.remove("light-theme");
                document.body.classList.add("dark-theme");

                if (statusText) {
                    statusText.innerText = "Enabled";
                    statusText.style.color = "#2dd4bf";
                }
                localStorage.setItem("pg_theme", "dark");
            } else {
                // Switch to Light Theme
                document.documentElement.classList.remove("dark-theme");
                document.documentElement.classList.add("light-theme");
                document.body.classList.remove("dark-theme");
                document.body.classList.add("light-theme");

                if (statusText) {
                    statusText.innerText = "Disabled";
                    statusText.style.color = "#64748b";
                }
                localStorage.setItem("pg_theme", "light");
            }
        }

        // Initialize theme state on page load
        window.addEventListener("DOMContentLoaded", function () {
            var savedTheme = localStorage.getItem("pg_theme");
            var chk = document.getElementById("chkDarkMode");
            var statusText = document.getElementById("lblDarkStatus");

            if (savedTheme === "dark") {
                if (chk) chk.checked = true;
                if (statusText) {
                    statusText.innerText = "Enabled";
                    statusText.style.color = "#2dd4bf";
                }
                document.documentElement.classList.remove("light-theme");
                document.documentElement.classList.add("dark-theme");
                document.body.classList.remove("light-theme");
                document.body.classList.add("dark-theme");
            } else {
                if (chk) chk.checked = false;
                if (statusText) {
                    statusText.innerText = "Disabled";
                    statusText.style.color = "#64748b";
                }
                document.documentElement.classList.remove("dark-theme");
                document.documentElement.classList.add("light-theme");
                document.body.classList.remove("dark-theme");
                document.body.classList.add("light-theme");
            }

            toggleDeleteButton();
        });

        // -------------------------------------------------------------
        // Account Deletion: Enable button only when checkbox is checked
        // -------------------------------------------------------------
        function toggleDeleteButton() {
            var chk = document.getElementById("chkConfirmDelete");
            var btn = document.getElementById("<%= btnDeleteAccount.ClientID %>");
            if (btn && chk) {
                btn.disabled = !chk.checked;
            }
        }

        function confirmDeleteAction() {
            var chk = document.getElementById("chkConfirmDelete");
            if (!chk || !chk.checked) {
                alert("Please check the confirmation box before deleting your account.");
                return false;
            }
            return confirm("WARNING: Are you sure you want to permanently delete your account? All your bookings, reviews, and saved PGs will be deleted permanently. This action cannot be undone!");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">
    <!-- TOP HEADER -->
    <div class="settings-top-header">
        <h1>Settings</h1>
        <p>Manage your display preferences and account status.</p>
    </div>

    <!-- Alert / Feedback message -->
    <asp:Label ID="lblStatusMessage" runat="server" Visible="false" CssClass="alert-box alert-success" style="margin-bottom: 24px; display: block;"></asp:Label>

    <!-- SETTINGS 2-CARD GRID -->
    <div class="settings-grid" style="grid-template-columns: repeat(auto-fit, minmax(320px, 1fr)); max-width: 900px;">

        <!-- CARD 1: THEME & DISPLAY -->
        <div class="settings-card">
            <div>
                <div class="settings-card-header">
                    <div class="settings-icon-box settings-icon-theme">
                        <i class="bi bi-circle-half"></i>
                    </div>
                    <h3 class="settings-card-title">Theme & Display</h3>
                </div>

                <h4 class="settings-item-title">Dark Mode</h4>
                <p class="settings-item-desc">Toggle between light and dark visual modes.</p>
            </div>

            <div class="settings-toggle-row" style="margin-top: 30px;">
                <span style="font-size: 13px; color: #475569; font-weight: 500;">Appearance</span>
                <div class="switch-wrapper">
                    <label class="switch-label">
                        <input type="checkbox" id="chkDarkMode" onchange="toggleDarkMode(this);" />
                        <span class="switch-slider">
                            <i class="bi bi-moon-fill" style="margin-left: 2px;"></i>
                            <i class="bi bi-sun-fill" style="margin-right: 2px;"></i>
                        </span>
                    </label>
                    <span id="lblDarkStatus" class="switch-status-text" style="color: #64748b;">Disabled</span>
                </div>
            </div>
        </div>

        <!-- CARD 2: ACCOUNT DELETION -->
        <div class="settings-card settings-card-danger">
            <div>
                <div class="settings-card-header">
                    <div class="settings-icon-box settings-icon-danger">
                        <i class="bi bi-trash3-fill"></i>
                    </div>
                    <h3 class="settings-card-title" style="color: #991b1b;">Account Deletion</h3>
                </div>

                <h4 class="danger-warning-title">Delete Account</h4>
                <p class="danger-warning-desc">
                    Permanently delete your PG Finder account and all saved booking history, preferences, and reviews. This action cannot be undone.
                </p>
            </div>

            <div style="margin-top: 20px;">
                <label class="danger-checkbox-row">
                    <input type="checkbox" id="chkConfirmDelete" onchange="toggleDeleteButton();" />
                    <span class="danger-checkbox-text">
                        I understand that this action is irreversible and my data will be permanently deleted.
                    </span>
                </label>

                <asp:Button ID="btnDeleteAccount" runat="server" Text="Delete Account" CssClass="btn-delete-account" OnClick="btnDeleteAccount_Click" OnClientClick="return confirmDeleteAction();" />
            </div>
        </div>

    </div>
</asp:Content>
