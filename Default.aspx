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
                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="search-select"
                                    ToolTip="Location">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="search-divider"></div>

                        <!-- Move-in Date Column -->
                        <div class="search-col">
                            <span class="search-label">Move-in Date</span>
                            <div class="search-value-wrap">
                                <asp:TextBox ID="txtMoveInDate" runat="server" TextMode="Date"
                                    CssClass="search-select search-date-input" ToolTip="Move-in Date" />
                            </div>
                        </div>

                        <div class="search-divider"></div>

                        <!-- Gender Column -->
                        <div class="search-col">
                            <span class="search-label">Gender</span>
                            <div class="search-value-wrap">
                                <asp:DropDownList ID="ddlGender" runat="server" CssClass="search-select"
                                    ToolTip="Gender">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <!-- Search Button -->
                        <asp:LinkButton ID="btnSearch" runat="server" CssClass="search-btn" OnClick="btnSearch_Click"
                            aria-label="Search">
                            <i class="bi bi-search"></i>
                        </asp:LinkButton>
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
                        <p><asp:Literal ID="litPopularSubtitle" runat="server" Text="Explore verified accommodations across India" /></p>
                    </div>
                    <a href="Pages/PGs.aspx" class="view-all">View All <i class="bi bi-arrow-right"></i></a>
                </div>

                <div class="pgs-grid">
                    <asp:Repeater ID="rptPopularPGs" runat="server">
                        <ItemTemplate>
                            <div class="pg-card">
                                <span class="pg-badge"><i class="bi bi-patch-check-fill"></i> Verified</span>
                                <%# (bool)Eval("HasImage")
                                    ? "<img src=\"" + ResolveUrl(Convert.ToString(Eval("ImageUrl"))) + "\" alt=\"" + HttpUtility.HtmlEncode(Convert.ToString(Eval("Name"))) + "\" />"
                                    : "<div class=\"pg-card-no-img-ph\"><i class=\"bi bi-image\"></i><span>No photo</span></div>" %>
                                <div class="pg-card-body">
                                    <h3><%#: Eval("Name") %></h3>
                                    <p class="location"><i class="bi bi-geo-alt-fill"></i> <%#: Eval("Location") %></p>
                                    <p class="price"><i class="bi bi-currency-rupee"></i><%# Convert.ToDecimal(Eval("Rent")).ToString("N0") %> /month</p>
                                    <div class="rating">
                                        <i class="bi bi-star-fill"></i>
                                        <i class="bi bi-star-fill"></i>
                                        <i class="bi bi-star-fill"></i>
                                        <i class="bi bi-star-fill"></i>
                                        <i class="bi bi-star-fill"></i> <%# Eval("Rating") %>
                                    </div>
                                </div>
                                <a href='<%# "Pages/PGDetails.aspx?id=" + Eval("Id") %>' class="btn-view" style="display:inline-block; text-align:center; text-decoration:none;">View</a>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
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
                    <asp:Repeater ID="rptTestimonials" runat="server">
                        <ItemTemplate>
                            <div class="testimonial-card">
                                <p class="rating"><i class="bi bi-star-fill"></i> <%#: Eval("RatingText") %></p>
                                <p class="quote">"<%#: Eval("Comment") %>"</p>
                                <div class="user-info">
                                    <div class="user-avatar"><i class="bi bi-person-fill"></i></div>
                                    <div>
                                        <p class="user-name"><%#: Eval("UserName") %></p>
                                        <p class="rating-text">
                                            <%# Eval("StarsHtml") %>
                                        </p>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </section>
    </asp:Content>