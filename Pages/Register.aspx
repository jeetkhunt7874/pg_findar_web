<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="pg_findar.Pages.Register" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Create Your Account - PG Finder</title>
    <!-- Google Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet">
    <!-- Bootstrap Icons -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
    <!-- Register Stylesheet -->
    <link rel="stylesheet" href="../css/register.css?v=2" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-card">
            <!-- Left Banner with Tint & Features -->
            <div class="register-banner">
                <div class="register-banner-overlay"></div>
                
                <!-- Back Button -->
                <div class="banner-top">
                    <a href="../Default.aspx" class="back-btn" title="Back to Home">
                        <i class="bi bi-arrow-left"></i>
                    </a>
                </div>

                <!-- Banner Content -->
                <div class="banner-bottom">
                    <h2 class="banner-headline">Your Journey to a Perfect<br />Home Starts Here</h2>
                    <p class="banner-subtext">Experience premium living with student-friendly spaces designed for comfort, productivity and community.</p>
                    
                    <!-- Badges -->
                    <div class="banner-badges">
                        <div class="banner-badge">
                            <i class="bi bi-shield-check badge-icon"></i>
                            <span>Verified Listings</span>
                        </div>
                        <div class="banner-badge">
                            <i class="bi bi-lightning-charge-fill badge-icon"></i>
                            <span>Fast Booking</span>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Right Form Area -->
            <div class="register-form-area">
                <h1 class="form-title">Create Your Account</h1>
                <p class="form-subtitle">Join thousands of students finding their ideal living space today.</p>

                <!-- Full Name Field -->
                <div class="form-group">
                    <label class="form-label" for="txtName">Full Name</label>
                    <div class="input-box">
                        <i class="bi bi-person field-icon"></i>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="John Doe"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                        ErrorMessage="Full Name is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revName" runat="server" ControlToValidate="txtName"
                        ErrorMessage="Name must contain letters only" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                        ValidationExpression="^[a-zA-Z\s]+$"></asp:RegularExpressionValidator>
                </div>

                <!-- Email Address Field -->
                <div class="form-group">
                    <label class="form-label" for="txtEmail">Email Address</label>
                    <div class="input-box">
                        <i class="bi bi-envelope field-icon"></i>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="john@example.com"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                        ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                        ErrorMessage="Invalid email address" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>

                <!-- Phone Number Field -->
                <div class="form-group">
                    <label class="form-label" for="txtPhone">Phone Number</label>
                    <div class="input-box">
                        <i class="bi bi-telephone field-icon"></i>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="+1 (555) 000-0000"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                        ErrorMessage="Phone number is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                        ErrorMessage="Enter a valid 10-digit mobile number" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                        ValidationExpression="^[0-9]{10}$"></asp:RegularExpressionValidator>
                </div>

                <!-- Password Field -->
                <div class="form-group">
                    <label class="form-label" for="txtPassword">Password</label>
                    <div class="input-box">
                        <i class="bi bi-lock field-icon"></i>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••"></asp:TextBox>
                        <button type="button" class="btn-eye-toggle" id="btnTogglePass" onclick="togglePasswordVisibility()" aria-label="Toggle password visibility">
                            <i class="bi bi-eye" id="eyeIcon"></i>
                        </button>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                        ErrorMessage="Password is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword"
                        ErrorMessage="Password must be at least 6 characters" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                        ValidationExpression="^.{6,}$"></asp:RegularExpressionValidator>
                </div>

                <!-- Confirm Password Field -->
                <div class="form-group">
                    <label class="form-label" for="txtConfirmPassword">Confirm Password</label>
                    <div class="input-box">
                        <i class="bi bi-shield-lock field-icon"></i>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword"
                        ErrorMessage="Please confirm your password" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="cmpPassword" runat="server" ControlToValidate="txtConfirmPassword"
                        ControlToCompare="txtPassword" ErrorMessage="Passwords do not match" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:CompareValidator>
                </div>

                <!-- Terms & Privacy Agreement -->
                <div class="terms-row">
                    <input type="checkbox" id="chkTerms" runat="server" class="terms-checkbox" required="required" />
                    <label for="chkTerms" class="terms-text">I agree to the <a href="#" class="terms-link">Terms &amp; Conditions</a> and <a href="#" class="terms-link">Privacy Policy</a>.</label>
                </div>

                <!-- Submit Button -->
                <asp:Button ID="btnSignUp" runat="server" Text="Sign Up" CssClass="btn-signup-submit" OnClick="btnSignUp_Click" />

                <!-- Feedback Message -->
                <asp:Label ID="lblMessage" runat="server" CssClass="message-alert" Visible="false"></asp:Label>

                <!-- Already have account redirect -->
                <div class="signin-redirect">
                    Already have an account? <a href="Login.aspx">Log in</a>
                </div>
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
