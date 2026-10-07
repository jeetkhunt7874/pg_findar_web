<%@ Page Title="My Reviews - PG Finder" Language="C#" MasterPageFile="~/MasterPages/User.Master" AutoEventWireup="true" CodeBehind="Reviews.aspx.cs" Inherits="pg_findar.Pages.Reviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/reviews.css?v=1") %>" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="UserContent" runat="server">
    <!-- TOP HEADER -->
    <div class="reviews-top-header">
        <h1>My Reviews</h1>
        <p>Manage your feedback and ratings for properties you've stayed in.</p>
    </div>

    <!-- Status Message (for Edit / Delete feedback) -->
    <asp:Label ID="lblReviewStatus" runat="server" Visible="false" CssClass="alert-box alert-success" style="margin-bottom: 20px;"></asp:Label>

    <!-- REVIEWS LIST -->
    <div class="reviews-list">

        <!-- REVIEW CARD 1: GREEN NEST PG -->
        <asp:Panel ID="pnlReview1" runat="server" CssClass="review-card">
            <div class="review-card-media">
                <img src="<%= ResolveUrl("~/images/Green Nest PG.png") %>" alt="Green Nest PG" />
            </div>
            <div class="review-card-body">
                <div>
                    <div class="review-card-header">
                        <div class="review-title-group">
                            <h3 class="review-pg-title">Green Nest PG</h3>
                            <span class="review-rating-badge"><i class="bi bi-star-fill"></i> 4.5</span>
                        </div>
                        <span class="review-date">Oct 12, 2023</span>
                    </div>

                    <p class="review-comment">
                        "Excellent stay! The facilities were top-notch and the community was very welcoming. The high-speed WiFi and regular cleaning services made my professional life so much easier."
                    </p>
                </div>

                <div class="review-card-bottom">
                    <hr class="review-divider" />
                    <div class="review-actions">
                        <a href="javascript:void(0);" class="btn-review-edit" onclick="alert('Edit Review feature: Green Nest PG');">Edit</a>
                        <asp:LinkButton ID="btnDeleteReview1" runat="server" CssClass="btn-review-delete" OnClick="btnDeleteReview1_Click" OnClientClick="return confirm('Are you sure you want to delete this review?');">Delete</asp:LinkButton>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- REVIEW CARD 2: URBAN HEIGHTS -->
        <asp:Panel ID="pnlReview2" runat="server" CssClass="review-card">
            <div class="review-card-media">
                <img src="<%= ResolveUrl("~/images/pg-dining.jpg") %>" alt="Urban Heights" />
            </div>
            <div class="review-card-body">
                <div>
                    <div class="review-card-header">
                        <div class="review-title-group">
                            <h3 class="review-pg-title">Urban Heights</h3>
                            <span class="review-rating-badge"><i class="bi bi-star-fill"></i> 5.0</span>
                        </div>
                        <span class="review-date">Aug 05, 2023</span>
                    </div>

                    <p class="review-comment">
                        "Absolutely loved the organic warmth of the decor and the quiet environment. Perfect for focused study sessions. The management is incredibly responsive."
                    </p>
                </div>

                <div class="review-card-bottom">
                    <hr class="review-divider" />
                    <div class="review-actions">
                        <a href="javascript:void(0);" class="btn-review-edit" onclick="alert('Edit Review feature: Urban Heights');">Edit</a>
                        <asp:LinkButton ID="btnDeleteReview2" runat="server" CssClass="btn-review-delete" OnClick="btnDeleteReview2_Click" OnClientClick="return confirm('Are you sure you want to delete this review?');">Delete</asp:LinkButton>
                    </div>
                </div>
            </div>
        </asp:Panel>

    </div>
</asp:Content>
