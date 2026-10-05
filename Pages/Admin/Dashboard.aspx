<%@ Page Title="Dashboard - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="pg_findar.AdminPages.AdminDashboard" %>
<%@ Import Namespace="pg_findar.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- HEADER -->
    <div class="page-head">
        <div>
            <h1>Dashboard</h1>
            <p>Welcome back, <%: AdminName %>. Here's what's happening today.</p>
        </div>
        <div class="head-actions">
            <a class="bell" href="<%= ResolveUrl("~/Pages/Admin/Bookings.aspx?status=Pending") %>" title="Pending approvals">
                <i class="bi bi-bell"></i>
                <asp:Label ID="lblBell" runat="server" CssClass="dot" Visible="false" />
            </a>
            <div class="admin-chip">
                <span class="avatar av-1"><%: AdminInitials %></span>
                <%: AdminName %>
            </div>
        </div>
    </div>

    <!-- STAT CARDS -->
    <div class="stat-grid cols-4">
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-grey"><i class="bi bi-people"></i></span>
                <asp:Label ID="lblUsersGrowth" runat="server" />
            </div>
            <div><div class="stat-label">Total Users</div><div class="stat-value"><asp:Literal ID="litUsers" runat="server" /></div></div>
        </div>
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-warm"><i class="bi bi-houses"></i></span>
                <asp:Label ID="lblPropertiesGrowth" runat="server" />
            </div>
            <div><div class="stat-label">Properties</div><div class="stat-value"><asp:Literal ID="litProperties" runat="server" /></div></div>
        </div>
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-grey"><i class="bi bi-journal-bookmark"></i></span>
                <asp:Label ID="lblBookingsGrowth" runat="server" />
            </div>
            <div><div class="stat-label">Total Bookings</div><div class="stat-value"><asp:Literal ID="litBookings" runat="server" /></div></div>
        </div>
        <div class="stat-card stack">
            <div class="stat-top">
                <span class="stat-icon ic-dark"><i class="bi bi-cash-stack"></i></span>
                <asp:Label ID="lblRevenueGrowth" runat="server" />
            </div>
            <div><div class="stat-label">Total Revenue</div><div class="stat-value"><asp:Literal ID="litRevenue" runat="server" /></div></div>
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
                <asp:Repeater ID="rptRecent" runat="server">
                    <HeaderTemplate>
                        <table class="data-table">
                            <thead><tr><th>USER</th><th>PG NAME</th><th>DATE</th><th>AMOUNT</th><th>STATUS</th></tr></thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><div class="cell-user"><span class="avatar <%# Eval("AvatarCssClass") %>"><%#: Eval("Initials") %></span><%#: Eval("UserName") %></div></td>
                            <td><%#: Eval("PropertyName") %></td>
                            <td><%# UiHelper.ShortDate(Eval("CreatedDate")) %></td>
                            <td class="num"><%# UiHelper.Money(Eval("Amount")) %></td>
                            <td><span class="<%# Eval("StatusCssClass") %>"><%#: Eval("StatusText") %></span></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                            </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
            <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty-state">
                <i class="bi bi-inbox"></i>No bookings yet.
            </asp:Panel>
        </section>

        <aside class="quick-actions">
            <h3>Quick Actions</h3>
            <div class="qa-grid">
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Properties.aspx?action=add") %>"><i class="bi bi-building-add"></i>Add PG</a>
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Users.aspx?action=add") %>"><i class="bi bi-person-plus"></i>Add User</a>
                <asp:LinkButton ID="btnReports" runat="server" CssClass="qa-tile" OnClick="btnReports_Click" CausesValidation="false"><i class="bi bi-file-earmark-text"></i>Reports</asp:LinkButton>
                <a class="qa-tile" href="<%= ResolveUrl("~/Pages/Admin/Reviews.aspx") %>"><i class="bi bi-envelope"></i>Messages</a>
            </div>
        </aside>
    </div>
</asp:Content>
