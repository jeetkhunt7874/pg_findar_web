<%@ Page Title="PGs" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="PGs.aspx.cs" Inherits="pg_findar.Pages.PGs" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/pgs.css?v=5") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="pgs-page-container">
        <div class="pgs-layout<%= IsUserLoggedIn ? "" : " no-filters" %>">
            <!-- LEFT SIDEBAR: FILTERS CARD (Only visible when logged in) -->
            <aside id="pnlFilters" runat="server" class="filters-card">
                <div class="filters-header">
                    <h3>Filters</h3>
                    <asp:LinkButton ID="btnClearAll" runat="server" CssClass="btn-clear-all" Text="Clear All" OnClick="btnClearAll_Click" CausesValidation="false" />
                </div>

                <!-- Location -->
                <div class="filter-group">
                    <label class="filter-label" for="<%= ddlFilterLocation.ClientID %>">Location</label>
                    <div class="location-select-wrap">
                        <asp:DropDownList ID="ddlFilterLocation" runat="server" CssClass="location-select" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterLocation_SelectedIndexChanged">
                            <asp:ListItem Value="All" Selected="True">All Locations</asp:ListItem>
                        </asp:DropDownList>
                        <i class="bi bi-chevron-down"></i>
                    </div>
                </div>

                <!-- Price Range -->
                <div class="filter-group">
                    <label class="filter-label">Max Budget (&#8377;)</label>
                    <div class="price-slider-wrap">
                        <asp:HiddenField ID="hfMaxPrice" runat="server" Value="15000" />
                        <input type="range" id="priceRange" class="price-slider" min="3000" max="15000" step="500" value="15000" oninput="updatePriceLabel(this.value)">
                        <div class="price-values">
                            <span>&#8377;3,000</span>
                            <span id="priceDisplay" class="price-current">&#8377;15,000</span>
                            <span>&#8377;15,000+</span>
                        </div>
                    </div>
                </div>

                <!-- Gender -->
                <div class="filter-group">
                    <label class="filter-label">Gender / Suitable For</label>
                    <div class="checkbox-list">
                        <label class="custom-checkbox">
                            <input type="checkbox" id="chkGenderAll" runat="server" onclick="onGenderChange('all')" checked />
                            <span>All / Unisex (Co-ed)</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" id="chkGenderBoys" runat="server" onclick="onGenderChange('boys')" />
                            <span>Boys</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" id="chkGenderGirls" runat="server" onclick="onGenderChange('girls')" />
                            <span>Girls</span>
                        </label>
                    </div>
                </div>

                <!-- Property / Accommodation Type -->
                <div class="filter-group">
                    <label class="filter-label">Property Type</label>
                    <div class="checkbox-list">
                        <label class="custom-checkbox">
                            <input type="checkbox" id="chkTypePG" runat="server" checked />
                            <span>PG (Paying Guest)</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" id="chkTypeHostel" runat="server" checked />
                            <span>Hostel</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" id="chkTypeRoom" runat="server" checked />
                            <span>Room</span>
                        </label>
                        <label class="custom-checkbox">
                            <input type="checkbox" id="chkTypeApartment" runat="server" checked />
                            <span>Apartment / Flat</span>
                        </label>
                    </div>
                </div>

                <!-- Food -->
                <div class="filter-group">
                    <label class="filter-label">Food</label>
                    <div class="checkbox-list">
                        <label class="custom-checkbox">
                            <input type="checkbox" id="chkFood" runat="server" />
                            <span>Food Included</span>
                        </label>
                    </div>
                </div>

                <!-- Apply Filters Button -->
                <asp:Button ID="btnApplyFilters" runat="server" Text="Apply Filters" CssClass="btn-apply-filters" OnClick="btnApplyFilters_Click" />
            </aside>

            <!-- RIGHT MAIN CONTENT: PGs LIST -->
            <main class="pgs-main-content">
                <!-- Header Title & Sorting -->
                <div class="pgs-header-row">
                    <div class="pgs-title-group">
                        <h1>PGs</h1>
                        <p><asp:Literal ID="litPGCount" runat="server">4 PGs found</asp:Literal></p>
                    </div>
                    <div class="pgs-sort-wrap">
                        <label for="<%= ddlSort.ClientID %>">Sort by:</label>
                        <div class="sort-select-box">
                            <asp:DropDownList ID="ddlSort" runat="server" CssClass="sort-select" AutoPostBack="true" OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">
                                <asp:ListItem Value="popularity" Selected="True">Popularity</asp:ListItem>
                                <asp:ListItem Value="price-low">Price: Low to High</asp:ListItem>
                                <asp:ListItem Value="price-high">Price: High to Low</asp:ListItem>
                                <asp:ListItem Value="rating">Rating</asp:ListItem>
                            </asp:DropDownList>
                            <i class="bi bi-chevron-down"></i>
                        </div>
                    </div>
                </div>

                <!-- Status / Error Alert -->
                <asp:Label ID="lblError" runat="server" Visible="false" CssClass="alert-box alert-danger" style="margin-bottom:20px; display:block; padding:12px 16px; border-radius:8px; background:#fee2e2; color:#991b1b; border:1px solid #f87171;"></asp:Label>

                <!-- PGs Horizontal Cards List -->
                <div class="pgs-list">
                    <asp:Repeater ID="rptPGs" runat="server" OnItemCommand="rptPGs_ItemCommand">
                        <ItemTemplate>
                            <div class="pg-horizontal-card">
                                <div class="pg-card-media">
                                    <span class="pg-rating-badge"><i class="bi bi-star-fill"></i> <%# Eval("Rating") %></span>
                                    <img src='<%# Eval("ImageUrl") %>' alt='<%#: Eval("Name") %>' onerror="this.onerror=null;this.src='<%= ResolveUrl("~/images/Green Nest PG.png") %>'" />
                                </div>
                                <div class="pg-card-details">
                                    <div>
                                        <div class="pg-card-top-row">
                                            <div>
                                                <h3 class="pg-card-title"><%#: Eval("Name") %></h3>
                                                <div class="pg-meta-pills">
                                                    <span class="pg-meta-pill pg-type-pill"><i class="bi bi-building"></i> <%#: Eval("PropertyType") %></span>
                                                    <span class="pg-meta-pill pg-gender-pill"><i class="bi bi-people"></i> For <%#: Eval("Gender") %></span>
                                                </div>
                                            </div>
                                            <div class="pg-card-price">&#8377;<%# Convert.ToDecimal(Eval("Rent")).ToString("N0") %><span class="price-period">/month</span></div>
                                        </div>
                                        <p class="pg-card-location"><i class="bi bi-geo-alt"></i> <%#: Eval("Location") %></p>
                                    </div>
                                    <div class="pg-amenities">
                                        <%# GetCardAmenitiesHtml(Eval("FoodIncluded")) %>
                                    </div>
                                    <div class="pg-card-bottom-row" style="display:flex; justify-content:space-between; align-items:center;">
                                        <a href='<%# "PGDetails.aspx?id=" + Eval("Id") %>' class="btn-details" style="display:inline-block; text-align:center; text-decoration:none;">View Details</a>

                                        <!-- Wishlist / Heart (Like) button: saves directly to database -->
                                        <asp:LinkButton ID="btnToggleLike" runat="server"
                                            CommandName="ToggleLike"
                                            CommandArgument='<%# Eval("Id") %>'
                                            CssClass="btn-heart-toggle"
                                            title='<%# (bool)Eval("IsSaved") ? "Saved in Favorites (Click to remove)" : "Save to Favorites" %>'
                                            style="background:none; border:none; cursor:pointer; font-size:20px; padding:4px 8px; text-decoration:none; display:inline-flex; align-items:center; gap:6px;">
                                            <i class='<%# (bool)Eval("IsSaved") ? "bi bi-suit-heart-fill" : "bi bi-suit-heart" %>'
                                               style='<%# (bool)Eval("IsSaved") ? "color:#e11d48;" : "color:#9ca3af;" %>'></i>
                                            <span style='<%# (bool)Eval("IsSaved") ? "font-size:12.5px; font-weight:700; color:#e11d48;" : "font-size:12.5px; font-weight:600; color:#6b7280;" %>'>
                                                <%# (bool)Eval("IsSaved") ? "Saved" : "Save" %>
                                            </span>
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Panel ID="pnlNoPGs" runat="server" Visible="false" CssClass="no-pgs-empty">
                        <i class="bi bi-building-x"></i>
                        <h3>No PGs Found</h3>
                        <p>There are currently no active PG listings matching this criteria.</p>
                    </asp:Panel>
                </div>

                <!-- Pagination Controls (Dynamic: Only shown when multiple pages exist) -->
                <asp:Panel ID="pnlPagination" runat="server" CssClass="pgs-pagination" Visible="false">
                    <asp:LinkButton ID="btnPrevPage" runat="server" CssClass="page-btn" OnClick="btnPrevPage_Click" aria-label="Previous Page" CausesValidation="false">
                        <i class="bi bi-chevron-left"></i>
                    </asp:LinkButton>
                    <asp:Repeater ID="rptPager" runat="server" OnItemCommand="rptPager_ItemCommand">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnPage" runat="server" 
                                CssClass='<%# (bool)Eval("IsActive") ? "page-btn active" : "page-btn" %>'
                                CommandName="GoPage" 
                                CommandArgument='<%# Eval("PageNumber") %>'
                                CausesValidation="false"><%# Eval("PageNumber") %></asp:LinkButton>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:LinkButton ID="btnNextPage" runat="server" CssClass="page-btn" OnClick="btnNextPage_Click" aria-label="Next Page" CausesValidation="false">
                        <i class="bi bi-chevron-right"></i>
                    </asp:LinkButton>
                </asp:Panel>
            </main>
        </div>
    </div>

    <script>
        function updatePriceLabel(val) {
            var display = document.getElementById('priceDisplay');
            if (display) {
                display.innerHTML = '&#8377;' + parseInt(val).toLocaleString();
            }
            var hf = document.getElementById('<%= hfMaxPrice.ClientID %>');
            if (hf) {
                hf.value = val;
            }
        }

        function onGenderChange(selected) {
            var chkAll = document.getElementById('<%= chkGenderAll.ClientID %>');
            var chkBoys = document.getElementById('<%= chkGenderBoys.ClientID %>');
            var chkGirls = document.getElementById('<%= chkGenderGirls.ClientID %>');

            if (selected === 'all' && chkAll && chkAll.checked) {
                if (chkBoys) chkBoys.checked = false;
                if (chkGirls) chkGirls.checked = false;
            } else if (selected !== 'all') {
                if (chkAll) chkAll.checked = false;
            }
        }

        window.addEventListener('DOMContentLoaded', function () {
            var hf = document.getElementById('<%= hfMaxPrice.ClientID %>');
            var slider = document.getElementById('priceRange');
            if (hf && slider && hf.value) {
                slider.value = hf.value;
                updatePriceLabel(hf.value);
            }
        });
    </script>
</asp:Content>
