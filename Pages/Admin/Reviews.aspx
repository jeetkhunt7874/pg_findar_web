<%@ Page Title="Manage Reviews - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Reviews.aspx.cs" Inherits="pg_findar.AdminPages.AdminReviews" %>
<%@ Register Src="~/Controls/Pager.ascx" TagPrefix="pg" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <!-- PAGE HEADER -->
    <div class="page-head">
        <div>
            <h1>Manage Reviews</h1>
            <p>Monitor, moderate, and respond to user feedback across properties.</p>
        </div>
    </div>

    <!-- STAT CARDS: DYNAMIC TOTAL REVIEWS & AVERAGE RATING -->
    <div class="stat-grid cols-2">
        <div class="stat-card compact">
            <span class="stat-icon ic-teal"><i class="bi bi-chat-left-text-fill"></i></span>
            <div>
                <div class="stat-label">TOTAL REVIEWS</div>
                <div class="stat-value"><asp:Literal ID="litTotal" runat="server">0</asp:Literal></div>
            </div>
        </div>
        <div class="stat-card compact">
            <span class="stat-icon ic-amber"><i class="bi bi-star-fill"></i></span>
            <div>
                <div class="stat-label">AVG RATING</div>
                <div class="stat-value"><asp:Literal ID="litAverage" runat="server">0.0</asp:Literal><small style="font-weight:400;color:var(--muted)">/5</small></div>
            </div>
        </div>
    </div>

    <!-- REVIEWS LIST: DYNAMIC REPEATER -->
    <div class="review-list">
        <asp:Repeater ID="rptReviews" runat="server" OnItemCommand="rptReviews_ItemCommand">
            <ItemTemplate>
                <article class="review-card">
                    <div class="review-who">
                        <span class="avatar <%# GetAvatarClass(Container.ItemIndex) %>"><%# GetInitials(Eval("UserName")) %></span>
                        <strong><%# Eval("UserName") %></strong>
                        <small><i class="bi bi-calendar3"></i> <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %></small>
                    </div>
                    <div class="review-body">
                        <h4><%# Eval("PropertyName") %></h4>
                        <div class="review-stars">
                            <%# RenderStars(Eval("Rating")) %>
                        </div>
                        <p>&ldquo;<%# Eval("Comment") %>&rdquo;</p>
                    </div>
                    <div class="review-tools">
                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="icon-btn danger" CommandName="DeleteReview" CommandArgument='<%# Eval("Id") %>' title="Remove review" OnClientClick="return confirmDelete(this, 'Are you sure you want to delete this review?');">
                            <i class="bi bi-trash"></i>
                        </asp:LinkButton>
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
            <div style="background:#fff; border-radius:16px; padding:48px 24px; text-align:center; color:#64748b; border:1px solid #e2e8f0; margin-top:12px;">
                <i class="bi bi-chat-square-dots" style="font-size:36px; color:#94a3b8; display:block; margin-bottom:12px;"></i>
                <h3 style="font-size:18px; color:#1e293b; margin-bottom:6px;">No Reviews Found</h3>
                <p style="font-size:14px; margin:0;">There are currently no reviews submitted by tenants.</p>
            </div>
        </asp:Panel>
    </div>

    <!-- DYNAMIC PAGER -->
    <section class="panel" style="margin-top:18px;">
        <pg:Pager ID="pager" runat="server" OnPageChanged="pager_PageChanged" />
    </section>

</asp:Content>
