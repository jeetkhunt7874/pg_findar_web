<%@ Page Title="Home" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="pg_findar.Default" %>

    <asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
        <style>
            .search-box {
                display: flex !important;
                align-items: center !important;
                width: 100% !important;
                max-width: 680px !important;
                height: 78px !important;
                background: #FFFFFF !important;
                border-radius: 18px !important;
                padding: 10px 14px 10px 24px !important;
                box-shadow: 0 10px 30px rgba(0, 0, 0, 0.08) !important;
                box-sizing: border-box !important;
            }

            .search-col {
                flex: 1 1 0 !important;
                min-width: 0 !important;
                display: flex !important;
                flex-direction: column !important;
                justify-content: center !important;
                padding: 0 16px !important;
                cursor: pointer !important;
            }

            .search-col:first-of-type {
                padding-left: 0 !important;
            }

            .search-label {
                font-size: 12px !important;
                font-weight: 500 !important;
                color: #8c97a7 !important;
                margin-bottom: 4px !important;
                line-height: 1 !important;
                letter-spacing: 0.1px !important;
                display: block !important;
            }

            .search-value-wrap {
                display: flex !important;
                align-items: center !important;
                width: 100% !important;
                position: relative !important;
            }

            .search-pin-icon {
                font-size: 15px !important;
                color: #1e293b !important;
                margin-right: 6px !important;
                flex-shrink: 0 !important;
            }

            .search-select {
                width: 100% !important;
                border: none !important;
                outline: none !important;
                box-shadow: none !important;
                background: transparent !important;
                font-family: inherit !important;
                font-size: 15px !important;
                font-weight: 700 !important;
                color: #1e293b !important;
                cursor: pointer !important;
                padding: 0 !important;
                margin: 0 !important;
                appearance: none !important;
                -webkit-appearance: none !important;
                -moz-appearance: none !important;
                white-space: nowrap !important;
                overflow: hidden !important;
                text-overflow: ellipsis !important;
            }

            .search-select option {
                font-weight: 500 !important;
                color: #333 !important;
                padding: 8px 12px !important;
                background: #fff !important;
            }

            .search-divider {
                width: 1px !important;
                height: 42px !important;
                background-color: #e2e8f0 !important;
                flex-shrink: 0 !important;
            }

            .search-btn {
                width: 54px !important;
                height: 54px !important;
                background-color: #15382b !important;
                color: #ffffff !important;
                border: none !important;
                border-radius: 14px !important;
                cursor: pointer !important;
                font-size: 19px !important;
                display: flex !important;
                align-items: center !important;
                justify-content: center !important;
                flex-shrink: 0 !important;
                margin-left: 12px !important;
                transition: background-color 0.2s ease, transform 0.2s ease !important;
                box-sizing: border-box !important;
            }

            .search-btn:hover {
                background-color: #0d271e !important;
                transform: scale(1.03) !important;
            }

            @media (max-width: 768px) {
                .search-box {
                    flex-direction: column !important;
                    width: 100% !important;
                    height: auto !important;
                    padding: 16px 20px !important;
                    gap: 12px !important;
                }

                .search-col {
                    width: 100% !important;
                    padding: 0 !important;
                }

                .search-divider {
                    width: 100% !important;
                    height: 1px !important;
                    margin: 2px 0 !important;
                }

                .search-btn {
                    width: 100% !important;
                    height: 48px !important;
                    margin-left: 0 !important;
                }
            }
        </style>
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
                    <a href="#" class="view-all">View All <i class="bi bi-arrow-right"></i></a>
                </div>

                <div class="pgs-grid">
                    <!-- PG Card 1 -->
                    <div class="pg-card">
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
                        <button class="btn-view">View</button>
                    </div>

                    <!-- PG Card 2 -->
                    <div class="pg-card">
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
                        <button class="btn-view">View</button>
                    </div>

                    <!-- PG Card 3 -->
                    <div class="pg-card">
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
                        <button class="btn-view">View</button>
                    </div>

                    <!-- PG Card 4 -->
                    <div class="pg-card">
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
                        <button class="btn-view">View</button>
                    </div>
                </div>
            </div>
        </section>

        <!-- FEATURES SECTION -->
        <section class="features">
            <div class="section-container">
                <div class="features-grid">
                    <div class="feature-card">
                        <div class="feature-icon"><i class="bi bi-patch-check-fill"></i></div>
                        <h3>Verified PGs</h3>
                        <p>All our listings are verified</p>
                    </div>
                    <div class="feature-card">
                        <div class="feature-icon"><i class="bi bi-tag-fill"></i></div>
                        <h3>Affordable Prices</h3>
                        <p>Best prices in the market</p>
                    </div>
                    <div class="feature-card">
                        <div class="feature-icon"><i class="bi bi-cup-hot-fill"></i></div>
                        <h3>Food Available</h3>
                        <p>Meals included in rent</p>
                    </div>
                    <div class="feature-card">
                        <div class="feature-icon"><i class="bi bi-shield-check"></i></div>
                        <h3>Safe & Secure</h3>
                        <p>24/7 security features</p>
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