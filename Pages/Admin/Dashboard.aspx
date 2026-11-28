<%@ Page Title="Dashboard - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="pg_findar.AdminPages.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- HEADER: Dynamic Admin Greeting & Info -->
    <div class="page-head">
        <div>
            <h1>Dashboard</h1>
            <p>Welcome back, <strong><%= HttpUtility.HtmlEncode(AdminName) %></strong>. Here's what's happening today.</p>
        </div>
        <div class="head-actions">
            <a class="bell" href="<%= ResolveUrl("~/Pages/Admin/Bookings.aspx?status=Pending") %>" title="Pending approvals">
                <i class="bi bi-bell"></i>
                <asp:Label ID="lblBell" runat="server" CssClass="dot" Text="0" />
            </a>
            <div class="admin-chip">
                <span class="avatar av-1"><%= HttpUtility.HtmlEncode(AdminInitials) %></span>
                <%= HttpUtility.HtmlEncode(AdminName) %>
            </div>
        </div>
    </div>

    <!-- STAT CARDS: Dynamic counts from database -->
    <div class="stat-grid cols-4">
        <!-- Card 1: Total Users -->
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-grey"><i class="bi bi-people"></i></span>
                <asp:Label ID="lblUsersGrowth" runat="server" CssClass="growth up"><i class="bi bi-arrow-up-short"></i> +12.5%</asp:Label>
            </div>
            <div>
                <div class="stat-label">Total Users</div>
                <div class="stat-value"><asp:Literal ID="litUsers" runat="server">0</asp:Literal></div>
            </div>
        </div>

        <!-- Card 2: Total Properties -->
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-warm"><i class="bi bi-houses"></i></span>
                <asp:Label ID="lblPropertiesGrowth" runat="server" CssClass="growth up"><i class="bi bi-arrow-up-short"></i> +8.2%</asp:Label>
            </div>
            <div>
                <div class="stat-label">Properties</div>
                <div class="stat-value"><asp:Literal ID="litProperties" runat="server">0</asp:Literal></div>
            </div>
        </div>

        <!-- Card 3: Total Bookings -->
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-grey"><i class="bi bi-journal-bookmark"></i></span>
                <asp:Label ID="lblBookingsGrowth" runat="server" CssClass="growth up"><i class="bi bi-arrow-up-short"></i> +15.4%</asp:Label>
            </div>
            <div>
                <div class="stat-label">Total Bookings</div>
                <div class="stat-value"><asp:Literal ID="litBookings" runat="server">0</asp:Literal></div>
            </div>
        </div>

        <!-- Card 4: Total Revenue -->
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-dark"><i class="bi bi-cash-stack"></i></span>
                <asp:Label ID="lblRevenueGrowth" runat="server" CssClass="growth up"><i class="bi bi-arrow-up-short"></i> +22.1%</asp:Label>
            </div>
            <div>
                <div class="stat-label">Total Revenue</div>
                <div class="stat-value"><asp:Literal ID="litRevenue" runat="server">&#8377;0</asp:Literal></div>
            </div>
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
                    <thead>
                        <tr>
                            <th>USER</th>
                            <th>PG NAME</th>
                            <th>DATE</th>
                            <th>AMOUNT</th>
                            <th>STATUS</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptRecent" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <div class="cell-user">
                                            <span class="avatar <%# GetAvatarClass(Container.ItemIndex) %>">
                                                <%#: GetInitials(Eval("UserName")) %>
                                            </span>
                                            <%#: Eval("UserName") %>
                                        </div>
                                    </td>
                                    <td><%#: Eval("PropertyName") %></td>
                                    <td><%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %></td>
                                    <td class="num">&#8377;<%# Convert.ToDecimal(Eval("Amount")).ToString("N0") %></td>
                                    <td>
                                        <span class="badge <%# GetStatusBadgeClass(Eval("Status")) %>">
                                            <%#: Eval("Status") %>
                                        </span>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>

                        <asp:PlaceHolder ID="pnlEmpty" runat="server" Visible="false">
                            <tr>
                                <td colspan="5" style="text-align: center; padding: 28px; color: #64748b;">
                                    <i class="bi bi-inbox" style="font-size: 26px; display: block; margin-bottom: 8px; color: #94a3b8;"></i>
                                    No bookings found yet.
                                </td>
                            </tr>
                        </asp:PlaceHolder>
                    </tbody>
                </table>
            </div>
        </section>

        <!-- Quick Actions Sidebar -->
        <aside class="quick-actions">
            <h3>Quick Actions</h3>
            <div class="qa-grid">
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Properties.aspx?action=add") %>"><i class="bi bi-building-add"></i>Add PG</a>
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Users.aspx?action=add") %>"><i class="bi bi-person-plus"></i>Add User</a>
                <asp:LinkButton ID="btnReports" runat="server" CssClass="qa-tile" OnClick="btnReports_Click"><i class="bi bi-file-earmark-text"></i>Reports</asp:LinkButton>
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Reviews.aspx#messagesSection") %>"><i class="bi bi-envelope"></i>Messages</a>
            </div>
        </aside>
    </div>
</asp:Content>
