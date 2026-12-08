<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="mailer" CodeFile="upcoming_auct.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   <div class="top_wrapper   no-transparent">

        <div class="header_page basic background_image" style="background-image: url(assets/img/default_header.jpg); background-repeat: no-repeat; -webkit-background-size: cover; -moz-background-size: cover; -o-background-size: cover; background-size: cover; color: #2f383d;">
            <div class="container">
                <style>
                    .breadcrumbs_c {
                        color: #fff;
                        font-size: 13px;
                    }

                    h1.title {
                        color: #fff !important;
                        font-size: 50px;
                    }
                </style>
                <style>
                .vc_col-sm-12 {
                    padding:0px;
                    padding-bottom: 10px;                                        
                }
                #gvAddUser td, #gvRemUser td, 
                #gvAddUser th , #gvRemUser th {
                    color: black;
                    padding: 5px;
                    font-size:13px;
                }
                marquee {
                    color: red;   
                    font-size:100%;
                    
                }
                .row-dynamic-el .header h2:after {
                    background: none;
                }
                .vc_col-sm-6, .vc_col-sm-3, .vc_col-sm-9 {
                    padding: 0px;
                                         
                }
                #gvLiveTender th , #gvUpCTender th, #gvLiveTender td , #gvUpCTender td {
                    color: black;
                    padding: 5px;
                    font-size:13px;
                }
                #gvAddUser td a, #gvRemUser td a, #gvSaleListing td a,#gvLiveTender td a, #gvUpCTender td a{
                    border: 1px solid #009dcd;
                    background: #009dcd;
                    color: white;
                    padding: 5px 8px;
                    border-radius: 5px;
                    -webkit-animation-name: example; /* Safari 4.0 - 8.0 */
                    -webkit-animation-duration: 2s; /* Safari 4.0 - 8.0 */
                    animation-name: example;
                    animation-duration: 1s;white-space: nowrap;
                    animation-iteration-count: infinite;
                }

/* Safari 4.0 - 8.0 */
                @-webkit-keyframes example {
                    0% {
                        background-color: #009dcd;
                        color: white;
                    }

                    50% {
                        background-color: white;
                        color: #009dcd;
                    }

                    100% {
                        background-color: #009dcd;
                        color: white;
                    }
                }

/* Standard syntax */
                @keyframes example {
                    0% {
                        background-color: #009dcd;
                        color: white;
                    }

                    50% {
                        background-color: white;
                        color: #009dcd;
                    }

                    100% {
                        background-color: #009dcd;
                        color: white;
                    }
                }/* Safari 4.0 - 8.0 */
                
                .owl-dots{display:none;}
                .owl-stage-outer{width:100%;}
            </style>
                <h1 class="title">Upcoming Auctions</h1>
                <div class="breadcrumbss">
                    <ul class="page_parents pull-right">
                        <li class="breadcrumbs_c"><i class="moon-home-3"></i>&nbsp;&nbsp;&nbsp;You are here</li>
                        <li class="breadcrumbs_c"><a class="breadcrumbs_c" href="index.html">Home</a></li>
                        <li class="breadcrumbs_c"><a class="breadcrumbs_c" href="#">Upcoming Auctions</a></li>
                    </ul>
                </div>
            </div>
        </div>
        <!-- .header -->

        <section id="content" class="composer_content">
            <div id="fws_556866fa6cce2" class="wpb_row animate_onoffset  vc_row-fluid  animate_onoffset row-dynamic-el section-style    borders  " style="padding-top: 20px !important; padding-bottom: 20px !important;">
                <div class="bg-overlay" style="background: rgba(, , , 0.5); z-index: 1;"></div>
                <div class="container  dark">
                    <div class="section_clear">
                        <div class="vc_col-sm-12 wpb_column column_container" style="" data-animation="" data-delay="0">
                            <div class="wpb_wrapper">
                                <div class="header" style="margin-bottom: 0px;">
                                    
                                    <h2 style="background: #009dcd; border: none; color: #fff; padding-top: 5px; padding-bottom: 5px; font-size:14px;"><span style="margin-left:10px; font-weight:bold;">Live Auctions</span><span style="float:right; font-weight:bold; color:white; font-size:85%; padding-right:10px;"><a href="javascript:void(0);" onclick="callAuct();" style="color:white;">Click Here for More Auctions</a></span></h2>
                                    <div class="vc_col-sm-12" style="font-size: 14px;">
                                        <asp:GridView ID="gvAddUser" runat="server" Width="100%" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" OnRowCommand="gvLiveTender_RowCommand">
                                            <Columns>
                                                <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                                <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                                <asp:TemplateField HeaderText="Event Name" >
                                                    <ItemTemplate>
                                                         <%# Eval("EventName") %><br /><marquee><%# Eval("FlagMsg") %></marquee>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                                <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                                <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                                <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                                                <%--<asp:CommandField ShowSelectButton="true" ItemStyle-HorizontalAlign="Center" HeaderText="Join Auction" SelectText="<i class='fa fa-2x fa-legal'></i>" />--%>
                                            </Columns>
                                        </asp:GridView>        
                                    </div>
                                </div><br />
                                <div class="header" style="margin-bottom: 0px;">
                                    
                                    <h2 style="background: #3d3c3c; border: none; color: #fff;  width:100%; padding-top: 5px; padding-bottom: 5px; font-size:14px;"><span style="margin-left:10px; font-weight:bold;">Upcoming Auctions</span><span style="float:right; padding-right:10px; color:white; font-size:85%; font-weight:bold;"><a href="javascript:void(0);" onclick="callAuct();" style="color:white;">Click Here for More Auctions</a></span></h2>
                                    <div class="vc_col-sm-12" style="font-size: 14px;">
                                        <asp:GridView ID="gvRemUser" runat="server" Width="100%" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" OnRowCommand="gvLiveTender_RowCommand">
                                            <Columns>
                                                <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                                <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                                <asp:TemplateField HeaderText="Event Name" >
                                                    <ItemTemplate>
                                                         <%# Eval("EventName") %><br /><marquee><%# Eval("FlagMsg") %></marquee>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                                <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                                <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                                <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                                                <%--<asp:CommandField ShowSelectButton="true" HeaderText="Join Auction" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-legal'></i>" />--%>
                                            </Columns>
                                        </asp:GridView>        
                                    </div>
                                </div>
                                
                               <br />
                                <div class="vc_col-sm-6" style="font-size: 14px; padding-right: 5px;">
                                    <div class="header" style="margin-bottom: 0px;">
                                        
                                        <h2 style="background: #009dcd; border: none; color: #fff; padding-top: 5px; padding-bottom: 5px; font-size:14px;"><span style="margin-left:10px; font-weight:bold;">Live Auctions</span><span style="float:right; padding-right:10px; color:white; font-size:85%; font-weight:bold;"><a href="javascript:void(0);" onclick="callTend();" style="color:white;">Click for More Tenders</a></span></h2>
                                    </div>
                                    <asp:GridView ID="gvLiveTender" runat="server" ShowHeader="true" Width="100%"
                                        AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound"
                                        OnRowCommand="gvLiveTender_RowCommand">
                                        <Columns>
                                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                            <asp:TemplateField HeaderText="Event Name" >
                                                <ItemTemplate>
                                                     <%# Eval("EventName") %><br /><marquee><%# Eval("FlagMsg") %></marquee>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                            <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField HeaderText="y_Delete" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                                            <%-- <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Request To Participate"  CommandName="Request" Text="<i class='fa fa-2x fa-hand-o-up'></i>" />
                            <asp:CommandField ShowSelectButton="true" ItemStyle-HorizontalAlign="Center" HeaderText="Upload Document" SelectText="<i class='fa fa-2x fa-upload'></i>" />--%>
                                        </Columns>
                                    </asp:GridView>   
                                </div>
                                <br />
                                <div class="vc_col-sm-6" style="font-size: 14px;padding-left: 5px;">
                                    <div class="header" style="margin-bottom: 0px;">
                                        
                                        <h2 style="background: #3d3c3c; border: none; color: #fff; padding-top: 5px; padding-bottom: 5px; font-size:14px;"><span style="margin-left:10px; font-weight:bold;">Upcoming Auctions</span><span style="float:right; padding-right:10px; color:white; font-size:85%; font-weight:bold;"><a href="javascript:void(0);" onclick="callTend();" style="color:white;">Click for More Tenders</a></span></h2>
                                    </div>
                                    <asp:GridView ID="gvUpCTender" runat="server" ShowHeader="true" Width="100%"
                                        AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound"
                                        OnRowCommand="gvLiveTender_RowCommand">
                                        <Columns>
                                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                            <asp:TemplateField HeaderText="Event Name" >
                                                <ItemTemplate>
                                                     <%# Eval("EventName") %><br /><marquee><%# Eval("FlagMsg") %></marquee>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                            <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField HeaderText="y_Delete" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <%--<asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                            <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Request For Participation" CommandName="Request" Text="<i class='fa fa-2x fa-hand-o-up'></i>" />
                            <asp:CommandField ShowSelectButton="true" HeaderText="Join Auction" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-legal'></i>" />--%>
                                        </Columns>
                                    </asp:GridView>      
                                </div>
                                <br />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
                   <script>
                function callAuct() {
                    location.href = "allauctionfront.aspx";
                }
                function callTend() {
                    location.href = "alltenderfront.aspx";
                }
            </script>


        <!-- Social Profiles -->
        <!-- Footer -->
    </div>
    <script>
    function resizeIframe(obj) {
            obj.style.height = obj.contentWindow.document.body.scrollHeight + 'px';
        }
</script>
</asp:Content>

