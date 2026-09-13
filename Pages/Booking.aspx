<%@ Page Title="Booking" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Booking.aspx.cs" Inherits="pg_findar.Pages.Booking" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="../css/booking.css?v=2" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/booking.css?v=2") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="booking-page-container">
        <!-- Page Title -->
        <h1 class="booking-main-title">Booking</h1>

        <!-- Stepper Progress Bar -->
        <div class="booking-stepper">
            <!-- Step 1 -->
            <div class="step-item completed">
                <div class="step-circle"><i class="bi bi-check-lg"></i></div>
                <span class="step-label">Select PG</span>
            </div>

            <div class="step-line completed"></div>

            <!-- Step 2 -->
            <div class="step-item active">
                <div class="step-circle">2</div>
                <span class="step-label">Your Details</span>
            </div>

            <div class="step-line"></div>

            <!-- Step 3 -->
            <div class="step-item">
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

        <!-- 2-Column Booking Layout -->
        <div class="booking-layout">
            <!-- LEFT COLUMN: SELECTED PG & STAY DETAILS -->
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

                <!-- Stay Details Card -->
                <div class="booking-card">
                    <h3 class="section-heading"><i class="bi bi-calendar-check"></i> Stay Preferences</h3>
                    <!-- 2x2 Form Grid -->
                    <div class="form-grid">
                        <!-- Move-in Date -->
                        <div class="form-field">
                            <label for="txtMoveInDate">Move-in Date</label>
                            <div class="input-with-icon">
                                <input type="date" id="txtMoveInDate" class="form-input date-input" value="2024-05-20" onclick="if(this.showPicker) this.showPicker();" />
                                <i class="bi bi-calendar3"></i>
                            </div>
                        </div>

                        <!-- Room Type -->
                        <div class="form-field">
                            <label for="ddlRoomType">Room Type</label>
                            <div class="input-with-icon">
                                <select id="ddlRoomType" class="form-select">
                                    <option value="Single Occupancy" selected>Single Occupancy</option>
                                    <option value="Double Sharing">Double Sharing</option>
                                    <option value="Triple Sharing">Triple Sharing</option>
                                </select>
                                <i class="bi bi-chevron-down"></i>
                            </div>
                        </div>

                        <!-- Duration -->
                        <div class="form-field">
                            <label for="ddlDuration">Duration</label>
                            <div class="input-with-icon">
                                <select id="ddlDuration" class="form-select" onchange="updateRentEstimate();">
                                    <option value="1" selected>1 Month</option>
                                    <option value="3">3 Months</option>
                                    <option value="6">6 Months</option>
                                    <option value="12">12 Months</option>
                                </select>
                                <i class="bi bi-chevron-down"></i>
                            </div>
                        </div>

                        <!-- Total Rent Preview -->
                        <div class="form-field">
                            <label>Estimated Rent</label>
                            <div id="totalRentDisplay" class="readonly-display">&#8377;6,500</div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- RIGHT COLUMN: TENANT PERSONAL DETAILS & PROCEED ACTION -->
            <div class="booking-right-col">
                <div class="booking-card tenant-details-card">
                    <h3 class="section-heading"><i class="bi bi-person-bounding-box"></i> Tenant Information</h3>

                    <div class="tenant-form-fields">
                        <div class="form-field">
                            <label for="txtFullName">Full Name <span class="required-star">*</span></label>
                            <input type="text" id="txtFullName" class="form-input" placeholder="e.g. Rahul Sharma" value="Rahul Sharma" />
                        </div>

                        <div class="form-field">
                            <label for="txtPhone">Phone Number <span class="required-star">*</span></label>
                            <input type="tel" id="txtPhone" class="form-input" placeholder="e.g. +91 9876543210" value="+91 98765 43210" />
                        </div>

                        <div class="form-field">
                            <label for="txtEmail">Email Address <span class="required-star">*</span></label>
                            <input type="email" id="txtEmail" class="form-input" placeholder="e.g. rahul@example.com" value="rahul.sharma@example.com" />
                        </div>

                        <div class="form-field">
                            <label for="ddlGender">Gender</label>
                            <div class="input-with-icon">
                                <select id="ddlGender" class="form-select">
                                    <option value="Male" selected>Male</option>
                                    <option value="Female">Female</option>
                                    <option value="Other">Other</option>
                                </select>
                                <i class="bi bi-chevron-down"></i>
                            </div>
                        </div>
                    </div>

                    <div class="step-guide-box">
                        <i class="bi bi-info-circle"></i>
                        <span>Payment method & itemized summary are available on the next step.</span>
                    </div>

                    <button type="button" class="btn-proceed-pay" onclick="goToPaymentPage();">
                        <span>Proceed to Payment</span>
                        <i class="bi bi-arrow-right"></i>
                    </button>

                    <p class="secure-note">
                        <i class="bi bi-shield-check"></i>
                        <span>Safe & secure 256-bit encrypted booking</span>
                    </p>
                </div>
            </div>
        </div>
    </div>

    <script>
        var MONTHLY_RENT = 6500;

        function updateRentEstimate() {
            var durationSelect = document.getElementById('ddlDuration');
            var months = parseInt(durationSelect.value) || 1;
            var rentTotal = months * MONTHLY_RENT;
            document.getElementById('totalRentDisplay').innerHTML = '&#8377;' + rentTotal.toLocaleString('en-IN');
        }

        function goToPaymentPage() {
            var duration = document.getElementById('ddlDuration').value;
            var moveInDate = document.getElementById('txtMoveInDate').value;
            var roomType = document.getElementById('ddlRoomType').value;
            var fullName = document.getElementById('txtFullName').value;
            var phone = document.getElementById('txtPhone').value;

            // Store in sessionStorage for smooth handoff
            if (window.sessionStorage) {
                sessionStorage.setItem('pg_booking_duration', duration);
                sessionStorage.setItem('pg_booking_date', moveInDate);
                sessionStorage.setItem('pg_booking_room', roomType);
                sessionStorage.setItem('pg_booking_name', fullName);
                sessionStorage.setItem('pg_booking_phone', phone);
            }

            // Redirect to Payment.aspx
            location.href = 'Payment.aspx?duration=' + encodeURIComponent(duration);
        }
    </script>
</asp:Content>
