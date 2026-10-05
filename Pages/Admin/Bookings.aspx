<%@ Page Title="All Bookings - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Bookings.aspx.cs" Inherits="pg_findar.AdminPages.AdminBookings" %>
<%@ Import Namespace="pg_findar.Helpers" %>
<%@ Register Src="~/Controls/Pager.ascx" TagPrefix="pg" TagName="Pager" %>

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
            <asp:LinkButton ID="btnExport" runat="server" CssClass="btn btn-outline" OnClick="btnExport_Click" CausesValidation="false"><i class="bi bi-download"></i> Export CSV</asp:LinkButton>
            <asp:LinkButton ID="btnManual" runat="server" CssClass="btn btn-primary" OnClick="btnManual_Click" CausesValidation="false"><i class="bi bi-plus-lg"></i> Manual Booking</asp:LinkButton>
        </div>
    </div>

    <!-- FILTER BAR -->
    <section class="panel" style="margin-bottom:22px;">
        <div class="filter-bar" style="padding:18px 20px; border:0;">
            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="search-box" style="max-width:380px;">
                <asp:LinkButton ID="btnSearch" runat="server" CssClass="search-ic" OnClick="btnSearch_Click" CausesValidation="false"><i class="bi bi-search"></i></asp:LinkButton>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by user name, property, or booking ID..." />
            </asp:Panel>
            <label>Status:</label>
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
            <label>Date Range:</label>
            <asp:DropDownList ID="ddlRange" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
            <asp:LinkButton ID="btnReset" runat="server" CssClass="link-btn" OnClick="btnReset_Click" CausesValidation="false">Reset Filters</asp:LinkButton>
        </div>
    </section>

    <!-- BOOKINGS TABLE -->
    <section class="panel">
        <div class="table-scroll">
            <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="rptBookings_ItemCommand">
                <HeaderTemplate>
                    <table class="data-table">
                        <thead><tr><th>User</th><th>Property</th><th>Move-in Date</th><th>Duration</th><th>Amount</th><th>Status</th><th>Actions</th></tr></thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><div class="cell-user"><span class="avatar <%# Eval("AvatarCssClass") %>"><%#: Eval("Initials") %></span><div><%#: Eval("UserName") %><small>B-ID: <%#: Eval("BookingCode") %></small></div></div></td>
                        <td class="stack"><%#: Eval("PropertyName") %><small><%#: Eval("RoomType") %></small></td>
                        <td><%# Eval("MoveInDate", "{0:MMM dd, yyyy}") %></td>
                        <td><%#: Eval("DurationText") %></td>
                        <td class="num"><%# UiHelper.Money(Eval("Amount")) %></td>
                        <td><span class="<%# Eval("StatusCssClass") %>"><%#: Eval("StatusText") %></span></td>
                        <td class="actions">
                            <asp:LinkButton runat="server" CommandName="ViewRow" CommandArgument='<%# Eval("Id") %>' CssClass="icon-btn" ToolTip="View details" CausesValidation="false"><i class="bi bi-eye"></i></asp:LinkButton>
                            <div class="kebab">
                                <button type="button" class="icon-btn" onclick="toggleMenu(this);" title="More actions"><i class="bi bi-three-dots-vertical"></i></button>
                                <div class="kebab-menu">
                                    <asp:LinkButton runat="server" CommandName="Confirmed" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"><i class="bi bi-check-circle"></i> Confirm</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="Pending" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"><i class="bi bi-hourglass-split"></i> Mark as pending</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="Cancelled" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"><i class="bi bi-x-circle"></i> Cancel booking</asp:LinkButton>
                                    <asp:LinkButton runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("Id") %>' CssClass="danger" CausesValidation="false" OnClientClick="return confirm('Delete this booking permanently?');"><i class="bi bi-trash"></i> Delete</asp:LinkButton>
                                </div>
                            </div>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty-state">
            <i class="bi bi-journal-x"></i>No bookings match your filters.
        </asp:Panel>

        <pg:Pager ID="pager" runat="server" OnPageChanged="pager_PageChanged" />
    </section>

    <!-- SUMMARY CARDS -->
    <div class="stat-grid cols-4" style="margin-top:24px;">
        <div class="stat-card stack compact"><span class="stat-icon ic-grey"><i class="bi bi-cash-stack"></i></span><div><div class="stat-label">Total Revenue (MTD)</div><div class="stat-value"><asp:Literal ID="litRevenue" runat="server" /></div></div></div>
        <div class="stat-card stack compact"><span class="stat-icon ic-warm"><i class="bi bi-clipboard-check"></i></span><div><div class="stat-label">Pending Approvals</div><div class="stat-value"><asp:Literal ID="litPending" runat="server" /></div></div></div>
        <div class="stat-card stack compact"><span class="stat-icon ic-blue"><i class="bi bi-door-open"></i></span><div><div class="stat-label">Occupancy Rate</div><div class="stat-value"><asp:Literal ID="litOccupancy" runat="server" /></div></div></div>
        <div class="stat-card stack compact"><span class="stat-icon ic-grey"><i class="bi bi-person-plus"></i></span><div><div class="stat-label">New Users (Last 7d)</div><div class="stat-value"><asp:Literal ID="litNewUsers" runat="server" /></div></div></div>
    </div>

    <!-- BOOKING DETAILS MODAL -->
    <asp:Panel ID="pnlView" runat="server" Visible="false" CssClass="modal-backdrop">
        <div class="modal-card">
            <div class="modal-head">
                <h2>Booking <asp:Literal ID="litViewCode" runat="server" /></h2>
                <asp:LinkButton ID="btnViewClose" runat="server" CssClass="icon-btn" OnClick="btnViewClose_Click" CausesValidation="false"><i class="bi bi-x-lg"></i></asp:LinkButton>
            </div>
            <dl class="detail-list">
                <dt>Tenant</dt><dd><asp:Literal ID="litViewUser" runat="server" /></dd>
                <dt>Property</dt><dd><asp:Literal ID="litViewProperty" runat="server" /></dd>
                <dt>Room type</dt><dd><asp:Literal ID="litViewRoom" runat="server" /></dd>
                <dt>Move-in date</dt><dd><asp:Literal ID="litViewMoveIn" runat="server" /></dd>
                <dt>Duration</dt><dd><asp:Literal ID="litViewDuration" runat="server" /></dd>
                <dt>Amount</dt><dd><asp:Literal ID="litViewAmount" runat="server" /></dd>
                <dt>Status</dt><dd><asp:Literal ID="litViewStatus" runat="server" /></dd>
                <dt>Booked on</dt><dd><asp:Literal ID="litViewCreated" runat="server" /></dd>
            </dl>
            <div class="modal-actions">
                <asp:Button ID="btnViewDone" runat="server" Text="Close" CssClass="btn btn-primary" OnClick="btnViewClose_Click" CausesValidation="false" />
            </div>
        </div>
    </asp:Panel>

    <!-- MANUAL BOOKING MODAL -->
    <asp:Panel ID="pnlModal" runat="server" Visible="false" CssClass="modal-backdrop">
        <div class="modal-card">
            <div class="modal-head">
                <h2>Manual Booking</h2>
                <asp:LinkButton ID="btnClose" runat="server" CssClass="icon-btn" OnClick="btnCancel_Click" CausesValidation="false"><i class="bi bi-x-lg"></i></asp:LinkButton>
            </div>
            <asp:Label ID="lblModalError" runat="server" CssClass="form-alert" Visible="false" />
            <div class="form-grid">
                <div class="form-field"><label>Tenant</label><asp:DropDownList ID="ddlUser" runat="server" /></div>
                <div class="form-field"><label>Property</label><asp:DropDownList ID="ddlProperty" runat="server" /></div>
                <div class="form-field"><label>Room type</label><asp:DropDownList ID="ddlRoom" runat="server" /></div>
                <div class="form-field"><label>Move-in date</label><asp:TextBox ID="txtMoveIn" runat="server" TextMode="Date" /></div>
                <div class="form-field"><label>Duration (months)</label><asp:DropDownList ID="ddlDuration" runat="server" /></div>
                <div class="form-field"><label>Total amount (&#8377;)</label><asp:TextBox ID="txtAmount" runat="server" TextMode="Number" placeholder="Auto: rent x months" /></div>
                <div class="form-field full"><label>Status</label><asp:DropDownList ID="ddlStatus" runat="server" /></div>
            </div>
            <div class="modal-actions">
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-ghost" OnClick="btnCancel_Click" CausesValidation="false" />
                <asp:Button ID="btnSave" runat="server" Text="Create Booking" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
