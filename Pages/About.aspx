<%@ Page Title="About Us" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="pg_findar.Pages.About" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/about.css?v=1") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    &nbsp;<!-- ABOUT SECTION --><section class="about-hero">
        <div class="section-container">
            <span class="about-hero-badge"><i class="bi bi-info-circle-fill"></i> Discover Our Story</span>
            <h1>About PG Finder</h1>
            <p>Your trusted platform for finding the perfect paying guest accommodation</p>
        </div>
    </section>

    <!-- ABOUT CONTENT -->
    <section class="about-content">
        <div class="section-container">
            <div class="about-grid">
                <div class="about-text">
                    <h2>Who We Are</h2>
                    <p>PG Finder is dedicated to revolutionizing the way students and professionals find their ideal paying guest accommodation. We understand the challenges of searching for a comfortable, safe, and affordable living space away from home.</p>
                    <p>Our platform brings together verified PG owners and seekers, making the process transparent, efficient, and hassle-free.</p>
                    
                    <div class="about-stats">
                        <div class="stat-item">
                            <span class="stat-number">500+</span>
                            <span class="stat-label">Verified PGs</span>
                        </div>
                        <div class="stat-item">
                            <span class="stat-number">10,000+</span>
                            <span class="stat-label">Happy Residents</span>
                        </div>
                        <div class="stat-item">
                            <span class="stat-number">15+</span>
                            <span class="stat-label">Cities Covered</span>
                        </div>
                    </div>
                </div>
                <div class="about-image">
                    <div class="about-image-card">
                        <img src="<%= ResolveUrl("~/images/about.jpg") %>" alt="About PG Finder" />
                        <div class="about-image-badge">
                            <i class="bi bi-patch-check-fill"></i> 100% Verified Properties
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- MISSION SECTION -->
    <section class="mission-section">
        <div class="section-container">
            <h2>Our Mission</h2>
            <p class="section-subtitle">Dedicated to creating safe, affordable, and hospitable co-living experiences</p>
            <div class="mission-grid">
                <div class="mission-card">
                    <div class="card-icon-wrap">🎯</div>
                    <h3>Our Goal</h3>
                    <p>To simplify the PG search process and connect seekers with their perfect homes with total transparency.</p>
                </div>
                <div class="mission-card">
                    <div class="card-icon-wrap">✨</div>
                    <h3>Our Vision</h3>
                    <p>To become India's most trusted and loved accommodation network for students and working professionals.</p>
                </div>
                <div class="mission-card">
                    <div class="card-icon-wrap">🤝</div>
                    <h3>Our Values</h3>
                    <p>Trust, transparency, hygiene, safety, and a customer-first approach in everything we do.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- WHY CHOOSE US -->
    <section class="why-choose-us">
        <div class="section-container">
            <h2>Why Choose PG Finder?</h2>
            <p class="section-subtitle">What makes us the preferred platform for thousands of residents</p>
            <ul class="benefits-list">
                <li>
                    <span class="benefit-icon"><i class="bi bi-check2"></i></span>
                    <span>Verified and trusted PG listings</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-check2"></i></span>
                    <span>Transparent pricing without hidden charges</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-check2"></i></span>
                    <span>Safe and secure accommodation options</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-check2"></i></span>
                    <span>24/7 dedicated customer support</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-check2"></i></span>
                    <span>Easy search, sort, and filter options</span>
                </li>
                <li>
                    <span class="benefit-icon"><i class="bi bi-check2"></i></span>
                    <span>Direct connection with verified PG owners</span>
                </li>
            </ul>

            <!-- CALL TO ACTION BANNER -->
            <div class="about-cta-card">
                <div class="about-cta-content">
                    <h3>Find your next home away from home</h3>
                    <p>Browse our verified paying guest rooms with meals, WiFi, and AC options today.</p>
                </div>
                <a href="<%= ResolveUrl("~/Pages/PGs.aspx") %>" class="btn-cta-explore">
                    Explore PGs <i class="bi bi-arrow-right"></i>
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

