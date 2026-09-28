<%@ Page Title="My Favorite - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true"
    CodeBehind="SavedPGs.aspx.cs" Inherits="pg_findar.Pages.SavedPGs" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
        <!-- Extra styling / scripts if needed -->
    </asp:Content>

    <asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">
        <!-- TOP HEADER -->
        <div class="favorites-top-header">
            <h1>My Favorite</h1>
            <p>Manage your favorite pgs for future stay</p>
        </div>

        <!-- 3-COLUMN FAVORITES GRID -->
        <div class="favorites-grid">

            <!-- CARD 1: GREEN NEST PG -->
            <div class="favorite-card">
                <div class="fav-media-wrap">
                    <img src="<%= ResolveUrl(" ~/images/Green Nest PG.png") %>" alt="Green Nest PG" />
                    <button type="button" class="btn-heart-badge" title="Remove from favorites"
                        onclick="alert('Removed from favorites');">
                        <i class="bi bi-suit-heart-fill"></i>
                    </button>
                </div>
                <div class="fav-card-body">
                    <div class="fav-card-header">
                        <h3 class="fav-title">Green Nest PG</h3>
                        <span class="rating-badge"><i class="bi bi-star-fill"></i> 4.5</span>
                    </div>
                    <p class="fav-location"><i class="bi bi-geo-alt"></i> Rajkot, Gujarat</p>
                    <div class="fav-amenities">
                        <span class="amenity-tag">WiFi</span>
                        <span class="amenity-tag">Food</span>
                        <span class="amenity-tag">AC</span>
                    </div>
                    <div class="fav-card-footer">
                        <div class="fav-price-box">
                            <span class="price-sub">Starting from</span>
                            <div class="price-val">&#8377;6,500<span class="price-unit">/month</span></div>
                        </div>
                        <button type="button" class="btn-fav-book" onclick="location.href='~/Pages/Booking.aspx';">
                            Book Now
                        </button>
                    </div>
                </div>
            </div>

            <!-- CARD 2: COMFORT LIVING PG -->
            <div class="favorite-card">
                <div class="fav-media-wrap">
                    <img src="<%= ResolveUrl(" ~/images/Comfort Living PG.png") %>" alt="Comfort Living PG" />
                    <button type="button" class="btn-heart-badge" title="Remove from favorites"
                        onclick="alert('Removed from favorites');">
                        <i class="bi bi-suit-heart-fill"></i>
                    </button>
                </div>
                <div class="fav-card-body">
                    <div class="fav-card-header">
                        <h3 class="fav-title">Comfort Living PG</h3>
                        <span class="rating-badge"><i class="bi bi-star-fill"></i> 4.8</span>
                    </div>
                    <p class="fav-location"><i class="bi bi-geo-alt"></i> Navrangpura, Ahmedabad</p>
                    <div class="fav-amenities">
                        <span class="amenity-tag">Laundry</span>
                        <span class="amenity-tag">Parking</span>
                    </div>
                    <div class="fav-card-footer">
                        <div class="fav-price-box">
                            <span class="price-sub">Starting from</span>
                            <div class="price-val">&#8377;8,000<span class="price-unit">/month</span></div>
                        </div>
                        <button type="button" class="btn-fav-book" onclick="location.href='~/Pages/Booking.aspx';">
                            Book Now
                        </button>
                    </div>
                </div>
            </div>

            <!-- CARD 3: SHREE GANESH PG -->
            <div class="favorite-card">
                <div class="fav-media-wrap">
                    <img src="<%= ResolveUrl(" ~/images/Shree Ganesh PG.png") %>" alt="Shree Ganesh PG" />
                    <button type="button" class="btn-heart-badge" title="Remove from favorites"
                        onclick="alert('Removed from favorites');">
                        <i class="bi bi-suit-heart-fill"></i>
                    </button>
                </div>
                <div class="fav-card-body">
                    <div class="fav-card-header">
                        <h3 class="fav-title">Shree Ganesh PG</h3>
                        <span class="rating-badge"><i class="bi bi-star-fill"></i> 4.2</span>
                    </div>
                    <p class="fav-location"><i class="bi bi-geo-alt"></i> Prahladnagar, Ahmedabad</p>
                    <div class="fav-amenities">
                        <span class="amenity-tag">Gym</span>
                        <span class="amenity-tag">WiFi</span>
                    </div>
                    <div class="fav-card-footer">
                        <div class="fav-price-box">
                            <span class="price-sub">Starting from</span>
                            <div class="price-val">&#8377;5,500<span class="price-unit">/month</span></div>
                        </div>
                        <button type="button" class="btn-fav-book" onclick="location.href='~/Pages/Booking.aspx';">
                            Book Now
                        </button>
                    </div>
                </div>
            </div>

            <!-- CARD 4: SAI KRUPA PG -->
            <div class="favorite-card">
                <div class="fav-media-wrap">
                    <img src="<%= ResolveUrl(" ~/images/Sai Krupa PG.png") %>" alt="Sai Krupa PG" />
                    <button type="button" class="btn-heart-badge" title="Remove from favorites"
                        onclick="alert('Removed from favorites');">
                        <i class="bi bi-suit-heart-fill"></i>
                    </button>
                </div>
                <div class="fav-card-body">
                    <div class="fav-card-header">
                        <h3 class="fav-title">Sai Krupa PG</h3>
                        <span class="rating-badge"><i class="bi bi-star-fill"></i> 4.6</span>
                    </div>
                    <p class="fav-location"><i class="bi bi-geo-alt"></i> Surat, Gujarat</p>
                    <div class="fav-amenities">
                        <span class="amenity-tag">CCTV</span>
                        <span class="amenity-tag">AC</span>
                    </div>
                    <div class="fav-card-footer">
                        <div class="fav-price-box">
                            <span class="price-sub">Starting from</span>
                            <div class="price-val">&#8377;7,200<span class="price-unit">/month</span></div>
                        </div>
                        <button type="button" class="btn-fav-book" onclick="location.href='~/Pages/Booking.aspx';">
                            Book Now
                        </button>
                    </div>
                </div>
            </div>

            <!-- CARD 5: STATIC PLACEHOLDER CARD (SPANS 2 COLUMNS) -->
            <div class="fav-placeholder-card">
                <div class="placeholder-icon-circle">
                    <i class="bi bi-bookmark"></i>
                </div>
                <h3 class="placeholder-title">Finding more options?</h3>
                <p class="placeholder-text">
                    Continue exploring our premium properties and save your favorites to compare later.
                </p>
                <a href="<%= ResolveUrl(" ~/Pages/PGs.aspx") %>" class="btn-placeholder-explore">
                    <i class="bi bi-compass"></i> Explore New PGs
                </a>
            </div>

        </div>
    </asp:Content>