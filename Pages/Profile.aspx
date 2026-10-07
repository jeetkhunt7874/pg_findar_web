<%@ Page Title="My Profile - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="pg_findar.Pages.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/profile.css?v=1") %>" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">
    <!-- TOP HEADER -->
    <div class="profile-top-header">
        <div>
            <h1>My Profile</h1>
            <p>Manage your account information and security settings.</p>
        </div>
        <div>
            <button type="button" class="btn-notification" title="Notifications" onclick="alert('No new notifications');">
                <i class="bi bi-bell"></i>
            </button>
        </div>
    </div>

    <!-- PROFILE HERO CARD -->
    <div class="profile-hero-card">
        <div class="hero-left">
            <div class="avatar-wrapper">
                <img src="<%= ResolveUrl("~/images/user-avatar.jpg") %>" alt="Profile Photo" class="hero-avatar" />
                <div class="avatar-edit-badge" title="Change Avatar" onclick="alert('Select image to change avatar');">
                    <i class="bi bi-pencil-fill"></i>
                </div>
            </div>
            <div class="hero-info">
                <h2><asp:Label ID="lblDisplayName" runat="server">Rahul Mehta</asp:Label></h2>
                <div class="hero-meta">
                    <i class="bi bi-envelope"></i>
                    <span><asp:Label ID="lblDisplayEmail" runat="server">rahulmehta@gmail.com</asp:Label></span>
                </div>
                <div class="hero-meta">
                    <i class="bi bi-telephone"></i>
                    <span><asp:Label ID="lblDisplayPhone" runat="server">9876543210</asp:Label></span>
                </div>
            </div>
        </div>
        <div class="hero-right">
            <button type="button" class="btn-outline-teal" onclick="alert('Viewing Public Profile');">View Public Profile</button>
            <button type="button" class="btn-solid-teal" onclick="alert('Edit Profile Photo');">Edit Profile Photo</button>
        </div>
    </div>

    <!-- TWO COLUMNS GRID -->
    <div class="profile-cards-grid">

        <!-- CARD 1: PERSONAL INFORMATION -->
        <div class="dashboard-card info-card">
            <div class="card-top-row">
                <h3 class="card-title">Personal Information</h3>
                <a href="javascript:void(0);" class="edit-all-link" onclick="focusField('<%= txtFullName.ClientID %>');">Edit All</a>
            </div>
            <hr class="card-divider" />

            <!-- Server Status Message -->
            <asp:Label ID="lblInfoMsg" runat="server" Visible="false"></asp:Label>

            <!-- Row 1: Full Name & Email -->
            <div class="form-row-2col">
                <div class="form-group">
                    <label>Full Name</label>
                    <div class="input-wrap">
                        <i class="bi bi-person field-icon"></i>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-input" Text="Rahul Mehta"></asp:TextBox>
                        <button type="button" class="btn-inline-edit" onclick="focusField('<%= txtFullName.ClientID %>');">Edit</button>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvFullName" runat="server" ControlToValidate="txtFullName"
                        ErrorMessage="Full Name is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" ValidationGroup="PersonalInfo"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revFullName" runat="server" ControlToValidate="txtFullName"
                        ErrorMessage="Name must contain letters only" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                        ValidationExpression="^[a-zA-Z\s]+$" ValidationGroup="PersonalInfo"></asp:RegularExpressionValidator>
                </div>
                <div class="form-group">
                    <label>Email Address</label>
                    <div class="input-wrap">
                        <i class="bi bi-envelope field-icon"></i>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-input" Text="rahulmehta@gmail.com"></asp:TextBox>
                        <button type="button" class="btn-inline-edit" onclick="focusField('<%= txtEmail.ClientID %>');">Edit</button>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                        ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" ValidationGroup="PersonalInfo"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                        ErrorMessage="Invalid email address" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="PersonalInfo"></asp:RegularExpressionValidator>
                </div>
            </div>

            <!-- Row 2: Phone Number & Gender -->
            <div class="form-row-2col">
                <div class="form-group">
                    <label>Phone Number</label>
                    <div class="input-wrap">
                        <i class="bi bi-telephone field-icon"></i>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-input" Text="9876543210"></asp:TextBox>
                        <button type="button" class="btn-inline-edit" onclick="focusField('<%= txtPhone.ClientID %>');">Edit</button>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                        ErrorMessage="Phone number is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" ValidationGroup="PersonalInfo"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                        ErrorMessage="Enter a valid 10-digit mobile number" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                        ValidationExpression="^[0-9]{10}$" ValidationGroup="PersonalInfo"></asp:RegularExpressionValidator>
                </div>
                <div class="form-group">
                    <label>Gender</label>
                    <div class="input-wrap">
                        <i class="bi bi-gender-ambiguous field-icon"></i>
                        <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Male" Selected="True">Male</asp:ListItem>
                            <asp:ListItem Value="Female">Female</asp:ListItem>
                            <asp:ListItem Value="Other">Other</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>

            <!-- Row 3: Current Address -->
            <div class="form-group full-width">
                <label>Current Address</label>
                <div class="input-wrap">
                    <i class="bi bi-geo-alt field-icon"></i>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-input" Text="123 North Street, Rajkot, Gujarat"></asp:TextBox>
                    <button type="button" class="btn-inline-edit" onclick="focusField('<%= txtAddress.ClientID %>');">Edit</button>
                </div>
            </div>

            <!-- Update Information Button -->
            <div class="card-btn-center">
                <asp:Button ID="btnUpdateInfo" runat="server" Text="Update Information" CssClass="btn-solid-teal btn-submit" OnClick="btnUpdateInfo_Click" ValidationGroup="PersonalInfo" />
            </div>
        </div>

        <!-- CARD 2: CHANGE PASSWORD -->
        <div class="dashboard-card password-card">
            <div class="card-top-row">
                <h3 class="card-title">
                    <i class="bi bi-shield-check"></i>
                    <span>Change Password</span>
                </h3>
            </div>
            <hr class="card-divider" />

            <!-- Server Status Message -->
            <asp:Label ID="lblPassMsg" runat="server" Visible="false"></asp:Label>

            <!-- Current Password -->
            <div class="form-group">
                <label>Current Password</label>
                <div class="input-wrap">
                    <i class="bi bi-lock field-icon"></i>
                    <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password" placeholder="Enter current password" CssClass="form-input"></asp:TextBox>
                    <button type="button" class="btn-inline-eye" onclick="togglePassword('<%= txtCurrentPassword.ClientID %>', this);">
                        <i class="bi bi-eye"></i>
                    </button>
                </div>
                <asp:RequiredFieldValidator ID="rfvCurrentPassword" runat="server" ControlToValidate="txtCurrentPassword"
                    ErrorMessage="Current password is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" ValidationGroup="PasswordSecurity"></asp:RequiredFieldValidator>
            </div>

            <!-- New Password -->
            <div class="form-group">
                <label>New Password</label>
                <div class="input-wrap">
                    <i class="bi bi-key field-icon"></i>
                    <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" placeholder="Enter new password" CssClass="form-input"></asp:TextBox>
                    <button type="button" class="btn-inline-eye" onclick="togglePassword('<%= txtNewPassword.ClientID %>', this);">
                        <i class="bi bi-eye"></i>
                    </button>
                </div>
                <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                    ErrorMessage="New password is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" ValidationGroup="PasswordSecurity"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revNewPassword" runat="server" ControlToValidate="txtNewPassword"
                    ErrorMessage="Password must be at least 8 characters with upper, lower, number and special char" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                    ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$" ValidationGroup="PasswordSecurity"></asp:RegularExpressionValidator>
            </div>

            <!-- Confirm Password -->
            <div class="form-group">
                <label>Confirm Password</label>
                <div class="input-wrap">
                    <i class="bi bi-arrow-repeat field-icon"></i>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" placeholder="Confirm new password" CssClass="form-input"></asp:TextBox>
                    <button type="button" class="btn-inline-eye" onclick="togglePassword('<%= txtConfirmPassword.ClientID %>', this);">
                        <i class="bi bi-eye"></i>
                    </button>
                </div>
                <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                    ErrorMessage="Please confirm new password" ForeColor="Red" Display="Dynamic" Font-Size="12px" ValidationGroup="PasswordSecurity"></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cmpNewPassword" runat="server" ControlToValidate="txtConfirmPassword"
                    ControlToCompare="txtNewPassword" ErrorMessage="Passwords do not match" ForeColor="Red" Display="Dynamic" Font-Size="12px" ValidationGroup="PasswordSecurity"></asp:CompareValidator>
            </div>

            <!-- Password Requirements Box -->
            <div class="password-rules-box">
                <div class="rules-title">Password must contain:</div>
                <div class="rule-item" id="ruleLength">
                    <i class="bi bi-circle"></i>
                    <span>At least 8 characters</span>
                </div>
                <div class="rule-item" id="ruleSpecial">
                    <i class="bi bi-circle"></i>
                    <span>At least one special character</span>
                </div>
                <div class="rule-item" id="ruleUpper">
                    <i class="bi bi-circle"></i>
                    <span>At least one uppercase letter (A-Z)</span>
                </div>
                <div class="rule-item" id="ruleNumber">
                    <i class="bi bi-circle"></i>
                    <span>At least one number (0-9)</span>
                </div>
            </div>

            <!-- Update Password Button -->
            <div class="card-btn-center">
                <asp:Button ID="btnUpdatePassword" runat="server" Text="Update Password" CssClass="btn-solid-teal btn-submit" OnClick="btnUpdatePassword_Click" ValidationGroup="PasswordSecurity" />
            </div>
        </div>

    </div>

    <!-- Client-side helper scripts for Edit focus, Password toggle, and live rule checking -->
    <script type="text/javascript">
        function focusField(id) {
            var field = document.getElementById(id);
            if (field) {
                field.focus();
                field.select();
            }
        }

        function togglePassword(inputId, btn) {
            var input = document.getElementById(inputId);
            var icon = btn.querySelector('i');
            if (input.type === "password") {
                input.type = "text";
                icon.className = "bi bi-eye-slash";
            } else {
                input.type = "password";
                icon.className = "bi bi-eye";
            }
        }

        // Live password requirement checker
        document.addEventListener("DOMContentLoaded", function () {
            var newPassInput = document.getElementById('<%= txtNewPassword.ClientID %>');
            if (newPassInput) {
                newPassInput.addEventListener("input", function () {
                    var val = newPassInput.value;

                    // 1. Length >= 8
                    setRuleStatus("ruleLength", val.length >= 8);

                    // 2. Special character
                    var hasSpecial = /[^A-Za-z0-9]/.test(val);
                    setRuleStatus("ruleSpecial", hasSpecial);

                    // 3. Uppercase letter
                    var hasUpper = /[A-Z]/.test(val);
                    setRuleStatus("ruleUpper", hasUpper);

                    // 4. Number
                    var hasNumber = /[0-9]/.test(val);
                    setRuleStatus("ruleNumber", hasNumber);
                });
            }
        });

        function setRuleStatus(ruleId, isPassed) {
            var el = document.getElementById(ruleId);
            if (!el) return;
            var icon = el.querySelector('i');
            if (isPassed) {
                el.classList.add('checked');
                icon.className = 'bi bi-check-circle-fill';
            } else {
                el.classList.remove('checked');
                icon.className = 'bi bi-circle';
            }
        }
    </script>
</asp:Content>
