<%@ Page Title="My Favorites - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true"
    CodeBehind="SavedPGs.aspx.cs" Inherits="pg_findar.Pages.SavedPGs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- No extra CSS needed — user-panel.css covers all styles -->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">

    <!-- TOP HEADER -->
    <div class="favorites-top-header">
        <h1>My Favorites</h1>
        <p>Manage your saved PGs for future stays.</p>
    </div>

    <!-- MESSAGE LABEL: shown when user has no saved PGs -->
    <asp:Label ID="lblNoFavorites" runat="server" Visible="false"
        style="display:block; text-align:center; padding:60px 20px; color:#6b7280; font-size:18px;">
        <i class="bi bi-bookmark-x" style="font-size:48px; display:block; margin-bottom:16px;"></i>
        You have no saved PGs yet. <a href="<%= ResolveUrl("~/Pages/PGs.aspx") %>" style="color:#164e4b;">Explore PGs</a> and save your favorites!
    </asp:Label>

    <!-- 3-COLUMN FAVORITES GRID — Repeater loads real data from database -->
    <div class="favorites-grid">

        <asp:Repeater ID="rptSavedPGs" runat="server" OnItemCommand="rptSavedPGs_ItemCommand">
            <ItemTemplate>

                <div class="favorite-card">
                    <!-- PG IMAGE + Heart (Remove) Button -->
                    <div class="fav-media-wrap">
                        <img src='<%# GetPGImage(Eval("PGName")) %>'
                             alt='<%# Eval("PGName") %>'
                             onerror="this.src='<%= ResolveUrl("~/images/Green Nest PG.png") %>'" />

                        <%-- Heart button → removes this PG from favorites --%>
                        <asp:LinkButton ID="btnRemoveFav" runat="server"
                            CommandName="Remove"
                            CommandArgument='<%# Eval("SavedId") %>'
                            CssClass="btn-heart-badge"
                            title="Remove from favorites"
                            OnClientClick="return confirm('Remove this PG from your favorites?');">
                            <i class="bi bi-suit-heart-fill"></i>
                        </asp:LinkButton>
                    </div>

                    <!-- CARD BODY -->
                    <div class="fav-card-body">
                        <div class="fav-card-header">
                            <!-- PG Name -->
                            <h3 class="fav-title"><%# Eval("PGName") %></h3>
                            <!-- Star Rating -->
                            <span class="rating-badge">
                                <i class="bi bi-star-fill"></i>
                                <%# string.Format("{0:0.0}", Eval("Rating")) %>
                            </span>
                        </div>

                        <!-- Location -->
                        <p class="fav-location">
                            <i class="bi bi-geo-alt"></i>
                            <%# Eval("City") %>, <%# Eval("State") %>
                        </p>

                        <!-- Amenity tags (only show tags for amenities that are ON in DB) -->
                        <div class="fav-amenities">
                            <%# GetAmenityTags(Eval("WiFiIncluded"), Eval("FoodIncluded"), Eval("ACIncluded"), Eval("LaundryIncluded")) %>
                        </div>

                        <!-- FOOTER: Price + Book Now / View Details -->
                        <div class="fav-card-footer">
                            <div class="fav-price-box">
                                <span class="price-sub">Starting from</span>
                                <div class="price-val">
                                    &#8377;<%# string.Format("{0:N0}", Eval("MonthlyRent")) %>
                                    <span class="price-unit">/month</span>
                                </div>
                            </div>

                            <div style="display:flex; gap:8px; flex-wrap:wrap;">
                                <%-- VIEW DETAILS button → goes to PGDetails page --%>
                                <asp:LinkButton ID="btnViewDetails" runat="server"
                                    CommandName="ViewDetails"
                                    CommandArgument='<%# Eval("PGId") %>'
                                    CssClass="btn-fav-view">
                                    <i class="bi bi-eye"></i> View
                                </asp:LinkButton>

                                <%-- BOOK NOW button → goes to Booking page for this PG --%>
                                <asp:LinkButton ID="btnBookNow" runat="server"
                                    CommandName="BookNow"
                                    CommandArgument='<%# Eval("PGId") %>'
                                    CssClass="btn-fav-book">
                                    Book Now
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>

            </ItemTemplate>
        </asp:Repeater>

        <!-- EXPLORE MORE PLACEHOLDER CARD (always visible at the end) -->
        <asp:Panel ID="pnlExplore" runat="server" CssClass="fav-placeholder-card">
            <div class="placeholder-icon-circle">
                <i class="bi bi-bookmark"></i>
            </div>
            <h3 class="placeholder-title">Finding more options?</h3>
            <p class="placeholder-text">
                Continue exploring our premium PGs and save your favorites to compare later.
            </p>
            <a href="<%= ResolveUrl("~/Pages/PGs.aspx") %>" class="btn-placeholder-explore">
                <i class="bi bi-compass"></i> Explore New PGs
            </a>
        </asp:Panel>

    </div>

</asp:Content>
