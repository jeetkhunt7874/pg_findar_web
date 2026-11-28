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
                        <span class="avatar <%# GetAvatarClass(Container.ItemIndex) %>"><%#: GetInitials(Eval("UserName")) %></span>
                        <strong><%#: Eval("UserName") %></strong>
                        <small><i class="bi bi-calendar3"></i> <%# Eval("CreatedDate", "{0:MMM dd, yyyy}") %></small>
                    </div>
                    <div class="review-body">
                        <h4><%#: Eval("PropertyName") %></h4>
                        <div class="review-stars">
                            <%# RenderStars(Eval("Rating")) %>
                        </div>
                        <p>&ldquo;<%#: Eval("Comment") %>&rdquo;</p>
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
            <div class="empty-state-card">
                <i class="bi bi-chat-square-dots"></i>
                <h3>No Reviews Found</h3>
                <p>There are currently no reviews submitted by tenants.</p>
            </div>
        </asp:Panel>
    </div>

    <!-- DYNAMIC PAGER -->
    <section class="panel" style="margin-top:18px;">
        <pg:Pager ID="pager" runat="server" OnPageChanged="pager_PageChanged" />
    </section>

    <!-- CONTACT INQUIRIES SECTION (DYNAMIC FROM ContactMessages) -->
    <section id="messagesSection" class="panel" style="margin-top:24px;">
        <div class="panel-head">
            <h2>Contact Messages (<asp:Literal ID="litMsgCount" runat="server" Text="0" />)</h2>
        </div>

        <div class="review-list" style="padding: 0 22px 22px 22px;">
            <asp:Repeater ID="rptMessages" runat="server" OnItemCommand="rptMessages_ItemCommand">
                <ItemTemplate>
                    <article class="review-card">
                        <div class="review-who">
                            <span class="avatar <%# GetAvatarClass(Container.ItemIndex) %>"><%#: GetInitials(Eval("FullName")) %></span>
                            <strong><%#: Eval("FullName") %></strong>
                            <small><i class="bi bi-envelope"></i> <%#: Eval("Email") %></small>
                            <small><i class="bi bi-telephone"></i> <%#: string.IsNullOrWhiteSpace(Convert.ToString(Eval("Phone"))) ? "-" : Eval("Phone") %></small>
                            <small><i class="bi bi-calendar3"></i> <%# Eval("CreatedAt", "{0:MMM dd, yyyy}") %></small>
                        </div>
                        <div class="review-body">
                            <h4><%#: Eval("Subject") %></h4>
                            <p><%#: Eval("Message") %></p>
                        </div>
                        <div class="review-tools">
                            <asp:LinkButton ID="btnDeleteMsg" runat="server" CssClass="icon-btn danger" CommandName="DeleteMessage" CommandArgument='<%# Eval("MessageId") %>' title="Delete message" OnClientClick="return confirmDelete(this, 'Are you sure you want to delete this inquiry message?');">
                                <i class="bi bi-trash"></i>
                            </asp:LinkButton>
                        </div>
                    </article>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlEmptyMessages" runat="server" Visible="false">
                <div class="empty-state-card">
                    <i class="bi bi-envelope-open"></i>
                    <h3>No Contact Inquiries</h3>
                    <p>No messages have been submitted through the Contact Us form yet.</p>
                </div>
            </asp:Panel>
        </div>
    </section>

</asp:Content>
