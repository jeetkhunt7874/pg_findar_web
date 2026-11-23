<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="pg_findar.Pages.Login" %>

    <!DOCTYPE html>
    <html lang="en">

    <head runat="server">
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        <title>Login - PG Finder</title>
        <!-- Google Fonts -->
        <link rel="preconnect" href="https://fonts.googleapis.com">
        <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
        <link
            href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&family=Playfair+Display:wght@700;900&display=swap"
            rel="stylesheet">
        <!-- Bootstrap Icons -->
        <link rel="stylesheet"
            href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
        <!-- Login Specific Stylesheet -->
        <link rel="stylesheet" href="../css/login.css?v=16" />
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
            <div class="login-card">
                <!-- Left Banner with Image & Tint Overlay -->
                <div class="login-banner">
                    <div class="login-banner-overlay"></div>
                    
                    <!-- Back Button -->
                    <div class="banner-top">
                        <a href="../Default.aspx" class="back-btn" title="Back to Home">
                            <i class="bi bi-arrow-left"></i>
                        </a>
                    </div>

                    <!-- Banner Center (Original Text) -->
                    <div class="banner-center">
                        <span class="banner-brand">PG Finder</span>
                        <h2 class="banner-headline">Welcome Back!</h2>
                        <p class="banner-subtext">Please login to continue</p>
                    </div>
                    <div class="banner-bottom"></div>
                </div>

                <!-- Right Login Form Area -->
                <div class="login-form-area">
                    <h1 class="form-title">Login</h1>
                    <p class="form-subtitle">Enter your credentials to login</p>

                    <!-- Email Input -->
                    <div class="form-group">
                        <label class="form-label" for="txtEmail">Email Address</label>
                        <div class="input-box">
                            <i class="bi bi-envelope-fill field-icon icon-email"></i>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"
                                placeholder="Enter your email"></asp:TextBox>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Invalid email address" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    </div>

                    <!-- Password Input -->
                    <div class="form-group">
                        <label class="form-label" for="txtPassword">Password</label>
                        <div class="input-box">
                            <i class="bi bi-lock-fill field-icon icon-lock"></i>
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"
                                placeholder="Enter your password"></asp:TextBox>
                            <button type="button" class="btn-eye-toggle" id="btnTogglePass"
                                onclick="togglePasswordVisibility()" aria-label="Toggle password visibility">
                                <i class="bi bi-eye" id="eyeIcon"></i>
                            </button>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                            ErrorMessage="Password is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                    </div>

                    <!-- Links Row -->
                    <div class="form-links-row">
                        <a href="ForgotPassword.aspx" class="forgot-link">Forgot Password ?</a>
                    </div>

                    <!-- Submit Button -->
                    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn-login-submit"
                        OnClick="btnLogin_Click" />

                    <!-- Redirect to Sign up -->
                    <div style="text-align: center; margin-top: 14px; font-size: 13px; color: #64748b;">
                        Don't have an account? <a href='<%= "Register.aspx" + (!string.IsNullOrEmpty(Request.QueryString["ReturnUrl"]) ? "?ReturnUrl=" + HttpUtility.UrlEncode(Request.QueryString["ReturnUrl"]) : "") %>' style="color: #3b664d; font-weight: 700; text-decoration: none;">Sign up</a>
                    </div>

                    <!-- Feedback Message -->
                    <asp:Label ID="lblMessage" runat="server" CssClass="message-alert" Visible="false"></asp:Label>
                </div>
            </div>
        </form>

        <script>
            function togglePasswordVisibility() {
                var passInput = document.getElementById('<%= txtPassword.ClientID %>');
                var eyeIcon = document.getElementById('eyeIcon');
                if (passInput.type === "password") {
                    passInput.type = "text";
                    eyeIcon.classList.remove('bi-eye');
                    eyeIcon.classList.add('bi-eye-slash');
                } else {
                    passInput.type = "password";
                    eyeIcon.classList.remove('bi-eye-slash');
                    eyeIcon.classList.add('bi-eye');
                }
            }
        </script>
    </body>

    </html>