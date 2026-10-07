<%@ Page Title="Dashboard - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="pg_findar.AdminPages.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- HEADER -->
    <div class="page-head">
        <div>
            <h1>Dashboard</h1>
            <p>Welcome back, Admin User. Here's what's happening today.</p>
        </div>
        <div class="head-actions">
            <a class="bell" href="<%= ResolveUrl("~/Pages/Admin/Bookings.aspx?status=Pending") %>" title="Pending approvals">
                <i class="bi bi-bell"></i>
                <span class="dot">3</span>
            </a>
            <div class="admin-chip">
                <span class="avatar av-1">AU</span>
                Admin User
            </div>
        </div>
    </div>

    <!-- STAT CARDS -->
    <div class="stat-grid cols-4">
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-grey"><i class="bi bi-people"></i></span>
                <span class="growth up"><i class="bi bi-arrow-up-short"></i> +12.5%</span>
            </div>
            <div><div class="stat-label">Total Users</div><div class="stat-value">1,248</div></div>
        </div>
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-warm"><i class="bi bi-houses"></i></span>
                <span class="growth up"><i class="bi bi-arrow-up-short"></i> +8.2%</span>
            </div>
            <div><div class="stat-label">Properties</div><div class="stat-value">48</div></div>
        </div>
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-grey"><i class="bi bi-journal-bookmark"></i></span>
                <span class="growth up"><i class="bi bi-arrow-up-short"></i> +15.4%</span>
            </div>
            <div><div class="stat-label">Total Bookings</div><div class="stat-value">312</div></div>
        </div>
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-dark"><i class="bi bi-cash-stack"></i></span>
                <span class="growth up"><i class="bi bi-arrow-up-short"></i> +22.1%</span>
            </div>
            <div><div class="stat-label">Total Revenue</div><div class="stat-value">&#8377;14,80,000</div></div>
        </div>
    </div>

    <!-- RECENT BOOKINGS + QUICK ACTIONS -->
    <div class="dash-grid">
        <section class="panel">
            <div class="panel-head">
                <h2>Recent Bookings</h2>
                <a class="link-btn" href="<%= ResolveUrl("~/Pages/Admin/Bookings.aspx") %>">View All</a>
            </div>

            <div class="table-scroll">
                <table class="data-table">
                    <thead><tr><th>USER</th><th>PG NAME</th><th>DATE</th><th>AMOUNT</th><th>STATUS</th></tr></thead>
                    <tbody>
                        <tr>
                            <td><div class="cell-user"><span class="avatar av-0">AS</span>Aarav Sharma</div></td>
                            <td>Green Park Luxury PG</td>
                            <td>Oct 05, 2024</td>
                            <td class="num">&#8377;12,500</td>
                            <td><span class="badge badge-green">Confirmed</span></td>
                        </tr>
                        <tr>
                            <td><div class="cell-user"><span class="avatar av-1">PP</span>Priya Patel</div></td>
                            <td>Sunshine Haven PG</td>
                            <td>Oct 04, 2024</td>
                            <td class="num">&#8377;15,000</td>
                            <td><span class="badge badge-amber">Pending</span></td>
                        </tr>
                        <tr>
                            <td><div class="cell-user"><span class="avatar av-2">RM</span>Rohan Mehta</div></td>
                            <td>Comfort Stays Boys PG</td>
                            <td>Oct 03, 2024</td>
                            <td class="num">&#8377;9,800</td>
                            <td><span class="badge badge-green">Confirmed</span></td>
                        </tr>
                        <tr>
                            <td><div class="cell-user"><span class="avatar av-3">NK</span>Neha Kapoor</div></td>
                            <td>Urban Living Girls Hostel</td>
                            <td>Oct 02, 2024</td>
                            <td class="num">&#8377;14,200</td>
                            <td><span class="badge badge-red">Cancelled</span></td>
                        </tr>
                        <tr>
                            <td><div class="cell-user"><span class="avatar av-4">SN</span>Suresh Nair</div></td>
                            <td>Royal Residency PG</td>
                            <td>Oct 01, 2024</td>
                            <td class="num">&#8377;11,000</td>
                            <td><span class="badge badge-green">Confirmed</span></td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </section>

        <aside class="quick-actions">
            <h3>Quick Actions</h3>
            <div class="qa-grid">
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Properties.aspx?action=add") %>"><i class="bi bi-building-add"></i>Add PG</a>
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Users.aspx?action=add") %>"><i class="bi bi-person-plus"></i>Add User</a>
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Bookings.aspx") %>"><i class="bi bi-file-earmark-text"></i>Reports</a>
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Reviews.aspx") %>"><i class="bi bi-envelope"></i>Messages</a>
            </div>
        </aside>
    </div>
</asp:Content>
