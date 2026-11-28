<%@ Page Title="Booking" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Booking.aspx.cs" Inherits="pg_findar.Pages.Booking" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/booking.css?v=7") %>" />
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
                            <img src="<%= ResolveUrl(SelectedPGImage) %>" alt="<%= HttpUtility.HtmlEncode(SelectedPGName) %>" />
                        </div>
                        <div class="selected-pg-info">
                            <h4 class="selected-pg-name"><%= HttpUtility.HtmlEncode(SelectedPGName) %></h4>
                            <p class="selected-pg-loc"><i class="bi bi-geo-alt"></i> <%= HttpUtility.HtmlEncode(SelectedPGLocation) %></p>
                            <div class="selected-pg-price"><%= HttpUtility.HtmlEncode(SelectedPGRent) %> <span>/month</span></div>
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
                            <label for="<%= txtMoveInDate.ClientID %>">Move-in Date</label>
                            <div class="input-with-icon">
                                <asp:TextBox ID="txtMoveInDate" runat="server" TextMode="Date" CssClass="form-input date-input" />
                                <i class="bi bi-calendar3"></i>
                            </div>
                        </div>

                        <!-- Room Type -->
                        <div class="form-field">
                            <label for="<%= ddlRoomType.ClientID %>">Room Type</label>
                            <div class="input-with-icon">
                                <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-select" onchange="updateRentEstimate();">
                                    <asp:ListItem Value="Single Occupancy" Selected="True">Single Occupancy</asp:ListItem>
                                    <asp:ListItem Value="Double Sharing">Double Sharing</asp:ListItem>
                                    <asp:ListItem Value="Triple Sharing">Triple Sharing</asp:ListItem>
                                </asp:DropDownList>
                                <i class="bi bi-chevron-down"></i>
                            </div>
                        </div>

                        <!-- Duration -->
                        <div class="form-field">
                            <label for="<%= ddlDuration.ClientID %>">Duration</label>
                            <div class="input-with-icon">
                                <asp:DropDownList ID="ddlDuration" runat="server" CssClass="form-select" onchange="updateRentEstimate();">
                                    <asp:ListItem Value="1" Selected="True">1 Month</asp:ListItem>
                                    <asp:ListItem Value="3">3 Months</asp:ListItem>
                                    <asp:ListItem Value="6">6 Months</asp:ListItem>
                                    <asp:ListItem Value="12">12 Months</asp:ListItem>
                                </asp:DropDownList>
                                <i class="bi bi-chevron-down"></i>
                            </div>
                        </div>

                        <!-- Total Rent Preview -->
                        <div class="form-field">
                            <label>Estimated Rent</label>
                            <div id="totalRentDisplay" class="readonly-display"><asp:Literal ID="litInitialRent" runat="server" /></div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- RIGHT COLUMN: TENANT PERSONAL DETAILS & PROCEED ACTION -->
            <div class="booking-right-col">
                <div class="booking-card tenant-details-card">
                    <h3 class="section-heading"><i class="bi bi-person-bounding-box"></i> Tenant Information</h3>

                    <div class="tenant-form-fields">
                        <asp:Label ID="lblBookingError" runat="server" Visible="false" CssClass="message-alert error" style="margin-bottom: 12px; display: block;"></asp:Label>

                        <div class="form-field">
                            <label for="<%= txtFullName.ClientID %>">Full Name <span class="field-profile-hint">(from Profile)</span></label>
                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-input readonly-input" ReadOnly="true" />
                        </div>

                        <div class="form-field">
                            <label for="<%= txtPhone.ClientID %>">Phone Number <span class="field-profile-hint">(from Profile)</span></label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-input readonly-input" ReadOnly="true" />
                        </div>

                        <div class="form-field">
                            <label for="<%= txtEmail.ClientID %>">Email Address <span class="field-profile-hint">(from Profile)</span></label>
                            <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-input readonly-input" ReadOnly="true" />
                        </div>

                        <div class="form-field">
                            <label for="<%= ddlGender.ClientID %>">Gender <span class="field-profile-hint">(from Profile)</span></label>
                            <div class="input-with-icon">
                                <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select readonly-input" Enabled="false">
                                    <asp:ListItem Value="Male" Selected="True">Male</asp:ListItem>
                                    <asp:ListItem Value="Female">Female</asp:ListItem>
                                    <asp:ListItem Value="Other">Other</asp:ListItem>
                                </asp:DropDownList>
                                <i class="bi bi-lock" style="color:#94a3b8;"></i>
                            </div>
                        </div>
                    </div>

                    <div class="step-guide-box" style="margin-top: 14px;">
                        <i class="bi bi-shield-check"></i>
                        <span>Tenant details are static and automatically loaded from your profile.</span>
                    </div>

                    <asp:LinkButton ID="btnProceedPay" runat="server" CssClass="btn-proceed-pay" OnClick="btnProceedPay_Click">
                        <span>Proceed to Payment</span>
                        <i class="bi bi-arrow-right"></i>
                    </asp:LinkButton>

                    <p class="secure-note">
                        <i class="bi bi-shield-check"></i>
                        <span>Safe & secure 256-bit encrypted booking</span>
                    </p>
                </div>
            </div>
        </div>
    </div>

    <script>
        var BASE_RENT = <%= BaseRentNumeric.ToString("0", System.Globalization.CultureInfo.InvariantCulture) %>;
        var ROOM_RENTS = <%= RoomRentMapJson %>;

        // Function to update rent estimate when room type or duration changes
        function updateRentEstimate() {
            var roomSelect = document.getElementById('<%= ddlRoomType.ClientID %>');
            var durationSelect = document.getElementById('<%= ddlDuration.ClientID %>');

            var roomType = roomSelect ? roomSelect.value : "Single Occupancy";
            var months = durationSelect ? (parseInt(durationSelect.value) || 1) : 1;

            var monthlyRent = (ROOM_RENTS && ROOM_RENTS[roomType]) ? Number(ROOM_RENTS[roomType]) : BASE_RENT;
            if (!ROOM_RENTS || !ROOM_RENTS[roomType]) {
                if (roomType === "Double Sharing") {
                    monthlyRent = Math.round(BASE_RENT / 2);
                } else if (roomType === "Triple Sharing") {
                    monthlyRent = Math.round(BASE_RENT / 3);
                }
            }

            // 2. Final price according to selected duration (months)
            var finalTotal = monthlyRent * months;

            // 3. Update the display box on screen
            var display = document.getElementById('totalRentDisplay');
            if (display) {
                display.innerHTML = '&#8377;' + finalTotal.toLocaleString('en-IN') +
                    ' <span class="rent-unit-hint">(&#8377;' + monthlyRent.toLocaleString('en-IN') + '/mo)</span>';
            }
        }

        // Run calculation as soon as page loads
        document.addEventListener('DOMContentLoaded', updateRentEstimate);
    </script>
</asp:Content>
