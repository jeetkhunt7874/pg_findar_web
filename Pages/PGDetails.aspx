<%@ Page Title="PG Details" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="PGDetails.aspx.cs" Inherits="pg_findar.Pages.PGDetails" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/pg-details.css?v=4") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="details-page-container">
        <div class="details-layout">
            <!-- LEFT COLUMN: GALLERY & CONTENT -->
            <div class="details-left-col">
                <% if (HasPGImage) { %>
                <div class="gallery-container">
                    <div class="gallery-main">
                        <img src="<%= ResolveUrl(PGImage) %>" alt="<%= HttpUtility.HtmlEncode(PGName) %>" />
                    </div>
                </div>
                <% } else { %>
                <div class="details-card no-photo-card">
                    <i class="bi bi-image"></i>
                    <p class="no-photo-title">No Photo Uploaded</p>
                    <p class="no-photo-sub">Photos have not been provided for this property.</p>
                </div>
                <% } %>

                <!-- About PG Card -->
                <div class="details-card about-card">
                    <h3>About PG</h3>
                    <p><%= HttpUtility.HtmlEncode(!string.IsNullOrWhiteSpace(PGDescription) ? PGDescription : PGName + " offers you comfortable, safe, and affordable living with essential modern amenities.") %></p>
                </div>

                <!-- Amenities Card -->
                <div class="details-card amenities-card">
                    <h3>Amenities</h3>
                    <div class="amenities-grid">
                        <asp:Repeater ID="rptAmenities" runat="server">
                            <ItemTemplate>
                                <div class="amenity-cell"><i class="bi <%#: Eval("IconClass") %>"></i><span><%#: Eval("Name") %></span></div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <!-- Dynamic Reviews Card -->
                <div class="details-card reviews-card">
                    <div class="reviews-card-header">
                        <h3>Reviews (<asp:Literal ID="litReviewCount" runat="server" Text="0" />)</h3>
                        <a href="javascript:void(0)" class="view-all-reviews" onclick="openReviewsModal(); return false;">
                            View All Reviews (<asp:Literal ID="litViewAllCount" runat="server" Text="0" />)
                        </a>
                    </div>

                    <div class="reviews-list">
                        <asp:Repeater ID="rptTopReviews" runat="server">
                            <ItemTemplate>
                                <div class="review-item review-item-clickable" role="button" tabindex="0"
                                    title="Click to view all reviews" onclick="openReviewsModal();"
                                    onkeydown="if(event.key==='Enter'||event.key===' '){event.preventDefault();openReviewsModal();}">
                                    <div class="review-avatar <%# Eval("AvatarCss") %>"><%#: Eval("Initials") %></div>
                                    <div class="review-body">
                                        <div class="review-top-line">
                                            <h4 class="reviewer-name"><%#: Eval("ReviewerName") %></h4>
                                            <span class="review-date"><%#: Eval("DateText") %></span>
                                        </div>
                                        <div class="review-stars"><%# Eval("StarsHtml") %></div>
                                        <p class="review-comment"><%#: Eval("Comment") %></p>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>

                        <asp:Panel ID="pnlNoReviews" runat="server" Visible="false" CssClass="no-reviews-box">
                            <i class="bi bi-chat-square-text"></i>
                            <p>No reviews yet for this PG. Book a stay to share your experience!</p>
                        </asp:Panel>
                    </div>
                </div>
            </div>

            <!-- RIGHT COLUMN: BOOKING & RULES CARDS -->
            <div class="details-right-col">
                <div class="details-card booking-card">
                    <h2 class="booking-title"><%= HttpUtility.HtmlEncode(PGName) %></h2>
                    <p class="booking-rating">
                        <i class="bi bi-star-fill"></i>
                        <strong><%= HttpUtility.HtmlEncode(PGRating) %></strong>
                        <span>(<%= ReviewTotal %> <%= ReviewTotal == 1 ? "Review" : "Reviews" %>)</span>
                    </p>
                    <p class="booking-location">
                        <i class="bi bi-geo-alt"></i>
                        <span><%= HttpUtility.HtmlEncode(PGLocation) %></span>
                    </p>
                    <div class="booking-price">
                        <span><%= HttpUtility.HtmlEncode(PGRent) %></span>
                        <span class="price-period">/month</span>
                    </div>

                    <div class="booking-actions">
                        <button type="button" class="btn-book-now" onclick="location.href='<%= BookNowUrl %>';">Book Now</button>
                        <asp:Button ID="btnSaveWishlist" runat="server" Text="Save to Wishlist" CssClass="btn-contact-owner" OnClick="btnSaveWishlist_Click" />
                    </div>

                    <p class="booking-phone">
                        <i class="bi bi-telephone"></i>
                        <span><%= HttpUtility.HtmlEncode(PGContact) %></span>
                    </p>
                </div>

                <div class="details-card rules-card">
                    <h3>PG Rules</h3>
                    <div class="rules-list">
                        <div class="rule-item"><i class="bi bi-slash-circle rule-ban"></i><span>No smoking</span></div>
                        <div class="rule-item"><i class="bi bi-slash-circle rule-ban"></i><span>No alcohol</span></div>
                        <div class="rule-item"><i class="bi bi-person-x rule-ban"></i><span>Visitors not allowed</span></div>
                        <div class="rule-item"><i class="bi bi-check-circle rule-check"></i><span>Maintain cleanliness</span></div>
                        <div class="rule-item"><i class="bi bi-lock rule-lock"></i><span>Lock-in period 1 month</span></div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- All Reviews Dialog Box -->
    <div id="allReviewsModal" class="reviews-modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="reviewsModalTitle" onclick="if(event.target===this) closeReviewsModal();">
        <div class="reviews-modal-dialog">
            <div class="reviews-modal-header">
                <div>
                    <h3 id="reviewsModalTitle">Reviews for <%= HttpUtility.HtmlEncode(PGName) %></h3>
                    <p class="reviews-modal-sub"><asp:Literal ID="litModalReviewMeta" runat="server" /></p>
                </div>
                <button type="button" class="reviews-modal-close" aria-label="Close reviews dialog" onclick="closeReviewsModal();">
                    <i class="bi bi-x-lg"></i>
                </button>
            </div>
            <div class="reviews-modal-body">
                <asp:Repeater ID="rptAllReviews" runat="server">
                    <ItemTemplate>
                        <div class="review-item modal-review-item">
                            <div class="review-avatar <%# Eval("AvatarCss") %>"><%#: Eval("Initials") %></div>
                            <div class="review-body">
                                <div class="review-top-line">
                                    <h4 class="reviewer-name"><%#: Eval("ReviewerName") %></h4>
                                    <span class="review-date"><%#: Eval("DateText") %></span>
                                </div>
                                <div class="review-stars"><%# Eval("StarsHtml") %></div>
                                <p class="review-comment"><%#: Eval("Comment") %></p>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:Panel ID="pnlModalNoReviews" runat="server" Visible="false" CssClass="no-reviews-box">
                    <i class="bi bi-star"></i>
                    <p>No reviews have been submitted for this PG yet.</p>
                </asp:Panel>
            </div>
        </div>
    </div>

    <script>
        function openReviewsModal() {
            var modal = document.getElementById('allReviewsModal');
            if (modal) {
                modal.classList.add('open');
                document.body.style.overflow = 'hidden';
            }
        }
        function closeReviewsModal() {
            var modal = document.getElementById('allReviewsModal');
            if (modal) {
                modal.classList.remove('open');
                document.body.style.overflow = '';
            }
        }
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape') closeReviewsModal();
        });
    </script>
</asp:Content>
