<%@ Page Title="Properties - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Properties.aspx.cs" Inherits="pg_findar.AdminPages.AdminProperties" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="page-head">
        <div>
            <h1>All Properties</h1>
            <div class="breadcrumb">Admin &rsaquo; <b>Properties</b></div>
        </div>
        <div class="head-actions">
            <div class="search-box pill-search" style="min-width:260px;">
                <button type="button" class="search-ic"><i class="bi bi-search"></i></button>
                <input type="text" placeholder="Search properties..." />
            </div>
            <button type="button" class="btn btn-primary" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.remove('hidden');"><i class="bi bi-plus-lg"></i> Add Property</button>
        </div>
    </div>

    <!-- STAT CARDS -->
    <div class="stat-grid cols-4">
        <div class="stat-card"><div style="flex:1"><div class="stat-label">Total Properties</div><div class="stat-value">48</div></div><span class="stat-icon ic-grey"><i class="bi bi-buildings"></i></span></div>
        <div class="stat-card"><div style="flex:1"><div class="stat-label">Active</div><div class="stat-value" style="color:#8a5300">42</div></div><span class="stat-icon ic-warm"><i class="bi bi-check-circle"></i></span></div>
        <div class="stat-card"><div style="flex:1"><div class="stat-label">Occupied</div><div class="stat-value">36</div></div><span class="stat-icon ic-grey"><i class="bi bi-door-closed"></i></span></div>
        <div class="stat-card"><div style="flex:1"><div class="stat-label">Under Maintenance</div><div class="stat-value">6</div></div><span class="stat-icon ic-grey"><i class="bi bi-tools"></i></span></div>
    </div>

    <section class="panel">
        <div class="panel-head">
            <h2>Properties List</h2>
            <div class="toolbar-right">
                <button type="button" class="btn btn-outline btn-sm" onclick="toggleFilters('propFilters');"><i class="bi bi-funnel"></i> Filter</button>
            </div>
        </div>

        <div id="propFilters" class="filter-bar hidden">
            <label>Status:</label>
            <select class="select-sm">
                <option>All Statuses</option>
                <option>Active</option>
                <option>Occupied</option>
                <option>Maintenance</option>
            </select>
            <a href="javascript:void(0);" class="link-btn">Reset Filters</a>
        </div>

        <div class="table-scroll">
            <table class="data-table">
                <thead><tr><th>PROPERTY NAME</th><th>LOCATION</th><th>RENT (&#8377;)</th><th>ROOMS</th><th>STATUS</th><th>ACTION</th></tr></thead>
                <tbody>
                    <tr>
                        <td>
                            <div class="cell-user">
                                <span class="thumb-ph"><i class="bi bi-house-door"></i></span>
                                <div><strong>Green Park Luxury PG</strong><small>ID: PG-1001</small></div>
                            </div>
                        </td>
                        <td>Koramangala, Bangalore</td>
                        <td class="num">&#8377;12,500</td>
                        <td>24</td>
                        <td><span class="badge badge-green">Active</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="cell-user">
                                <span class="thumb-ph"><i class="bi bi-house-door"></i></span>
                                <div><strong>Sunshine Haven PG</strong><small>ID: PG-1002</small></div>
                            </div>
                        </td>
                        <td>Indiranagar, Bangalore</td>
                        <td class="num">&#8377;15,000</td>
                        <td>18</td>
                        <td><span class="badge badge-green">Active</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="cell-user">
                                <span class="thumb-ph"><i class="bi bi-house-door"></i></span>
                                <div><strong>Comfort Stays Boys PG</strong><small>ID: PG-1003</small></div>
                            </div>
                        </td>
                        <td>HSR Layout, Bangalore</td>
                        <td class="num">&#8377;9,800</td>
                        <td>30</td>
                        <td><span class="badge badge-green">Active</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="cell-user">
                                <span class="thumb-ph"><i class="bi bi-house-door"></i></span>
                                <div><strong>Urban Living Girls Hostel</strong><small>ID: PG-1004</small></div>
                            </div>
                        </td>
                        <td>Whitefield, Bangalore</td>
                        <td class="num">&#8377;14,200</td>
                        <td>20</td>
                        <td><span class="badge badge-green">Active</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="cell-user">
                                <span class="thumb-ph"><i class="bi bi-house-door"></i></span>
                                <div><strong>Royal Residency PG</strong><small>ID: PG-1005</small></div>
                            </div>
                        </td>
                        <td>Electronic City, Bangalore</td>
                        <td class="num">&#8377;11,000</td>
                        <td>16</td>
                        <td><span class="badge badge-amber">Maintenance</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="pager-bar">
            <span class="pager-summary">Showing 1 to 5 of 48 properties</span>
            <div class="pager-links">
                <span class="pg-btn current">1</span>
                <a href="#" class="pg-btn">2</a>
                <a href="#" class="pg-btn">3</a>
                <span class="pg-gap">...</span>
                <a href="#" class="pg-btn">10</a>
            </div>
        </div>
    </section>

    <!-- ADD / EDIT MODAL -->
    <asp:Panel ID="pnlModal" runat="server" CssClass="modal-backdrop hidden">
        <div class="modal-card">
            <div class="modal-head">
                <h2>Add Property</h2>
                <button type="button" class="icon-btn" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');"><i class="bi bi-x-lg"></i></button>
            </div>
            <div class="form-grid">
                <div class="form-field full"><label>Property name</label><input type="text" placeholder="e.g. Green Park PG" /></div>
                <div class="form-field full"><label>Location</label><input type="text" placeholder="e.g. Koramangala, Bangalore" /></div>
                <div class="form-field"><label>Monthly rent (&#8377;)</label><input type="number" placeholder="12500" /></div>
                <div class="form-field"><label>Rooms</label><input type="number" placeholder="24" /></div>
                <div class="form-field"><label>Status</label><select><option>Active</option><option>Occupied</option><option>Maintenance</option></select></div>
                <div class="form-field"><label>Photo</label><select><option>(no photo)</option></select></div>
            </div>
            <div class="modal-actions">
                <button type="button" class="btn btn-ghost" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');">Cancel</button>
                <button type="button" class="btn btn-primary" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');">Save Property</button>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
