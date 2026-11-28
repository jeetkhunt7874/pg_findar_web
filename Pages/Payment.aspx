<%@ Page Title="Payment" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true"
    CodeBehind="Payment.aspx.cs" Inherits="pg_findar.Pages.Payment" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/booking.css?v=7") %>" />
</asp:Content>

    <asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
        <div class="booking-page-container">
            <!-- Page Title -->
            <h1 class="booking-main-title">Payment</h1>

            <!-- Stepper Progress Bar (Step 3 Active) -->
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
                <div class="step-item active">
                    <div class="step-circle">3</div>
                    <span class="step-label">Payment</span>
                </div>

                <div class="step-line"></div>

                <!-- Step 4 -->
                <div class="step-item">
                    <div class="step-circle">4</div>
                    <span class="step-label">Confirm</span>
                </div>
            </div>

            <!-- 2-Column Payment Layout -->
            <div class="booking-layout">
                <!-- LEFT COLUMN: SELECTED PG & PAYMENT METHOD -->
                <div class="booking-left-col">
                    <!-- Selected PG Card -->
                    <div class="booking-card">
                        <h3 class="selected-pg-title">Selected PG</h3>
                        <div class="selected-pg-mini">
                            <div class="selected-pg-thumb">
                                <img src="<%= ResolveUrl(SelectedPGImage) %>" alt="<%= HttpUtility.HtmlEncode(CurrentBooking.PGName) %>" />
                            </div>
                            <div class="selected-pg-info">
                                <h4 class="selected-pg-name"><%= HttpUtility.HtmlEncode(CurrentBooking.PGName) %></h4>
                                <p class="selected-pg-loc"><i class="bi bi-geo-alt"></i> <%= HttpUtility.HtmlEncode(CurrentBooking.PGLocation) %></p>
                                <div class="selected-pg-price">&#8377;<%= CurrentBooking.MonthlyRent.ToString("N0") %> <span>/month</span></div>
                            </div>
                        </div>
                    </div>

                    <!-- Shifted Payment Method Card -->
                    <div class="booking-card">
                        <h3 class="payment-section-title">Payment Method</h3>
                        <label class="payment-method-pill">
                            <input type="radio" name="paymentMethod" value="cod" checked="checked" />
                            <i class="bi bi-cash-stack"></i>
                            <span>COD</span>
                        </label>
                    </div>

                    <!-- Back Navigation Action -->
                    <div>
                        <button type="button" class="btn-back-step" onclick="location.href='<%= ResolveUrl("~/Pages/Booking.aspx?id=" + CurrentBooking.PGId) %>';">
                            <i class="bi bi-arrow-left"></i>
                            <span>Back to Your Details</span>
                        </button>
                    </div>
                </div>

                <!-- RIGHT COLUMN: SHIFTED PAYMENT SUMMARY CARD -->
                <div class="booking-right-col">
                    <div class="booking-card payment-summary-card">
                        <h3 class="summary-title">Payment Summary</h3>

                        <div class="summary-list">
                            <div class="summary-row">
                                <asp:Label ID="lblRentLabel" runat="server" Text="Rent (1 Month)" />
                                <asp:Label ID="lblRentAmount" runat="server" Text="&#8377;6,500" />
                            </div>
                            <div class="summary-row">
                                <span>Security Deposit</span>
                                <asp:Label ID="lblDepositAmount" runat="server" Text="&#8377;5,000" />
                            </div>
                            <div class="summary-row">
                                <span>Documentation Fee</span>
                                <asp:Label ID="lblDocFee" runat="server" Text="&#8377;500" />
                            </div>
                        </div>

                        <div class="summary-divider"></div>

                        <div class="summary-total-row">
                            <span>Total Amount</span>
                            <asp:Label ID="lblTotalAmount" runat="server" CssClass="total-amount" Text="&#8377;12,000" />
                        </div>

                        <div class="deposit-alert-box">
                            <i class="bi bi-info-circle"></i>
                            <p>Security deposit is 100% refundable at the end of the stay duration.</p>
                        </div>

                        <asp:LinkButton ID="btnConfirmPayment" runat="server" CssClass="btn-proceed-pay" OnClick="btnConfirmPayment_Click">
                            <i class="bi bi-shield-check"></i>
                            <span>Confirm &amp; Place Booking</span>
                        </asp:LinkButton>

                        <p class="secure-note">
                            <i class="bi bi-lock-fill"></i>
                            <span>Your booking is 100% secure</span>
                        </p>
                    </div>
                </div>
            </div>
        </div>
    </asp:Content>