<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="EventDetail" CodeFile="eventdetail.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" id="dvHeader" runat="server" style="padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="font-weight-bold text-9"><asp:Label ID="lblheadTitle" runat="server" Font-Size="34px"></asp:Label></h1>
                    <span class="sub-title "><asp:Label ID="lblSubtitle" runat="server"></asp:Label></span>
                </div>
                <div class="col-md-12 align-self-center order-1">
                    <ul class="breadcrumb breadcrumb-light d-block text-center">
                        <li><a href="#">Home</a></li>
                        <li class="active"><asp:Label ID="lblPosttype" runat="server"></asp:Label></li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    
    <div class="container py-4">
        <div class="row">
            <div class="col-lg-3 order-lg-2">
                <aside class="sidebar">
                    <h5 class="font-weight-bold pt-4">Related <asp:Label ID="lblType" runat="server"></asp:Label></h5>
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
                                            &nbsp;</div>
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
                <div class="blog-posts single-post">
                    <article class="post post-large blog-single-post border-0 m-0 p-0">
                        <div class="post-image ml-0">
                            <asp:Panel ID="pnlImage" runat="server">
                                <a href="#"><img src="#" runat="server" id="imgPost" class="img-fluid img-thumbnail img-thumbnail-no-borders rounded-0" alt="" /></a>
                            </asp:Panel>
                            <asp:Panel ID="pnlVideo" runat="server">
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                <iframe id="ifYtube"  style="width:100%; height:430px;" src="https://www.youtube.com/embed/5pEcLAWlDTM?si=70vR0gXWwXNykHkn" title="BOOK LAUNCH EVENT" frameborder="0" allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture" allowfullscreen=""></iframe>
                            </asp:Panel>
                        </div>
                        <div class="post-date ml-0">
                            <span class="day"><asp:Label ID="lblDay" runat="server"></asp:Label></span>
                            <span class="month"><asp:Label ID="lblMonth" runat="server"></asp:Label></span>
                        </div>
                        <div class="post-content ml-0">
                            <h2 class="font-weight-bold"><asp:Label ID="lblTitle" runat="server" Font-Size="28px"></asp:Label></h2>
                            <div class="post-meta">
                                <span><i class="far fa-user"></i>By <a href="#"><asp:Label ID="lblAuthor" runat="server"></asp:Label></a> </span>
                            </div>
                            <div id="dvDescription" runat="server"></div>
                            <h5 class="font-weight-bold pt-4"><asp:Label ID="lblRelLink" runat="server"></asp:Label></h5>
                            <asp:HyperLink id="hplRelLink" runat="server" target="_blank"  rel="noopener noreferrer"></asp:HyperLink>
                        </div>
                    </article>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(document).ready(function () {
            document.getElementById('ifYtube').src = document.getElementById("<%=HiddenField1.ClientID%>").value;
        })
    </script>
</asp:Content>


