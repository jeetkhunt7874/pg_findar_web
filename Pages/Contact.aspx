<%@ Page Title="Contact Us" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true"
    CodeBehind="Contact.aspx.cs" Inherits="pg_findar.Pages.Contact" %>

    <asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
        <link rel="stylesheet" href="<%= ResolveUrl(" ~/css/contact.css?v=1") %>" />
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

                        <div id="contactSuccessAlert" class="contact-alert-success">
                            <i class="bi bi-check-circle-fill"></i>
                            <span>Thank you! Your message has been sent successfully. We'll get back to you
                                shortly.</span>
                        </div>

                        <div class="contact-form">
                            <div class="form-group">
                                <label for="txtName"><i class="bi bi-person"></i> Full Name</label>
                                <input type="text" id="txtName" name="name" placeholder="Enter your full name"
                                    required />
                            </div>

                            <div class="form-group">
                                <label for="txtEmail"><i class="bi bi-envelope"></i> Email Address</label>
                                <input type="email" id="txtEmail" name="email" placeholder="example@domain.com"
                                    required />
                            </div>

                            <div class="form-group">
                                <label for="txtPhone"><i class="bi bi-telephone"></i> Phone Number</label>
                                <input type="tel" id="txtPhone" name="phone" placeholder="+91 98765 43210" />
                            </div>

                            <div class="form-group">
                                <label for="txtSubject"><i class="bi bi-tag"></i> Subject</label>
                                <input type="text" id="txtSubject" name="subject"
                                    placeholder="What is this inquiry regarding?" required />
                            </div>

                            <div class="form-group">
                                <label for="txtMessage"><i class="bi bi-chat-left-text"></i> Message</label>
                                <textarea id="txtMessage" name="message" rows="5"
                                    placeholder="Write your message here..." required></textarea>
                            </div>

                            <button type="button" id="btnSubmitContact" class="btn-submit"
                                onclick="handleContactSubmit()">
                                <i class="bi bi-send-fill"></i> Send Message
                            </button>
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
                                    <p>PG Finder India Pvt. Ltd.<br>
                                        Rajkot, Gujarat, India</p>
                                </div>
                            </div>

                            <div class="contact-info-card">
                                <div class="contact-info-icon">
                                    <i class="bi bi-envelope-fill"></i>
                                </div>
                                <div class="contact-info-content">
                                    <h3>Email Us</h3>
                                    <p><a href="mailto:info@pgfinder.com">info@pgfinder.com</a><br>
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
                                    <p><a href="tel:+919876543210">+91 98765 43210</a><br>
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
                                    <p>Monday - Friday: 9:00 AM - 6:00 PM<br>
                                        Saturday: 10:00 AM - 4:00 PM<br>
                                        Sunday: Closed</p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- FAQ SECTION -->
        <section class="faq-section">
            <div class="section-container">
                <h2>Frequently Asked Questions</h2>
                <p class="section-subtitle">Quick answers to common questions about our platform</p>
                <div class="faq-grid">
                    <div class="faq-card">
                        <h3><i class="bi bi-patch-question-fill"></i> How do I list my PG?</h3>
                        <p>Fill out the listing form with your PG details, amenities, and photos. It will be verified by
                            our team before going live.</p>
                    </div>
                    <div class="faq-card">
                        <h3><i class="bi bi-patch-check-fill"></i> Are all listings verified?</h3>
                        <p>Yes, all our PG listings are manually verified to ensure high authenticity, security, and
                            transparent amenities.</p>
                    </div>
                    <div class="faq-card">
                        <h3><i class="bi bi-stopwatch-fill"></i> What is the response time?</h3>
                        <p>We respond to all user inquiries and verification requests within 24 hours during working
                            days.</p>
                    </div>
                    <div class="faq-card">
                        <h3><i class="bi bi-cash-coin"></i> Is there a service fee?</h3>
                        <p>Searching and connecting with PG owners is completely free for seekers with no hidden
                            brokerage fees.</p>
                    </div>
                </div>
            </div>
        </section>

        <script>
            // Form submission feedback
            function handleContactSubmit() {
                var name = document.getElementById('txtName').value.trim();
                var email = document.getElementById('txtEmail').value.trim();
                var message = document.getElementById('txtMessage').value.trim();

                if (!name || !email || !message) {
                    alert('Please fill out your Name, Email, and Message before submitting.');
                    return;
                }

                var alertBox = document.getElementById('contactSuccessAlert');
                if (alertBox) {
                    alertBox.style.display = 'flex';
                    alertBox.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
                }

                // Reset inputs
                document.getElementById('txtName').value = '';
                document.getElementById('txtEmail').value = '';
                var phone = document.getElementById('txtPhone');
                if (phone) phone.value = '';
                var subject = document.getElementById('txtSubject');
                if (subject) subject.value = '';
                document.getElementById('txtMessage').value = '';

                setTimeout(function () {
                    if (alertBox) {
                        alertBox.style.display = 'none';
                    }
                }, 6000);
            }

            // Highlight active navbar link for Contact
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