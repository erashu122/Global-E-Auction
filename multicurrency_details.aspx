<%@ Page Language="C#" AutoEventWireup="true" CodeFile="multicurrency_details.aspx.cs" Inherits="multicurrency_details" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Global e-Auction</title>
    <meta http-equiv="Content-Type" content="text/html;charset=utf-8" />
    <!-- stylesheets -->
    <link href="resources/font-awesome-4.3.0/css/font-awesome.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="resources/css/reset.css" />
    <link rel="stylesheet" type="text/css" href="resources/css/style.css" media="screen" />
    <link rel="stylesheet" type="text/css" href="resources/css/style_full.css" />
    <link id="color" rel="stylesheet" type="text/css" href="resources/css/colors/blue.css" />
    <link rel="shortcut icon" type="image/x-icon" href="img/favicon.png">
    <!-- scripts (jquery) -->
    <script src="resources/scripts/jquery-1.6.4.min.js" type="text/javascript"></script>
    <!--[if IE]><script language="javascript" type="text/javascript" src="resources/scripts/excanvas.min.js"></script><![endif]-->
    <script src="resources/scripts/jquery-ui-1.8.16.custom.min.js" type="text/javascript"></script>
    <script src="resources/scripts/jquery.ui.selectmenu.js" type="text/javascript"></script>
    <script src="resources/scripts/jquery.flot.min.js" type="text/javascript"></script>
    <script src="resources/scripts/tiny_mce/tiny_mce.js" type="text/javascript"></script>
    <script src="resources/scripts/tiny_mce/jquery.tinymce.js" type="text/javascript"></script>
    <!-- scripts (custom) -->
    <script src="1.2.2/ng_lite.js" type="text/javascript"></script>
    <script src="resources/scripts/smooth.js" type="text/javascript"></script>
    <script src="1.2.2/components/timepicker_lite.js" type="text/javascript"></script>
    <script type="text/javascript">

    style_path = "resources/css/colors";

    $("#date-picker").datepicker();

    $("#box-tabs, #box-left-tabs").tabs();
        let diff;
        let st = '+';
        let gMin = -1;
        let counter = 0;
        let hasUpdatedOnce = false;

        function padstring(num) {
            return num < 10 ? "0" + num : num;
        }

        function setDivClock() {
            const now = new Date(); // current date/time
            let targetTime;

            // Add or subtract the diff in milliseconds directly
            if (st === '+') {
                targetTime = new Date(now.getTime() + diff);
            } else {
                targetTime = new Date(now.getTime() - diff);
            }

            // Format date
            const month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];

            const dateStr = `${padstring(targetTime.getDate())}-${month[targetTime.getMonth()]}-${targetTime.getFullYear()}`;

            // Format time in 12-hour format with AM/PM
            const hour12 = targetTime.getHours() % 12 || 12;
            const ampm = targetTime.getHours() >= 12 ? 'PM' : 'AM';
            const timeStr = `${padstring(hour12)}:${padstring(targetTime.getMinutes())}:${padstring(targetTime.getSeconds())} ${ampm}`;

            const fullTime = `${dateStr} ${timeStr}`;

            // Display results
            document.getElementById("divclockDate").textContent = dateStr;
            document.getElementById("divclockTime").textContent = timeStr;
            document.getElementById("divclock").textContent = fullTime;
        }

    function getServerTime() {
        $.ajax({
            type: "POST",
            url: "multicurrency_details.aspx/GetDate",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (r) {
                const serverTime = r.d;
                const res = serverTime.split(' ');
                const dateParts = res[0].split('-');
                const timeParts = res[1].split(':');

                const serverDate = new Date(dateParts[2], dateParts[1] - 1, dateParts[0], timeParts[0], timeParts[1], timeParts[2]);
                const clientDate = new Date();
                diff = clientDate - serverDate;

                st = clientDate > serverDate ? '-' : '+';
                $("#divclock").html(serverTime);
            }
         });
        }

        function updateClockAndGrid() {
            setDivClock(); // Update the time display
            counter++;

            const tagDiv = document.getElementById("divclock");
            if (!tagDiv || !tagDiv.textContent) return;

            // Get the current minute from the displayed time
            const parts = tagDiv.textContent.split(' ');
            if (parts.length < 2) return;

            const timeParts = parts[1].split(':');
            if (timeParts.length < 2) return;
            var min = timeParts[2];
            if (min == 0) {
                if ('requestAnimationFrame' in window) {
                    requestAnimationFrame(BindGrid);
                    requestAnimationFrame(getAuctionMessage);
                } else {
                    BindGrid();
                    getAuctionMessage();
                }
            }
            requestIdleCallback(() => {
                if (!window.grid2Paused && !window.rank1InProgress && !window.isGrid2Running) {
                    BindGrid2();
                }
            });
        }

    // Initial sync with server clock
        getServerTime();

    // Schedule execution every second using animation frame fallback
        setInterval(() => {
            if ('requestAnimationFrame' in window) {
                requestAnimationFrame(updateClockAndGrid);
            } else {
                updateClockAndGrid();
            }
        }, 1000);

    </script>
    <style>
        p::-webkit-scrollbar {
            width: 13px;
            height: 13px;
        }
        #GridView1 tbody,
        #GridView2 tbody {
            transition: opacity 0.2s ease-in-out;
            opacity: 1;
        }
        #GridView1 td, #GridView2 td {
            height: 146px !important;
        }
        .custom-scroll::-webkit-scrollbar-button:vertical {
            background-color: red;
            border: 1px dashed blue;
        }
		
		.scroll {
            display: block;
            border: 1px solid red;
            padding: 5px;
            margin-top: 5px;
            width: 300px;
            height: 50px;
            overflow: scroll;
        }
        .pagination table {
            width: 0 !important;
            float: right;
        }

            .pagination table td {
                border: none !important;
                padding: 0px 1px !important;
                vertical-align: middle !important;
            }

            .pagination table span {
                padding: 6px;
                background: #b4b4b4 url("../images/pager_selected.png") repeat-x !important;
                border-top: 1px solid #cccccc !important;
                border-left: 1px solid #bebebe !important;
                border-right: 1px solid #b1b1b1 !important;
                border-bottom: 1px solid #afafaf !important;
            }

            .pagination table a {
                float: left;
                padding: 6px;
                background: #ebebeb url("../images/pager.png") repeat-x;
                border-top: 1px solid #dedede;
                border-left: 1px solid #cfcfcf;
                border-right: 1px solid #c4c4c4;
                border-bottom: 1px solid #c4c4c4;
                color: #4A4A4A;
                font-weight: bold;
            }

        .hide {
            display: none;
        }

        .btn-Primary {
            margin: 0px 5px;
            padding: 8px 9px;
            background: #336699;
            /*position: absolute;*/
            color: white;
        }

        .lable label {
            color: #393939;
            font-weight: bold;
            padding: 8px 0 0 5px;
            position: absolute;
        }

        #button {
            border-radius: 50%;
            border: 1px solid black;
            padding-top: 3px;
            padding-bottom: 3px;
        }

        #info {
            margin-left: 5%;
        }

        #help_container {
            border: 0.5px solid black;
            background-color: #efefef;
            width: 20%;
        }

        #close {
            float: right;
            margin-top: 1%;
            background-color: #efefef;
            border: 0px solid #efefef;
        }

        #help_text {
            margin: 5%;
            font-family: Arial;
            font-size: 15px;
        }
    </style>
    <script type="text/javascript" src="resources/scripts/Jquery.1.8.0.min.js"></script>
    <script type="text/javascript" src="resources/scripts/multigriddetails.js"></script>
    <link href="resources/Content/jquery.alerts.css" rel="stylesheet" />
    <script src="resources/Scripts/jquery-1.7.1.js"></script>
    <script src="resources/Scripts/jquery-1.7.1.min.js"></script>
    <script src="resources/Scripts/jquery.alerts.js"></script>
    <link rel="stylesheet" href="resources/css/TableCSSCode.css" type="text/css" />
    <style type="text/css">
        #content div.box table td{    padding: 4px 0px 4px 0px !important}
        .tblpopup {
            line-height: 40px;
            margin-left: auto;
            margin-right: auto;
            font-family: 'Comic Sans MS';
            font-size: 18px;
        }

        .tblpopup1 {
            line-height: 20px;
            font-family: 'Comic Sans MS';
            font-size: 18px;
            border: 10px solid #000;
            border-collapse: collapse;
            border-radius: 3px;
            margin-left: auto;
            margin-right: auto;
            margin-top: 22px;
            margin-bottom: 15px;
            background-color: #fff !important;
        }

        a.tooltip {
            outline: none;
        }

            a.tooltip strong {
                line-height: 30px;
            }

            a.tooltip:hover {
                text-decoration: none;
            }

            a.tooltip span {
                z-index: 10;
                display: none;
                padding: 14px 20px;
                margin-top: -30px;
                margin-left: 28px;
                width: 200px;
                line-height: 16px;
                border: 1px solid lightyellow;
            }

            a.tooltip:hover span {
                display: inline;
                position: absolute;
                color: #111;
                border: 1px solid #DCA;
                background: #fffAF0;
                border: 1px solid lightyellow;
            }

        .callout {
            z-index: 20;
            position: absolute;
            top: 30px;
            border: 0;
            left: -12px;
        }

        /*CSS3 extras*/
        a.tooltip span {
            border-radius: 4px;
            box-shadow: 5px 5px 8px #CCC;
        }
#msg span{
font-size:15px!important}
        .tblpopup1 tr td {
            font-family: times new roman !important;
            font-size: 17px !important;
            padding: 10px !important;
        }

        .tblpopup1 tr {
            border: 1px solid #ccc !important;
        }

        #GridView1 td, #GridView2 td {
            height: 138px;
        }
        .tblpopup1 {
            border: 1px solid #696969 !important;
            box-shadow: 0 0 3px 0 #c0c0c0 !important;
        }

        #popup_message1 {
            padding-left: 5px !important;
        }

        #popup_panel1 {
            margin-bottom: 20px !important;
            margin-top: 20px !important;
        }
        .blink_me {
  animation: blinker 1s linear infinite;
}

@keyframes blinker {
  50% {
    opacity: 0;
  }
}
    </style>
    <link rel="stylesheet" href="resources/css/auction-portal.css?v=4" media="screen" />
</head>
<body class="auction-standalone">

    <!-- header -->

    <div id="header" style="border-bottom:2px solid #039DCD">
        <!-- logo -->
        <div id="logo">
            <h1><a href="#" title="Global e-Auction">
                <img src="resources/images/logo.png" style="height:50px;" alt="Global e-Auction" /></a></h1>
        </div>
        		<ul id="user" style="margin-bottom:0px;">
                
                <li class="first"><a href="index-cust.aspx" style="
    font-size: 15px;
    color: #0066CC;
">Back</a></li>
                <li class="last"><a href="Default.aspx" style="
    color: #0066CC;
"><i class="fa fa-home fa-2x"></i></a></li>
            </ul>
        <!-- end logo -->
       
        <div id="header-inner" style="height: 0px;">
            <ul id="quick" style="display:none;">
                <li><a href="Default.aspx" title="Products"><span class="icon"><i class="fa fa-home fa-2x" style="font-size: 14px;"></i></span><span>Home</span></a></li>
                <li><a href="#" title="About Us"><span class="icon"><i class="fa fa-info-circle fa-2x" style="font-size: 14px;"></i></span><span>About Us</span></a></li>
                <li><a href="Auctions.aspx" title="Auctions"><span class="icon"><i class="fa fa-legal fa-2x" style="font-size: 14px;"></i></span><span>Auctions</span></a></li>
                <li><a href="login.aspx" title="Pages"><span class="icon"><i class="fa fa-sign-in fa-2x" style="font-size: 14px;"></i></span><span>Login</span></a></li>
                <li><a href="registration.aspx" title="Links"><span class="icon"><i class="fa fa-edit fa-2x" style="font-size: 14px;"></i></span><span>Register</span></a></li>
                <li><a href="#" title="Settings"><span class="icon"><i class="fa fa-phone-square fa-2x" style="font-size: 14px;"></i></span><span>Contact Us</span></a></li>
            </ul>
            <!-- end quick -->
            <div class="corner tl"></div>
            <div class="corner tr"></div>
        </div>
    </div>
    <style>
        #content div.box h1, #content div.box h2, #content div.box h3, #content div.box h4, #content div.box h5, #content div.box h6 {
            border-bottom: none;
        }
    </style>
    <!-- end header -->
    <!-- content -->
    <form id="Form2" runat="server" method="post">
        <asp:TextBox ID="txtEvent" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtType" runat="server" style="visibility:hidden;"></asp:TextBox>
        <asp:TextBox ID="txtSubType" runat="server" style="visibility:hidden;"></asp:TextBox>
        <div id="content">
            <div class="box" style="background:#faffde; border: 3px solid #336699;">
                <center>
                    <div class="title">
                       <h4 style="color:white;font-family:time new roman;font-size: 27px; float:none;"><b>Bidding Window</b></h4>
                    </div> 
                </center>
                <h1 style="text-align:center; padding:0px;"> <p style="font-family:time new roman;font-size: 35px;color:black">Welcome to Global E-Auctions and E-Procurement for Bidding</p></h1>
                <h4 style="text-align:right;font-family:time new roman;font-size: 23px;color:black">Bidder Helpline : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br> Phone No.&nbsp;&nbsp;: <span style="color:blue">+91-11-47087983</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br>Mobile No.&nbsp;: <span style="color:blue">+91-9667739997<span style="color:black;font-size: 25px;">&nbsp;/&nbsp;</span>+91-9717894635</span>&nbsp;&nbsp;&nbsp;&nbsp;</h4>
                <h4 style="text-align:left;font-family:time new roman;font-size: 23px;color:black">  
                        Today’s Date &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: <span id="divclockDate" style="color:blue">&nbsp;04-May-2021</span><div class="pull-right">User Currency : <span id="usercur" style="color:blue"> </span></div><br>&nbsp;
                    <br>Indian Standard Time : <span id="divclockTime" style="color:blue">11:01:41 AM </span><!--</h4-->
                    <div class="pull-right">User Currency Rate : <span id="usercuramt" style="color:blue"> </span></div>
                </h4>
                <h4 style="text-align:left;font-family:time new roman;font-size: 23px;color:black">     Company Name &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: <asp:Label ID="lblonbehalf" ForeColor="Blue" runat="server"></asp:Label><br>&nbsp;<br>         Event &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : <asp:Label ID="lblEvent" ForeColor="Blue" runat="server"></asp:Label><!--</h4-->
                    <div class="pull-right">Event Currency : <span id="eventcur" style="color:blue"></span></div>
                </h4>
                <h4 style="text-align:left;font-family:time new roman;font-size: 23px;color:black">  Message for Bidders &nbsp;&nbsp; : <span id="auctionmessage" style="color:red;" class="blink_me"> &nbsp;E-Auction is in progress.......!</span></h4>
                <div style="height: 32px; display:none; width: 250px; font-family: 'Comic Sans MS'; color: rgba(184, 68, 68, 1); margin-left: auto; margin-right: auto; font-size: 17px;">Today’s Date:</div>
                <div id="divclock" style="height: 32px; display:none; width: 250px; font-family: 'Comic Sans MS'; color: rgba(184, 68, 68, 1); margin-left: auto; margin-right: auto; font-size: 17px;">Today’s Date:</div>
                <div  style="height: 32px; visibility: hidden; width:0px; display:none; float:left; position:absolute; font-family: 'Comic Sans MS'; color: rgba(184, 68, 68, 1); margin-left: auto; margin-right: auto; font-size: 17px;"></div>
                <h4 style="text-align:center; padding:0px; display:none;">Event : </h4>
                <h4 style="text-align:center; display:none;">Company Name : </h4>
                <div  style="color:maroon; font-size:medium; font-weight:bold; padding:5px 10px;"></div>
                <div id="serverclock" style="visibility: hidden;"></div>
                <div id="sorrypan" style="width: 100%; display: none;">
                    <center><img src="resources/images/sorry.png" /></center>
                </div>
                <div id="startpan" style="width: 100%; display: none;">
                    <center>
                        <span id="strtAuct" style="font-weight: bold; font-size: 14px; color: #2253A7;"></span>
                        <br /><br />
                        <img src="resources/images/thanks.png" style="height:50%;"/>
                    </center>
                </div>
                <style>
                    .green_head th {
                        color: white;
                        background-color: #012b02 !important;
                        font-size:13px;
                    }
                    #content div.box table th {
                        padding: 5px !important;
                    }
                </style>
                <input type="hidden" id="eventCount" />
                 <input type="hidden" runat="server" id="currencyid" />
                 <input type="hidden"  runat="server" id="currencyamount" />
                 <input type="hidden"  runat="server" id="eventcurrency" />
                <div id="msg" runat="server"></div>
                <div id="bidpan">
                    <table class="table ">
                        <tr>
                            <td style="padding-right: 0px; border-color: white;">
                                <table id="GridView1" class="CSSTableGenerator">
                                    <thead class="green_head">
                                        <tr>
                                            <th>S. No.</th>
                                            <th>Auction No</th>
                                            <th><span id="ItemType"></span></th>
                                            <th><span id="qtytruck"></span></th>
                                            <th>Unit</th>
                                            
                                            <th>Event Currency <br>Details (<span id="auctcur"></span>)</th>
                                            <th>User Currency <br>Details</th>
                                            <th>Amount</th>
                                            <th>Bid<br />&nbsp;
                                            </th>
                                            <!--<th>Auto<br />Bid</th>-->
                                            <th>Timings</th>
                                        </tr>
                                    </thead>
                                    
                                </table>
                            </td>
                            <td style="padding-left: 0px; border-color: white;">
                                <table class="CSSTableGenerator" id="GridView2">
                                    <thead class="green_head">
                                        <tr>
                                            <th>My&nbsp;Last Bid</th>
                                            <th ><span id="bidtype"></span><br>(User Curr)</th>
											<th >H1 price <br>(Event Curr)</th>
                                            <th>Left&nbsp;Time</th>
                                            <th>Click&nbsp;For<br/>Rank&nbsp;1</th>
                                            <th style="display:none;">Remarks</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>

        <!-- end content -->
        <!-- footer -->
        <div id="footer">
            <div id="copyright">
                <p style="float: left;">
                    COPYRIGHT &copy; 2015 - Global e-Auction.  ALL RIGHTS RESERVED 
                    
                </p>
               <p style="float: right;">Design & Developed by <a href="https://globaleauction.com" target="_blank"  rel="noopener noreferrer" style="color: #009dcd;">Global E Auction Pvt. Ltd.</a></p>
            </div>
        </div>

    </form>
    <script>
        //var EventEndTime = setInterval(function () {
        //    var count = eventCount.value;
        //    var num;
        //    parseInt(count, num);
        //    for (var i = 0; i < count; i++)
        //    {
        //        var dtSt = new Date($("#evEnd" + i).val());
        //        var dtCur = new Date($("#divclock").html());
        //        var str = "";
        //        var diff = dtSt - dtCur;
        //        var totalseconds = dateDiff('s', diff);
        //        str += dateDiff('h', diff) + ":";
        //        diff = diff - (dateDiff('h', diff) * 3600000);
        //        str += dateDiff('n', diff) + ":";
        //        diff = diff - (dateDiff('n', diff) * 60000);
        //        var totalseconds = dateDiff('s', diff);
        //        str += dateDiff('s', diff) + "";
        //        $("#leftTime" + i).html("Left Time:<br/>" + str);
                
        //    }
        //}, 1000);
        content.style.minHeight = ($("body").innerHeight() - (footer.clientHeight + header.clientHeight + 10)) + "px";

    </script>
    <script>
        var curramt = document.getElementById("<%=currencyamount.ClientID%>").value;
        var currency = document.getElementById("<%=currencyid.ClientID%>").value;
        var eventcurrency = document.getElementById("<%=eventcurrency.ClientID%>").value;
        document.getElementById("usercur").innerHTML = currency;
        document.getElementById("eventcur").innerHTML = eventcurrency;
        document.getElementById("auctcur").innerHTML = eventcurrency;
        document.getElementById("usercuramt").innerHTML = curramt;
        
    </script>
    <!-- end footert -->
</body>

</html>
