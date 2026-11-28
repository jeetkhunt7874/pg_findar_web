<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="pg_findar.Pages.ForgotPassword" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Forgot Password - PG Finder</title>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <link rel="stylesheet" href="../css/forgot-password.css?v=4" />
    <link rel="stylesheet" href="../css/swal-custom.css?v=1" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script type="text/javascript">
        (function () {
            var isLoggedIn = <%= (Session != null && Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"]) ? "true" : "false" %>;
            var theme = localStorage.getItem("pg_theme");
            if (isLoggedIn && theme === "dark") {
                document.documentElement.classList.remove("light-theme");
                document.documentElement.classList.add("dark-theme");
            } else {
                document.documentElement.classList.remove("dark-theme");
                document.documentElement.classList.add("light-theme");
            }
        })();
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="forgot-card">
            <div class="forgot-banner">
                <div class="forgot-banner-overlay"></div>
                <div class="banner-content">
                    <h2 class="banner-headline">Reset password</h2>
                </div>
            </div>

            <div class="forgot-form-area">
                <div class="form-inner">
                    <h1 class="form-title">Forgot Password?</h1>

                    <!-- Step 1: Request Dynamic Verification Code -->
                    <asp:Panel ID="pnlStepEmail" runat="server" Visible="true">
                        <p class="form-subtitle">Enter your registered email address to generate a dynamic 6-digit verification code.</p>

                        <div class="form-group">
                            <label class="form-label" for="txtEmail">Email Address</label>
                            <div class="input-box">
                                <i class="bi bi-envelope-fill field-icon"></i>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter your email"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                ValidationGroup="StepEmail" ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" />
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                                ValidationGroup="StepEmail" ErrorMessage="Invalid email address" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />
                        </div>

                        <div class="buttons-group">
                            <asp:Button ID="btnSendCode" runat="server" Text="Send Verification Code" CssClass="btn-submit"
                                ValidationGroup="StepEmail" OnClick="btnSendCode_Click" />
                            <a href="Login.aspx" class="btn-back-login">
                                <i class="bi bi-arrow-left"></i> Back to login
                            </a>
                        </div>
                    </asp:Panel>

                    <!-- Step 2: Verify Dynamic Code & Set New Password -->
                    <asp:Panel ID="pnlStepVerify" runat="server" Visible="false">
                        <p class="form-subtitle">Enter the 6-digit verification code and choose a new password.</p>

                        <div class="code-notice-box">
                            <i class="bi bi-shield-check"></i>
                            <span><asp:Literal ID="litCodeNotice" runat="server" /></span>
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtCode">Verification Code</label>
                            <div class="input-box">
                                <i class="bi bi-key-fill field-icon"></i>
                                <asp:TextBox ID="txtCode" runat="server" CssClass="form-control" MaxLength="6" placeholder="Enter 6-digit code"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode"
                                ValidationGroup="StepVerify" ErrorMessage="Verification code is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" />
                            <asp:RegularExpressionValidator ID="revCode" runat="server" ControlToValidate="txtCode"
                                ValidationGroup="StepVerify" ErrorMessage="Enter a valid 6-digit code" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationExpression="^\d{6}$" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtNewPassword">New Password</label>
                            <div class="input-box">
                                <i class="bi bi-lock-fill field-icon"></i>
                                <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Minimum 6 characters"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txtNewPassword"
                                ValidationGroup="StepVerify" ErrorMessage="New password is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtConfirmPassword">Confirm Password</label>
                            <div class="input-box">
                                <i class="bi bi-lock-fill field-icon"></i>
                                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Re-enter new password"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                                ValidationGroup="StepVerify" ErrorMessage="Confirm password is required" ForeColor="Red" Display="Dynamic" Font-Size="12px" />
                            <asp:CompareValidator ID="cvConfirmPassword" runat="server" ControlToCompare="txtNewPassword" ControlToValidate="txtConfirmPassword"
                                ValidationGroup="StepVerify" ErrorMessage="Passwords do not match" ForeColor="Red" Display="Dynamic" Font-Size="12px" />
                        </div>

                        <div class="step-links-row">
                            <asp:LinkButton ID="btnResendCode" runat="server" CssClass="step-link-btn" CausesValidation="false" OnClick="btnResendCode_Click">
                                <i class="bi bi-arrow-clockwise"></i> Resend Code
                            </asp:LinkButton>
                            <asp:LinkButton ID="lnkChangeEmail" runat="server" CssClass="step-link-btn" CausesValidation="false" OnClick="lnkChangeEmail_Click">
                                <i class="bi bi-pencil"></i> Change Email
                            </asp:LinkButton>
                        </div>

                        <div class="buttons-group">
                            <asp:Button ID="btnResetPassword" runat="server" Text="Verify &amp; Reset Password" CssClass="btn-submit"
                                ValidationGroup="StepVerify" OnClick="btnResetPassword_Click" />
                            <a href="Login.aspx" class="btn-back-login">
                                <i class="bi bi-arrow-left"></i> Back to login
                            </a>
                        </div>
                    </asp:Panel>

                    <asp:Label ID="lblMessage" runat="server" CssClass="message-alert" Visible="false"></asp:Label>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
