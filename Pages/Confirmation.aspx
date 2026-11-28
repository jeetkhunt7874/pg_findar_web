<%@ Page Title="Booking Confirmed" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true"
    CodeBehind="Confirmation.aspx.cs" Inherits="pg_findar.Pages.Confirmation" %>

    <asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
        <link rel="stylesheet" href="<%= ResolveUrl("~/css/booking.css?v=7") %>" />
    </asp:Content>

    <asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
        <div class="booking-page-container">
            <!-- Stepper Progress Bar (Step 4 Complete) -->
            <div class="booking-stepper">
                <!-- Step 1 -->
                <div class="step-item completed">
                    <div class="step-circle"><i class="bi bi-check-lg"></i></div>
                    <span class="step-label">Select PG</span>
                </div>

                <div class="step-line completed"></div>

                <!-- Step 2 -->
                <div class="step-item completed">
                    <div class="step-circle"><i class="bi bi-check-lg"></i></div>
                    <span class="step-label">Your Details</span>
                </div>

                <div class="step-line completed"></div>

                <!-- Step 3 -->
                <div class="step-item completed">
                    <div class="step-circle"><i class="bi bi-check-lg"></i></div>
                    <span class="step-label">Payment</span>
                </div>

                <div class="step-line completed"></div>

                <!-- Step 4 -->
                <div class="step-item active completed">
                    <div class="step-circle"><i class="bi bi-check-lg"></i></div>
                    <span class="step-label">Confirm</span>
                </div>
            </div>

            <!-- Confirmation Content Card -->
            <div class="confirmation-wrapper">
                <div class="booking-card confirmation-card">
                    <div class="success-icon-badge">
                        <i class="bi bi-check2-circle"></i>
                    </div>
                    <h1 class="confirmation-heading">Booking Confirmed!</h1>
                    <p class="confirmation-subtext">
                        <asp:Literal ID="litConfirmationSubtext" runat="server">
                            Your reservation for <strong>Green Nest PG</strong> has been successfully booked with
                            <strong>Cash on Delivery (COD)</strong>.
                        </asp:Literal>
                    </p>

                    <div class="confirmation-info-box">
                        <div class="modal-info-row">
                            <span>Booking Reference</span>
                            <strong class="booking-id-tag">
                                <asp:Label ID="lblBookingRef" runat="server" Text="#PGF-2026-8942" />
                            </strong>
                        </div>
                        <div class="modal-info-row">
                            <span>Selected PG</span>
                            <strong>
                                <asp:Label ID="lblPGName" runat="server" Text="Green Nest PG, Rajkot" />
                            </strong>
                        </div>
                        <div class="modal-info-row">
                            <span>Move-in Date</span>
                            <strong>
                                <asp:Label ID="lblMoveInDate" runat="server" Text="20 May 2026" />
                            </strong>
                        </div>
                        <div class="modal-info-row">
                            <span>Duration</span>
                            <strong>
                                <asp:Label ID="lblDuration" runat="server" Text="1 Month" />
                            </strong>
                        </div>
                        <div class="modal-info-row">
                            <span>Payment Mode</span>
                            <strong>
                                <asp:Label ID="lblPaymentMode" runat="server" Text="Cash on Delivery (COD)" />
                            </strong>
                        </div>
                        <div class="modal-info-row highlight-row">
                            <span>Total Payable at Check-in</span>
                            <strong class="highlight-total">
                                <asp:Label ID="lblPayableAmount" runat="server" Text="&#8377;12,000" />
                            </strong>
                        </div>
                    </div>

                    <div class="confirmation-actions">
                        <button type="button" class="btn-proceed-pay" onclick="window.location.href='<%= ResolveUrl("~/Default.aspx") %>';">
                            <i class="bi bi-house-door"></i>
                            <span>Go to Home</span>
                        </button>
                        <button type="button" class="btn-secondary-link" onclick="window.location.href='<%= ResolveUrl("~/Pages/MyBookings.aspx") %>';">
                            <i class="bi bi-calendar2-check"></i>
                            <span>View My Bookings</span>
                        </button>
                        <button type="button" class="btn-secondary-link" onclick="window.location.href='<%= ResolveUrl("~/Pages/PGs.aspx") %>';">
                            <i class="bi bi-search"></i>
                            <span>Explore More PGs</span>
                        </button>
                    </div>
                </div>
            </div>
        </div>
    </asp:Content>