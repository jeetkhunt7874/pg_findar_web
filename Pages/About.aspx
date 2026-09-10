<%@ Page Title="About Us" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="pg_findar.Pages.About" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- ABOUT SECTION -->
    <section class="about-hero">
        <div class="section-container">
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
                </div>
                <div class="about-image">
                    <img src="~/images/about.jpg" alt="About PG Finder">
                </div>
            </div>
        </div>
    </section>

    <!-- MISSION SECTION -->
    <section class="mission-section">
        <div class="section-container">
            <h2>Our Mission</h2>
            <div class="mission-grid">
                <div class="mission-card">
                    <h3>🎯 Our Goal</h3>
                    <p>To simplify the PG search process and connect seekers with their perfect homes.</p>
                </div>
                <div class="mission-card">
                    <h3>✨ Our Vision</h3>
                    <p>To become the most trusted platform for PG accommodations across India.</p>
                </div>
                <div class="mission-card">
                    <h3>🤝 Our Values</h3>
                    <p>Trust, transparency, quality, and customer-first approach in everything we do.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- WHY CHOOSE US -->
    <section class="why-choose-us">
        <div class="section-container">
            <h2>Why Choose PG Finder?</h2>
            <ul class="benefits-list">
                <li>✓ Verified and trusted PG listings</li>
                <li>✓ Transparent pricing without hidden charges</li>
                <li>✓ Safe and secure accommodation options</li>
                <li>✓ 24/7 customer support</li>
                <li>✓ Easy search and filter options</li>
                <li>✓ Direct contact with PG owners</li>
            </ul>
        </div>
    </section>
</asp:Content>
