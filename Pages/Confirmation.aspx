<%@ Page Title="Booking Confirmed" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Confirmation.aspx.cs" Inherits="pg_findar.Pages.Confirmation" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="../css/booking.css?v=3" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/booking.css?v=3") %>" />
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
                    Your reservation for <strong>Green Nest PG</strong> has been successfully booked with <strong>Cash on Delivery (COD)</strong>.
                </p>

                <div class="confirmation-info-box">
                    <div class="modal-info-row">
                        <span>Booking Reference</span>
                        <strong class="booking-id-tag">#PGF-2024-8942</strong>
                    </div>
                    <div class="modal-info-row">
                        <span>Selected PG</span>
                        <strong>Green Nest PG, Rajkot</strong>
                    </div>
                    <div class="modal-info-row">
                        <span>Move-in Date</span>
                        <strong id="confirmMoveInDate">20 May 2024</strong>
                    </div>
                    <div class="modal-info-row">
                        <span>Duration</span>
                        <strong id="confirmDuration">1 Month</strong>
                    </div>
                    <div class="modal-info-row">
                        <span>Payment Mode</span>
                        <strong>Cash on Delivery (COD)</strong>
                    </div>
                    <div class="modal-info-row highlight-row">
                        <span>Total Payable at Check-in</span>
                        <strong id="confirmPayableAmount" class="highlight-total">&#8377;12,000</strong>
                    </div>
                </div>

                <div class="confirmation-actions">
                    <button type="button" class="btn-proceed-pay" onclick="location.href='<%= ResolveUrl("~/Default.aspx") %>';">
                        <i class="bi bi-house-door"></i>
                        <span>Go to Home</span>
                    </button>
                    <button type="button" class="btn-secondary-link" onclick="location.href='<%= ResolveUrl("~/Pages/PGs.aspx") %>';">
                        <i class="bi bi-search"></i>
                        <span>Explore More PGs</span>
                    </button>
                </div>
            </div>
        </div>
    </div>

    <script>
        var MONTHLY_RENT = 6500;
        var DEPOSIT = 5000;
        var DOC_FEE = 500;

        function loadConfirmationDetails() {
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

            document.getElementById('confirmDuration').innerText = duration + (duration === 1 ? ' Month' : ' Months');
            document.getElementById('confirmPayableAmount').innerHTML = '&#8377;' + grandTotal.toLocaleString('en-IN');

            if (window.sessionStorage) {
                var date = sessionStorage.getItem('pg_booking_date');
                if (date) {
                    document.getElementById('confirmMoveInDate').innerText = date;
                }
            }
        }

        window.addEventListener('DOMContentLoaded', loadConfirmationDetails);
    </script>
</asp:Content>
