<%@ Page Title="Frequently Asked Questions - PG Finder" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/faq.css?v=3") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- FAQ HERO SECTION -->
    <section class="faq-hero">
        <div class="faq-hero-container">
            <span class="faq-hero-badge"><i class="bi bi-patch-question-fill"></i> Help &amp; Support</span>
            <h1>Frequently Asked Questions</h1>
            <p>Everything you need to know about finding, booking, and listing paying guest accommodations on PG Finder.</p>
        </div>
    </section>

    <!-- FAQ MAIN CONTENT -->
    <section class="faq-section">
        <div class="faq-container">
            <!-- Accordion List -->
            <div class="faq-list" id="faqAccordion">
                <!-- Question 1: How do I list my PG? -->
                <div class="faq-item">
                    <div class="faq-question" onclick="toggleFaq(this)">
                        <h3>
                            <i class="bi bi-patch-question-fill q-icon"></i>
                            How do I list my PG?
                        </h3>
                        <span class="faq-toggle-icon"><i class="bi bi-chevron-down"></i></span>
                    </div>
                    <div class="faq-answer">
                        <p>Fill out the listing form with your PG details, amenities, room photos, and monthly pricing. Your property will be reviewed and verified by our team before going live on the platform.</p>
                    </div>
                </div>

                <!-- Question 2: Are all listings verified? -->
                <div class="faq-item">
                    <div class="faq-question" onclick="toggleFaq(this)">
                        <h3>
                            <i class="bi bi-patch-check-fill q-icon"></i>
                            Are all listings verified?
                        </h3>
                        <span class="faq-toggle-icon"><i class="bi bi-chevron-down"></i></span>
                    </div>
                    <div class="faq-answer">
                        <p>Yes, all our PG listings are manually verified to ensure high authenticity, tenant security, hygienic standards, and 100% transparent amenities without hidden surprises.</p>
                    </div>
                </div>

                <!-- Question 3: What is the response time? -->
                <div class="faq-item">
                    <div class="faq-question" onclick="toggleFaq(this)">
                        <h3>
                            <i class="bi bi-stopwatch-fill q-icon"></i>
                            What is the response time?
                        </h3>
                        <span class="faq-toggle-icon"><i class="bi bi-chevron-down"></i></span>
                    </div>
                    <div class="faq-answer">
                        <p>We respond to all seeker inquiries, booking verifications, and property owner listing requests within 24 hours during working days.</p>
                    </div>
                </div>

                <!-- Question 4: Is there a service fee? -->
                <div class="faq-item">
                    <div class="faq-question" onclick="toggleFaq(this)">
                        <h3>
                            <i class="bi bi-cash-coin q-icon"></i>
                            Is there a service fee for seekers?
                        </h3>
                        <span class="faq-toggle-icon"><i class="bi bi-chevron-down"></i></span>
                    </div>
                    <div class="faq-answer">
                        <p>No! Searching and connecting directly with PG owners is completely free for seekers with zero hidden brokerage charges or membership fees.</p>
                    </div>
                </div>

                <!-- Question 5: How do I book a PG? -->
                <div class="faq-item">
                    <div class="faq-question" onclick="toggleFaq(this)">
                        <h3>
                            <i class="bi bi-house-check-fill q-icon"></i>
                            How do I book a PG through PG Finder?
                        </h3>
                        <span class="faq-toggle-icon"><i class="bi bi-chevron-down"></i></span>
                    </div>
                    <div class="faq-answer">
                        <p>Browse through our listings, select your preferred city and room sharing (single, double, triple), review amenities and reviews, and click "Book Now" to reserve your room instantly.</p>
                    </div>
                </div>

                <!-- Question 6: Is security deposit refundable? -->
                <div class="faq-item">
                    <div class="faq-question" onclick="toggleFaq(this)">
                        <h3>
                            <i class="bi bi-shield-lock-fill q-icon"></i>
                            Is the security deposit refundable?
                        </h3>
                        <span class="faq-toggle-icon"><i class="bi bi-chevron-down"></i></span>
                    </div>
                    <div class="faq-answer">
                        <p>Yes, security deposits are fully refundable when moving out, provided you follow the mutually agreed notice period (usually 30 days) and there is no damage to the property.</p>
                    </div>
                </div>

                <!-- Question 7: Amenities included -->
                <div class="faq-item">
                    <div class="faq-question" onclick="toggleFaq(this)">
                        <h3>
                            <i class="bi bi-stars q-icon"></i>
                            What amenities are typically included in a PG?
                        </h3>
                        <span class="faq-toggle-icon"><i class="bi bi-chevron-down"></i></span>
                    </div>
                    <div class="faq-answer">
                        <p>Most verified PGs offer high-speed Wi-Fi, 3 daily home-style meals, air conditioning/coolers, geysers, regular room housekeeping, power backup, CCTV surveillance, and laundry access.</p>
                    </div>
                </div>

                <!-- Question 8: Can I schedule a visit? -->
                <div class="faq-item">
                    <div class="faq-question" onclick="toggleFaq(this)">
                        <h3>
                            <i class="bi bi-calendar2-check-fill q-icon"></i>
                            Can I schedule an in-person property visit before booking?
                        </h3>
                        <span class="faq-toggle-icon"><i class="bi bi-chevron-down"></i></span>
                    </div>
                    <div class="faq-answer">
                        <p>Yes! We highly encourage visits. You can contact the PG owner directly or schedule a tour through our contact page to inspect the room, facilities, and locality in person.</p>
                    </div>
                </div>
            </div>

            <!-- Still Have Questions CTA -->
            <div class="faq-cta-card">
                <div class="faq-cta-info">
                    <h3>Still have questions?</h3>
                    <p>Can't find the answer you're looking for? Our friendly support team is always here to assist you.</p>
                </div>
                <a href="<%= ResolveUrl("~/Pages/Contact.aspx") %>" class="btn-faq-contact">
                    <i class="bi bi-envelope-fill"></i> Contact Support
                </a>
            </div>
        </div>
    </section>

    <!-- FAQ Scripts -->
    <script>
        // Toggle Accordion Item
        function toggleFaq(questionElem) {
            var item = questionElem.parentElement;
            var wasActive = item.classList.contains('active');
            
            // Close all items
            var allItems = document.querySelectorAll('.faq-item');
            allItems.forEach(function (i) {
                i.classList.remove('active');
            });

            // If it wasn't open, open it
            if (!wasActive) {
                item.classList.add('active');
            }
        }

        // Highlight Active Link in Navbar
        document.addEventListener('DOMContentLoaded', function () {
            var links = document.querySelectorAll('.nav-links a');
            links.forEach(function (link) {
                if (link.getAttribute('href') && link.getAttribute('href').indexOf('FAQ.aspx') !== -1) {
                    link.classList.add('active-link');
                }
            });

            // Open first FAQ by default
            var firstItem = document.querySelector('.faq-item');
            if (firstItem) {
                firstItem.classList.add('active');
            }
        });
    </script>
</asp:Content>
