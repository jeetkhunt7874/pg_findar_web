<%@ Page Title="My Bookings - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true"
    CodeBehind="MyBookings.aspx.cs" Inherits="pg_findar.Pages.MyBookings" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
        <link rel="stylesheet" href="<%= ResolveUrl(" ~/css/my-bookings.css?v=1") %>" />
    </asp:Content>

    <asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">
        <!-- TOP HEADER -->
        <div class="bookings-top-header">
            <h1>My Bookings</h1>
            <p>Manage your current and upcoming stays.</p>
        </div>

        <!-- BOOKINGS LIST -->
        <div class="bookings-list">

            <!-- BOOKING CARD 1: GREEN NEST PG (CONFIRMED) -->
            <div class="booking-card">
                <div class="booking-card-media">
                    <img src="<%= ResolveUrl(" ~/images/Green Nest PG.png") %>" alt="Green Nest PG" />
                </div>
                <div class="booking-card-body">
                    <div class="booking-card-header">
                        <div>
                            <h3 class="pg-title">Green Nest PG</h3>
                            <p class="pg-location"><i class="bi bi-geo-alt"></i> Rajkot, Gujarat</p>
                        </div>
                        <div>
                            <span class="status-badge badge-confirmed">
                                <span class="status-dot"></span> CONFIRMED
                            </span>
                        </div>
                    </div>

                    <div class="booking-divider"></div>

                    <div class="booking-details-grid">
                        <div class="detail-col">
                            <span class="detail-label">Move-in Date</span>
                            <strong class="detail-value">20 May 2024</strong>
                        </div>
                        <div class="detail-col">
                            <span class="detail-label">Duration</span>
                            <strong class="detail-value">6 Months</strong>
                        </div>
                        <div class="detail-col">
                            <span class="detail-label">Rent</span>
                            <strong class="detail-value">&#8377;6,500<span class="unit">/month</span></strong>
                        </div>
                        <div class="detail-col">
                            <span class="detail-label">Total Paid</span>
                            <strong class="detail-value">&#8377;39,000</strong>
                        </div>
                    </div>

                    <div class="booking-actions">
                        <button type="button" class="btn-action-primary"
                            onclick="location.href='~/Pages/PGDetails.aspx';">
                            <i class="bi bi-eye"></i> View Details
                        </button>
                        <button type="button" class="btn-action-outline"
                            onclick="alert('Downloading Receipt for Green Nest PG (Invoice #PGF-2024-8391)...');">
                            <i class="bi bi-download"></i> Download Receipt
                        </button>
                        <button type="button" class="btn-action-review" onclick="openReviewModal('Green Nest PG');"
                            style="border: 1.5px solid #eab308 !important; color: #ca8a04 !important;">
                            <i class="bi bi-star" style="color: #eab308 !important;"></i> Review
                        </button>
                    </div>
                </div>
            </div>

            <!-- BOOKING CARD 2: COMFORT LIVING PG (PENDING) -->
            <asp:Panel ID="pnlBookingPending" runat="server" CssClass="booking-card">
                <div class="booking-card-media">
                    <img src="<%= ResolveUrl(" ~/images/Comfort Living PG.png") %>" alt="Comfort Living PG" />
                </div>
                <div class="booking-card-body">
                    <div class="booking-card-header">
                        <div>
                            <h3 class="pg-title">Comfort Living PG</h3>
                            <p class="pg-location"><i class="bi bi-geo-alt"></i> Rajkot, Gujarat</p>
                        </div>
                        <div>
                            <span class="status-badge badge-pending">
                                <span class="status-dot"></span> PENDING
                            </span>
                        </div>
                    </div>

                    <div class="booking-divider"></div>

                    <div class="booking-details-grid">
                        <div class="detail-col">
                            <span class="detail-label">Move-in Date</span>
                            <strong class="detail-value">10 Jun 2024</strong>
                        </div>
                        <div class="detail-col">
                            <span class="detail-label">Duration</span>
                            <strong class="detail-value">6 Months</strong>
                        </div>
                        <div class="detail-col">
                            <span class="detail-label">Rent</span>
                            <strong class="detail-value">&#8377;7,000<span class="unit">/month</span></strong>
                        </div>
                        <div class="detail-col">
                            <span class="detail-label">Total Paid</span>
                            <strong class="detail-value">&#8377;0</strong>
                        </div>
                    </div>

                    <div class="booking-actions">
                        <button type="button" class="btn-action-primary" onclick="location.href='PGDetails.aspx';">
                            <i class="bi bi-eye"></i> View Details
                        </button>
                        <asp:LinkButton ID="btnCancelBooking" runat="server" CssClass="btn-action-cancel"
                            OnClick="btnCancelBooking_Click"
                            OnClientClick="return confirm('Are you sure you want to cancel this booking?');">
                            <i class="bi bi-x-circle"></i> Cancel Booking
                        </asp:LinkButton>
                    </div>
                </div>
            </asp:Panel>

        </div>

        <!-- LOOKING FOR MORE SECTION -->
        <div class="explore-more-section">
            <div class="explore-icon-circle">
                <i class="bi bi-search"></i>
            </div>
            <h2 class="explore-title">Looking for more?</h2>
            <p class="explore-desc">
                Explore other high-quality PGs in your preferred locations with premium amenities and secure
                environments.
            </p>
            <a href="<%= ResolveUrl(" ~/Pages/PGs.aspx") %>" class="btn-explore-pgs">Explore Available PGs</a>
        </div>

        <!-- WRITE A REVIEW MODAL POPUP (WITH BLURRED BACKGROUND) -->
        <div id="reviewModalOverlay" class="review-modal-backdrop" onclick="closeReviewModalOnOutsideClick(event);">
            <div class="review-modal-card" onclick="event.stopPropagation();">
                <div class="review-modal-header">
                    <h3 class="review-modal-title">Write a Review</h3>
                    <button type="button" class="btn-modal-close" onclick="closeReviewModal();" title="Close">
                        <i class="bi bi-x-lg"></i>
                    </button>
                </div>

                <div class="review-modal-body">
                    <asp:HiddenField ID="hfPGName" runat="server" Value="Green Nest PG" />
                    <asp:HiddenField ID="hfRating" runat="server" Value="4" />

                    <label class="review-field-label">Overall Rating</label>
                    <div class="star-rating-select" id="starRatingGroup">
                        <i class="bi bi-star-fill" data-score="1" onclick="setRatingScore(1);"></i>
                        <i class="bi bi-star-fill" data-score="2" onclick="setRatingScore(2);"></i>
                        <i class="bi bi-star-fill" data-score="3" onclick="setRatingScore(3);"></i>
                        <i class="bi bi-star-fill" data-score="4" onclick="setRatingScore(4);"></i>
                        <i class="bi bi-star" data-score="5" onclick="setRatingScore(5);"></i>
                    </div>

                    <label class="review-field-label" style="margin-top: 18px;">Your Review</label>
                    <asp:TextBox ID="txtReviewContent" runat="server" TextMode="MultiLine" Rows="5"
                        CssClass="review-textarea" placeholder="Share your experience living here..."></asp:TextBox>
                </div>

                <div class="review-modal-footer">
                    <button type="button" class="btn-review-cancel" onclick="closeReviewModal();">Cancel</button>
                    <asp:Button ID="btnSubmitReview" runat="server" Text="Submit Review" CssClass="btn-review-submit"
                        OnClick="btnSubmitReview_Click" />
                </div>
            </div>
        </div>

        <script type="text/javascript">
            function openReviewModal(pgTitle) {
                var modal = document.getElementById("reviewModalOverlay");
                var hf = document.getElementById("<%= hfPGName.ClientID %>");
                if (hf && pgTitle) {
                    hf.value = pgTitle;
                }
                if (modal) {
                    modal.classList.add("show");
                    document.body.style.overflow = "hidden";
                }
            }

            function closeReviewModal() {
                var modal = document.getElementById("reviewModalOverlay");
                if (modal) {
                    modal.classList.remove("show");
                    document.body.style.overflow = "";
                }
            }

            function closeReviewModalOnOutsideClick(e) {
                if (e.target && e.target.id === "reviewModalOverlay") {
                    closeReviewModal();
                }
            }

            function setRatingScore(score) {
                var hf = document.getElementById("<%= hfRating.ClientID %>");
                if (hf) {
                    hf.value = score;
                }
                var stars = document.querySelectorAll("#starRatingGroup i");
                stars.forEach(function (star, index) {
                    if (index < score) {
                        star.className = "bi bi-star-fill";
                    } else {
                        star.className = "bi bi-star";
                    }
                });
            }

            document.addEventListener("keydown", function (e) {
                if (e.key === "Escape") {
                    closeReviewModal();
                }
            });
        </script>
    </asp:Content>