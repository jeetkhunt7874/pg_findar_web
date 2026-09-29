<%@ Page Title="Blog & Stories" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Blog.aspx.cs" Inherits="pg_findar.Pages.Blog" %>

<asp:Content ID="headContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/css/blog.css?v=1") %>" />
</asp:Content>

<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- BLOG HERO -->
    <section class="blog-hero">
        <div class="section-container">
            <span class="blog-hero-badge"><i class="bi bi-journal-richtext"></i> Community Stories & Insights</span>
            <h1>PG Finder Blog & Stories</h1>
            <p>Helpful guides, budgeting tips, and real-life experiences from students, working professionals, and PG owners across India.</p>

            <!-- CATEGORY FILTER PILLS -->
            <div class="blog-categories">
                <button type="button" class="category-pill active" onclick="filterBlogCategory('all', this)">All Stories</button>
                <button type="button" class="category-pill" onclick="filterBlogCategory('guide', this)">PG Guides</button>
                <button type="button" class="category-pill" onclick="filterBlogCategory('student', this)">Student Life</button>
                <button type="button" class="category-pill" onclick="filterBlogCategory('city', this)">City Guides</button>
                <button type="button" class="category-pill" onclick="filterBlogCategory('safety', this)">Safety & Health</button>
            </div>
        </div>
    </section>

    <!-- BLOG CONTENT -->
    <section class="blog-content">
        <div class="section-container">
            <!-- FEATURED ARTICLE -->
            <article class="featured-post-card" data-category="guide">
                <div class="featured-image-wrap">
                    <span class="featured-badge"><i class="bi bi-star-fill"></i> Featured Guide</span>
                    <img src="<%= ResolveUrl("~/images/blog-featured.jpg") %>" alt="Student checking into modern PG" />
                </div>
                <div class="featured-content">
                    <div class="post-meta-top">
                        <span class="post-tag">PG Guide</span>
                        <span class="post-read-time"><i class="bi bi-clock"></i> 5 min read</span>
                    </div>
                    <h2 class="featured-title">The Ultimate Checklist: What to Look for Before Booking Your First PG</h2>
                    <p class="featured-excerpt">From meal hygiene and WiFi reliability to biometric access, water supply, and hidden security deposits — here is the complete checklist every student and professional needs before making a decision.</p>
                    <div class="post-author-row">
                        <div class="author-info">
                            <div class="author-avatar">AS</div>
                            <div class="author-details">
                                <span class="author-name">Ananya Sharma</span>
                                <span class="post-date">Sep 24, 2026</span>
                            </div>
                        </div>
                        <a href="javascript:void(0)" class="btn-read-post" onclick="showArticleNotice('The Ultimate Checklist')">
                            Read Article <i class="bi bi-arrow-right"></i>
                        </a>
                    </div>
                </div>
            </article>

            <!-- LATEST STORIES HEADER -->
            <div class="blog-section-header">
                <h2>Latest Articles & Stories</h2>
            </div>

            <!-- BLOG POSTS GRID -->
            <div class="blog-grid" id="blogGrid">
                <!-- Post 1 -->
                <article class="blog-card" data-category="safety">
                    <div class="blog-card-media">
                        <span class="blog-card-tag">Food & Health</span>
                        <img src="<%= ResolveUrl("~/images/pg-dining.jpg") %>" alt="PG Dining Area" />
                    </div>
                    <div class="blog-card-body">
                        <div class="blog-card-meta">
                            <span><i class="bi bi-clock"></i> 4 min read</span>
                            <span>Sep 20, 2026</span>
                        </div>
                        <h3 class="blog-card-title">Navigating PG Food: Tips for Eating Healthy Away from Home</h3>
                        <p class="blog-card-excerpt">How to balance hostel mess meals with nutritious snacks, fresh fruits, and simple hacks for staying energetic and healthy.</p>
                        <div class="blog-card-footer">
                            <div class="author-info">
                                <div class="author-avatar">VD</div>
                                <span class="author-name">Vikram Dave</span>
                            </div>
                            <a href="javascript:void(0)" class="btn-read-post" onclick="showArticleNotice('Navigating PG Food')">Read <i class="bi bi-arrow-right"></i></a>
                        </div>
                    </div>
                </article>

                <!-- Post 2 -->
                <article class="blog-card" data-category="student">
                    <div class="blog-card-media">
                        <span class="blog-card-tag">Student Life</span>
                        <img src="<%= ResolveUrl("~/images/Comfort Living PG.png") %>" alt="Comfort Living PG Room" />
                    </div>
                    <div class="blog-card-body">
                        <div class="blog-card-meta">
                            <span><i class="bi bi-clock"></i> 4 min read</span>
                            <span>Sep 18, 2026</span>
                        </div>
                        <h3 class="blog-card-title">Living on a Budget: How College Students Can Save Money in a PG</h3>
                        <p class="blog-card-excerpt">Smart strategies on managing monthly allowances, shared laundry schedules, transit passes, and avoiding unnecessary expenses.</p>
                        <div class="blog-card-footer">
                            <div class="author-info">
                                <div class="author-avatar">KV</div>
                                <span class="author-name">Karan Verma</span>
                            </div>
                            <a href="javascript:void(0)" class="btn-read-post" onclick="showArticleNotice('Living on a Budget')">Read <i class="bi bi-arrow-right"></i></a>
                        </div>
                    </div>
                </article>

                <!-- Post 3 -->
                <article class="blog-card" data-category="student">
                    <div class="blog-card-media">
                        <span class="blog-card-tag">Community</span>
                        <img src="<%= ResolveUrl("~/images/about.jpg") %>" alt="Students in PG lounge" />
                    </div>
                    <div class="blog-card-body">
                        <div class="blog-card-meta">
                            <span><i class="bi bi-clock"></i> 3 min read</span>
                            <span>Sep 14, 2026</span>
                        </div>
                        <h3 class="blog-card-title">Co-Living Etiquette: How to Be a Great Roommate in a Shared Room</h3>
                        <p class="blog-card-excerpt">Respecting study schedules, quiet hours, personal boundaries, and turning shared accommodation into lifelong friendships.</p>
                        <div class="blog-card-footer">
                            <div class="author-info">
                                <div class="author-avatar">RJ</div>
                                <span class="author-name">Rohan Joshi</span>
                            </div>
                            <a href="javascript:void(0)" class="btn-read-post" onclick="showArticleNotice('Co-Living Etiquette')">Read <i class="bi bi-arrow-right"></i></a>
                        </div>
                    </div>
                </article>

                <!-- Post 4 -->
                <article class="blog-card" data-category="city">
                    <div class="blog-card-media">
                        <span class="blog-card-tag">City Guide</span>
                        <img src="<%= ResolveUrl("~/images/Green Nest PG.png") %>" alt="Rajkot PG Building" />
                    </div>
                    <div class="blog-card-body">
                        <div class="blog-card-meta">
                            <span><i class="bi bi-clock"></i> 6 min read</span>
                            <span>Sep 10, 2026</span>
                        </div>
                        <h3 class="blog-card-title">Top 5 Student-Friendly Localities in Rajkot with Great PG Facilities</h3>
                        <p class="blog-card-excerpt">A neighborhood comparison covering public transit, distance to major universities, safety ratings, and average rent rates.</p>
                        <div class="blog-card-footer">
                            <div class="author-info">
                                <div class="author-avatar">PM</div>
                                <span class="author-name">Pooja Mehta</span>
                            </div>
                            <a href="javascript:void(0)" class="btn-read-post" onclick="showArticleNotice('Top Localities in Rajkot')">Read <i class="bi bi-arrow-right"></i></a>
                        </div>
                    </div>
                </article>

                <!-- Post 5 -->
                <article class="blog-card" data-category="safety">
                    <div class="blog-card-media">
                        <span class="blog-card-tag">Safety & Security</span>
                        <img src="<%= ResolveUrl("~/images/Sai Krupa PG.png") %>" alt="Secure PG Entrance" />
                    </div>
                    <div class="blog-card-body">
                        <div class="blog-card-meta">
                            <span><i class="bi bi-clock"></i> 5 min read</span>
                            <span>Sep 06, 2026</span>
                        </div>
                        <h3 class="blog-card-title">Safety First: Key Security Features Every Good PG Must Have</h3>
                        <p class="blog-card-excerpt">Why biometric gates, 24/7 CCTV surveillance, female warden presence, and verified emergency contacts matter when picking a PG.</p>
                        <div class="blog-card-footer">
                            <div class="author-info">
                                <div class="author-avatar">SP</div>
                                <span class="author-name">Dr. Sunita Patel</span>
                            </div>
                            <a href="javascript:void(0)" class="btn-read-post" onclick="showArticleNotice('Safety First in PGs')">Read <i class="bi bi-arrow-right"></i></a>
                        </div>
                    </div>
                </article>

                <!-- Post 6 -->
                <article class="blog-card" data-category="guide">
                    <div class="blog-card-media">
                        <span class="blog-card-tag">PG Owner Guide</span>
                        <img src="<%= ResolveUrl("~/images/signup-banner.jpg") %>" alt="Friendly Host Welcoming Tenant" />
                    </div>
                    <div class="blog-card-body">
                        <div class="blog-card-meta">
                            <span><i class="bi bi-clock"></i> 5 min read</span>
                            <span>Aug 29, 2026</span>
                        </div>
                        <h3 class="blog-card-title">How PG Owners Can Create a Welcoming and Transparent Community</h3>
                        <p class="blog-card-excerpt">Best practices for landlords on setting clear house agreements, prompt maintenance fixes, and building long-term tenant trust.</p>
                        <div class="blog-card-footer">
                            <div class="author-info">
                                <div class="author-avatar">AT</div>
                                <span class="author-name">Amit Trivedi</span>
                            </div>
                            <a href="javascript:void(0)" class="btn-read-post" onclick="showArticleNotice('PG Owner Guide')">Read <i class="bi bi-arrow-right"></i></a>
                        </div>
                    </div>
                </article>
            </div>

            <!-- NEWSLETTER / SUBSCRIBE CTA -->
            <div class="blog-cta-card">
                <div class="blog-cta-content">
                    <h3>Stay updated with student living tips</h3>
                    <p>Get the latest city guides, budget hacks, and PG recommendations delivered straight to your inbox.</p>
                </div>
                <div class="blog-cta-action">
                    <input type="email" id="txtNewsletterEmail" class="blog-cta-input" placeholder="Enter your email address" />
                    <button type="button" class="btn-blog-subscribe" onclick="handleNewsletterSubscribe()">Subscribe</button>
                </div>
            </div>
        </div>
    </section>

    <script>
        // Category filtering
        function filterBlogCategory(cat, btn) {
            var pills = document.querySelectorAll('.category-pill');
            pills.forEach(function (p) { p.classList.remove('active'); });
            btn.classList.add('active');

            var cards = document.querySelectorAll('#blogGrid .blog-card');
            cards.forEach(function (card) {
                var cardCat = card.getAttribute('data-category');
                if (cat === 'all' || cardCat === cat) {
                    card.style.display = 'flex';
                } else {
                    card.style.display = 'none';
                }
            });

            var featCard = document.querySelector('.featured-post-card');
            if (featCard) {
                var featCat = featCard.getAttribute('data-category');
                if (cat === 'all' || featCat === cat) {
                    featCard.style.display = 'grid';
                } else {
                    featCard.style.display = 'none';
                }
            }
        }

        function showArticleNotice(title) {
            alert('Opening article: "' + title + '"\nFull reading mode is coming soon!');
        }

        function handleNewsletterSubscribe() {
            var emailInput = document.getElementById('txtNewsletterEmail');
            var email = emailInput ? emailInput.value.trim() : '';
            if (!email || email.indexOf('@') === -1) {
                alert('Please enter a valid email address.');
                return;
            }
            alert('Thank you for subscribing to PG Finder stories & tips!');
            if (emailInput) emailInput.value = '';
        }

        // Highlight active navigation tab for Blog
        document.addEventListener('DOMContentLoaded', function () {
            var links = document.querySelectorAll('.nav-links a');
            links.forEach(function (link) {
                if (link.getAttribute('href') && link.getAttribute('href').indexOf('Blog.aspx') !== -1) {
                    link.classList.add('active-link');
                }
            });
        });
    </script>
</asp:Content>
