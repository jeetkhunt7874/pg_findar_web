<%@ Page Title="Settings - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="pg_findar.Pages.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/settings.css?v=1") %>" />
    <script type="text/javascript">
        // Dark Mode Toggle Logic
        function toggleDarkMode(checkbox) {
            var statusText = document.getElementById("lblDarkStatus");
            if (checkbox.checked) {
                document.body.classList.add("dark-mode-preview");
                if (statusText) {
                    statusText.innerText = "Enabled";
                    statusText.style.color = "#15803d";
                }
                localStorage.setItem("pg_theme", "dark");
            } else {
                document.body.classList.remove("dark-mode-preview");
                if (statusText) {
                    statusText.innerText = "Disabled";
                    statusText.style.color = "#64748b";
                }
                localStorage.setItem("pg_theme", "light");
            }
        }

        // Initialize state on page load
        window.addEventListener("DOMContentLoaded", function () {
            var savedTheme = localStorage.getItem("pg_theme");
            var chk = document.getElementById("chkDarkMode");
            var statusText = document.getElementById("lblDarkStatus");
            if (savedTheme === "dark" && chk) {
                chk.checked = true;
                if (statusText) {
                    statusText.innerText = "Enabled";
                    statusText.style.color = "#15803d";
                }
            }

            toggleDeleteButton();
        });

        // Delete button validation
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
            return confirm("WARNING: Are you absolutely sure you want to delete your PG Finder account? This cannot be undone.");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">
    <!-- TOP HEADER -->
    <div class="settings-top-header">
        <h1>Settings</h1>
        <p>Manage your display preferences, language options, and account status.</p>
    </div>

    <!-- Alert / Feedback message -->
    <asp:Label ID="lblStatusMessage" runat="server" Visible="false" CssClass="alert-box alert-success" style="margin-bottom: 24px; display: block;"></asp:Label>

    <!-- SETTINGS 3-CARD GRID -->
    <div class="settings-grid">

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

            <div class="settings-toggle-row">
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

        <!-- CARD 2: LANGUAGE SETTINGS -->
        <div class="settings-card">
            <div>
                <div class="settings-card-header">
                    <div class="settings-icon-box settings-icon-lang">
                        <i class="bi bi-globe2"></i>
                    </div>
                    <h3 class="settings-card-title">Language Settings</h3>
                </div>

                <h4 class="settings-item-title">Preferred Language</h4>
                <p class="settings-item-desc">Choose your preferred language for the PG Finder platform.</p>

                <asp:DropDownList ID="ddlLanguage" runat="server" CssClass="settings-select" AutoPostBack="true" OnSelectedIndexChanged="ddlLanguage_SelectedIndexChanged">
                    <asp:ListItem Text="English" Value="en" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="Hindi (हिंदी)" Value="hi"></asp:ListItem>
                    <asp:ListItem Text="Gujarati (ગુજરાતી)" Value="gu"></asp:ListItem>
                    <asp:ListItem Text="Tamil (தமிழ்)" Value="ta"></asp:ListItem>
                    <asp:ListItem Text="Bengali (বাংলা)" Value="bn"></asp:ListItem>
                    <asp:ListItem Text="Telugu (తెలుగు)" Value="te"></asp:ListItem>
                </asp:DropDownList>
            </div>

            <div style="margin-top: 18px; padding-top: 12px; border-top: 1px solid #f1f5f9;">
                <asp:Label ID="lblLangSaved" runat="server" Text="Active" style="font-size: 12px; color: #15803d; font-weight: 600; display: inline-flex; align-items: center; gap: 4px;">
                    <i class="bi bi-check-circle-fill"></i> Language preference saved
                </asp:Label>
            </div>
        </div>

        <!-- CARD 3: ACCOUNT DELETION -->
        <div class="settings-card">
            <div>
                <div class="settings-card-header">
                    <div class="settings-icon-box settings-icon-danger">
                        <i class="bi bi-trash3-fill"></i>
                    </div>
                    <h3 class="settings-card-title" style="color: #991b1b;">Account Deletion</h3>
                </div>

                <h4 class="danger-warning-title">Account Deletion</h4>
                <p class="danger-warning-desc">
                    Permanently delete your PG Finder account and all saved booking history, preferences, and payment details. This action cannot be undone.
                </p>
            </div>

            <div>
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
