<%@ Page Title="Users - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="pg_findar.AdminPages.AdminUsers" %>
<%@ Import Namespace="pg_findar.Helpers" %>
<%@ Register Src="~/Controls/Pager.ascx" TagPrefix="pg" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="page-head">
        <div>
            <h1>Users</h1>
            <p>Manage all registered users and their permissions.</p>
        </div>
        <div class="head-actions">
            <asp:LinkButton ID="btnAddUser" runat="server" CssClass="btn btn-primary" OnClick="btnAddUser_Click" CausesValidation="false"><i class="bi bi-person-plus"></i> Add User</asp:LinkButton>
        </div>
    </div>

    <!-- STAT CARDS -->
    <div class="stat-grid cols-3">
        <div class="stat-card compact"><span class="stat-icon ic-teal"><i class="bi bi-people"></i></span><div><div class="stat-label">Total Users</div><div class="stat-value"><asp:Literal ID="litTotal" runat="server" /></div></div></div>
        <div class="stat-card compact"><span class="stat-icon ic-amber"><i class="bi bi-shield-check"></i></span><div><div class="stat-label">Active Now</div><div class="stat-value"><asp:Literal ID="litActive" runat="server" /></div></div></div>
        <div class="stat-card compact"><span class="stat-icon ic-red"><i class="bi bi-person-slash"></i></span><div><div class="stat-label">Inactive</div><div class="stat-value"><asp:Literal ID="litInactive" runat="server" /></div></div></div>
    </div>

    <section class="panel">
        <div class="toolbar">
            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="search-box">
                <asp:LinkButton ID="btnSearch" runat="server" CssClass="search-ic" OnClick="btnSearch_Click" CausesValidation="false"><i class="bi bi-search"></i></asp:LinkButton>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by name or email..." />
            </asp:Panel>
            <div class="toolbar-right">
                <button type="button" class="btn btn-outline btn-sm" onclick="toggleFilters('userFilters');"><i class="bi bi-funnel"></i> Filters</button>
                <asp:LinkButton ID="btnExport" runat="server" CssClass="btn btn-outline btn-sm" OnClick="btnExport_Click" CausesValidation="false"><i class="bi bi-download"></i> Export</asp:LinkButton>
            </div>
        </div>

        <div id="userFilters" class="filter-bar <%= FiltersOpen ? "" : "hidden" %>">
            <label>Role:</label>
            <asp:DropDownList ID="ddlRoleFilter" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
            <label>Status:</label>
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
            <asp:LinkButton ID="btnReset" runat="server" CssClass="link-btn" OnClick="btnReset_Click" CausesValidation="false">Reset Filters</asp:LinkButton>
        </div>

        <div class="table-scroll">
            <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                <HeaderTemplate>
                    <table class="data-table">
                        <thead><tr><th>Name</th><th>Email</th><th>Phone</th><th>Role</th><th>Status</th><th>Actions</th></tr></thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><div class="cell-user"><span class="avatar <%# Eval("AvatarCssClass") %>"><%#: Eval("Initials") %></span><%#: Eval("FullName") %></div></td>
                        <td><%#: Eval("Email") %></td>
                        <td class="muted"><%#: Eval("Phone") %></td>
                        <td><span class="role-pill <%# Eval("RoleCssClass") %>"><%#: Eval("Role") %></span></td>
                        <td><span class="status-text <%# Eval("StatusCssClass") %>"><%#: Eval("StatusText") %></span></td>
                        <td class="actions">
                            <asp:LinkButton runat="server" CommandName="EditRow" CommandArgument='<%# Eval("Id") %>' CssClass="icon-btn" ToolTip="Edit" CausesValidation="false"><i class="bi bi-pencil"></i></asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("Id") %>' CssClass="icon-btn danger" ToolTip="Delete" CausesValidation="false" OnClientClick="return confirm('Delete this user and all of their bookings and reviews?');"><i class="bi bi-trash"></i></asp:LinkButton>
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
            <i class="bi bi-person-x"></i>No users match your search.
        </asp:Panel>

        <pg:Pager ID="pager" runat="server" OnPageChanged="pager_PageChanged" />
    </section>

    <!-- ADD / EDIT MODAL -->
    <asp:Panel ID="pnlModal" runat="server" Visible="false" CssClass="modal-backdrop">
        <div class="modal-card">
            <div class="modal-head">
                <h2><asp:Literal ID="litModalTitle" runat="server" /></h2>
                <asp:LinkButton ID="btnClose" runat="server" CssClass="icon-btn" OnClick="btnCancel_Click" CausesValidation="false"><i class="bi bi-x-lg"></i></asp:LinkButton>
            </div>
            <asp:Label ID="lblModalError" runat="server" CssClass="form-alert" Visible="false" />
            <div class="form-grid">
                <div class="form-field full"><label>Full name</label><asp:TextBox ID="txtName" runat="server" MaxLength="100" /></div>
                <div class="form-field"><label>Email</label><asp:TextBox ID="txtEmail" runat="server" MaxLength="150" TextMode="Email" /></div>
                <div class="form-field"><label>Phone</label><asp:TextBox ID="txtPhone" runat="server" MaxLength="20" /></div>
                <div class="form-field"><label>Role</label><asp:DropDownList ID="ddlRole" runat="server" /></div>
                <div class="form-field"><label>Status</label><asp:DropDownList ID="ddlStatus" runat="server" /></div>
                <div class="form-field full"><label><asp:Literal ID="litPasswordLabel" runat="server" /></label><asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="60" /></div>
            </div>
            <div class="modal-actions">
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-ghost" OnClick="btnCancel_Click" CausesValidation="false" />
                <asp:Button ID="btnSave" runat="server" Text="Save User" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
