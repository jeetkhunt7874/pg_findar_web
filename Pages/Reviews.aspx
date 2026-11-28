<%@ Page Title="My Reviews - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeBehind="Reviews.aspx.cs" Inherits="pg_findar.Pages.Reviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- user-panel.css handles all styling -->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">

    <!-- TOP HEADER -->
    <div class="reviews-top-header">
        <h1>My Reviews</h1>
        <p>Manage your feedback and ratings for properties you've stayed in.</p>
    </div>

    <!-- Status Message (Alert Box) -->
    <asp:Label ID="lblReviewStatus" runat="server" Visible="false" CssClass="alert-box alert-success" style="margin-bottom: 20px; display: block;"></asp:Label>

    <!-- Empty State (shown when user has no reviews) -->
    <asp:Label ID="lblNoReviews" runat="server" Visible="false"
        style="display:block; text-align:center; padding:60px 20px; color:#6b7280; font-size:18px;">
        <i class="bi bi-chat-square-text" style="font-size:48px; display:block; margin-bottom:16px;"></i>
        You haven't written any reviews yet.<br />
        <a href="<%= ResolveUrl("~/Pages/MyBookings.aspx") %>" style="color:#2dd4bf; text-decoration:none; font-weight:600; display:inline-block; margin-top:10px;">
            Go to My Bookings
        </a> to review a PG!
    </asp:Label>

    <!-- REVIEWS LIST — Repeater loads dynamic data from database -->
    <div class="reviews-list">
        <asp:Repeater ID="rptReviews" runat="server" OnItemCommand="rptReviews_ItemCommand">
            <ItemTemplate>

                <div class="review-card">
                    <!-- PG Image -->
                    <div class="review-card-media">
                        <img src='<%# GetPGImage(Eval("PGName"), Eval("ImageUrl")) %>'
                             alt='<%#: Eval("PGName") %>'
                             onerror="this.onerror=null;this.src='<%= ResolveUrl("~/images/Green Nest PG.png") %>'" />
                    </div>

                    <!-- Review Card Body -->
                    <div class="review-card-body">
                        <div>
                            <div class="review-card-header">
                                <div class="review-title-group">
                                    <h3 class="review-pg-title"><%#: Eval("PGName") %></h3>
                                    <span class="review-rating-badge">
                                        <i class="bi bi-star-fill"></i>
                                        <%# string.Format("{0:0.0}", Eval("Rating")) %>
                                    </span>
                                </div>
                                <span class="review-date"><%# FormatDate(Eval("ReviewDate")) %></span>
                            </div>

                            <p class="review-comment">
                                "<%#: Eval("ReviewComment") %>"
                            </p>
                        </div>

                        <!-- Card Bottom: Actions -->
                        <div class="review-card-bottom">
                            <hr class="review-divider" />
                            <div class="review-actions">

                                <!-- Edit Button: Opens Edit Review Modal -->
                                <a href="javascript:void(0);" class="btn-review-edit"
                                   data-reviewid='<%# Eval("ReviewId") %>'
                                   data-pgname='<%#: Eval("PGName") %>'
                                   data-rating='<%# Eval("Rating") %>'
                                   data-comment='<%#: Eval("ReviewComment") %>'
                                   onclick="openEditModalFromButton(this);">
                                    <i class="bi bi-pencil-square"></i> Edit
                                </a>

                                <!-- Delete Button: Deletes permanently from database -->
                                <asp:LinkButton ID="btnDelete" runat="server"
                                    CommandName="DeleteReview"
                                    CommandArgument='<%# Eval("ReviewId") %>'
                                    CssClass="btn-review-delete"
                                    OnClientClick="return confirmUserAction(this, 'Are you sure you want to permanently delete this review?', 'Yes, Delete');">
                                    <i class="bi bi-trash3"></i> Delete
                                </asp:LinkButton>

                            </div>
                        </div>
                    </div>
                </div>

            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- =====================================================
         EDIT REVIEW MODAL POPUP
         ===================================================== -->
    <div id="editReviewModalOverlay" class="review-modal-backdrop" onclick="closeEditModalOnOutsideClick(event);">
        <div class="review-modal-card" onclick="event.stopPropagation();">
            <div class="review-modal-header">
                <h3 class="review-modal-title">Edit Review</h3>
                <button type="button" class="btn-modal-close" onclick="closeEditModal();" title="Close">
                    <i class="bi bi-x-lg"></i>
                </button>
            </div>

            <div class="review-modal-body">
                <!-- Hidden Fields to store which review is being edited -->
                <asp:HiddenField ID="hfEditReviewId" runat="server" Value="0" />
                <asp:HiddenField ID="hfEditRating" runat="server" Value="5" />

                <!-- PG Name display -->
                <label class="review-field-label">PG Accommodation</label>
                <div style="font-size:16px; font-weight:700; margin-bottom:16px;" id="lblEditPGName">
                    Green Nest PG
                </div>

                <!-- Star Rating Selector -->
                <label class="review-field-label">Your Rating</label>
                <div class="star-rating-select" id="editStarRatingGroup">
                    <i class="bi bi-star-fill" data-score="1" onclick="setEditRatingScore(1);"></i>
                    <i class="bi bi-star-fill" data-score="2" onclick="setEditRatingScore(2);"></i>
                    <i class="bi bi-star-fill" data-score="3" onclick="setEditRatingScore(3);"></i>
                    <i class="bi bi-star-fill" data-score="4" onclick="setEditRatingScore(4);"></i>
                    <i class="bi bi-star-fill" data-score="5" onclick="setEditRatingScore(5);"></i>
                </div>

                <!-- Review Comment Textbox -->
                <label class="review-field-label" style="margin-top: 18px;">Your Review</label>
                <asp:TextBox ID="txtEditComment" runat="server" TextMode="MultiLine" Rows="5"
                    CssClass="review-textarea" placeholder="Update your experience living here..."></asp:TextBox>
            </div>

            <div class="review-modal-footer">
                <button type="button" class="btn-review-cancel" onclick="closeEditModal();">Cancel</button>
                <asp:Button ID="btnSaveEditReview" runat="server" Text="Save Changes"
                    CssClass="btn-review-submit" OnClick="btnSaveEditReview_Click" />
            </div>
        </div>
    </div>

    <!-- Client-Side JavaScript for Edit Modal & Star Rating -->
    <script type="text/javascript">

        function openEditModalFromButton(btn) {
            if (!btn) return;
            openEditModal(
                btn.getAttribute('data-reviewid') || 0,
                btn.getAttribute('data-pgname') || '',
                parseInt(btn.getAttribute('data-rating') || '5', 10) || 5,
                btn.getAttribute('data-comment') || ''
            );
        }

        // Open Edit Modal with existing review data
        function openEditModal(reviewId, pgName, rating, comment) {
            document.getElementById('<%= hfEditReviewId.ClientID %>').value = reviewId;
            document.getElementById('lblEditPGName').innerText = pgName;
            document.getElementById('<%= txtEditComment.ClientID %>').value = comment;

            // Set star rating
            setEditRatingScore(rating);

            // Show modal
            var modal = document.getElementById("editReviewModalOverlay");
            if (modal) {
                modal.classList.add("show");
                document.body.style.overflow = "hidden";
            }
        }

        function closeEditModal() {
            var modal = document.getElementById("editReviewModalOverlay");
            if (modal) {
                modal.classList.remove("show");
                document.body.style.overflow = "";
            }
        }

        function closeEditModalOnOutsideClick(e) {
            if (e.target && e.target.id === "editReviewModalOverlay") {
                closeEditModal();
            }
        }

        // Set star rating score (1 to 5)
        function setEditRatingScore(score) {
            document.getElementById('<%= hfEditRating.ClientID %>').value = score;

            var stars = document.querySelectorAll("#editStarRatingGroup i");
            stars.forEach(function (star, index) {
                if (index < score) {
                    star.className = "bi bi-star-fill";
                } else {
                    star.className = "bi bi-star";
                }
            });
        }

        // Close on Escape key
        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape") closeEditModal();
        });

    </script>

</asp:Content>
