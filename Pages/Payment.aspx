<%@ Page Title="Payment" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true"
    CodeBehind="Payment.aspx.cs" Inherits="pg_findar.Pages.Payment" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="../css/booking.css?v=2" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/booking.css?v=2") %>" />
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
                                <img src="<%= ResolveUrl("~/images/Green Nest PG.png") %>" alt="Green Nest PG" />
                            </div>
                            <div class="selected-pg-info">
                                <h4 class="selected-pg-name">Green Nest PG</h4>
                                <p class="selected-pg-loc"><i class="bi bi-geo-alt"></i> Rajkot, Gujarat</p>
                                <div class="selected-pg-price">&#8377;6,500 <span>/month</span></div>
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
                        <button type="button" class="btn-back-step" onclick="location.href='Booking.aspx';">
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
                                <span id="summaryRentLabel">Rent (1 Month)</span>
                                <span id="summaryRentAmount">&#8377;6,500</span>
                            </div>
                            <div class="summary-row">
                                <span>Security Deposit</span>
                                <span>&#8377;5,000</span>
                            </div>
                            <div class="summary-row">
                                <span>Documentation Fee</span>
                                <span>&#8377;500</span>
                            </div>
                        </div>

                        <div class="summary-divider"></div>

                        <div class="summary-total-row">
                            <span>Total Amount</span>
                            <span id="summaryTotalAmount" class="total-amount">&#8377;12,000</span>
                        </div>

                        <div class="deposit-alert-box">
                            <i class="bi bi-info-circle"></i>
                            <p>Security deposit is 100% refundable at the end of the stay duration.</p>
                        </div>

                        <button type="button" class="btn-proceed-pay" onclick="confirmPayment();">
                            <i class="bi bi-shield-check"></i>
                            <span>Proceed to Payment</span>
                        </button>

                        <p class="secure-note">
                            <i class="bi bi-lock-fill"></i>
                            <span>Your booking is 100% secure</span>
                        </p>
                    </div>
                </div>
            </div>
        </div>

        <script>
            var MONTHLY_RENT = 6500;
            var DEPOSIT = 5000;
            var DOC_FEE = 500;

            function initPaymentSummary() {
                var urlParams = new URLSearchParams(window.location.search);
                var duration = parseInt(urlParams.get('duration'));

                if (!duration && window.sessionStorage) {
                    duration = parseInt(sessionStorage.getItem('pg_booking_duration'));
                }

                if (!duration || isNaN(duration)) {
                    duration = 1;
                }

                var rentTotal = duration * MONTHLY_RENT;
                var grandTotal = rentTotal + DEPOSIT + DOC_FEE;

                var rentLabelText = 'Rent (' + duration + (duration === 1 ? ' Month)' : ' Months)');
                document.getElementById('summaryRentLabel').innerText = rentLabelText;
                document.getElementById('summaryRentAmount').innerHTML = '&#8377;' + rentTotal.toLocaleString('en-IN');
                document.getElementById('summaryTotalAmount').innerHTML = '&#8377;' + grandTotal.toLocaleString('en-IN');
            }

            function confirmPayment() {
                var btn = document.querySelector('.btn-proceed-pay');
                if (btn) {
                    btn.innerHTML = '<i class="bi bi-hourglass-split"></i> Processing...';
                    btn.style.opacity = '0.85';
                    setTimeout(function () {
                        var urlParams = new URLSearchParams(window.location.search);
                        var duration = urlParams.get('duration') || '1';
                        location.href = 'Confirmation.aspx?duration=' + encodeURIComponent(duration);
                    }, 400);
                }
            }

            window.addEventListener('DOMContentLoaded', initPaymentSummary);
        </script>
    </asp:Content>