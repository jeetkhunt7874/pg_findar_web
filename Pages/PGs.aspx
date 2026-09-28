<%@ Page Title="PGs" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="PGs.aspx.cs" Inherits="pg_findar.Pages.PGs" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/pgs.css?v=1") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="pgs-page-container">
        <div class="pgs-layout">
            <!-- LEFT SIDEBAR: FILTERS CARD -->
            <aside class="filters-card">
                <div class="filters-header">
                    <h3>Filters</h3>
                    <button type="button" class="btn-clear-all" onclick="resetFilters()">Clear All</button>
                </div>

                <!-- Location -->
                <div class="filter-group">
                    <label class="filter-label" for="ddlFilterLocation">Location</label>
                    <div class="location-select-wrap">
                        <asp:DropDownList ID="ddlFilterLocation" runat="server" CssClass="location-select">
                            <asp:ListItem Value="Rajkot" Selected="True">Rajkot</asp:ListItem>
                            <asp:ListItem Value="Ahmedabad">Ahmedabad</asp:ListItem>
                            <asp:ListItem Value="Surat">Surat</asp:ListItem>
                            <asp:ListItem Value="Vadodara">Vadodara</asp:ListItem>
                            <asp:ListItem Value="Gandhinagar">Gandhinagar</asp:ListItem>
                            <asp:ListItem Value="Mumbai">Mumbai</asp:ListItem>
                            <asp:ListItem Value="Pune">Pune</asp:ListItem>
                        </asp:DropDownList>
                        <i class="bi bi-chevron-down"></i>
                    </div>
                </div>

                <!-- Price Range -->
                <div class="filter-group">
                    <label class="filter-label">Price Range</label>
                    <div class="price-slider-wrap">
                        <input type="range" id="priceRange" class="price-slider" min="3000" max="10000" step="500" value="7000" oninput="updatePriceLabel(this.value)">
                        <div class="price-values">
                            <span>&#8377;3000</span>
                            <span id="priceDisplay">&#8377;7000</span>
                            <span>&#8377;10000+</span>
                        </div>
                    </div>
                </div>

                <!-- Gender -->
                <div class="filter-group">
                    <label class="filter-label">Gender</label>
                    <div class="checkbox-list">
                        <label class="custom-checkbox">
                            <input type="checkbox" name="gender" value="boys">
                            <span>Boys</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" name="gender" value="girls">
                            <span>Girls</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" name="gender" value="all" checked>
                            <span>All</span>
                        </label>
                    </div>
                </div>

                <!-- Room Type -->
                <div class="filter-group">
                    <label class="filter-label">Room Type</label>
                    <div class="checkbox-list">
                        <label class="custom-checkbox">
                            <input type="checkbox" name="roomType" value="single">
                            <span>Single</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" name="roomType" value="double">
                            <span>Double</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" name="roomType" value="triple">
                            <span>Triple</span>
                        </label>
                    </div>
                </div>

                <!-- Food -->
                <div class="filter-group">
                    <label class="filter-label">Food</label>
                    <div class="checkbox-list">
                        <label class="custom-checkbox">
                            <input type="checkbox" name="food" value="available">
                            <span>Available</span>
                        </label>
                    </div>
                </div>

                <!-- Apply Filters Button -->
                <button type="button" class="btn-apply-filters" onclick="applyFilters()">Apply Filters</button>
            </aside>

            <!-- RIGHT MAIN CONTENT: PGs LIST -->
            <main class="pgs-main-content">
                <!-- Header Title & Sorting -->
                <div class="pgs-header-row">
                    <div class="pgs-title-group">
                        <h1>PGs</h1>
                        <p>120+ PGs found</p>
                    </div>
                    <div class="pgs-sort-wrap">
                        <label for="ddlSort">Sort by:</label>
                        <div class="sort-select-box">
                            <select id="ddlSort" class="sort-select">
                                <option value="popularity" selected>Popularity</option>
                                <option value="price-low">Price: Low to High</option>
                                <option value="price-high">Price: High to Low</option>
                                <option value="rating">Rating</option>
                            </select>
                            <i class="bi bi-chevron-down"></i>
                        </div>
                    </div>
                </div>

                <!-- PGs Horizontal Cards List -->
                <div class="pgs-list">
                    <!-- PG Card 1: Green Nest PG -->
                    <div class="pg-horizontal-card">
                        <div class="pg-card-media">
                            <span class="pg-rating-badge"><i class="bi bi-star-fill"></i> 4.5 (128)</span>
                            <img src="<%= ResolveUrl("~/images/Green Nest PG.png") %>" alt="Green Nest PG" />
                        </div>
                        <div class="pg-card-details">
                            <div>
                                <div class="pg-card-top-row">
                                    <h3 class="pg-card-title">Green Nest PG</h3>
                                    <div class="pg-card-price">&#8377;6,500<span class="price-period">/month</span></div>
                                </div>
                                <p class="pg-card-location"><i class="bi bi-geo-alt"></i> Rajkot, Gujarat &bull; 1.2 km away</p>
                            </div>
                            <div class="pg-amenities">
                                <span class="amenity-item"><i class="bi bi-wifi"></i> WiFi</span>
                                <span class="amenity-item"><i class="bi bi-cup-hot"></i> Food</span>
                                <span class="amenity-item"><i class="bi bi-snow"></i> AC</span>
                            </div>
                            <div class="pg-card-bottom-row">
                                <button type="button" class="btn-details" onclick="location.href='PGDetails.aspx';">View Details</button>
                            </div>
                        </div>
                    </div>

                    <!-- PG Card 2: Comfort Living PG -->
                    <div class="pg-horizontal-card">
                        <div class="pg-card-media">
                            <span class="pg-rating-badge"><i class="bi bi-star-fill"></i> 4.6 (98)</span>
                            <img src="<%= ResolveUrl("~/images/Comfort Living PG.png") %>" alt="Comfort Living PG" />
                        </div>
                        <div class="pg-card-details">
                            <div>
                                <div class="pg-card-top-row">
                                    <h3 class="pg-card-title">Comfort Living PG</h3>
                                    <div class="pg-card-price">&#8377;7,000<span class="price-period">/month</span></div>
                                </div>
                                <p class="pg-card-location"><i class="bi bi-geo-alt"></i> Rajkot, Gujarat &bull; 1.5 km away</p>
                            </div>
                            <div class="pg-amenities">
                                <span class="amenity-item"><i class="bi bi-wifi"></i> WiFi</span>
                                <span class="amenity-item"><i class="bi bi-cup-hot"></i> Food</span>
                                <span class="amenity-item"><i class="bi bi-basket"></i> Laundry</span>
                            </div>
                            <div class="pg-card-bottom-row">
                                <button type="button" class="btn-details" onclick="location.href='PGDetails.aspx';">View Details</button>
                            </div>
                        </div>
                    </div>

                    <!-- PG Card 3: Shree Ganesh PG -->
                    <div class="pg-horizontal-card">
                        <div class="pg-card-media">
                            <span class="pg-rating-badge"><i class="bi bi-star-fill"></i> 4.3 (85)</span>
                            <img src="<%= ResolveUrl("~/images/Shree Ganesh PG.png") %>" alt="Shree Ganesh PG" />
                        </div>
                        <div class="pg-card-details">
                            <div>
                                <div class="pg-card-top-row">
                                    <h3 class="pg-card-title">Shree Ganesh PG</h3>
                                    <div class="pg-card-price">&#8377;5,500<span class="price-period">/month</span></div>
                                </div>
                                <p class="pg-card-location"><i class="bi bi-geo-alt"></i> Rajkot, Gujarat &bull; 1.7 km away</p>
                            </div>
                            <div class="pg-amenities">
                                <span class="amenity-item"><i class="bi bi-wifi"></i> WiFi</span>
                                <span class="amenity-item"><i class="bi bi-snow"></i> AC</span>
                            </div>
                            <div class="pg-card-bottom-row">
                                <button type="button" class="btn-details" onclick="location.href='PGDetails.aspx';">View Details</button>
                            </div>
                        </div>
                    </div>

                    <!-- PG Card 4: Sai Krupa PG -->
                    <div class="pg-horizontal-card">
                        <div class="pg-card-media">
                            <span class="pg-rating-badge"><i class="bi bi-star-fill"></i> 4.2 (66)</span>
                            <img src="<%= ResolveUrl("~/images/Sai Krupa PG.png") %>" alt="Sai Krupa PG" />
                        </div>
                        <div class="pg-card-details">
                            <div>
                                <div class="pg-card-top-row">
                                    <h3 class="pg-card-title">Sai Krupa PG</h3>
                                    <div class="pg-card-price">&#8377;4,800<span class="price-period">/month</span></div>
                                </div>
                                <p class="pg-card-location"><i class="bi bi-geo-alt"></i> Rajkot, Gujarat &bull; 2.0 km away</p>
                            </div>
                            <div class="pg-amenities">
                                <span class="amenity-item"><i class="bi bi-wifi"></i> WiFi</span>
                                <span class="amenity-item"><i class="bi bi-cup-hot"></i> Food</span>
                                <span class="amenity-item"><i class="bi bi-snow"></i> AC</span>
                            </div>
                            <div class="pg-card-bottom-row">
                                <button type="button" class="btn-details" onclick="location.href='PGDetails.aspx';">View Details</button>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Pagination Controls -->
                <div class="pgs-pagination">
                    <a href="javascript:void(0)" class="page-btn" aria-label="Previous Page"><i class="bi bi-chevron-left"></i></a>
                    <a href="javascript:void(0)" class="page-btn active">1</a>
                    <a href="javascript:void(0)" class="page-btn">2</a>
                    <a href="javascript:void(0)" class="page-btn">3</a>
                    <span class="page-dots">...</span>
                    <a href="javascript:void(0)" class="page-btn">12</a>
                    <a href="javascript:void(0)" class="page-btn" aria-label="Next Page"><i class="bi bi-chevron-right"></i></a>
                </div>
            </main>
        </div>
    </div>

    <script>
        function updatePriceLabel(val) {
            var display = document.getElementById('priceDisplay');
            if (display) {
                display.innerHTML = '&#8377;' + parseInt(val).toLocaleString();
            }
        }

        function resetFilters() {
            var locDdl = document.getElementById('<%= ddlFilterLocation.ClientID %>');
            if (locDdl) locDdl.selectedIndex = 0;
            var slider = document.getElementById('priceRange');
            if (slider) {
                slider.value = 7000;
                updatePriceLabel(7000);
            }
            var checkboxes = document.querySelectorAll('.filters-card input[type="checkbox"]');
            checkboxes.forEach(function (cb) {
                cb.checked = (cb.value === 'all');
            });
        }

        function applyFilters() {
            var btn = document.querySelector('.btn-apply-filters');
            if (btn) {
                var originalText = btn.innerHTML;
                btn.innerHTML = '<i class="bi bi-check2"></i> Filters Applied';
                setTimeout(function () {
                    btn.innerHTML = originalText;
                }, 1200);
            }
        }
    </script>
</asp:Content>
