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
        <link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap"
            rel="stylesheet">
        <!-- Bootstrap Icons -->
        <link rel="stylesheet"
            href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" />
        <!-- Register Stylesheet -->
        <link rel="stylesheet" href="../css/register.css?v=6" />
        <!-- SweetAlert2 & Custom Popup Styling -->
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
                        <p class="banner-subtext">Experience premium living with student-friendly spaces designed for
                            comfort, productivity and community.</p>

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
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="John Doe">
                            </asp:TextBox>
                        </div>
                        <span class="val-error-msg" id="errName" style="display:none;"></span>
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                            ErrorMessage="Full Name is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            EnableClientScript="false"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revName" runat="server" ControlToValidate="txtName"
                            ErrorMessage="Name must contain letters only" ForeColor="Red" Display="Dynamic"
                            Font-Size="12px" ValidationExpression="^[a-zA-Z\s]+$" EnableClientScript="false">
                        </asp:RegularExpressionValidator>
                    </div>

                    <!-- Email Address Field -->
                    <div class="form-group">
                        <label class="form-label" for="txtEmail">Email Address</label>
                        <div class="input-box">
                            <i class="bi bi-envelope field-icon"></i>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"
                                placeholder="john@example.com"></asp:TextBox>
                        </div>
                        <span class="val-error-msg" id="errEmail" style="display:none;"></span>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            EnableClientScript="false"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Invalid email address" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                            EnableClientScript="false"></asp:RegularExpressionValidator>
                    </div>

                    <!-- Phone Number Field -->
                    <div class="form-group">
                        <label class="form-label" for="txtPhone">Phone Number</label>
                        <div class="input-box">
                            <i class="bi bi-telephone field-icon"></i>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" MaxLength="10"
                                placeholder="9876543210"></asp:TextBox>
                        </div>
                        <span class="val-error-msg" id="errPhone" style="display:none;"></span>
                        <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                            ErrorMessage="Phone number is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            EnableClientScript="false"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                            ErrorMessage="Enter a valid 10-digit mobile number" ForeColor="Red" Display="Dynamic"
                            Font-Size="12px" ValidationExpression="^[0-9]{10}$" EnableClientScript="false">
                        </asp:RegularExpressionValidator>
                    </div>

                    <!-- Password Field -->
                    <div class="form-group">
                        <label class="form-label" for="txtPassword">Password</label>
                        <div class="input-box">
                            <i class="bi bi-lock field-icon"></i>
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"
                                placeholder="••••••••"></asp:TextBox>
                            <button type="button" class="btn-eye-toggle" id="btnTogglePass"
                                onclick="togglePasswordVisibility()" aria-label="Toggle password visibility">
                                <i class="bi bi-eye" id="eyeIcon"></i>
                            </button>
                        </div>
                        <span class="val-error-msg" id="errPassword" style="display:none;"></span>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                            ErrorMessage="Password is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            EnableClientScript="false"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtPassword"
                            ErrorMessage="Password must be at least 6 characters" ForeColor="Red" Display="Dynamic"
                            Font-Size="12px" ValidationExpression="^.{6,}$" EnableClientScript="false">
                        </asp:RegularExpressionValidator>
                    </div>

                    <!-- Confirm Password Field -->
                    <div class="form-group">
                        <label class="form-label" for="txtConfirmPassword">Confirm Password</label>
                        <div class="input-box">
                            <i class="bi bi-shield-lock field-icon"></i>
                            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control"
                                TextMode="Password" placeholder="••••••••"></asp:TextBox>
                        </div>
                        <span class="val-error-msg" id="errConfirmPassword" style="display:none;"></span>
                        <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server"
                            ControlToValidate="txtConfirmPassword" ErrorMessage="Please confirm your password"
                            ForeColor="Red" Display="Dynamic" Font-Size="12px" EnableClientScript="false">
                        </asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="cmpPassword" runat="server" ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtPassword" ErrorMessage="Passwords do not match" ForeColor="Red"
                            Display="Dynamic" Font-Size="12px" EnableClientScript="false"></asp:CompareValidator>
                    </div>

                    <!-- Terms & Privacy Agreement -->
                    <div class="terms-row">
                        <input type="checkbox" id="chkTerms" runat="server" class="terms-checkbox" />
                        <label for="<%= chkTerms.ClientID %>" class="terms-text">I agree to the <a href="javascript:void(0);" class="terms-link" onclick="event.stopPropagation();">Terms
                                &amp; Conditions</a> and <a href="javascript:void(0);" class="terms-link" onclick="event.stopPropagation();">Privacy Policy</a>.</label>
                    </div>
                    <span class="val-error-msg" id="errTerms" style="display:none; margin-bottom: 6px;"></span>

                    <!-- Submit Button -->
                    <asp:Button ID="btnSignUp" runat="server" Text="Sign Up" CssClass="btn-signup-submit"
                        OnClick="btnSignUp_Click" />

                    <!-- Feedback Message -->
                    <asp:Label ID="lblMessage" runat="server" CssClass="message-alert" Visible="false"></asp:Label>

                    <!-- Already have account redirect -->
                    <div class="signin-redirect">
                        Already have an account? <a href='<%= "Login.aspx" + (!string.IsNullOrEmpty(Request.QueryString["ReturnUrl"]) ? "?ReturnUrl=" + HttpUtility.UrlEncode(Request.QueryString["ReturnUrl"]) : "") %>'>Log in</a>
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

            document.addEventListener('DOMContentLoaded', function () {
                var txtName = document.getElementById('<%= txtName.ClientID %>');
                var txtEmail = document.getElementById('<%= txtEmail.ClientID %>');
                var txtPhone = document.getElementById('<%= txtPhone.ClientID %>');
                var txtPassword = document.getElementById('<%= txtPassword.ClientID %>');
                var txtConfirmPassword = document.getElementById('<%= txtConfirmPassword.ClientID %>');
                var chkTerms = document.getElementById('<%= chkTerms.ClientID %>');
                var btnSignUp = document.getElementById('<%= btnSignUp.ClientID %>');
                var formArea = document.querySelector('.register-form-area');

                var errName = document.getElementById('errName');
                var errEmail = document.getElementById('errEmail');
                var errPhone = document.getElementById('errPhone');
                var errPassword = document.getElementById('errPassword');
                var errConfirmPassword = document.getElementById('errConfirmPassword');
                var errTerms = document.getElementById('errTerms');

                function getBox(input) {
                    return input ? input.closest('.input-box') : null;
                }

                function showError(input, errSpan, message) {
                    if (errSpan) {
                        errSpan.textContent = message;
                        errSpan.style.display = 'block';
                    }
                    var box = getBox(input);
                    if (box) {
                        box.classList.add('input-error');
                    }
                }

                function clearError(input, errSpan) {
                    if (errSpan) {
                        errSpan.textContent = '';
                        errSpan.style.display = 'none';
                    }
                    var box = getBox(input);
                    if (box) {
                        box.classList.remove('input-error');
                    }
                    updateValidationActiveState();
                }

                function updateValidationActiveState() {
                    var errorSpans = document.querySelectorAll('.val-error-msg');
                    var hasVisibleError = false;
                    for (var i = 0; i < errorSpans.length; i++) {
                        if (errorSpans[i].style.display === 'block' && errorSpans[i].textContent.trim() !== '') {
                            hasVisibleError = true;
                            break;
                        }
                    }
                    if (formArea) {
                        if (hasVisibleError) {
                            formArea.classList.add('validation-active');
                        } else {
                            formArea.classList.remove('validation-active');
                        }
                    }
                }

                function validateName() {
                    var val = txtName.value.trim();
                    if (!val) {
                        showError(txtName, errName, 'Full Name is required');
                        return false;
                    }
                    if (!/^[a-zA-Z\s]+$/.test(val)) {
                        showError(txtName, errName, 'Name must contain letters only');
                        return false;
                    }
                    clearError(txtName, errName);
                    return true;
                }

                function validateEmail() {
                    var val = txtEmail.value.trim();
                    if (!val) {
                        showError(txtEmail, errEmail, 'Email is required');
                        return false;
                    }
                    var emailRegex = /^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/;
                    if (!emailRegex.test(val)) {
                        showError(txtEmail, errEmail, 'Invalid email address');
                        return false;
                    }
                    clearError(txtEmail, errEmail);
                    return true;
                }

                function validatePhone() {
                    var val = txtPhone.value.trim();
                    if (!val) {
                        showError(txtPhone, errPhone, 'Phone number is required');
                        return false;
                    }
                    if (!/^[0-9]{10}$/.test(val)) {
                        showError(txtPhone, errPhone, 'Enter a valid 10-digit mobile number');
                        return false;
                    }
                    clearError(txtPhone, errPhone);
                    return true;
                }

                function validatePassword() {
                    var val = txtPassword.value;
                    if (!val) {
                        showError(txtPassword, errPassword, 'Password is required');
                        return false;
                    }
                    if (val.length < 6) {
                        showError(txtPassword, errPassword, 'Password must be at least 6 characters');
                        return false;
                    }
                    clearError(txtPassword, errPassword);
                    if (txtConfirmPassword.value) {
                        validateConfirmPassword();
                    }
                    return true;
                }

                function validateConfirmPassword() {
                    var val = txtConfirmPassword.value;
                    if (!val) {
                        showError(txtConfirmPassword, errConfirmPassword, 'Please confirm your password');
                        return false;
                    }
                    if (val !== txtPassword.value) {
                        showError(txtConfirmPassword, errConfirmPassword, 'Passwords do not match');
                        return false;
                    }
                    clearError(txtConfirmPassword, errConfirmPassword);
                    return true;
                }

                function validateTerms() {
                    if (!chkTerms.checked) {
                        showError(null, errTerms, 'Please accept the Terms & Conditions and Privacy Policy.');
                        return false;
                    }
                    clearError(null, errTerms);
                    return true;
                }

                // Real-time listeners: remove validation as user enters details!
                if (txtName) {
                    txtName.addEventListener('input', function () {
                        validateName();
                    });
                }
                if (txtEmail) {
                    txtEmail.addEventListener('input', function () {
                        validateEmail();
                    });
                }
                if (txtPhone) {
                    txtPhone.addEventListener('input', function () {
                        this.value = this.value.replace(/[^0-9]/g, '');
                        validatePhone();
                    });
                }
                if (txtPassword) {
                    txtPassword.addEventListener('input', function () {
                        validatePassword();
                    });
                }
                if (txtConfirmPassword) {
                    txtConfirmPassword.addEventListener('input', function () {
                        validateConfirmPassword();
                    });
                }
                if (chkTerms) {
                    chkTerms.addEventListener('change', function () {
                        validateTerms();
                    });
                }

                // When user clicks Sign Up button
                if (btnSignUp) {
                    btnSignUp.addEventListener('click', function (e) {
                        var vName = validateName();
                        var vEmail = validateEmail();
                        var vPhone = validatePhone();
                        var vPassword = validatePassword();
                        var vConfirm = validateConfirmPassword();
                        var vTerms = validateTerms();

                        updateValidationActiveState();

                        if (!vName || !vEmail || !vPhone || !vPassword || !vConfirm || !vTerms) {
                            e.preventDefault();
                            var firstError = document.querySelector('.input-box.input-error, #errTerms[style*="display: block"]');
                            if (firstError) {
                                firstError.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
                            }
                            return false;
                        }
                    });
                }
            });
        </script>
    </body>

    </html>