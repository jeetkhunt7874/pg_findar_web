<%@ Page Title="Home" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="pg_findar.Default" %>

    <asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    </asp:Content>

    <asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
        <!-- HERO SECTION -->
        <section class="hero">
            <div class="hero-container">
                <div class="hero-left">
                    <h1>Find Your<br>Perfect PG</h1>
                    <p>Safe • Comfortable • Affordable<br>Your new home is just a search away!</p>
                    <div class="search-box">
                        <!-- Location Column -->
                        <div class="search-col">
                            <span class="search-label">Location</span>
                            <div class="search-value-wrap">
                                <i class="bi bi-geo-alt search-pin-icon"></i>
                                <select class="search-select" title="Location">
                                    <option value="Rajkot, Gujarat" selected>Rajkot, Gujarat</option>
                                    <option value="Ahmedabad, Gujarat">Ahmedabad, Gujarat</option>
                                    <option value="Surat, Gujarat">Surat, Gujarat</option>
                                    <option value="Vadodara, Gujarat">Vadodara, Gujarat</option>
                                    <option value="Mumbai, Maharashtra">Mumbai, Maharashtra</option>
                                    <option value="Pune, Maharashtra">Pune, Maharashtra</option>
                                    <option value="Delhi, NCR">Delhi, NCR</option>
                                    <option value="Bangalore, Karnataka">Bangalore, Karnataka</option>
                                </select>
                            </div>
                        </div>

                        <div class="search-divider"></div>

                        <!-- Move-in Date Column -->
                        <div class="search-col">
                            <span class="search-label">Move-in Date</span>
                            <div class="search-value-wrap">
                                <select class="search-select" title="Move-in Date">
                                    <option value="" selected>Select Date</option>
                                    <option value="immediate">Immediate</option>
                                    <option value="today">Today</option>
                                    <option value="tomorrow">Tomorrow</option>
                                    <option value="this-week">This Week</option>
                                    <option value="next-week">Next Week</option>
                                    <option value="this-month">This Month</option>
                                </select>
                            </div>
                        </div>

                        <div class="search-divider"></div>

                        <!-- Gender Column -->
                        <div class="search-col">
                            <span class="search-label">Gender</span>
                            <div class="search-value-wrap">
                                <select class="search-select" title="Gender">
                                    <option value="Any" selected>Any</option>
                                    <option value="Boys">Male / Boys</option>
                                    <option value="Girls">Female / Girls</option>
                                    <option value="Unisex">Unisex / Co-ed</option>
                                </select>
                            </div>
                        </div>

                        <!-- Search Button -->
                        <button class="search-btn" aria-label="Search">
                            <i class="bi bi-search"></i>
                        </button>
                    </div>
                </div>
                <div class="hero-right">
                    <img src="images/Rectangle 25.png" alt="Modern PG" class="hero-image">
                </div>
            </div>
        </section>

        <!-- POPULAR PGs SECTION -->
        <section class="popular-pgs">
            <div class="section-container">
                <div class="section-header">
                    <div class="section-title-group">
                        <h2>Popular PGs</h2>
                        <p>You need raving great accommodations in Rajkot</p>
                    </div>
                    <a href="Pages/PGs.aspx" class="view-all">View All <i class="bi bi-arrow-right"></i></a>
                </div>

                <div class="pgs-grid">
                    <!-- PG Card 1 -->
                    <div class="pg-card">
                        <span class="pg-badge"><i class="bi bi-patch-check-fill"></i> Verified</span>
                        <img src="images/Green Nest PG.png" alt="Green Nest PG">
                        <div class="pg-card-body">
                            <h3>Green Nest PG</h3>
                            <p class="location"><i class="bi bi-geo-alt-fill"></i> Rajkot</p>
                            <p class="price"><i class="bi bi-currency-rupee"></i>5,000 /month</p>
                            <div class="rating">
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i> 4.8
                            </div>
                        </div>
                        <button type="button" class="btn-view" onclick="location.href='Pages/PGs.aspx';">View</button>
                    </div>

                    <!-- PG Card 2 -->
                    <div class="pg-card">
                        <span class="pg-badge featured"><i class="bi bi-lightning-fill"></i> Trending</span>
                        <img src="images/Comfort Living PG.png" alt="Comfort Living PG">
                        <div class="pg-card-body">
                            <h3>Comfort Living PG</h3>
                            <p class="location"><i class="bi bi-geo-alt-fill"></i> Rajkot</p>
                            <p class="price"><i class="bi bi-currency-rupee"></i>6,000 /month</p>
                            <div class="rating">
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i> 4.9
                            </div>
                        </div>
                        <button type="button" class="btn-view" onclick="location.href='Pages/PGs.aspx';">View</button>
                    </div>

                    <!-- PG Card 3 -->
                    <div class="pg-card">
                        <span class="pg-badge"><i class="bi bi-patch-check-fill"></i> Verified</span>
                        <img src="images/Shree Ganesh PG.png" alt="Shree Ganesh PG">
                        <div class="pg-card-body">
                            <h3>Shree Ganesh PG</h3>
                            <p class="location"><i class="bi bi-geo-alt-fill"></i> Rajkot</p>
                            <p class="price"><i class="bi bi-currency-rupee"></i>4,500 /month</p>
                            <div class="rating">
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-half"></i> 4.6
                            </div>
                        </div>
                        <button type="button" class="btn-view" onclick="location.href='Pages/PGs.aspx';">View</button>
                    </div>

                    <!-- PG Card 4 -->
                    <div class="pg-card">
                        <span class="pg-badge popular"><i class="bi bi-star-fill"></i> Top Rated</span>
                        <img src="images/Sai Krupa PG.png" alt="Sai Krupa PG">
                        <div class="pg-card-body">
                            <h3>Sai Krupa PG</h3>
                            <p class="location"><i class="bi bi-geo-alt-fill"></i> Rajkot</p>
                            <p class="price"><i class="bi bi-currency-rupee"></i>5,500 /month</p>
                            <div class="rating">
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-fill"></i>
                                <i class="bi bi-star-half"></i> 4.7
                            </div>
                        </div>
                        <button type="button" class="btn-view" onclick="location.href='Pages/PGs.aspx';">View</button>
                    </div>
                </div>
            </div>
        </section>

        <!-- FEATURES SECTION -->
        <section class="features">
            <div class="section-container">
                <div class="features-grid">
                    <!-- Feature 1: Verified PGs -->
                    <div class="feature-item">
                        <div class="feature-icon-box icon-verified">
                            <i class="bi bi-patch-check"></i>
                        </div>
                        <div class="feature-info">
                            <h4>Verified PGs</h4>
                            <p>All PGs are verified for your safety</p>
                        </div>
                    </div>

                    <!-- Feature 2: Affordable Prices -->
                    <div class="feature-item">
                        <div class="feature-icon-box icon-affordable">
                            <i class="bi bi-coin"></i>
                        </div>
                        <div class="feature-info">
                            <h4>Affordable Prices</h4>
                            <p>Best prices for comfortable living</p>
                        </div>
                    </div>

                    <!-- Feature 3: Food Available -->
                    <div class="feature-item">
                        <div class="feature-icon-box icon-food">
                            <i class="bi bi-book"></i>
                        </div>
                        <div class="feature-info">
                            <h4>Food Available</h4>
                            <p>Tasty &amp; hygienic food options</p>
                        </div>
                    </div>

                    <!-- Feature 4: Safe & Secure -->
                    <div class="feature-item">
                        <div class="feature-icon-box icon-secure">
                            <i class="bi bi-shield-check"></i>
                        </div>
                        <div class="feature-info">
                            <h4>Safe &amp; Secure</h4>
                            <p>24/7 security and CCTV</p>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <!-- TESTIMONIALS SECTION -->
        <section class="testimonials">
            <div class="section-container">
                <h2>What Our Users Say</h2>

                <div class="testimonials-grid">
                    <!-- Testimonial 1 -->
                    <div class="testimonial-card">
                        <p class="rating"><i class="bi bi-star-fill"></i> 4.2</p>
                        <p class="quote">"Great PG! The rooms are clean and the food is delicious."</p>
                        <div class="user-info">
                            <div class="user-avatar"><i class="bi bi-person-fill"></i></div>
                            <div>
                                <p class="user-name">Rahul Mehta</p>
                                <p class="rating-text">
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                </p>
                            </div>
                        </div>
                    </div>

                    <!-- Testimonial 2 -->
                    <div class="testimonial-card">
                        <p class="rating"><i class="bi bi-star-fill"></i> 4.3</p>
                        <p class="quote">"Very comfortable stay and the environment is peaceful."</p>
                        <div class="user-info">
                            <div class="user-avatar"><i class="bi bi-person-fill"></i></div>
                            <div>
                                <p class="user-name">Anil Patel</p>
                                <p class="rating-text">
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                </p>
                            </div>
                        </div>
                    </div>

                    <!-- Testimonial 3 -->
                    <div class="testimonial-card">
                        <p class="rating"><i class="bi bi-star-fill"></i> 4.5</p>
                        <p class="quote">"Most experience in Rajkot. Highly recommended!"</p>
                        <div class="user-info">
                            <div class="user-avatar"><i class="bi bi-person-fill"></i></div>
                            <div>
                                <p class="user-name">Neha Shah</p>
                                <p class="rating-text">
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                </p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </asp:Content>