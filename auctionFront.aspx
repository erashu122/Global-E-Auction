<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="auctionFront.aspx.cs" Inherits="auctionFront" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
    <link href="resources/font-awesome-4.3.0/css/font-awesome.css" rel="stylesheet" />
    <script>
        function showAuction() {
            window.parent.location.href = "Auctions.aspx";
        }
        function showTender() {
            window.parent.location.href = "Tenders.aspx";
        }

    </script>
    <link rel="stylesheet" href="resources/css/auction-portal.css?v=4" media="screen" />
</head>
<body class="auction-standalone">
    <form id="form1" runat="server" method="post">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <%--<asp:Timer ID="Timer1" id-="timer1" runat="server" OnTick="Unnamed_Tick" Interval="60000"></asp:Timer>--%>
                <div class="row">
                    <div class="col-md-12" style="border-radius: 10px;">
                        <div id="div10" class="main">
                            <div class="title" id="Div11" style="margin-bottom: 0px;">
                                <h5 class="live">Live Auctions
                                    <ul class="links" style="float: right; margin: 0px; padding: 0px;">
                                        <li><a href="javascript:void(0);" onclick="callAuct();">Click for More Auctions</a></li>
                                    </ul>
                                </h5>
                            </div>
                            <div>
                                <div>
                                    <asp:GridView ID="gvAddUser" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" OnRowCommand="gvLiveTender_RowCommand">
                                        <Columns>
                                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                            <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                            <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                            <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                            <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                                            <%--<asp:CommandField ShowSelectButton="true" ItemStyle-HorizontalAlign="Center" HeaderText="Join Auction" SelectText="<i class='fa fa-2x fa-legal'></i>" />--%>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <div id="divmain1" class="main">
                            <div class="title" id="Div21" style="margin-bottom: 0px;">
                                <h5 class="upcoming">Upcoming Auctions
							
                        <ul class="links" style="float: right; margin: 0px; padding: 0px;">
                            <li><a href="javascript:void(0);" onclick="callAuct();">Click for More Auctions</a></li>
                        </ul>
                                </h5>
                            </div>
                            <div>
                                <div>
                                    <asp:GridView ID="gvRemUser" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" OnRowCommand="gvLiveTender_RowCommand">
                                        <Columns>
                                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                            <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                            <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                            <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                            <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                                            <%--<asp:CommandField ShowSelectButton="true" HeaderText="Join Auction" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-legal'></i>" />--%>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <hr style="margin-bottom: 5px; margin-top: 5px; margin-left: 15px;" />
                <div class="row" style="border-radius: 10px;">


                    <div class="col-md-6">
                        <div id="div12" class="main">
                            <div class="title" id="Div13" style="margin-bottom: 0px;">
                                <h5 class="live">Live Auctions
							
                        <ul class="links" style="float: right; margin: 0px; padding: 0px;">
                            <li><a href="javascript:void(0);" onclick="callTend();">Click for More Auctions</a></li>
                        </ul>
                                </h5>

                            </div>
                            <div>
                                <div>
                                    <asp:GridView ID="gvLiveTender" runat="server" ShowHeader="true"
                                        AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound"
                                        OnRowCommand="gvLiveTender_RowCommand">
                                        <Columns>
                                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                            <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                            <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField HeaderText="y_Delete" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                                            <%-- <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Request To Participate"  CommandName="Request" Text="<i class='fa fa-2x fa-hand-o-up'></i>" />
                            <asp:CommandField ShowSelectButton="true" ItemStyle-HorizontalAlign="Center" HeaderText="Upload Document" SelectText="<i class='fa fa-2x fa-upload'></i>" />--%>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div id="div14" class="main">
                            <div class="title" id="Div15" style="margin-bottom: 0px;">
                                <h5 class="upcoming">Upcoming Auctions
							        <ul class="links" style="float: right; margin: 0px; padding: 0px;">
                                        <li><a href="javascript:void(0);" onclick="callTend();">Click for More Auctions</a></li>
                                    </ul>
                                </h5>
                            </div>
                            <div>
                                <div>
                                    <asp:GridView ID="gvUpCTender" runat="server" ShowHeader="true"
                                        AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound"
                                        OnRowCommand="gvLiveTender_RowCommand">
                                        <Columns>
                                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                            <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                            <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField HeaderText="y_Delete" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                            <%--<asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="Click Here" />
                            <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Request For Participation" CommandName="Request" Text="<i class='fa fa-2x fa-hand-o-up'></i>" />
                            <asp:CommandField ShowSelectButton="true" HeaderText="Join Auction" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-legal'></i>" />--%>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
    <script>
        function callAuct() {
            
            location.href = "allauctionfront.aspx";

        }
        function callTend() {
            location.href = "alltenderfront.aspx";
        }

        function getCookie(cname) {
            var name = cname + "=";
            var ca = document.cookie.split(';');
            for (var i = 0; i < ca.length; i++) {
                var c = ca[i];
                while (c.charAt(0) == ' ') c = c.substring(1);
                if (c.indexOf(name) == 0) return c.substring(name.length, c.length);
            }
            return "";
        }
    </script>
</body>


</html>

