<%@ Page Title="Green Nest PG Details" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="PGDetails.aspx.cs" Inherits="pg_findar.Pages.PGDetails" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/pg-details.css?v=3") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="details-page-container">
        <div class="details-layout">
            <!-- LEFT COLUMN: GALLERY & CONTENT -->
            <div class="details-left-col">
                <!-- Photo Gallery (Only displayed if image exists) -->
                <% if (HasPGImage) { %>
                <div class="gallery-container">
                    <div class="gallery-main">
                        <img src="<%= ResolveUrl(PGImage) %>" alt="<%= HttpUtility.HtmlEncode(PGName) %>" />
                    </div>
                </div>
                <% } else { %>
                <div class="details-card" style="padding:32px 20px; text-align:center; color:#6b7280; background:#f8fafc; border:1.5px dashed #cbd5e1; border-radius:16px; margin-bottom:24px;">
                    <i class="bi bi-image" style="font-size:2.8rem; display:block; margin-bottom:8px; color:#94a3b8;"></i>
                    <p style="margin:0; font-size:1.05rem; font-weight:600; color:#334155;">No Photo Uploaded</p>
                    <p style="margin:4px 0 0; font-size:0.875rem; color:#94a3b8;">Photos have not been provided for this property.</p>
                </div>
                <% } %>

                <!-- About PG Card -->
                <div class="details-card about-card">
                    <h3>About PG</h3>
                    <p>Green Nest PG offers you a comfortable and peaceful living. Our rooms are well furnished and maintained. We provide tasty food, WiFi, RO water and 24x7 security. Located in the heart of Rajkot, Gujarat, it provides easy access to major colleges and corporate offices.</p>
                </div>

                <!-- Amenities Card -->
                <div class="details-card amenities-card">
                    <h3>Amenities</h3>
                    <div class="amenities-grid">
                        <div class="amenity-cell">
                            <i class="bi bi-wifi"></i>
                            <span>WiFi</span>
                        </div>
                        <div class="amenity-cell">
                            <i class="bi bi-cup-hot"></i>
                            <span>Food</span>
                        </div>
                        <div class="amenity-cell">
                            <i class="bi bi-snow"></i>
                            <span>AC</span>
                        </div>
                        <div class="amenity-cell">
                            <i class="bi bi-basket"></i>
                            <span>Laundry</span>
                        </div>
                        <div class="amenity-cell">
                            <i class="bi bi-droplet"></i>
                            <span>RO Water</span>
                        </div>
                        <div class="amenity-cell">
                            <i class="bi bi-p-circle"></i>
                            <span>Parking</span>
                        </div>
                        <div class="amenity-cell">
                            <i class="bi bi-lightning-charge"></i>
                            <span>Power Backup</span>
                        </div>
                        <div class="amenity-cell">
                            <i class="bi bi-camera-video"></i>
                            <span>CCTV</span>
                        </div>
                    </div>
                </div>

                <!-- Reviews Card -->
                <div class="details-card reviews-card">
                    <div class="reviews-card-header">
                        <h3>Reviews</h3>
                        <a href="javascript:void(0)" class="view-all-reviews" onclick="alert('Opening all reviews');">View All Reviews</a>
                    </div>
                    <div class="reviews-list">
                        <!-- Review 1 -->
                        <div class="review-item">
                            <div class="review-avatar avatar-rm">RM</div>
                            <div class="review-body">
                                <div class="review-top-line">
                                    <h4 class="reviewer-name">Rahul Mehta</h4>
                                    <span class="review-date">12 May 2024</span>
                                </div>
                                <div class="review-stars">
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                </div>
                                <p class="review-comment">Great PG! The rooms are clean and the food is excellent.</p>
                            </div>
                        </div>

                        <!-- Review 2 -->
                        <div class="review-item">
                            <div class="review-avatar avatar-ap">AP</div>
                            <div class="review-body">
                                <div class="review-top-line">
                                    <h4 class="reviewer-name">Ankit Patel</h4>
                                    <span class="review-date">28 Apr 2024</span>
                                </div>
                                <div class="review-stars">
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                    <i class="bi bi-star-fill"></i>
                                </div>
                                <p class="review-comment">Good environment and nice management.</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- RIGHT COLUMN: BOOKING & RULES CARDS -->
            <div class="details-right-col">
                <!-- Booking Card -->
                <div class="details-card booking-card">
                    <h2 class="booking-title"><%= PGName %></h2>
                    <p class="booking-rating">
                        <i class="bi bi-star-fill"></i>
                        <strong><%= PGRating %></strong>
                        <span>(Verified Rating)</span>
                    </p>
                    <p class="booking-location">
                        <i class="bi bi-geo-alt"></i>
                        <span><%= PGLocation %></span>
                    </p>
                    <div class="booking-price">
                        <span><%= PGRent %></span>
                        <span class="price-period">/month</span>
                    </div>

                    <div class="booking-actions">
                        <button type="button" class="btn-book-now" onclick="location.href='Booking.aspx?id=<%= Request.QueryString["id"] != null ? Request.QueryString["id"] : "1" %>';">Book Now</button>
                        <asp:Button ID="btnSaveWishlist" runat="server" Text="🤍 Save to Wishlist" CssClass="btn-contact-owner" OnClick="btnSaveWishlist_Click" style="border:none; cursor:pointer;" />
                    </div>

                    <p class="booking-phone">
                        <i class="bi bi-telephone"></i>
                        <span><%= PGContact %></span>
                    </p>
                </div>

                <!-- PG Rules Card -->
                <div class="details-card rules-card">
                    <h3>PG Rules</h3>
                    <div class="rules-list">
                        <div class="rule-item">
                            <i class="bi bi-slash-circle rule-ban"></i>
                            <span>No smoking</span>
                        </div>
                        <div class="rule-item">
                            <i class="bi bi-slash-circle rule-ban"></i>
                            <span>No alcohol</span>
                        </div>
                        <div class="rule-item">
                            <i class="bi bi-person-x rule-ban"></i>
                            <span>Visitors not allowed</span>
                        </div>
                        <div class="rule-item">
                            <i class="bi bi-check-circle rule-check"></i>
                            <span>Maintain cleanliness</span>
                        </div>
                        <div class="rule-item">
                            <i class="bi bi-lock rule-lock"></i>
                            <span>Lock-in period 1 month</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
