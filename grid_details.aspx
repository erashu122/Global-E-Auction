<%@ Page Title="" Language="C#" AutoEventWireup="true" Inherits="grid_details" CodeFile="grid_details.aspx.cs" ClientIDMode="Static" %>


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
    <script src="resources/scripts/smooth.menu.js" type="text/javascript"></script>
    <script src="resources/scripts/smooth.chart.js" type="text/javascript"></script>
    <script src="resources/scripts/smooth.table.js" type="text/javascript"></script>
    <script src="resources/scripts/smooth.form.js" type="text/javascript"></script>
    <script src="resources/scripts/smooth.dialog.js" type="text/javascript"></script>
    <script src="resources/scripts/smooth.autocomplete.js" type="text/javascript"></script>
    <script type="text/javascript">

        style_path = "resources/css/colors";

        $("#date-picker").datepicker();

        $("#box-tabs, #box-left-tabs").tabs();
        var counter = 0;
        function setDivClock() {
            var n = new Date();
            var d, h, s, m, ms;
            var dif = diff;
            d = parseInt(dif / 86400000);
            dif = dif % 86400000;
            h = parseInt(dif / 3600000);
            dif = dif % 3600000;
            m = parseInt(dif / 60000);
            dif = dif % 60000;
            s = parseInt(dif / 1000);
            dif = dif % 1000;
            ms = dif;

            if (st == '+') {
                n.setDate(n.getDate() + d);
                n.setHours(n.getHours() + h);
                n.setMinutes(n.getMinutes() + m);
                n.setSeconds(n.getSeconds() + s);
                n.setMilliseconds(n.getMilliseconds() + ms);
            }
            else {
                n.setDate(n.getDate() - d);
                n.setHours(n.getHours() - h);
                n.setMinutes(n.getMinutes() - m);
                n.setSeconds(n.getSeconds() - s);
                n.setMilliseconds(n.getMilliseconds() - ms);
            }
            var month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
            document.getElementById("divclockDate").innerHTML = padstring(n.getDate()) + '-' + month[n.getMonth()] + '-' + n.getFullYear();
            document.getElementById("divclockTime").innerHTML = ((n.getHours() > 12) ? padstring(n.getHours() - 12) : padstring(n.getHours())) + ':' + padstring(n.getMinutes()) + ':' + padstring(n.getSeconds()) + ' ' + ((n.getHours() >= 12) ? "PM" : "AM");
            //document.getElementById("divclock").innerHTML = padstring(n.getDate()) + '-' + month[n.getMonth()] + '-' + n.getFullYear() + ' ' + ((n.getHours() > 12) ? padstring(n.getHours() - 12) : padstring(n.getHours())) + ':' + padstring(n.getMinutes()) + ':' + padstring(n.getSeconds()) + ' ' + ((n.getHours() >= 12) ? "PM" : "AM");
        }
        function padstring(A) {
            if (A < 10)
                return "0" + A;
            else
                return A;
        }
        var diff;
        var st = '+';
        function getServerTime() {
            $.ajax({
                type: "POST",
                url: "grid_details.aspx/GetDate",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {
                    var diff1 = r.d;
                    var cd = new Date();

                    var res = diff1.split(' ');
                    var res1 = res[0].split('-');
                    var res2 = res[1].split(':');

                    var sd = new Date(res1[2], parseInt(res1[1]) - 1, res1[0], res2[0], res2[1], res2[2]);
                    diff = cd - sd;
                    if (cd > sd)
                        st = '-';
                    $("#divclockTime").text(res[1]);
                }
            });
        }
        getServerTime();
        var gMin = 0;

        var AuctionClockInterval = setInterval(function () {
            setDivClock();
            updateAuctionCountdowns();
        }, 1000);
    </script>
    <style>
        .bid-input{
	display:block;
	width:100px!important;
	}
        .rank1-button.hide {
    display: none !important;
}
        p::-webkit-scrollbar {
            width: 13px;
            height: 13px;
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
    
        #AuctionGrid td { height: 146px !important; vertical-align: middle; }
        #AuctionGrid th { position: sticky; top: 0; z-index: 2; }
        .auction-grid-wrap { width: 100%; overflow-x: auto; }
        #AuctionGrid .auction-closed { opacity: .72; background: #f1f3f5 !important; }
        #AuctionGrid .auction-closed td { color: #6c757d !important; }
        #AuctionGrid .auction-live { box-shadow: inset 4px 0 0 #198754; }
        #AuctionGrid .auction-pending { box-shadow: inset 4px 0 0 #ffc107; }
        #AuctionGrid .auction-status { display:inline-block; margin-top:5px; padding:3px 7px; border-radius:12px; font-size:11px; font-weight:700; }
        #AuctionGrid .status-live { background:#d1e7dd; color:#0f5132; }
        #AuctionGrid .status-closed { background:#e9ecef; color:#495057; }
        #AuctionGrid .status-pending { background:#fff3cd; color:#664d03; }
        #AuctionGrid button:disabled, #AuctionGrid input:disabled { cursor:not-allowed; opacity:.55; }
</style>
    <script type="text/javascript" src="resources/scripts/Jquery.1.8.0.min.js"></script>
     <script src="resources/Scripts/jquery.alerts.js"></script>
     <script src="Scripts/jquery.signalR-2.4.3.min.js"></script>
     <script src="signalr/hubs"></script>
     <script type="text/javascript" src="resources/scripts/griddetails.js?v=live-refresh"></script>
     <link href="resources/Content/jquery.alerts.css" rel="stylesheet" />
     <link rel="stylesheet" href="resources/css/TableCSSCode.css" type="text/css" />
    <style type="text/css">
        .bid-tooltip {
    position: relative;
    display: inline-block;
    cursor: pointer;
    font-weight: bold;
}
.bid-button{
    margin-top:10px;
}
/* Tooltip box */
.bid-tooltip::after {
    content: attr(data-tooltip);
    position: absolute;
    left: 50%;
    bottom: calc(100% + 8px);
    transform: translateX(-50%);

    background: #222;
    color: #fff;

    padding: 7px 12px;
    border-radius: 5px;

    font-family: Arial, sans-serif;
    font-size: 12px;
    font-weight: normal;

    white-space: nowrap;

    opacity: 0;
    visibility: hidden;

    transition: opacity 0.2s ease;

    z-index: 99999;
    pointer-events: none;

    box-shadow: 0 3px 10px rgba(0,0,0,0.25);
}

/* Arrow */
.bid-tooltip::before {
    content: "";
    position: absolute;

    left: 50%;
    bottom: calc(100% + 3px);

    transform: translateX(-50%);

    border-left: 5px solid transparent;
    border-right: 5px solid transparent;
    border-top: 6px solid #222;

    opacity: 0;
    visibility: hidden;

    z-index: 99999;
}

/* Show tooltip */
.bid-tooltip:hover::after,
.bid-tooltip:hover::before {
    opacity: 1;
    visibility: visible;
}
        #header ul#user li a {
    color: #4e4e4e;
    font-weight: bold;
    text-decoration: none;
}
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

.CSSTableGenerator  .ranknone td{
    background-color:#ca8585a8!important;
}
.CSSTableGenerator .rankone td{
    background-color:#b4ffb6!important;
}

        .tblpopup1 tr td {
            font-family: times new roman !important;
            font-size: 17px !important;
            padding: 10px !important;
        }

        .tblpopup1 tr {
            border: 1px solid #ccc !important;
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
/* =========================================
   BIDDING INFORMATION BOX
   ========================================= */

.bidding-info-box {
    width: 98%;
    margin: 12px auto 15px auto;
    background: #ffffff;
    border: 1px solid #d7e4ea;
    border-radius: 8px;
    box-shadow: 0 3px 12px rgba(0,0,0,0.08);
    overflow: hidden;
    font-family: "Times New Roman", Times, serif;
}

/* Blue Title */
.bidding-title {
    background: #243f58;
    display: flex;
    align-items: center;
    justify-content: space-between;
    flex-wrap: wrap;
    gap: 8px 16px;
    padding: 12px 20px;
    font-family: "Segoe UI", system-ui, sans-serif;
}

.bidding-title h4 {
    margin: 0;
    padding: 0;
    color: #ffffff;
    font-size: 1.125rem;
    font-weight: bold;
}

.bidding-connection {
    padding: 4px 10px;
    border-radius: 20px;
    background: #eaf0f4;
    color: #243f58;
    font: 600 .8125rem/1.4 "Segoe UI", system-ui, sans-serif;
}

.bidding-connection[data-status="live"] { background: #d9f0e4; color: #174633; }
.bidding-connection[data-status="delayed"] { background: #f8e5c8; color: #633b0d; }

.bidding-info-box .bidding-identity {
    display: grid;
    gap: 12px;
    min-width: 0;
    background: #eaf0f4;
    font-family: "Segoe UI", system-ui, sans-serif;
}

.bidding-identity .info-label {
    display: block;
    margin-bottom: 3px;
    color: #425669;
    font: 600 .8125rem/1.4 "Segoe UI", system-ui, sans-serif;
}

.bidding-company,
.bidding-event-name {
    display: block;
    color: #1b3043;
    font-size: 1rem;
    font-weight: 650;
    line-height: 1.35;
    overflow-wrap: anywhere;
}

.bidding-company { font-size: clamp(1.125rem, 2vw, 1.5rem); }

/* Welcome Text */
.full-width-section {
    grid-column: 1 / -1;
    width: 100%;
    box-sizing: border-box;
    padding: 12px 20px;
    border-top: 1px solid #e1e8ec;
    background: #fafcfd;
}

.full-info-row {
    display: grid;
    grid-template-columns: 170px 20px 1fr;
    align-items: center;
    width: 100%;
    font-family: "Times New Roman", Times, serif;
    font-size: 19px;
    min-height: 38px;
}

/* Two-column information */
.bidding-info-grid {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 0;
}

/* Section */
.info-section {
    padding: 14px 20px;
}

.info-section:first-child {
    border-right: 1px solid #e1e8ec;
}

/* Row */
.info-row {
    display: grid;
    grid-template-columns: 170px 20px 1fr;
    align-items: center;
    min-height: 25px;
    font-size: 19px;
    color: #222;
}

/* Labels */
.info-label {
    font-weight: bold;
    color: #333;
    font-size:12px;
    font-family:'Times New Roman', Times, serif
}

.info-colon {
    text-align: center;
    font-weight: bold;
}

/* Values */
.info-value {
    color: #0645d8;
    font-weight: bold;
    font-size:12px;
}

.blue-value {
    color: #0645d8;
    font-weight: bold;
}

/* Message */
.message-row {
    margin-top: 5px;
}

.message-value {
    color: red;
    font-weight: bold;
    font-size:12px !important;
}

/* Helpline */
.helpline-box {
    margin-top: 8px;
    padding: 10px 14px;
    background: #f4f9fc;
    border-left: 4px solid #039DCD;
    border-radius: 5px;
    font-size: 18px;
    line-height: 30px;
}

.helpline-title {
    font-size: 20px;
    font-weight: bold;
    color: #222;
    margin-bottom: 2px;
}

/* Blink message */
.blink_me {
    animation: blinker 1.2s linear infinite;
}

@keyframes blinker {
    50% {
        opacity: 0.35;
    }
}

/* =========================================
   MOBILE
   ========================================= */

@media (max-width: 768px) {

    .bidding-info-box {
        width: 96%;
        margin-top: 8px;
    }

    .bidding-title h4 {
        font-size: 20px;
    }

     .full-width-section {
        padding: 10px 12px;
    }

    .full-info-row {
        grid-template-columns: 125px 15px 1fr;
        font-size: 15px;
    }

    .bidding-info-grid {
        grid-template-columns: 1fr;
    }

    .info-section {
        padding: 10px 12px;
    }

    .info-section:first-child {
        border-right: none;
        border-bottom: 1px solid #e1e8ec;
    }

    .info-row {
        grid-template-columns: 125px 15px 1fr;
        font-size: 15px;
        min-height: 34px;
    }

    .helpline-box {
        font-size: 15px;
        line-height: 26px;
    }

    .helpline-title {
        font-size: 17px;
    }
}
.main-header {
    width: 100%;
    min-height: 68px;
    display: flex;
    align-items: center;
    box-sizing: border-box;
    padding: 5px 15px;
    background: #fff;
    border-bottom: 2px solid #039DCD;
    gap: 15px;
}

/* Logo */
.main-header #logo {
    flex: 0 0 auto;
}

.main-header #logo h1 {
    margin: 0;
    padding: 0;
}

.main-header #logo img {
    height: 50px;
    width: auto;
    display: block;
}

/* Welcome */
.header-welcome {
    flex: 1;
    text-align: center;
    padding: 0 10px;
}

.header-welcome h3 {
    margin: 0;
    font-family: "Times New Roman", Times, serif;
    font-size: 18px;
    color: #222;
    white-space: nowrap;
}

/* Helpline */
.header-helpline {
    flex: 0 0 auto;
    text-align: left;
    padding: 4px 12px;
    border-left: 1px solid #d5e5eb;
    border-right: 1px solid #d5e5eb;
    font-family: Arial, sans-serif;
    font-size: 12px;
    line-height: 17px;
    color: #0645d8;
    white-space: nowrap;
}

.helpline-heading {
    color: #222;
    font-weight: bold;
    font-size: 13px;
    margin-bottom: 1px;
}

/* Back / Home */
.header-buttons {
    flex: 0 0 auto;
    display: flex;
    align-items: center;
    gap: 12px;
    list-style: none;
    margin: 0;
    padding: 0;
}

.header-buttons li {
    margin: 0;
    padding: 0;
}

.header-buttons a {
    width: 34px;
    height: 34px;
    display: flex;
    align-items: center;
    justify-content: center;
    text-decoration: none;
    font-size: 19px;
    color: #039DCD;
    border: 1px solid #039DCD;
    border-radius: 5px;
    background: #f5fcff;
}

.header-buttons a:hover {
    background: #039DCD;
    color: #fff;
}@media (max-width: 900px) {

    .main-header {
        gap: 8px;
        padding: 5px 8px;
    }

    .main-header #logo img {
        height: 40px;
    }

    .header-welcome h3 {
        font-size: 14px;
    }

    .header-helpline {
        font-size: 10px;
        line-height: 14px;
        padding: 3px 7px;
    }

    .helpline-heading {
        font-size: 11px;
    }

    .header-buttons {
        gap: 5px;
    }

    .header-buttons a {
        width: 30px;
        height: 30px;
        font-size: 16px;
    }
}

@media (max-width: 650px) {

    .main-header {
        min-height: 55px;
    }

    .main-header #logo img {
        height: 34px;
    }

    .header-welcome {
        padding: 0 3px;
    }

    .header-welcome h3 {
        font-size: 11px;
        white-space: normal;
        line-height: 14px;
    }

    .header-helpline {
        display: none;
    }
}
    </style>
    <link rel="stylesheet" href="resources/css/auction-portal.css?v=4" media="screen" />
</head>
<body class="auction-standalone">

    <!-- header -->

    <div id="header" class="main-header">

    <!-- Logo -->
    <div id="logo">
        <h1>
            <a href="#" title="Global e-Auction">
                <img src="resources/images/logo.png"
                     alt="Global e-Auction" />
            </a>
        </h1>
    </div>

    <!-- Welcome -->
    <div class="header-welcome">
        <h3>
            Welcome to Global E-Auctions and E-Procurement for Bidding
        </h3>
    </div>

    <!-- Bidder Helpline -->
    <div class="header-helpline">
        <div class="helpline-heading">
            Bidder Helpline
        </div>

        <div>
            <span>+91-11-47087983</span>
        </div>

        <div>
            <span>+91-9667739997 / +91-9717894635</span>
        </div>
    </div>

    <!-- Back / Home -->
    <ul class="header-buttons">
	<p class="welcome-text">welcome,<b><asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></b></p>
	<div class="header-links">
        <li>
            <a href="auctions.aspx" title="Back">
                <i class="fa fa-backward"></i>
            </a>
        </li>

        <li>
            <a href="default.aspx" title="Home">
                <i class="fa fa-home"></i>
            </a>
        </li>
		</div>
    </ul>

</div>

    <!-- ================= BIDDING WINDOW INFO ================= -->
<div class="bidding-info-box">

    <!-- Box Header -->
    <div class="bidding-title">
        <h4>Bidding Window</h4>
        <span id="auctionConnectionStatus" class="bidding-connection" role="status">Connecting…</span>
    </div>


    <!-- Main Information -->
    <div class="bidding-info-grid">
         
        <!-- Left : Event Information -->
        <div class="info-section bidding-identity">
            <div>
                <span class="info-label">Company Name</span>
                <asp:Label ID="lblonbehalf" CssClass="bidding-company" runat="server"></asp:Label>
            </div>
            <div>
                <span class="info-label">Event</span>
                <asp:Label ID="lblEvent" CssClass="bidding-event-name" runat="server"></asp:Label>
                <div id="serverclock" style="visibility:hidden;"></div>
            </div>
        </div>

        <!-- Right : Date / Time / Helpline -->
        <div class="info-section">

            <div class="info-row">
                <span  class="info-label">Today's Date</span>
                <span class="info-colon">:</span>
                <span id="divclockDate" class="info-value blue-value">
                    04-May-2021
                </span>
            </div>

            <div class="info-row">
                <span class="info-label">Indian Standard Time</span>
                <span class="info-colon">:</span>
                <span id="divclockTime" class="info-value blue-value">
                    11:01:41 AM
                </span>
            </div>

            

        </div>
         <div class="full-width-section">

        <div class="full-info-row">
            <span class="info-label">Message for Bidders</span>
            <span class="info-colon">:</span>

            <span id="auctionmessage"
                  class="blink_me message-value">
                E-Auction is in progress.......!
            </span>
        </div>
<div class="full-info-row">
     <span class="info-label"></span>
 <span class="info-colon"></span>
     <input type="hidden" id="eventCount" />
 
 <div id="msg" class="message-value" runat="server"></div>
</div>
    </div>
       
    </div>

</div>










    <!-- end header -->
    <!-- content -->
    <form id="Form1" runat="server">
        <asp:TextBox ID="txtEvent" runat="server" style="visibility:hidden;"></asp:TextBox>
        <asp:TextBox ID="txtType" runat="server" style="visibility:hidden;"></asp:TextBox>
        <asp:TextBox ID="txtSubType" runat="server" style="visibility:hidden;"></asp:TextBox>
       
            <div class="bidding-info-box" style="margin-top: -10px;">
               
                <div id="sorrypan" style="width: 100%; display: none;">
                    <center><img src="resources/images/sorry.png" /></center>
                </div>
                <div id="startpan" style="width: 100%;margin-top:20px; display: none;">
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
                        font-size:15px;
                    }
                </style>
               
                <div id="bidpan" style="overflow:auto !important">
                    <div class="auction-grid-wrap">
                        <table id="AuctionGrid" class="CSSTableGenerator auction-grid" style="width: stretch;">
                            <thead class="green_head">
                                <tr>
                                    <th>SNo.</th>
                                    <th>AuctionNo</th>
                                    <th><span id="ItemType"></span></th>
                                    <th><span id="qtytruck"></span></th>
                                    <th>Unit</th>
                                    <th>Details</th>
                                    <th>Amount</th>
                                    <th>LastBid</th>
                                    <th><span id="bidtype"></span></th>
                                    <th>LeftTime</th>
                                   
                                    <th>Rank</th>
                                    <th>Timings</th>
                                </tr>
                            </thead>
                            <tbody></tbody>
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
               <p style="float: right;">Design & Developed by <a href="https://globaleauction.com" target="_blank" style="color: #009dcd;">Global E Auction Pvt. Ltd.</p>
            </div>
        </div>

    </form>
    
   
    <!-- end footert -->
</body>



</html>
