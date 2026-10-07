<%@ Page Title="Users - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="pg_findar.AdminPages.AdminUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="page-head">
        <div>
            <h1>Users</h1>
            <p>Manage all registered users and their permissions.</p>
        </div>
        <div class="head-actions">
            <button type="button" class="btn btn-primary" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.remove('hidden');"><i class="bi bi-person-plus"></i> Add User</button>
        </div>
    </div>

    <!-- STAT CARDS -->
    <div class="stat-grid cols-3">
        <div class="stat-card compact"><span class="stat-icon ic-teal"><i class="bi bi-people"></i></span><div><div class="stat-label">Total Users</div><div class="stat-value">1,248</div></div></div>
        <div class="stat-card compact"><span class="stat-icon ic-amber"><i class="bi bi-shield-check"></i></span><div><div class="stat-label">Active Now</div><div class="stat-value">1,180</div></div></div>
        <div class="stat-card compact"><span class="stat-icon ic-red"><i class="bi bi-person-slash"></i></span><div><div class="stat-label">Inactive</div><div class="stat-value">68</div></div></div>
    </div>

    <section class="panel">
        <div class="toolbar">
            <div class="search-box">
                <button type="button" class="search-ic"><i class="bi bi-search"></i></button>
                <input type="text" placeholder="Search by name or email..." />
            </div>
            <div class="toolbar-right">
                <button type="button" class="btn btn-outline btn-sm" onclick="toggleFilters('userFilters');"><i class="bi bi-funnel"></i> Filters</button>
            </div>
        </div>

        <div id="userFilters" class="filter-bar hidden">
            <label>Role:</label>
            <select class="select-sm">
                <option>All Roles</option>
                <option>User</option>
                <option>Admin</option>
            </select>
            <label>Status:</label>
            <select class="select-sm">
                <option>All Statuses</option>
                <option>Active</option>
                <option>Inactive</option>
            </select>
            <a href="javascript:void(0);" class="link-btn">Reset Filters</a>
        </div>

        <div class="table-scroll">
            <table class="data-table">
                <thead><tr><th>Name</th><th>Email</th><th>Phone</th><th>Role</th><th>Status</th><th>Actions</th></tr></thead>
                <tbody>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-0">RS</span>Rahul Sharma</div></td>
                        <td>rahul.sharma@gmail.com</td>
                        <td class="muted">+91 98765 43210</td>
                        <td><span class="role-pill role-user">User</span></td>
                        <td><span class="status-text dot-active">Active</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-1">PP</span>Priya Patel</div></td>
                        <td>priya.patel@yahoo.com</td>
                        <td class="muted">+91 98765 43211</td>
                        <td><span class="role-pill role-user">User</span></td>
                        <td><span class="status-text dot-active">Active</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-2">AV</span>Aniket Verma</div></td>
                        <td>aniket.v@pgfinder.com</td>
                        <td class="muted">+91 98765 43212</td>
                        <td><span class="role-pill role-admin">Admin</span></td>
                        <td><span class="status-text dot-active">Active</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-3">SG</span>Sneha Gupta</div></td>
                        <td>sneha.g@outlook.com</td>
                        <td class="muted">+91 98765 43213</td>
                        <td><span class="role-pill role-user">User</span></td>
                        <td><span class="status-text dot-inactive">Inactive</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                    <tr>
                        <td><div class="cell-user"><span class="avatar av-4">VS</span>Vikram Singh</div></td>
                        <td>vikram.s@gmail.com</td>
                        <td class="muted">+91 98765 43214</td>
                        <td><span class="role-pill role-user">User</span></td>
                        <td><span class="status-text dot-active">Active</span></td>
                        <td class="actions">
                            <button type="button" class="icon-btn" title="Edit"><i class="bi bi-pencil"></i></button>
                            <button type="button" class="icon-btn danger" title="Delete"><i class="bi bi-trash"></i></button>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>

        <div class="pager-bar">
            <span class="pager-summary">Showing 1 to 5 of 1,248 users</span>
            <div class="pager-links">
                <span class="pg-btn current">1</span>
                <a href="#" class="pg-btn">2</a>
                <a href="#" class="pg-btn">3</a>
                <span class="pg-gap">...</span>
                <a href="#" class="pg-btn">250</a>
            </div>
        </div>
    </section>

    <!-- ADD / EDIT MODAL -->
    <asp:Panel ID="pnlModal" runat="server" CssClass="modal-backdrop hidden">
        <div class="modal-card">
            <div class="modal-head">
                <h2>Add User</h2>
                <button type="button" class="icon-btn" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');"><i class="bi bi-x-lg"></i></button>
            </div>
            <div class="form-grid">
                <div class="form-field full"><label>Full name</label><input type="text" placeholder="e.g. John Doe" /></div>
                <div class="form-field"><label>Email</label><input type="email" placeholder="user@example.com" /></div>
                <div class="form-field"><label>Phone</label><input type="text" placeholder="+91 98765 43210" /></div>
                <div class="form-field"><label>Role</label><select><option>User</option><option>Admin</option></select></div>
                <div class="form-field"><label>Status</label><select><option>Active</option><option>Inactive</option></select></div>
                <div class="form-field full"><label>Password</label><input type="password" /></div>
            </div>
            <div class="modal-actions">
                <button type="button" class="btn btn-ghost" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');">Cancel</button>
                <button type="button" class="btn btn-primary" onclick="document.getElementById('<%= pnlModal.ClientID %>').classList.add('hidden');">Save User</button>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
