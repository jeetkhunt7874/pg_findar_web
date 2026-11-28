<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="pg_findar.Pages.ForgotPassword" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Forgot Password - PG Finder</title>
    <!-- Google Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet">
    <!-- Bootstrap Icons -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <!-- Forgot Password Stylesheet -->
    <link rel="stylesheet" href="../css/forgot-password.css?v=2" />
    <!-- SweetAlert2 & Custom Popup Styling -->
    <link rel="stylesheet" href="../css/swal-custom.css?v=1" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script type="text/javascript">
        (function () {
            var theme = localStorage.getItem("pg_theme");
            if (theme === "dark") {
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
            <!-- Left Banner with Image and Overlay -->
            <div class="forgot-banner">
                <div class="forgot-banner-overlay"></div>
                <div class="banner-content">
                    <h2 class="banner-headline">Reset password</h2>
                </div>
            </div>

            <!-- Right Form Area -->
            <div class="forgot-form-area">
                <div class="form-inner">
                    <h1 class="form-title">Forgot Password?</h1>
                    <p class="form-subtitle">Enter your email address and we'll send you a link to reset your password.</p>

                    <!-- Email Address Field -->
                    <div class="form-group">
                        <label class="form-label" for="txtEmail">Email Address</label>
                        <div class="input-box">
                            <i class="bi bi-envelope-fill field-icon"></i>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter your email"></asp:TextBox>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Invalid email address" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    </div>

                    <!-- Action Buttons -->
                    <div class="buttons-group">
                        <asp:Button ID="btnSendLink" runat="server" Text="Send Reset Link" CssClass="btn-submit" OnClick="btnSendLink_Click" />
                        <a href="Login.aspx" class="btn-back-login">
                            <i class="bi bi-arrow-left"></i> Back to login
                        </a>
                    </div>

                    <!-- Feedback Alert Message -->
                    <asp:Label ID="lblMessage" runat="server" CssClass="message-alert" Visible="false"></asp:Label>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
