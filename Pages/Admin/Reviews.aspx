<%@ Page Title="Manage Reviews - Admin Panel" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="Reviews.aspx.cs" Inherits="pg_findar.AdminPages.AdminReviews" %>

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
        <div class="stat-card compact"><span class="stat-icon ic-teal"><i class="bi bi-chat-left-text-fill"></i></span><div><div class="stat-label">TOTAL REVIEWS</div><div class="stat-value">142</div></div></div>
        <div class="stat-card compact"><span class="stat-icon ic-amber"><i class="bi bi-star-fill"></i></span><div><div class="stat-label">AVG RATING</div><div class="stat-value">4.8<small style="font-weight:400;color:var(--muted)">/5</small></div></div></div>
    </div>

    <div class="review-list">
        <article class="review-card">
            <div class="review-who">
                <span class="avatar av-0">AS</span>
                <strong>Aarav Sharma</strong>
                <small><i class="bi bi-calendar3"></i> Oct 02, 2024</small>
            </div>
            <div class="review-body">
                <h4>Green Park Luxury PG</h4>
                <div class="review-stars"><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i></div>
                <p>&ldquo;Excellently managed property with high cleanliness standards, great food, and responsive admin team. Highly recommended!&rdquo;</p>
            </div>
            <div class="review-tools">
                <button type="button" class="icon-btn danger" title="Remove review"><i class="bi bi-trash"></i></button>
            </div>
        </article>

        <article class="review-card">
            <div class="review-who">
                <span class="avatar av-1">DJ</span>
                <strong>Divya Joshi</strong>
                <small><i class="bi bi-calendar3"></i> Sep 28, 2024</small>
            </div>
            <div class="review-body">
                <h4>Sunshine Haven PG</h4>
                <div class="review-stars"><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-off"></i></div>
                <p>&ldquo;Spacious rooms and prompt maintenance support. Great location close to tech parks.&rdquo;</p>
            </div>
            <div class="review-tools">
                <button type="button" class="icon-btn danger" title="Remove review"><i class="bi bi-trash"></i></button>
            </div>
        </article>

        <article class="review-card">
            <div class="review-who">
                <span class="avatar av-2">RP</span>
                <strong>Rajesh Patel</strong>
                <small><i class="bi bi-calendar3"></i> Sep 25, 2024</small>
            </div>
            <div class="review-body">
                <h4>Comfort Stays Boys PG</h4>
                <div class="review-stars"><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i></div>
                <p>&ldquo;Very affordable rent with good Wi-Fi speed and laundry facility. Staff is polite and helpful.&rdquo;</p>
            </div>
            <div class="review-tools">
                <button type="button" class="icon-btn danger" title="Remove review"><i class="bi bi-trash"></i></button>
            </div>
        </article>

        <article class="review-card">
            <div class="review-who">
                <span class="avatar av-3">MR</span>
                <strong>Meera Roy</strong>
                <small><i class="bi bi-calendar3"></i> Sep 18, 2024</small>
            </div>
            <div class="review-body">
                <h4>Urban Living Girls Hostel</h4>
                <div class="review-stars"><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i><i class="bi bi-star-fill star-on"></i></div>
                <p>&ldquo;Safe environment for working professionals with 24/7 security guards and biometrics.&rdquo;</p>
            </div>
            <div class="review-tools">
                <button type="button" class="icon-btn danger" title="Remove review"><i class="bi bi-trash"></i></button>
            </div>
        </article>
    </div>

    <section class="panel" style="margin-top:18px;">
        <div class="pager-bar">
            <span class="pager-summary">Showing 1 to 4 of 142 reviews</span>
            <div class="pager-links">
                <span class="pg-btn current">1</span>
                <a href="#" class="pg-btn">2</a>
                <a href="#" class="pg-btn">3</a>
                <span class="pg-gap">...</span>
                <a href="#" class="pg-btn">36</a>
            </div>
        </div>
    </section>
</asp:Content>
