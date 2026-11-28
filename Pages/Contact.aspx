<%@ Page Title="Contact Us" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true"
    CodeBehind="Contact.aspx.cs" Inherits="pg_findar.Pages.Contact" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/contact.css?v=4") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- CONTACT HERO -->
    <section class="contact-hero">
        <div class="section-container">
            <span class="contact-hero-badge"><i class="bi bi-chat-dots-fill"></i> Get in Touch</span>
            <h1>Contact Us</h1>
            <p>We'd love to hear from you. Get in touch with us today!</p>
        </div>
    </section>

    <!-- CONTACT CONTENT -->
    <section class="contact-content">
        <div class="section-container">
            <div class="contact-grid">
                <!-- CONTACT FORM -->
                <div class="contact-form-section">
                    <h2>Send us a Message</h2>

                    <asp:Label ID="lblContactMessage" runat="server" Visible="false" CssClass="message-alert"
                        style="display:block; padding:12px 16px; border-radius:10px; font-size:14px; font-weight:600; margin-bottom:18px;" />

                    <div class="contact-form">
                        <div class="form-group">
                            <label for="<%= txtName.ClientID %>"><i class="bi bi-person"></i> Full Name</label>
                            <asp:TextBox ID="txtName" runat="server" MaxLength="100" placeholder="Enter your full name" />
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                                ErrorMessage="Full Name is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationGroup="ContactForm" />
                            <asp:RegularExpressionValidator ID="revName" runat="server" ControlToValidate="txtName"
                                ErrorMessage="Name must contain letters only" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationExpression="^[a-zA-Z\s]+$" ValidationGroup="ContactForm" />
                        </div>

                        <div class="form-group">
                            <label for="<%= txtEmail.ClientID %>"><i class="bi bi-envelope"></i> Email Address</label>
                            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="100" placeholder="example@domain.com" />
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationGroup="ContactForm" />
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                                ErrorMessage="Please enter a valid email address" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="ContactForm" />
                        </div>

                        <div class="form-group">
                            <label for="<%= txtPhone.ClientID %>"><i class="bi bi-telephone"></i> Phone Number</label>
                            <asp:TextBox ID="txtPhone" runat="server" MaxLength="20" placeholder="+91 98765 43210" />
                            <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                                ErrorMessage="Phone number is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationGroup="ContactForm" />
                            <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                                ErrorMessage="Enter a valid 10-digit phone number" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationExpression="^[0-9+\-\s]{10,15}$" ValidationGroup="ContactForm" />
                        </div>

                        <div class="form-group">
                            <label for="<%= txtSubject.ClientID %>"><i class="bi bi-tag"></i> Subject</label>
                            <asp:TextBox ID="txtSubject" runat="server" MaxLength="150" placeholder="What is this inquiry regarding?" />
                            <asp:RequiredFieldValidator ID="rfvSubject" runat="server" ControlToValidate="txtSubject"
                                ErrorMessage="Subject is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationGroup="ContactForm" />
                        </div>

                        <div class="form-group">
                            <label for="<%= txtMessage.ClientID %>"><i class="bi bi-chat-left-text"></i> Message</label>
                            <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5"
                                placeholder="Write your message here..." />
                            <asp:RequiredFieldValidator ID="rfvMessage" runat="server" ControlToValidate="txtMessage"
                                ErrorMessage="Message is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                                ValidationGroup="ContactForm" />
                        </div>

                        <asp:Button ID="btnSubmitContact" runat="server" Text="Send Message" CssClass="btn-submit"
                            OnClick="btnSubmitContact_Click" ValidationGroup="ContactForm" />
                    </div>
                </div>

                <!-- CONTACT INFO -->
                <div class="contact-info-section">
                    <h2>Contact Information</h2>

                    <div class="contact-info-list">
                        <div class="contact-info-card">
                            <div class="contact-info-icon">
                                <i class="bi bi-geo-alt-fill"></i>
                            </div>
                            <div class="contact-info-content">
                                <h3>Address</h3>
                                <p>PG Finder India Pvt. Ltd.<br />
                                    Rajkot, Gujarat, India</p>
                            </div>
                        </div>

                        <div class="contact-info-card">
                            <div class="contact-info-icon">
                                <i class="bi bi-envelope-fill"></i>
                            </div>
                            <div class="contact-info-content">
                                <h3>Email Us</h3>
                                <p><a href="mailto:info@pgfinder.com">info@pgfinder.com</a><br />
                                    <a href="mailto:support@pgfinder.com">support@pgfinder.com</a>
                                </p>
                            </div>
                        </div>

                        <div class="contact-info-card">
                            <div class="contact-info-icon">
                                <i class="bi bi-telephone-fill"></i>
                            </div>
                            <div class="contact-info-content">
                                <h3>Call Us</h3>
                                <p><a href="tel:+919876543210">+91 98765 43210</a><br />
                                    <a href="tel:+919123456789">+91 91234 56789</a>
                                </p>
                            </div>
                        </div>

                        <div class="contact-info-card">
                            <div class="contact-info-icon">
                                <i class="bi bi-clock-fill"></i>
                            </div>
                            <div class="contact-info-content">
                                <h3>Working Hours</h3>
                                <p>Monday - Friday: 9:00 AM - 6:00 PM<br />
                                    Saturday: 10:00 AM - 4:00 PM<br />
                                    Sunday: Closed</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            var links = document.querySelectorAll('.nav-links a');
            links.forEach(function (link) {
                if (link.getAttribute('href') && link.getAttribute('href').indexOf('Contact.aspx') !== -1) {
                    link.classList.add('active-link');
                }
            });
        });
    </script>
</asp:Content>
