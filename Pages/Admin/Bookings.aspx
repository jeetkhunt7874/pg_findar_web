<%@ Page Title="All Bookings - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Bookings.aspx.cs" Inherits="pg_findar.AdminPages.AdminBookings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="page-head">
        <div>
            <div class="breadcrumb">Admin / <b>All Bookings</b></div>
            <h1 style="font-size:22px; margin-top:8px;">All Bookings</h1>
            <p>Manage and monitor property occupancy across the platform.</p>
        </div>
        <div class="head-actions">
            <button type="button" class="btn btn-primary" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.remove('hidden');"><i class="bi bi-plus-lg"></i> Manual Booking</button>
        </div>
    </div>

    <!-- FILTER BAR -->
    <section class="panel" style="margin-bottom:22px;">
        <div class="filter-bar" style="padding:18px 20px; border:0;">
            <div class="search-box" style="max-width:380px;">
                <button type="button" class="search-ic"><i class="bi bi-search"></i></button>
                <input type="text" placeholder="Search by user name, property, or booking ID..." />
            </div>
            <label>Status:</label>
            <select class="select-sm">
                <option>All Statuses</option>
                <option>Confirmed</option>
                <option>Pending</option>
                <option>Cancelled</option>
            </select>
            <label>Date Range:</label>
            <select class="select-sm">
                <option>All Time</option>
                <option>Next 30 Days</option>
                <option>Last 30 Days</option>
                <option>This Year</option>
            </select>
            <a href="javascript:void(0);" class="link-btn">Reset Filters</a>
        </div>
    </section>

    <!-- BOOKINGS TABLE -->
    <section class="panel">
        <div class="table-scroll">
            <table class="data-table">
                <thead><tr><th>User</th><th>Property</th><th>Move-in Date</th><th>Duration</th><th>Amount</th><th>Status</th><th>Actions</th></tr></thead>
                <tbody>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-0">AK</span><div>Amit Kumar<small>B-ID: BK-2024-001</small></div></div></td>
                        <td class="stack">Green Park Luxury PG<small>Private Room</small></td>
                        <td>Oct 15, 2024</td>
                        <td>6 Months</td>
                        <td class="num">&#8377;75,000</td>
                        <td><span class="badge badge-green">Confirmed</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="View details" onclick="document.getElementById('<%= pnlView.ClientID %>').classList.remove('hidden');"><i class="bi bi-eye"></i></button>
                            <div class="kebab">
                                <button type="button" class="icon-btn" onclick="toggleMenu(this);" title="More actions"><i class="bi bi-three-dots-vertical"></i></button>
                                <div class="kebab-menu">
                                    <a href="javascript:void(0);"><i class="bi bi-check-circle"></i> Confirm</a>
                                    <a href="javascript:void(0);"><i class="bi bi-hourglass-split"></i> Mark as pending</a>
                                    <a href="javascript:void(0);"><i class="bi bi-x-circle"></i> Cancel booking</a>
                                    <a href="javascript:void(0);" class="danger"><i class="bi bi-trash"></i> Delete</a>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-1">RS</span>Riya Shah<small>B-ID: BK-2024-002</small></div></td>
                        <td class="stack">Sunshine Haven PG<small>Double Sharing</small></td>
                        <td>Oct 20, 2024</td>
                        <td>3 Months</td>
                        <td class="num">&#8377;45,000</td>
                        <td><span class="badge badge-amber">Pending</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="View details" onclick="document.getElementById('<%= pnlView.ClientID %>').classList.remove('hidden');"><i class="bi bi-eye"></i></button>
                            <div class="kebab">
                                <button type="button" class="icon-btn" onclick="toggleMenu(this);" title="More actions"><i class="bi bi-three-dots-vertical"></i></button>
                                <div class="kebab-menu">
                                    <a href="javascript:void(0);"><i class="bi bi-check-circle"></i> Confirm</a>
                                    <a href="javascript:void(0);"><i class="bi bi-hourglass-split"></i> Mark as pending</a>
                                    <a href="javascript:void(0);"><i class="bi bi-x-circle"></i> Cancel booking</a>
                                    <a href="javascript:void(0);" class="danger"><i class="bi bi-trash"></i> Delete</a>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-2">RM</span>Rohan Mehta<small>B-ID: BK-2024-003</small></div></td>
                        <td class="stack">Comfort Stays Boys PG<small>Triple Sharing</small></td>
                        <td>Nov 01, 2024</td>
                        <td>12 Months</td>
                        <td class="num">&#8377;1,17,600</td>
                        <td><span class="badge badge-green">Confirmed</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="View details" onclick="document.getElementById('<%= pnlView.ClientID %>').classList.remove('hidden');"><i class="bi bi-eye"></i></button>
                            <div class="kebab">
                                <button type="button" class="icon-btn" onclick="toggleMenu(this);" title="More actions"><i class="bi bi-three-dots-vertical"></i></button>
                                <div class="kebab-menu">
                                    <a href="javascript:void(0);"><i class="bi bi-check-circle"></i> Confirm</a>
                                    <a href="javascript:void(0);"><i class="bi bi-hourglass-split"></i> Mark as pending</a>
                                    <a href="javascript:void(0);"><i class="bi bi-x-circle"></i> Cancel booking</a>
                                    <a href="javascript:void(0);" class="danger"><i class="bi bi-trash"></i> Delete</a>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-3">NK</span>Neha Kapoor<small>B-ID: BK-2024-004</small></div></td>
                        <td class="stack">Urban Living Girls Hostel<small>Single AC</small></td>
                        <td>Oct 12, 2024</td>
                        <td>1 Month</td>
                        <td class="num">&#8377;14,200</td>
                        <td><span class="badge badge-red">Cancelled</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="View details" onclick="document.getElementById('<%= pnlView.ClientID %>').classList.remove('hidden');"><i class="bi bi-eye"></i></button>
                            <div class="kebab">
                                <button type="button" class="icon-btn" onclick="toggleMenu(this);" title="More actions"><i class="bi bi-three-dots-vertical"></i></button>
                                <div class="kebab-menu">
                                    <a href="javascript:void(0);"><i class="bi bi-check-circle"></i> Confirm</a>
                                    <a href="javascript:void(0);"><i class="bi bi-hourglass-split"></i> Mark as pending</a>
                                    <a href="javascript:void(0);"><i class="bi bi-x-circle"></i> Cancel booking</a>
                                    <a href="javascript:void(0);" class="danger"><i class="bi bi-trash"></i> Delete</a>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-4">SN</span>Suresh Nair<small>B-ID: BK-2024-005</small></div></td>
                        <td class="stack">Royal Residency PG<small>Double Sharing</small></td>
                        <td>Nov 05, 2024</td>
                        <td>6 Months</td>
                        <td class="num">&#8377;66,000</td>
                        <td><span class="badge badge-green">Confirmed</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="View details" onclick="document.getElementById('<%= pnlView.ClientID %>').classList.remove('hidden');"><i class="bi bi-eye"></i></button>
                            <div class="kebab">
                                <button type="button" class="icon-btn" onclick="toggleMenu(this);" title="More actions"><i class="bi bi-three-dots-vertical"></i></button>
                                <div class="kebab-menu">
                                    <a href="javascript:void(0);"><i class="bi bi-check-circle"></i> Confirm</a>
                                    <a href="javascript:void(0);"><i class="bi bi-hourglass-split"></i> Mark as pending</a>
                                    <a href="javascript:void(0);"><i class="bi bi-x-circle"></i> Cancel booking</a>
                                    <a href="javascript:void(0);" class="danger"><i class="bi bi-trash"></i> Delete</a>
                                </div>
                            </div>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="pager-bar">
            <span class="pager-summary">Showing 1 to 5 of 312 bookings</span>
            <div class="pager-links">
                <span class="pg-btn current">1</span>
                <a href="#" class="pg-btn">2</a>
                <a href="#" class="pg-btn">3</a>
                <span class="pg-gap">...</span>
                <a href="#" class="pg-btn">63</a>
            </div>
        </div>
    </section>

    <!-- SUMMARY CARDS -->
    <div class="stat-grid cols-4" style="margin-top:24px;">
        <div class="stat-card stack compact"><span class="stat-icon ic-grey"><i class="bi bi-cash-stack"></i></span><div><div class="stat-label">Total Revenue (MTD)</div><div class="stat-value">&#8377;3,17,800</div></div></div>
        <div class="stat-card stack compact"><span class="stat-icon ic-warm"><i class="bi bi-clipboard-check"></i></span><div><div class="stat-label">Pending Approvals</div><div class="stat-value">5</div></div></div>
        <div class="stat-card stack compact"><span class="stat-icon ic-blue"><i class="bi bi-door-open"></i></span><div><div class="stat-label">Occupancy Rate</div><div class="stat-value">88%</div></div></div>
        <div class="stat-card stack compact"><span class="stat-icon ic-grey"><i class="bi bi-person-plus"></i></span><div><div class="stat-label">New Users (Last 7d)</div><div class="stat-value">24</div></div></div>
    </div>

    <!-- BOOKING DETAILS MODAL -->
    <asp:Panel ID="pnlView" runat="server" CssClass="modal-backdrop hidden">
        <div class="modal-card">
            <div class="modal-head">
                <h2>Booking BK-2024-001</h2>
                <button type="button" class="icon-btn" onclick="document.getElementById('<%= pnlView.ClientID %>').classList.add('hidden');"><i class="bi bi-x-lg"></i></button>
            </div>
            <dl class="detail-list">
                <dt>Tenant</dt><dd>Amit Kumar</dd>
                <dt>Property</dt><dd>Green Park Luxury PG</dd>
                <dt>Room type</dt><dd>Private Room</dd>
                <dt>Move-in date</dt><dd>15 Oct 2024</dd>
                <dt>Duration</dt><dd>6 Months</dd>
                <dt>Amount</dt><dd>&#8377;75,000</dd>
                <dt>Status</dt><dd><span class="badge badge-green">Confirmed</span></dd>
                <dt>Booked on</dt><dd>05 Oct 2024, 10:30 AM</dd>
            </dl>
            <div class="modal-actions">
                <button type="button" class="btn btn-primary" onclick="document.getElementById('<%= pnlView.ClientID %>').classList.add('hidden');">Close</button>
            </div>
        </div>
    </asp:Panel>

    <!-- MANUAL BOOKING MODAL -->
    <asp:Panel ID="pnlModal" runat="server" CssClass="modal-backdrop hidden">
        <div class="modal-card">
            <div class="modal-head">
                <h2>Manual Booking</h2>
                <button type="button" class="icon-btn" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');"><i class="bi bi-x-lg"></i></button>
            </div>
            <div class="form-grid">
                <div class="form-field"><label>Tenant</label><select><option>Amit Kumar (amit@gmail.com)</option><option>Priya Patel (priya@yahoo.com)</option></select></div>
                <div class="form-field"><label>Property</label><select><option>Green Park Luxury PG - &#8377;12,500/mo</option><option>Sunshine Haven PG - &#8377;15,000/mo</option></select></div>
                <div class="form-field"><label>Room type</label><select><option>Single AC</option><option>Double Sharing</option><option>Triple Sharing</option></select></div>
                <div class="form-field"><label>Move-in date</label><input type="date" /></div>
                <div class="form-field"><label>Duration (months)</label><select><option>1 Month</option><option>3 Months</option><option selected="selected">6 Months</option><option>12 Months</option></select></div>
                <div class="form-field"><label>Total amount (&#8377;)</label><input type="number" placeholder="Auto: rent x months" /></div>
                <div class="form-field full"><label>Status</label><select><option>Confirmed</option><option>Pending</option><option>Cancelled</option></select></div>
            </div>
            <div class="modal-actions">
                <button type="button" class="btn btn-ghost" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');">Cancel</button>
                <button type="button" class="btn btn-primary" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');">Create Booking</button>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
