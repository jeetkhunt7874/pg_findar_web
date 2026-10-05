<%@ Page Title="Manage Reviews - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Reviews.aspx.cs" Inherits="pg_findar.AdminPages.AdminReviews" %>
<%@ Import Namespace="pg_findar.Helpers" %>
<%@ Register Src="~/Controls/Pager.ascx" TagPrefix="pg" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="AdminContent" runat="server">

    <div class="page-head">
        <div>
            <h1>Manage Reviews</h1>
            <p>Monitor, moderate, and respond to user feedback across properties.</p>
        </div>
    </div>

    <div class="stat-grid cols-2">
        <div class="stat-card compact"><span class="stat-icon ic-teal"><i class="bi bi-chat-left-text-fill"></i></span><div><div class="stat-label">TOTAL REVIEWS</div><div class="stat-value"><asp:Literal ID="litTotal" runat="server" /></div></div></div>
        <div class="stat-card compact"><span class="stat-icon ic-amber"><i class="bi bi-star-fill"></i></span><div><div class="stat-label">AVG RATING</div><div class="stat-value"><asp:Literal ID="litAverage" runat="server" /><small style="font-weight:400;color:var(--muted)">/5</small></div></div></div>
    </div>

    <asp:Repeater ID="rptReviews" runat="server" OnItemCommand="rptReviews_ItemCommand">
        <HeaderTemplate><div class="review-list"></HeaderTemplate>
        <ItemTemplate>
            <article class="<%# Eval("CardCssClass") %>">
                <div class="review-who">
                    <span class="avatar <%# Eval("AvatarCssClass") %>"><%#: Eval("Initials") %></span>
                    <strong><%#: Eval("UserName") %></strong>
                    <small><i class="bi bi-calendar3"></i> <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %></small>
                </div>
                <div class="review-body">
                    <h4><%#: Eval("PropertyName") %></h4>
                    <div class="review-stars"><%# UiHelper.Stars(Eval("Rating")) %></div>
                    <p>&ldquo;<%#: Eval("Comment") %>&rdquo;</p>
                </div>
                <div class="review-tools">
                    <asp:LinkButton runat="server" CommandName="DeleteRow" CommandArgument='<%# Eval("Id") %>' CssClass="icon-btn danger" ToolTip="Remove review" CausesValidation="false" OnClientClick="return confirm('Remove this review permanently?');"><i class="bi bi-trash"></i></asp:LinkButton>
                </div>
            </article>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="panel empty-state">
        <i class="bi bi-chat-square"></i>No reviews yet.
    </asp:Panel>

    <section class="panel" style="margin-top:18px;">
        <pg:Pager ID="pager" runat="server" OnPageChanged="pager_PageChanged" />
    </section>
</asp:Content>
