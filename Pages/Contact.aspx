<%@ Page Title="Contact Us" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="pg_findar.Pages.Contact" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- CONTACT HERO -->
    <section class="contact-hero">
        <div class="section-container">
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
                    <asp:Label ID="lblContactMessage" runat="server" Visible="false" style="margin-bottom: 16px; display: block; padding: 12px; border-radius: 8px; font-weight: 500;"></asp:Label>

                    <div class="form-group">
                        <label for="txtName">Name</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-input" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                            ErrorMessage="Name is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revName" runat="server" ControlToValidate="txtName"
                            ErrorMessage="Name must contain letters only" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            ValidationExpression="^[a-zA-Z\s]+$"></asp:RegularExpressionValidator>
                    </div>

                    <div class="form-group">
                        <label for="txtEmail">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-input" />
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Invalid email address" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    </div>

                    <div class="form-group">
                        <label for="txtPhone">Phone</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-input" />
                        <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone"
                            ErrorMessage="Phone number is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone"
                            ErrorMessage="Enter a valid 10-digit mobile number" ForeColor="Red" Display="Dynamic" Font-Size="12px"
                            ValidationExpression="^[0-9]{10}$"></asp:RegularExpressionValidator>
                    </div>

                    <div class="form-group">
                        <label for="txtSubject">Subject</label>
                        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-input" />
                    </div>

                    <div class="form-group">
                        <label for="txtMessage">Message</label>
                        <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5" CssClass="form-input" />
                        <asp:RequiredFieldValidator ID="rfvMessage" runat="server" ControlToValidate="txtMessage"
                            ErrorMessage="Message is required" ForeColor="Red" Display="Dynamic" Font-Size="12px"></asp:RequiredFieldValidator>
                    </div>

                    <asp:Button ID="btnSubmitContact" runat="server" Text="Send Message" CssClass="btn-submit" OnClick="btnSubmitContact_Click" />
                </div>

                <!-- CONTACT INFO -->
                <div class="contact-info-section">
                    <h2>Contact Information</h2>

                    <div class="contact-info-card">
                        <h3>📍 Address</h3>
                        <p>PG Finder India Pvt. Ltd.<br>
                        Rajkot, Gujarat<br>
                        India</p>
                    </div>

                    <div class="contact-info-card">
                        <h3>📧 Email</h3>
                        <p><a href="mailto:info@pgfinder.com">info@pgfinder.com</a><br>
                        <a href="mailto:support@pgfinder.com">support@pgfinder.com</a></p>
                    </div>

                    <div class="contact-info-card">
                        <h3>📞 Phone</h3>
                        <p><a href="tel:+919876543210">+91 9876543210</a><br>
                        <a href="tel:+919123456789">+91 9123456789</a></p>
                    </div>

                    <div class="contact-info-card">
                        <h3>🕒 Working Hours</h3>
                        <p>Monday - Friday: 9:00 AM - 6:00 PM<br>
                        Saturday: 10:00 AM - 4:00 PM<br>
                        Sunday: Closed</p>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- FAQ SECTION -->
    <section class="faq-section">
        <div class="section-container">
            <h2>Frequently Asked Questions</h2>
            <div class="faq-grid">
                <div class="faq-card">
                    <h3>How do I list my PG?</h3>
                    <p>Fill out the listing form with your PG details and it will be verified before going live.</p>
                </div>
                <div class="faq-card">
                    <h3>Are all listings verified?</h3>
                    <p>Yes, all our listings are manually verified to ensure quality and authenticity.</p>
                </div>
                <div class="faq-card">
                    <h3>What is the response time?</h3>
                    <p>We respond to all inquiries within 24 hours during working days.</p>
                </div>
                <div class="faq-card">
                    <h3>Is there a service fee?</h3>
                    <p>Listing is free for verified PG owners. No hidden charges.</p>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
