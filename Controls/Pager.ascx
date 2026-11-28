<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Pager.ascx.cs" Inherits="pg_findar.Controls.Pager" %>

<div class="pager-bar">
    <span class="pager-summary"><asp:Literal ID="litSummary" runat="server" /></span>
    <div class="pager-links">
        <asp:Repeater ID="rptPages" runat="server" OnItemCommand="rptPages_ItemCommand">
            <ItemTemplate>
                <asp:LinkButton runat="server" CommandName="Go" CommandArgument='<%# Eval("PageIndex") %>'
                    CssClass='<%# Eval("CssClass") %>' Text='<%# Eval("Text") %>'
                    Visible='<%# !(bool)Eval("IsGap") %>' Enabled='<%# (bool)Eval("Enabled") %>' />
                <asp:Label runat="server" CssClass="pg-gap" Text="..." Visible='<%# (bool)Eval("IsGap") %>' />
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>
