<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="AllAuctionFront" CodeFile="allauctionfront.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .title h5 {
            margin: 0px;
        }

        .col-md-6 {
            width: 50%;
            float: left;
        }

        .hide {
            display: none;
        }

        .live {
            background: #1AA7D2 none repeat scroll 0 0;
        }

        .upcoming {
            background: #3D3C3C none repeat scroll 0 0;
        }

        .links li {
            list-style: none;
        }

        .main {
            overflow: auto;
            background: #fff;
            border: 1px solid #ccc;
            margin-top: 10px;
            margin-left: 15px;
            margin-bottom: 26px;
        }

        table {
            border-collapse: collapse;
            /*margin-bottom: 15px;
            margin-left: 15px;
            margin-top: 15px;*/
            width: 100%;
            box-shadow: 0 0 2px 0 #000;
            border: 1px solid #dcdcdc;
        }

            table th {
                font-size: 13px;
                padding: 5px;
            }

            table td {
                font-size: 13px;
                padding: 5px;
            }

                table td a {
                    color: rgb(26, 167, 210) !important;
                }

                    table td a:hover {
                        color: #3D3C3C !important;
                    }

        .title h5 {
            margin: 0px;
            color: #fff;
            font-size: 15px;
            padding: 10px;
        }

            .title h5 a {
                color: white;
                font-size: 12px;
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
    <link href="resources/font-awesome-4.3.0/css/font-awesome.css" rel="stylesheet" />
    <script>
        function showAuction() {
            window.parent.location.href = "Auctions.aspx";
        }
        function showTender() {
            window.parent.location.href = "Tenders.aspx";
        }

    </script>
    <link href="assets/font-awesome-4.4.0/css/font-awesome.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <%--<asp:Timer ID="Timer1" id-="timer1" runat="server" OnTick="Unnamed_Tick" Interval="60000"></asp:Timer>--%>
            <style>
                .vc_col-sm-12 {
                    padding: 0px;
                    padding-bottom: 10px;
                }

                #gvAddUser td, #gvRemUser td,
                #gvAddUser th, #gvRemUser th {
                    color: black;
                    padding: 5px;
                    font-size: 13px;
                }

                sup {
                    color: red;
                    vertical-align: super;
                    text-decoration-style: wavy;
                    font-size: 100%;
                }

                .row-dynamic-el .header h2:after {
                    background: none;
                }
            </style>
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
                        <h1 class="title">All Auctions</h1>
                        <div class="breadcrumbss">
                            <ul class="page_parents pull-right">
                                <li class="breadcrumbs_c"><i class="moon-home-3"></i>&nbsp;&nbsp;&nbsp;You are here</li>
                                <li class="breadcrumbs_c"><a class="breadcrumbs_c" href="index.html">Home</a></li>
                                <li class="breadcrumbs_c"><a class="breadcrumbs_c" href="#">All Auctions</a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div id="Div3" class="wpb_row animate_onoffset  vc_row-fluid  animate_onoffset row-dynamic-el section-style" style="margin-top: 20px;">
                    <div class="container  dark">
                        <div class="section_clear">
                            <div class="vc_col-sm-12 wpb_column column_container" style="" data-animation="" data-delay="0">
                                <div class="wpb_wrapper">
                                    <div class="header" style="margin-bottom: 0px;">
                                        <h2 style="background: #009dcd; border: none; color: #fff; padding-top: 5px; padding-bottom: 5px; font-size: 14px;"><span style="margin-left: 10px; font-weight: bold;">Live Auctions</span></h2>
                                        <div class="vc_col-sm-12" style="font-size: 14px;">
                                            <asp:GridView ID="gvAddUser" runat="server" Width="100%" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" OnRowCommand="gvLiveTender_RowCommand">
                                                <Columns>
                                                    <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                                    <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                                    <asp:TemplateField HeaderText="Event Name">
                                                        <ItemTemplate>
                                                             <%# Eval("EventName") %><br /><sup><marquee><%# Eval("FlagMsg") %></marquee></sup>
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
                                    </div>
                                    <div class="header" style="margin-bottom: 0px;">

                                        <h2 style="background: #3d3c3c; border: none; color: #fff; width: 100%; padding-top: 5px; padding-bottom: 5px; font-size: 14px;"><span style="margin-left: 10px; font-weight: bold;">Upcoming Auctions</span></h2>
                                        <div class="vc_col-sm-12" style="font-size: 14px;">
                                            <asp:GridView ID="gvRemUser" runat="server" Width="100%" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" OnRowCommand="gvLiveTender_RowCommand">
                                                <Columns>
                                                    <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                                    <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                                    <asp:TemplateField HeaderText="Event Name">
                                                        <ItemTemplate>
                                                            <%# Eval("EventName") %>&nbsp;<sup><%# Eval("FlagMsg") %></sup>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                                    <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                                    <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>



