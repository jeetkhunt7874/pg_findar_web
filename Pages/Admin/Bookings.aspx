
<%@ Page Title="All Bookings - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Bookings.aspx.cs" Inherits="pg_findar.AdminPages.AdminBookings" %>
<%@ Register Src="~/Controls/Pager.ascx" TagPrefix="pg" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- PAGE HEADER -->
    <div class="page-head">
        <div>
            <div class="breadcrumb">Admin / <b>All Bookings</b></div>
            <h1 style="font-size:22px; margin-top:8px;">All Bookings</h1>
            <p>Manage and monitor property occupancy across the platform.</p>
        </div>
        <div class="head-actions">
            <asp:LinkButton ID="btnManual" runat="server" CssClass="btn btn-primary" OnClick="btnManual_Click">
                <i class="bi bi-plus-lg"></i> Manual Booking
            </asp:LinkButton>
        </div>
    </div>

    <!-- FILTER BAR -->
    <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="panel" style="margin-bottom:22px;">
        <div class="filter-bar" style="padding:18px 20px; border:0;">
            <div class="search-box" style="max-width:380px;">
                <asp:LinkButton ID="btnSearch" runat="server" CssClass="search-ic" OnClick="btnSearch_Click">
                    <i class="bi bi-search"></i>
                </asp:LinkButton>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by user name, property, or booking ID..." AutoPostBack="true" OnTextChanged="btnSearch_Click" />
            </div>
            <label>Status:</label>
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                <asp:ListItem Value="" Text="All Statuses" />
                <asp:ListItem Value="Confirmed" Text="Confirmed" />
                <asp:ListItem Value="Pending" Text="Pending" />
                <asp:ListItem Value="Cancelled" Text="Cancelled" />
            </asp:DropDownList>
            <label>Date Range:</label>
            <asp:DropDownList ID="ddlRange" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                <asp:ListItem Value="all" Text="All Time" />
                <asp:ListItem Value="next30" Text="Next 30 Days" />
                <asp:ListItem Value="last30" Text="Last 30 Days" />
                <asp:ListItem Value="year" Text="This Year" />
            </asp:DropDownList>
            <asp:LinkButton ID="btnReset" runat="server" CssClass="link-btn" OnClick="btnReset_Click">Reset Filters</asp:LinkButton>
        </div>
    </asp:Panel>

    <!-- BOOKINGS TABLE -->
    <section class="panel">
        <div class="table-scroll">
            <table class="data-table">
                <thead>
                    <tr>
                        <th>User</th>
                        <th>Property</th>
                        <th>Move-in Date</th>
                        <th>Duration</th>
                        <th>Amount</th>
                        <th>Status</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptBookings" runat="server" OnItemCommand="rptBookings_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div class="cell-user">
                                        <span class="avatar <%# GetAvatarClass(Container.ItemIndex) %>"><%#: GetInitials(Eval("UserName")) %></span>
                                        <div>
                                            <%#: Eval("UserName") %>
                                            <small>B-ID: <%#: Eval("BookingCode") %></small>
                                        </div>
                                    </div>
                                </td>
                                <td class="stack">
                                    <%#: Eval("PropertyName") %>
                                    <small><%#: Eval("RoomType") %></small>
                                </td>
                                <td><%# Eval("MoveInDate", "{0:MMM dd, yyyy}") %></td>
                                <td><%# Eval("DurationMonths") %> Month<%# Convert.ToInt32(Eval("DurationMonths")) == 1 ? "" : "s" %></td>
                                <td class="num">&#8377;<%# Convert.ToDecimal(Eval("Amount")).ToString("N0") %></td>
                                <td><span class="badge <%# GetStatusBadgeClass(Eval("Status")) %>"><%#: Eval("Status") %></span></td>
                                <td class="actions">
                                    <asp:LinkButton ID="btnViewRow" runat="server" CssClass="icon-btn" CommandName="ViewRow" CommandArgument='<%# Eval("Id") %>' title="View details">
                                        <i class="bi bi-eye"></i>
                                    </asp:LinkButton>
                                    <div class="kebab">
                                        <button type="button" class="icon-btn" onclick="toggleMenu(this);" title="More actions"><i class="bi bi-three-dots-vertical"></i></button>
                                        <div class="kebab-menu">
                                            <asp:LinkButton ID="btnConfirm" runat="server" CommandName="StatusConfirm" CommandArgument='<%# Eval("Id") %>'>
                                                <i class="bi bi-check-circle"></i> Confirm
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnPending" runat="server" CommandName="StatusPending" CommandArgument='<%# Eval("Id") %>'>
                                                <i class="bi bi-hourglass-split"></i> Mark as pending
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnCancel" runat="server" CommandName="StatusCancel" CommandArgument='<%# Eval("Id") %>'>
                                                <i class="bi bi-x-circle"></i> Cancel booking
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("Id") %>' CssClass="danger" OnClientClick="return confirmDelete(this, 'Are you sure you want to delete this booking?');">
                                                <i class="bi bi-trash"></i> Delete
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:PlaceHolder ID="pnlEmpty" runat="server" Visible="false">
                        <tr>
                            <td colspan="7" style="text-align: center; padding: 36px; color: #64748b;">
                                <i class="bi bi-journal-x" style="font-size: 32px; display: block; margin-bottom: 8px; color: #94a3b8;"></i>
                                No bookings found matching your criteria.
                            </td>
                        </tr>
                    </asp:PlaceHolder>
                </tbody>
            </table>
        </div>

        <!-- Dynamic Pager Control -->
        <pg:Pager ID="pager" runat="server" OnPageChanged="pager_PageChanged" />
    </section>

    <!-- SUMMARY CARDS: Dynamic Booking Metrics -->
    <div class="stat-grid cols-4" style="margin-top:24px;">
        <div class="stat-card stack compact">
            <span class="stat-icon ic-grey"><i class="bi bi-cash-stack"></i></span>
            <div>
                <div class="stat-label">Total Revenue</div>
                <div class="stat-value"><asp:Literal ID="litRevenue" runat="server">&#8377;0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card stack compact">
            <span class="stat-icon ic-warm"><i class="bi bi-clipboard-check"></i></span>
            <div>
                <div class="stat-label">Pending Approvals</div>
                <div class="stat-value"><asp:Literal ID="litPending" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card stack compact">
            <span class="stat-icon ic-blue"><i class="bi bi-journal-bookmark"></i></span>
            <div>
                <div class="stat-label">Total Bookings</div>
                <div class="stat-value"><asp:Literal ID="litOccupancy" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card stack compact">
            <span class="stat-icon ic-grey"><i class="bi bi-check-circle"></i></span>
            <div>
                <div class="stat-label">Confirmed Bookings</div>
                <div class="stat-value"><asp:Literal ID="litNewUsers" runat="server">0</asp:Literal></div>
            </div>
        </div>
    </div>

    <!-- BOOKING DETAILS MODAL -->
    <asp:Panel ID="pnlView" runat="server" CssClass="modal-backdrop" Visible="false">
        <div class="modal-card">
            <div class="modal-head">
                <h2>Booking <asp:Literal ID="litViewCode" runat="server" /></h2>
                <asp:LinkButton ID="btnViewClose" runat="server" CssClass="icon-btn" OnClick="btnViewClose_Click">
                    <i class="bi bi-x-lg"></i>
                </asp:LinkButton>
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
                <asp:Button ID="btnViewDone" runat="server" Text="Close" CssClass="btn btn-primary" OnClick="btnViewClose_Click" />
            </div>
        </div>
    </asp:Panel>

    <!-- MANUAL BOOKING MODAL -->
    <asp:Panel ID="pnlModal" runat="server" CssClass="modal-backdrop" Visible="false">
        <div class="modal-card">
            <div class="modal-head">
                <h2>Manual Booking</h2>
                <asp:LinkButton ID="btnClose" runat="server" CssClass="icon-btn" OnClick="btnCancel_Click">
                    <i class="bi bi-x-lg"></i>
                </asp:LinkButton>
            </div>
            <asp:Label ID="lblModalError" runat="server" CssClass="message-alert error" Visible="false" style="margin-bottom:12px; display:block;" />
            <div class="form-grid">
                <div class="form-field">
                    <label for="<%= ddlUser.ClientID %>">Tenant</label>
                    <asp:DropDownList ID="ddlUser" runat="server" CssClass="select-sm" />
                </div>
                <div class="form-field">
                    <label for="<%= ddlProperty.ClientID %>">Property</label>
                    <asp:DropDownList ID="ddlProperty" runat="server" CssClass="select-sm" />
                </div>
                <div class="form-field">
                    <label for="<%= ddlRoom.ClientID %>">Room type</label>
                    <asp:DropDownList ID="ddlRoom" runat="server" CssClass="select-sm">
                        <asp:ListItem Value="Single Occupancy" Selected="True">Single Occupancy</asp:ListItem>
                        <asp:ListItem Value="Double Sharing">Double Sharing</asp:ListItem>
                        <asp:ListItem Value="Triple Sharing">Triple Sharing</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-field">
                    <label for="<%= txtMoveIn.ClientID %>">Move-in date</label>
                    <asp:TextBox ID="txtMoveIn" runat="server" TextMode="Date" CssClass="form-input" />
                </div>
                <div class="form-field">
                    <label for="<%= ddlDuration.ClientID %>">Duration (months)</label>
                    <asp:DropDownList ID="ddlDuration" runat="server" CssClass="select-sm">
                        <asp:ListItem Value="1">1 Month</asp:ListItem>
                        <asp:ListItem Value="3">3 Months</asp:ListItem>
                        <asp:ListItem Value="6" Selected="True">6 Months</asp:ListItem>
                        <asp:ListItem Value="12">12 Months</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-field">
                    <label for="<%= txtAmount.ClientID %>">Total amount (&#8377;)</label>
                    <asp:TextBox ID="txtAmount" runat="server" TextMode="Number" CssClass="form-input" placeholder="e.g. 6500" />
                </div>
                <div class="form-field full">
                    <label for="<%= ddlStatus.ClientID %>">Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="select-sm">
                        <asp:ListItem Value="Confirmed" Selected="True">Confirmed</asp:ListItem>
                        <asp:ListItem Value="Pending">Pending</asp:ListItem>
                        <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="modal-actions">
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-ghost" OnClick="btnCancel_Click" />
                <asp:Button ID="btnSave" runat="server" Text="Create Booking" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            </div>
        </div>
    </asp:Panel>

</asp:Content>
