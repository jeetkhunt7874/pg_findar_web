<%@ Page Title="About Us" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true"
    CodeBehind="About.aspx.cs" Inherits="pg_findar.Pages.About" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/about.css?v=5") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- HERO SECTION -->
    <section class="about-hero">
        <div class="section-container">
            <span class="about-hero-badge"><i class="bi bi-info-circle-fill"></i> Discover Our Story</span>
            <h1>About PG Finder</h1>
            <p>Your trusted platform for finding the perfect, verified paying guest accommodation</p>
        </div>
    </section>

    <!-- WHO WE ARE SECTION -->
    <section class="about-content">
        <div class="section-container">
            <div class="about-grid">
                <div class="about-text">
                    <h2>Who We Are</h2>
                    <p>PG Finder is dedicated to revolutionizing the way students and working professionals find their ideal paying guest accommodation. We understand the challenges of searching for a comfortable, safe, and affordable living space away from home.</p>
                    <p>Our platform directly connects verified PG owners with seekers, making room discovery completely transparent, efficient, and hassle-free.</p>

                    <div class="about-stats">
                        <div class="stat-item">
                            <span class="stat-number"><asp:Literal ID="litVerifiedPGs" runat="server" Text="0" /></span>
                            <span class="stat-label">Verified PGs</span>
                        </div>
                        <div class="stat-item">
                            <span class="stat-number"><asp:Literal ID="litHappyResidents" runat="server" Text="0" /></span>
                            <span class="stat-label">Happy Residents</span>
                        </div>
                        <div class="stat-item">
                            <span class="stat-number"><asp:Literal ID="litCitiesCovered" runat="server" Text="0" /></span>
                            <span class="stat-label">Cities Covered</span>
                        </div>
                    </div>
                </div>
                <div class="about-image">
                    <div class="about-image-card">
                        <img src="<%= ResolveUrl("~/images/about.jpg") %>" alt="About PG Finder"
                             onerror="this.onerror=null;this.src='../images/about.jpg';" />
                        <div class="about-image-badge">
                            <i class="bi bi-patch-check-fill"></i> 100% Verified Properties
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- MISSION, VISION & VALUES SECTION -->
    <section class="mission-section">
        <div class="section-container">
            <h2>Our Mission & Vision</h2>
            <p class="section-subtitle">Dedicated to creating safe, affordable, and hospitable co-living experiences for everyone.</p>
            <div class="mission-grid">
                <div class="mission-card">
                    <div class="card-icon-wrap">🎯</div>
                    <h3>Our Goal</h3>
                    <p>To simplify the PG search process and connect seekers with their perfect homes with complete transparency and zero guesswork.</p>
                </div>
                <div class="mission-card">
                    <div class="card-icon-wrap">✨</div>
                    <h3>Our Vision</h3>
                    <p>To become India's most trusted and preferred accommodation platform for students, interns, and young working professionals.</p>
                </div>
                <div class="mission-card">
                    <div class="card-icon-wrap">🤝</div>
                    <h3>Our Values</h3>
                    <p>Trust, transparency, hygiene, 24/7 security, and an empathetic student-first approach in every accommodation we list.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- WHY CHOOSE US SECTION -->
    <section class="why-choose-us">
        <div class="section-container">
            <h2>Why Choose PG Finder?</h2>
            <p class="section-subtitle">We remove the stress from PG hunting with verified listings and direct owner connections.</p>
            
            <ul class="benefits-list">
                <li>
                    <span class="benefit-icon"><i class="bi bi-shield-check"></i></span>
                    <span>100% Physically Verified Properties</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-currency-rupee"></i></span>
                    <span>Zero Brokerage & Transparent Rent</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-geo-alt"></i></span>
                    <span>Prime Locations Near Colleges & IT Hubs</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-cup-hot"></i></span>
                    <span>Hygienic Food & Clean Living Spaces</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-wifi"></i></span>
                    <span>High-Speed WiFi & Power Backup</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-headset"></i></span>
                    <span>24/7 Student & Resident Support</span>
                </li>
            </ul>

            <!-- CALL TO ACTION BANNER -->
            <div class="about-cta-card">
                <div class="about-cta-content">
                    <h3>Ready to Find Your New Home?</h3>
                    <p>Browse hundreds of verified PGs tailored to your budget and preferences.</p>
                </div>
                <a href="<%= ResolveUrl("~/Pages/PGs.aspx") %>" class="btn-cta-explore">
                    <span>Explore Verified PGs</span>
                    <i class="bi bi-arrow-right"></i>
                </a>
            </div>
        </div>
    </section>

    <script>
        // Highlight active navigation tab for About Us
        document.addEventListener('DOMContentLoaded', function () {
            var links = document.querySelectorAll('.nav-links a');
            links.forEach(function (link) {
                if (link.getAttribute('href') && link.getAttribute('href').indexOf('About.aspx') !== -1) {
                    link.classList.add('active-link');
                }
            });
        });
    </script>
</asp:Content>