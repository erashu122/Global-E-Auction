<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="Seminars_Conference" CodeFile="seminars_conference.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">Seminar / Conference</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
            </div>
        </div>
    </section>
    <div class="container py-4">
		<div class="row">
			<div class="col-lg-3 order-lg-2">
				<aside class="sidebar">
					<style>
                        .post-info a {
                            font-size:14px;
                        }
						article.post-large {
                            margin-left: 60px;
                            border-bottom: 1px solid rgba(0,0,0,.06);
                            margin-bottom: 50px;
                            padding-bottom: 20px;
                        }
						article.post-large h2 {
							margin-bottom: 5px;
							font-size: 28px !important;
						}
                    </style>
					<div class="input-group mb-3 pb-1"> 
                        <input class="form-control text-1" placeholder="Search..."  id="txtSearch" name="s" runat="server" type="text" maxlength="50" />
                        <span class="input-group-append"> 
                            <asp:LinkButton ID="lnkSearch" runat="server" OnClick="lnkSearch_Click" class="btn btn-dark text-1 p-2"><i class="fas fa-search m-2"></i></asp:LinkButton>
					    </span> 
                    </div>
                    <h5 class="font-weight-bold pt-4">Archives</h5>
					<ul class="nav nav-list flex-column mb-5" id="lstArchive" runat="server">
						
					</ul>
					<h5 class="font-weight-bold pt-4">Articles</h5>
					<div class="tabs tabs-dark mb-4 pb-2">
						<ul class="simple-post-list">
                            <asp:Repeater ID="rptArticles" runat="server">
                                <ItemTemplate>
                                    <li>
                                        <div class="post-image">
                                            <div class="img-thumbnail img-thumbnail-no-borders d-block">
                                                <a href='<%# Eval("newslink") %>'>
                                                    <img src="<%# Eval("RefImages") %>"" width="50" height="50" alt="">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="post-info">
                                            <a href='<%# Eval("newslink") %>'><%# Eval("Title") %></a>
                                            <div class="post-meta"><%# Eval("NewsDate") %></div>
                                        </div>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
							
						</ul>
							
					</div>
					<h5 class="font-weight-bold pt-4">News</h5>
					<div class="tabs tabs-dark mb-4 pb-2">
						<ul class="simple-post-list">
                            <asp:Repeater ID="rpt_News" runat="server">
                                <ItemTemplate>
                                    <li>
                                        <div class="post-image">
                                            <div class="img-thumbnail img-thumbnail-no-borders d-block">
                                                <a href='<%# Eval("newslink") %>'>
                                                    <img src="<%# Eval("RefImages") %>"" width="50" height="50" alt="">
                                                </a>
                                            </div>
                                        </div>
                                        <div class="post-info">
                                           <a href='<%# Eval("newslink") %>'><%# Eval("Title") %></a>
                                            <div class="post-meta"><%# Eval("NewsDate") %></div>
                                        </div>
                                    </li>
                                </ItemTemplate>
                            </asp:Repeater>
						</ul>
					</div>
				</aside>
			</div>
			<div class="col-lg-9 order-lg-1">
				<div class="blog-posts">
                    <asp:Repeater ID="rptConference" runat="server">
                        <ItemTemplate>
                            <article class="post post-large">
                                <div class="post-image">
                                    <%# Eval("ContentElem") %>
                                </div>
                                <div class="post-date">
                                    <span class="day"><%# Eval("NewsDay") %></span>
                                    <span class="month"><%# Eval("NewsMonth") %></span>
                                </div>
                                <div class="post-content">
                                    <h2 class="font-weight-semibold text-6 line-height-3 mb-3">
                                        <a href='<%# Eval("newslink") %>'><%# Eval("Title") %></a></h2>
                                    <p><%# Eval("Description") %></p>
                                    <div class="post-meta">
                                        <span><i class="far fa-user"></i>By <a href="#"><%# Eval("Author") %></a> </span>
                                        <span class="d-block d-sm-inline-block float-sm-right mt-3 mt-sm-0">
                                            <a href='<%# Eval("newslink") %>' class="btn btn-xs btn-light text-1 text-uppercase">Read More</a></span>
                                    </div>
                                </div>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>	
                    <div id="pg" runat="server"></div>
					<%--<ul class="pagination float-right">
						<li class="page-item"><a class="page-link" href="#"><i class="fas fa-angle-left"></i></a></li>
						<li class="page-item active"><a class="page-link" href="#">1</a></li>
						<li class="page-item"><a class="page-link" href="#">2</a></li>
						<li class="page-item"><a class="page-link" href="#">3</a></li>
						<li class="page-item"><a class="page-link" href="#"><i class="fas fa-angle-right"></i></a></li>
					</ul>--%>
				</div>
			</div>
		</div>
	</div>
</asp:Content>

