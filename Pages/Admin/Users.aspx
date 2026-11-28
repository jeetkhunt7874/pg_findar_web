<%@ Page Title="Users - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="pg_findar.AdminPages.AdminUsers" %>
<%@ Register Src="~/Controls/Pager.ascx" TagPrefix="pg" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- PAGE HEADER -->
    <div class="page-head">
        <div>
            <h1>Users</h1>
            <p>Manage all registered users and their permissions.</p>
        </div>
        <div class="head-actions">
            <asp:LinkButton ID="btnAddUser" runat="server" CssClass="btn btn-primary" OnClick="btnAddUser_Click">
                <i class="bi bi-person-plus"></i> Add User
            </asp:LinkButton>
        </div>
    </div>

    <!-- STAT CARDS -->
    <div class="stat-grid cols-3">
        <div class="stat-card compact">
            <span class="stat-icon ic-teal"><i class="bi bi-people"></i></span>
            <div>
                <div class="stat-label">Total Users</div>
                <div class="stat-value"><asp:Literal ID="litTotal" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card compact">
            <span class="stat-icon ic-amber"><i class="bi bi-shield-check"></i></span>
            <div>
                <div class="stat-label">Active Users</div>
                <div class="stat-value"><asp:Literal ID="litActive" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card compact">
            <span class="stat-icon ic-red"><i class="bi bi-person-slash"></i></span>
            <div>
                <div class="stat-label">Inactive Users</div>
                <div class="stat-value"><asp:Literal ID="litInactive" runat="server">0</asp:Literal></div>
            </div>
        </div>
    </div>

    <!-- USERS TABLE PANEL -->
    <section class="panel">
        <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="toolbar">
            <div class="search-box">
                <asp:LinkButton ID="btnSearch" runat="server" CssClass="search-ic" OnClick="btnSearch_Click">
                    <i class="bi bi-search"></i>
                </asp:LinkButton>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by name, email, or phone..." AutoPostBack="true" OnTextChanged="btnSearch_Click" />
            </div>
            <div class="toolbar-right">
                <button type="button" class="btn btn-outline btn-sm" onclick="toggleFilters('userFilters');"><i class="bi bi-funnel"></i> Filters</button>
            </div>
        </asp:Panel>

        <div id="userFilters" class='filter-bar <%= FiltersOpen ? "" : "hidden" %>'>
            <label>Role:</label>
            <asp:DropDownList ID="ddlRoleFilter" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                <asp:ListItem Value="" Text="All Roles" />
                <asp:ListItem Value="User" Text="User" />
                <asp:ListItem Value="Admin" Text="Admin" />
            </asp:DropDownList>
            <label>Status:</label>
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                <asp:ListItem Value="" Text="All Statuses" />
                <asp:ListItem Value="1" Text="Active" />
                <asp:ListItem Value="0" Text="Inactive" />
            </asp:DropDownList>
            <asp:LinkButton ID="btnReset" runat="server" CssClass="link-btn" OnClick="btnReset_Click">Reset Filters</asp:LinkButton>
        </div>

        <div class="table-scroll">
            <table class="data-table">
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Email</th>
                        <th>Phone</th>
                        <th>Role</th>
                        <th>Status</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <div class="cell-user">
                                        <span class='avatar <%# GetAvatarClass(Container.ItemIndex) %>'><%#: GetInitials(Eval("Username")) %></span>
                                        <strong><%#: Eval("Username") %></strong>
                                    </div>
                                </td>
                                <td><%#: Eval("Email") %></td>
                                <td class="muted"><%#: string.IsNullOrWhiteSpace(Eval("phone") as string) ? "-" : Eval("phone") %></td>
                                <td>
                                    <span class='role-pill <%# GetRoleCssClass(Eval("userRole")) %>'><%#: Eval("userRole") %></span>
                                </td>
                                <td>
                                    <span class='status-text <%# Convert.ToBoolean(Eval("isActive")) ? "dot-active" : "dot-inactive" %>'>
                                        <%# Convert.ToBoolean(Eval("isActive")) ? "Active" : "Inactive" %>
                                    </span>
                                </td>
                                <td class="actions">
                                    <asp:LinkButton ID="btnEdit" runat="server" CssClass="icon-btn" title="Edit" CommandName="EditUser" CommandArgument='<%# Eval("UserID") %>'>
                                        <i class="bi bi-pencil"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CssClass="icon-btn danger" title="Delete" CommandName="DeleteUser" CommandArgument='<%# Eval("UserID") %>' OnClientClick="return confirmDelete(this, 'Are you sure you want to delete this user?');">
                                        <i class="bi bi-trash"></i>
                                    </asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="empty-state" style="padding:40px; text-align:center;">
            <i class="bi bi-people" style="font-size:36px; color:#94a3b8; display:block; margin-bottom:12px;"></i>
            <p style="color:#64748b; font-size:15px; margin:0;">No users found matching your search or filter.</p>
        </asp:Panel>

        <pg:Pager ID="pager" runat="server" OnPageChanged="pager_PageChanged" />
    </section>

    <!-- ADD / EDIT USER MODAL -->
    <asp:Panel ID="pnlModal" runat="server" CssClass="modal-backdrop" Visible="false">
        <div class="modal-card">
            <div class="modal-head">
                <h2><asp:Literal ID="litModalTitle" runat="server" Text="Add User" /></h2>
                <asp:LinkButton ID="btnClose" runat="server" CssClass="icon-btn" OnClick="btnCancel_Click" CausesValidation="false">
                    <i class="bi bi-x-lg"></i>
                </asp:LinkButton>
            </div>
            <asp:Label ID="lblModalError" runat="server" CssClass="alert alert-danger" Visible="false" style="display:block; margin:10px 0; color:#dc2626; font-size:13px;" />
            <div class="form-grid">
                <div class="form-field full">
                    <label for="<%= txtName.ClientID %>">Full Name *</label>
                    <asp:TextBox ID="txtName" runat="server" placeholder="e.g. John Doe" />
                </div>
                <div class="form-field">
                    <label for="<%= txtEmail.ClientID %>">Email Address *</label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" placeholder="user@example.com" />
                </div>
                <div class="form-field">
                    <label for="<%= txtPhone.ClientID %>">Phone Number</label>
                    <asp:TextBox ID="txtPhone" runat="server" placeholder="+91 98765 43210" />
                </div>
                <div class="form-field">
                    <label for="<%= ddlRole.ClientID %>">Role</label>
                    <asp:DropDownList ID="ddlRole" runat="server">
                        <asp:ListItem Value="User" Text="User" />
                        <asp:ListItem Value="Admin" Text="Admin" />
                    </asp:DropDownList>
                </div>
                <div class="form-field">
                    <label for="<%= ddlStatus.ClientID %>">Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server">
                        <asp:ListItem Value="1" Text="Active" />
                        <asp:ListItem Value="0" Text="Inactive" />
                    </asp:DropDownList>
                </div>
                <div class="form-field full">
                    <label for="<%= txtPassword.ClientID %>"><asp:Literal ID="litPasswordLabel" runat="server" Text="Password *" /></label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" placeholder="Enter password" />
                </div>
            </div>
            <div class="modal-actions">
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-ghost" Text="Cancel" OnClick="btnCancel_Click" CausesValidation="false" />
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save User" OnClick="btnSave_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
