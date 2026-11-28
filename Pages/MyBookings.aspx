<%@ Page Title="My Bookings - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeBehind="MyBookings.aspx.cs" Inherits="pg_findar.Pages.MyBookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- No extra CSS needed — user-panel.css covers all styles -->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">

    <!-- TOP HEADER -->
    <div class="bookings-top-header">
        <h1>My Bookings</h1>
        <p>View and manage all your PG bookings.</p>
    </div>

    <!-- Hidden fields used by Review Modal to know which PG and booking -->
    <asp:HiddenField ID="hfPGId"      runat="server" Value="0" />
    <asp:HiddenField ID="hfPGName"    runat="server" Value="" />
    <asp:HiddenField ID="hfRating"    runat="server" Value="4" />
    <asp:HiddenField ID="hfBookingId" runat="server" Value="0" />

    <!-- MESSAGE LABEL (shown when no bookings found) -->
    <asp:Label ID="lblNoBookings" runat="server" Visible="false"
        style="display:block; text-align:center; padding:60px 20px; color:#6b7280; font-size:18px;">
        <i class="bi bi-calendar-x" style="font-size:48px; display:block; margin-bottom:16px;"></i>
        You have no bookings yet. <a href="<%= ResolveUrl("~/Pages/PGs.aspx") %>" style="color:#164e4b;">Explore PGs</a>
    </asp:Label>

    <!-- BOOKINGS LIST — Repeater loads real data from database -->
    <div class="bookings-list">
        <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="rptBookings_ItemCommand">
            <ItemTemplate>

                <div class="booking-card">
                    <!-- PG IMAGE -->
                    <div class="booking-card-media">
                        <img src='<%# GetPGImage(Eval("PGName"), Eval("ImageUrl")) %>'
                             alt='<%#: Eval("PGName") %>'
                             onerror="this.onerror=null;this.src='<%= ResolveUrl("~/images/Green Nest PG.png") %>'" />
                    </div>

                    <!-- CARD BODY -->
                    <div class="booking-card-body">
                        <div class="booking-card-header">
                            <div>
                                <!-- PG Name and Location -->
                                <h3 class="pg-title"><%#: Eval("PGName") %></h3>
                                <p class="pg-location">
                                    <i class="bi bi-geo-alt"></i>
                                    <%#: Eval("DisplayLocation") %>
                                </p>
                                <!-- Booking Reference -->
                                <p class="booking-ref-line">
                                    Ref: <strong><%#: Eval("BookingReference") %></strong>
                                </p>
                            </div>
                            <div>
                                <!-- STATUS BADGE: green=Confirmed, yellow=Pending, red=Cancelled -->
                                <span class='<%# GetStatusBadgeClass(Eval("BookingStatus").ToString()) %>'>
                                    <span class="status-dot"></span>
                                    <%#: Eval("BookingStatus").ToString().ToUpper() %>
                                </span>
                            </div>
                        </div>

                        <div class="booking-divider"></div>

                        <!-- BOOKING DETAILS GRID -->
                        <div class="booking-details-grid">
                            <div class="detail-col">
                                <span class="detail-label">Move-in Date</span>
                                <strong class="detail-value"><%# FormatDate(Eval("MoveInDate")) %></strong>
                            </div>
                            <div class="detail-col">
                                <span class="detail-label">Duration</span>
                                <strong class="detail-value"><%# Eval("DurationMonths") %> Month(s)</strong>
                            </div>
                            <div class="detail-col">
                                <span class="detail-label">Rent</span>
                                <strong class="detail-value">&#8377;<%# string.Format("{0:N0}", Eval("MonthlyRent")) %><span class="unit">/month</span></strong>
                            </div>
                            <div class="detail-col">
                                <span class="detail-label">Total Paid</span>
                                <strong class="detail-value">&#8377;<%# string.Format("{0:N0}", Eval("TotalAmount")) %></strong>
                            </div>
                        </div>

                        <!-- ACTION BUTTONS -->
                        <div class="booking-actions">

                            <%-- VIEW DETAILS button → goes to PGDetails page for this PG --%>
                            <asp:LinkButton ID="btnViewDetails" runat="server"
                                CommandName="ViewDetails"
                                CommandArgument='<%# Eval("PGId") %>'
                                CssClass="btn-action-primary">
                                <i class="bi bi-eye"></i> View Details
                            </asp:LinkButton>

                            <%-- REVIEW button — only show if booking is Confirmed --%>
                            <asp:Panel ID="pnlReview" runat="server"
                                Visible='<%# Eval("BookingStatus").ToString() == "Confirmed" %>'
                                style="display:inline-block;">
                                <button type="button" class="btn-action-review"
                                    data-pgid='<%# Eval("PGId") %>'
                                    data-pgname='<%#: Eval("PGName") %>'
                                    data-bookingid='<%# Eval("BookingId") %>'
                                    onclick="openReviewModalFromButton(this);">
                                    <i class="bi bi-star"></i> Review
                                </button>
                            </asp:Panel>

                            <%-- CANCEL button — only show if status is NOT Cancelled --%>
                            <asp:Panel ID="pnlCancel" runat="server"
                                Visible='<%# Eval("BookingStatus").ToString() != "Cancelled" %>'
                                style="display:inline-block;">
                                <asp:LinkButton ID="btnCancelBooking" runat="server"
                                    CommandName="Cancel"
                                    CommandArgument='<%# Eval("BookingId") %>'
                                    CssClass="btn-action-cancel"
                                    OnClientClick="return confirmUserAction(this, 'Are you sure you want to cancel this booking? This cannot be undone.', 'Yes, Cancel');">
                                    <i class="bi bi-x-circle"></i> Cancel Booking
                                </asp:LinkButton>
                            </asp:Panel>

                        </div>
                    </div>
                </div>

            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- EXPLORE MORE SECTION -->
    <div class="explore-more-section">
        <div class="explore-icon-circle">
            <i class="bi bi-search"></i>
        </div>
        <h2 class="explore-title">Looking for more?</h2>
        <p class="explore-desc">
            Explore other high-quality PGs in your preferred locations with premium amenities and secure environments.
        </p>
        <a href="<%= ResolveUrl("~/Pages/PGs.aspx") %>" class="btn-explore-pgs">Explore Available PGs</a>
    </div>

    <!-- =====================================================
         WRITE A REVIEW MODAL POPUP
         ===================================================== -->
    <div id="reviewModalOverlay" class="review-modal-backdrop" onclick="closeReviewModalOnOutsideClick(event);">
        <div class="review-modal-card" onclick="event.stopPropagation();">
            <div class="review-modal-header">
                <h3 class="review-modal-title">Write a Review</h3>
                <button type="button" class="btn-modal-close" onclick="closeReviewModal();" title="Close">
                    <i class="bi bi-x-lg"></i>
                </button>
            </div>

            <div class="review-modal-body">
                <label class="review-field-label">Overall Rating</label>
                <div class="star-rating-select" id="starRatingGroup">
                    <i class="bi bi-star-fill" data-score="1" onclick="setRatingScore(1);"></i>
                    <i class="bi bi-star-fill" data-score="2" onclick="setRatingScore(2);"></i>
                    <i class="bi bi-star-fill" data-score="3" onclick="setRatingScore(3);"></i>
                    <i class="bi bi-star-fill" data-score="4" onclick="setRatingScore(4);"></i>
                    <i class="bi bi-star"      data-score="5" onclick="setRatingScore(5);"></i>
                </div>

                <label class="review-field-label" style="margin-top: 18px;">Your Review</label>
                <asp:TextBox ID="txtReviewContent" runat="server" TextMode="MultiLine" Rows="5"
                    CssClass="review-textarea" placeholder="Share your experience living here..."></asp:TextBox>
            </div>

            <div class="review-modal-footer">
                <button type="button" class="btn-review-cancel" onclick="closeReviewModal();">Cancel</button>
                <asp:Button ID="btnSubmitReview" runat="server" Text="Submit Review"
                    CssClass="btn-review-submit" OnClick="btnSubmitReview_Click" />
            </div>
        </div>
    </div>

    <script type="text/javascript">

        function openReviewModalFromButton(btn) {
            if (!btn) return;
            openReviewModal(
                btn.getAttribute('data-pgid') || 0,
                btn.getAttribute('data-pgname') || '',
                btn.getAttribute('data-bookingid') || 0
            );
        }

        // -------------------------------------------------------
        // Open review modal — sets the hidden fields with PG info
        // -------------------------------------------------------
        function openReviewModal(pgId, pgName, bookingId) {
            // Set hidden fields so the server knows which PG and booking to review
            document.getElementById('<%= hfPGId.ClientID %>').value = pgId;
            document.getElementById('<%= hfPGName.ClientID %>').value = pgName;
            document.getElementById('<%= hfBookingId.ClientID %>').value = bookingId;

            var txtReview = document.getElementById('<%= txtReviewContent.ClientID %>');
            if (txtReview) txtReview.value = "";
            setRatingScore(4);

            // Show the modal
            var modal = document.getElementById("reviewModalOverlay");
            if (modal) {
                var titleEl = modal.querySelector(".review-modal-title");
                if (titleEl && pgName) titleEl.textContent = "Review " + pgName;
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

        // -------------------------------------------------------
        // Star rating selector
        // -------------------------------------------------------
        function setRatingScore(score) {
            // Save rating score into hidden field
            document.getElementById('<%= hfRating.ClientID %>').value = score;

            // Update star icons — filled up to selected score
            var stars = document.querySelectorAll("#starRatingGroup i");
            stars.forEach(function (star, index) {
                star.className = (index < score) ? "bi bi-star-fill" : "bi bi-star";
            });
        }

        // Close modal on Escape key
        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape") closeReviewModal();
        });

    </script>

</asp:Content>
