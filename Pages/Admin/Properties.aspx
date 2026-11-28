<%@ Page Title="Properties - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Properties.aspx.cs" Inherits="pg_findar.AdminPages.AdminProperties" %>
<%@ Import Namespace="pg_findar.Helpers" %>
<%@ Register Src="~/Controls/Pager.ascx" TagPrefix="pg" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="page-head">
        <div>
            <h1>All Properties</h1>
            <div class="breadcrumb">Admin &rsaquo; <b>Properties</b></div>
        </div>
        <div class="head-actions">
            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="search-box pill-search" style="min-width:260px;">
                <asp:LinkButton ID="btnSearch" runat="server" CssClass="search-ic" OnClick="btnSearch_Click" CausesValidation="false"><i class="bi bi-search"></i></asp:LinkButton>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search properties..." />
            </asp:Panel>
            <asp:LinkButton ID="btnAdd" runat="server" CssClass="btn btn-primary" OnClick="btnAdd_Click" CausesValidation="false"><i class="bi bi-plus-lg"></i> Add Property</asp:LinkButton>
        </div>
    </div>

    <!-- STAT CARDS -->
    <div class="stat-grid cols-4">
        <div class="stat-card"><div style="flex:1"><div class="stat-label">Total Properties</div><div class="stat-value"><asp:Literal ID="litTotal" runat="server" /></div></div><span class="stat-icon ic-grey"><i class="bi bi-buildings"></i></span></div>
        <div class="stat-card"><div style="flex:1"><div class="stat-label">Active</div><div class="stat-value stat-active"><asp:Literal ID="litActive" runat="server" /></div></div><span class="stat-icon ic-warm"><i class="bi bi-check-circle"></i></span></div>
        <div class="stat-card"><div style="flex:1"><div class="stat-label">Occupied</div><div class="stat-value"><asp:Literal ID="litOccupied" runat="server" /></div></div><span class="stat-icon ic-grey"><i class="bi bi-door-closed"></i></span></div>
        <div class="stat-card"><div style="flex:1"><div class="stat-label">Under Maintenance</div><div class="stat-value"><asp:Literal ID="litMaintenance" runat="server" /></div></div><span class="stat-icon ic-grey"><i class="bi bi-tools"></i></span></div>
    </div>

    <section class="panel">
        <div class="panel-head">
            <h2>Properties List</h2>
            <div class="toolbar-right">
                <button type="button" class="btn btn-outline btn-sm" onclick="toggleFilters('propFilters');"><i class="bi bi-funnel"></i> Filter</button>
            </div>
        </div>

        <div id="propFilters" class="filter-bar <%= ddlStatusFilter != null && ddlStatusFilter.SelectedIndex > 0 ? "" : "hidden" %>">
            <label>Status:</label>
            <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="select-sm" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
            <asp:LinkButton ID="btnReset" runat="server" CssClass="link-btn" OnClick="btnReset_Click" CausesValidation="false">Reset Filters</asp:LinkButton>
        </div>

        <div class="table-scroll">
            <asp:Repeater ID="rptProperties" runat="server" OnItemCommand="rptProperties_ItemCommand">
                <HeaderTemplate>
                    <table class="data-table">
                        <thead><tr><th>PROPERTY NAME</th><th>LOCATION</th><th>RENT (&#8377;)</th><th>ROOMS</th><th>STATUS</th><th>ACTION</th></tr></thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td>
                            <div class="cell-user">
                                <%# (bool)Eval("HasImage")
                                    ? "<img class=\"thumb\" src=\"" + ResolveUrl(Convert.ToString(Eval("ImageUrl"))) + "\" alt=\"\" />"
                                    : "<span class=\"thumb-ph\"><i class=\"bi bi-house-door\"></i></span>" %>
                                <div><strong><%#: Eval("Name") %></strong><small>ID: <%#: Eval("Code") %> &bull; <%#: Eval("PropertyType") %> (<%#: Eval("Gender") %>)</small></div>
                            </div>
                        </td>
                        <td><%#: Eval("Location") %></td>
                        <td class="num"><%# UiHelper.Money(Eval("Rent")) %></td>
                        <td><%#: Eval("Rooms") %></td>
                        <td><span class="<%# Eval("StatusCssClass") %>"><%#: Eval("StatusText") %></span></td>
                        <td class="actions">
                            <asp:LinkButton runat="server" CommandName="EditRow" CommandArgument='<%# Eval("Id") %>' CssClass="icon-btn" ToolTip="Edit" CausesValidation="false"><i class="bi bi-pencil"></i></asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("Id") %>' CssClass="icon-btn danger" ToolTip="Delete" CausesValidation="false" OnClientClick="return confirmDelete(this, 'Are you sure you want to delete this PG property?');"><i class="bi bi-trash"></i></asp:LinkButton>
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
            <i class="bi bi-building-x"></i>No properties match your search.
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
                <div class="form-field full"><label for="<%= txtName.ClientID %>">Property name</label><asp:TextBox ID="txtName" runat="server" MaxLength="120" /></div>
                <div class="form-field full"><label for="<%= txtLocation.ClientID %>">Location</label><asp:TextBox ID="txtLocation" runat="server" MaxLength="150" /></div>
                <div class="form-field"><label for="<%= txtRent.ClientID %>">Monthly rent (&#8377;)</label><asp:TextBox ID="txtRent" runat="server" TextMode="Number" /></div>
                <div class="form-field"><label for="<%= txtDeposit.ClientID %>">Security deposit (&#8377;)</label><asp:TextBox ID="txtDeposit" runat="server" TextMode="Number" /></div>
                <div class="form-field"><label for="<%= txtRooms.ClientID %>">Rooms</label><asp:TextBox ID="txtRooms" runat="server" TextMode="Number" /></div>
                <div class="form-field">
                    <label for="<%= ddlFoodIncluded.ClientID %>">Food Included</label>
                    <asp:DropDownList ID="ddlFoodIncluded" runat="server">
                        <asp:ListItem Value="1" Selected="True">Yes (Food Included)</asp:ListItem>
                        <asp:ListItem Value="0">No Food</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-field">
                    <label for="<%= ddlPropertyType.ClientID %>">Property Type</label>
                    <asp:DropDownList ID="ddlPropertyType" runat="server">
                        <asp:ListItem Value="PG">PG (Paying Guest)</asp:ListItem>
                        <asp:ListItem Value="Hostel">Hostel</asp:ListItem>
                        <asp:ListItem Value="Room">Room</asp:ListItem>
                        <asp:ListItem Value="Apartment">Apartment / Flat</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-field">
                    <label for="<%= ddlGender.ClientID %>">Suitable For (Gender)</label>
                    <asp:DropDownList ID="ddlGender" runat="server">
                        <asp:ListItem Value="Boys">Boys Only</asp:ListItem>
                        <asp:ListItem Value="Girls">Girls Only</asp:ListItem>
                        <asp:ListItem Value="Unisex">Both (Boys &amp; Girls / Co-ed)</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-field"><label for="<%= txtContactPhone.ClientID %>">Contact Phone</label><asp:TextBox ID="txtContactPhone" runat="server" MaxLength="20" placeholder="+91 98765 43210" /></div>
                <div class="form-field"><label for="<%= ddlStatus.ClientID %>">Status</label><asp:DropDownList ID="ddlStatus" runat="server" /></div>
                <div class="form-field full">
                    <label for="<%= fuImage.ClientID %>">Upload PG Image <span style="color:#ef4444;">*</span></label>
                    <asp:FileUpload ID="fuImage" runat="server" accept=".jpg,.jpeg,.png,.webp" CssClass="file-upload-input" />
                    <small class="upload-hint"><i class="bi bi-info-circle"></i> Allowed formats: <b>JPG, JPEG, PNG, WEBP</b> (Max 5 MB)</small>
                </div>
                <div class="form-field full">
                    <label for="<%= ddlImage.ClientID %>">Or Select Existing Gallery Image</label>
                    <asp:DropDownList ID="ddlImage" runat="server" />
                </div>
            </div>
            <div class="modal-actions">
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-ghost" OnClick="btnCancel_Click" CausesValidation="false" />
                <asp:Button ID="btnSave" runat="server" Text="Save Property" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
