<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Inspection.aspx.cs" Inherits="Inspection" %>


<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Global E-Auction</title>
    <meta http-equiv="Content-Type" content="text/html;charset=utf-8" />
    <!-- stylesheets -->
    <link href="resources/font-awesome-4.3.0/css/font-awesome.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="resources/css/reset.css" />
    <link rel="stylesheet" type="text/css" href="resources/css/style.css" media="screen" />
    <link rel="stylesheet" type="text/css" href="resources/css/style_full.css" />
    <link id="color" rel="stylesheet" type="text/css" href="resources/css/colors/blue.css" />
    <link rel="shortcut icon" type="image/x-icon" href="img/favicon.png">
    <!-- scripts (jquery) -->
    <script src="https://code.jquery.com/jquery-3.6.0.js" integrity="sha384-S58meLBGKxIiQmJ/pJ8ilvFUcGcqgla+mWH9EEKGm6i6rKxSTA2kpXJQJ8n7XK4w" crossorigin="anonymous"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js" integrity="sha384-PtTRqvDhycIBU6x1wwIqnbDo8adeWIWP3AHmnrvccafo35E7oIvW7HPXn2YimvWu" crossorigin="anonymous" referrerpolicy="no-referrer"></script>
    <script src="resources/scripts/jquery.ui.selectmenu.js" type="text/javascript"></script>
    <script src="resources/scripts/jquery.flot.min.js" type="text/javascript"></script>
    <script src="https://cdn.tiny.cloud/1/no-api-key/tinymce/5/tinymce.min.js" integrity="sha384-NKY0e9un3m1H2vsJ1ArmazPVBPw5gqVXFFhZKLr85LCY/Srt/B4c0OLH5Tb9QSDP" crossorigin="anonymous"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/tinymce/5.2.2/jquery.tinymce.min.js" integrity="sha384-EsE7vfyjOKRA0lAJaG9xlU6hU04D5CwOP4sr+GaDHZrStFonMgd+TTBLTcCMIdB6" crossorigin="anonymous"></script>
    <!-- scripts (custom) -->
    <script src="1.2.2/ng_lite.js" type="text/javascript"></script>
    <script src="resources/scripts/smooth.js" type="text/javascript"></script>
    <script src="1.2.2/components/timepicker_lite.js" type="text/javascript"></script>
    <script type="text/javascript">
        style_path = "resources/css/colors";
        $("#date-picker").datepicker();
        $("#box-tabs, #box-left-tabs").tabs();
    </script>
    <style type="text/css">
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

        .bid-tooltip {
            position: relative;
            display: inline-block;
            cursor: pointer;
            font-weight: bold;
        }

        .bid-button {
            margin-top: 10px;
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

        #msg span {
            font-size: 15px !important
        }

        .CSSTableGenerator .ranknone td {
            background-color: #ca8585a8 !important;
        }

        .CSSTableGenerator .rankone td {
            background-color: #b4ffb6 !important;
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
            background: linear-gradient(90deg, #03abcd, #0816a5);
            text-align: center;
            padding: 8px 10px;
        }

            .bidding-title h4 {
                margin: 0;
                padding: 0;
                color: #ffffff;
                font-size: 25px;
                font-weight: bold;
            }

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
            font-size: 12px;
            font-family: 'Times New Roman', Times, serif
        }

        .info-colon {
            text-align: center;
            font-weight: bold;
        }

        /* Values */
        .info-value {
            color: #0645d8;
            font-weight: bold;
            font-size: 12px;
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
            font-size: 12px !important;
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

        .welcome-text {
            margin: 0 0 5px 0;
        }
        /* Back / Home */
        .header-buttons {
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
                }

        @media (max-width: 900px) {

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

        .header-links {
            display: flex;
            flex-direction: row;
            align-items: center;
            gap: 10px;
        }
    </style>
    <script type="text/javascript" src="resources/scripts/Jquery.1.8.0.min.js"></script>
    <link href="resources/Content/jquery.alerts.css" rel="stylesheet" />
    <script src="resources/Scripts/jquery-1.7.1.js"></script>
    <script src="resources/Scripts/jquery-1.7.1.min.js"></script>
    <script src="Scripts/jquery.signalR-2.4.3.min.js"></script>
    <script src="signalr/hubs"></script>
    <script src="resources/Scripts/jquery.alerts.js"></script>
    <link rel="stylesheet" href="resources/css/TableCSSCode.css" type="text/css" />
    <style type="text/css">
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
    </style>

    <style type="text/css">

        #AuctionGrid tr.auction-closed-row {
            opacity: .68;
            background: #f1f3f5 !important;
        }
        #AuctionGrid tr.auction-closed-row td {
            color: #6c757d !important;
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
            <h3>Welcome to Global E-Auctions and E-Procurement for Bidding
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
            <p class="welcome-text">welcome,<b><asp:Label ID="Label3" runat="server" Text="Label"></asp:Label></b></p>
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
    <!-- end header -->
    <div class="bidding-info-box">

        <!-- Box Header -->
        <div class="bidding-title">
            <h4>Guest Window</h4>
        </div>


        <!-- Main Information -->
        <div class="bidding-info-grid">

            <!-- Left : Event Information -->
            <div class="info-section">

                <div class="info-row">
                    <span class="info-label">Company Name</span>
                    <span class="info-colon">:</span>
                    <span class="info-value">
                        <asp:Label ID="Label1" ForeColor="Blue" runat="server"></asp:Label>

                    </span>
                </div>

                <div class="info-row">
                    <span class="info-label">Event</span>
                    <span class="info-colon">:</span>
                    <span class="info-value">
                        <asp:Label ID="Label2" ForeColor="Blue" runat="server"></asp:Label>
                        <div id="divclock" style="display: none;"></div>
                    </span>
                </div>



            </div>

            <!-- Right : Date / Time / Helpline -->
            <div class="info-section">

                <div class="info-row">
                    <span class="info-label">Today's Date</span>
                    <span class="info-colon">:</span>
                    <span id="divclockDate" class="info-value blue-value">04-May-2021
                    </span>
                </div>

                <div class="info-row">
                    <span class="info-label">Indian Standard Time</span>
                    <span class="info-colon">:</span>
                    <span id="divclockTime" class="info-value blue-value">11:01:41 AM
                    </span>
                </div>



            </div>
            <div class="full-width-section">

                <div class="full-info-row">
                    <span class="info-label">Message for Bidders</span>
                    <span class="info-colon">:</span>

                    <span id="auctionmessage"
                        class="blink_me message-value">E-Auction is in progress.......!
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
    <!-- content -->
    <form id="Form1" runat="server" method="post">
        <asp:TextBox ID="txtEvent" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtType" runat="server"></asp:TextBox>
        <asp:TextBox ID="txtSubType" runat="server"></asp:TextBox>
        <style>
            .green_head th {
                color: white;
                background-color: #0b3465 !important;
                font-size: 15px;
            }

            
        </style>
        <div id="bidding-info-box">

            <div id="sorrypan" style="width: 100%; display: none;">
                <center>
                    <img src="resources/images/sorry.png" /></center>
            </div>
            <div id="bidpan">

                <div class="auction-grid-wrap">
                    <table id="AuctionGrid" class="CSSTableGenerator auction-grid" style="width: stretch;">
                        <thead class="green_head">
                            <tr>
                                <th>SL No.</th>
                                <th>Auction No</th>
                                <th><span id="ItemType"></span></th>
                                <th><span id="qtytruck"></span></th>
                                <th>Unit</th>
                                <th style='display: none;'>Specification</th>
                                <th>Details</th>
                                <th>Timing</th>
                                <th><span id="bidtype"></span></th>
                                <th>No of bids</th>
                                <th>No of bidders</th>
                                <th>Left Time</th>
                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                </div>
            </div>

        </div>

        <!-- end content -->
        <!-- footer -->
        <div id="footer">
            <div id="copyright">
                <p style="float:left;">
                    COPYRIGHT &copy; 2015 - Global E-Auction.  ALL RIGHTS RESERVED 
                    
                </p>
               <p style="float: right;">Design & Developed by <a href="https://globaleauction.com" target="_blank"  rel="noopener noreferrer" style="color: #009dcd;">Global E Auction Pvt. Ltd.</a></p>
             </div>
    </div>
    </form>
    <script type="text/javascript">
        var diff;
        var st = '+';
        var gMin = 0;
        var inspectionLoadVersion = 0;
        LoadData();
        var counter = 0;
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
                url: "grid_details.aspx/GetDate",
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



        // Initial sync with server clock
        getServerTime();
        function padstring(A) {
            if (A < 10)
                return "0" + A;
            else
                return A;
        }
        // Clock/countdown is client-side. Auction values are refreshed by SignalR.
        var BidIntervals = setInterval(function () {
            setDivClock();
            counter++;
        }, 1000);
        function LoadData() {
            var version = ++inspectionLoadVersion;

            var EventID = $("#txtEvent").val();
            var EventType = $("#txtType").val();
            var EventSubType = $("#txtSubType").val();

            $.ajax({
                type: "POST",
                url: "Inspection.aspx/Filldata",
                data: "{'EventId':'" + EventID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {
                    if (version !== inspectionLoadVersion) return;

                    sorrypan.style.display = "none";
                    bidpan.style.display = "block";

                    ItemType.innerText = (EventType == "Transportation Auction" ? "Destinations" : "Items");
                    qtytruck.innerText = (EventType == "Transportation Auction" ? "Type of truck" : "Quantity");
                    bidtype.innerText = (EventSubType == "Rank Auction")
                        ? "Current Rank"
                        : ((EventType == "Reverse Auction" || EventType == "Transportation Auction") ? "Lowest" : "Highest") + " Price";

                    if (r.d.length == 0) {
                        sorrypan.style.display = "block";
                        bidpan.style.display = "none";
                        return;
                    }

                    eventCount.value = r.d.length;

                    // Get all Subevent IDs
                    var serverIds = $.map(r.d, function (item) {
                        return item.ID;
                    });

                    BidDetails(serverIds).done(function (snapshot) {
                    if (version !== inspectionLoadVersion) return;
                    var bidData = snapshot.d || [];
                    $.each(r.d, function (i, item) {

                        var Bid = bidData.find(function (x) {
                            return Number(x.SubevntId) === Number(item.ID);
                        });

                        if (!Bid) {
                            Bid = {
                                highestbid: "0.00",
                                BidsCount: 0,
                                BidderCount: 0,
                                End: "",
                                enddate: "",
                                endtime: ""
                            };
                        }

                        var rowId = "row_" + item.ID;

                        //====================================================
                        // Row does not exist -> Create once
                        //====================================================
                        if ($("#" + rowId).length == 0) {

                            var html = "";

                            html += "<tr id='" + rowId + "'>";
                            html += "<td>" + item.SerialNo + "</td>";
                            html += "<td><b>" + item.SubEventNo + "</b></td>";

                            html += "<td style='max-width:250px;font-size:12px'><b>" + item.SubLotName + "</b>";
                            html += "<input type='hidden' id='spandata" + item.ID + "' value='" + item.SubEventName + "' />";
                            html += "</td>";

                            html += "<td>" + item.Quantity + "</td>";
                            html += "<td>" + item.Unit + "</td>";

                            html += "<td>";
                            html += "<b>Start Value</b><br/>";
                            html += "<span style='color:blue'><b>" + item.StartValue + "</b></span>";
                            html += "<hr/>";
                            html += "<b>Minimum " + (item.SubEventType == "Reverse Auction" ? "Decrement" : "Increment") + "</b><br/>";

                            var inc = item.SubEventType == "Reverse Auction"
                                ? (item.Increment * -1)
                                : item.Increment;

                            html += "<span style='color:blue'><b>" + inc + "</b></span>";
                            html += "</td>";

                            html += "<td>";
                            html += "<b>Start Time</b><br/>";
                            html += "<span style='color:blue'><b>" + item.StartStr + "</b></span>";
                            html += "<hr/>";
                            html += "<b>End Time</b><br/>";
                            html += "<span id='endTime" + item.ID + "' style='color:blue'><b>" + item.EndStr + "</b></span>";
                            html += "</td>";

                            html += "<td id='highestBid" + item.ID + "' style='font-weight:600'>" + Bid.highestbid + "</td>";
                            html += "<td id='bidCount" + item.ID + "'>" + Bid.BidsCount + "</td>";
                            html += "<td id='bidderCount" + item.ID + "'>" + Bid.BidderCount + "</td>";

                            html += "<td>";
                            html += "<input type='hidden' id='evEndTime" + i + "' value='" + item.EndStr + "' />";
                            html += "<span id='leftTime" + i + "'></span>";
                            html += "</td>";

                            html += "</tr>";

                            $("#AuctionGrid tbody").append(html);


                        }
                        //====================================================
                        // Row exists -> Update only changed values
                        //====================================================
                        else {

                            $("#highestBid" + item.ID).text(Bid.highestbid);
                            $("#bidCount" + item.ID).text(Bid.BidsCount);
                            $("#bidderCount" + item.ID).text(Bid.BidderCount);

                            var dateStr = Bid.End;
                            var formattedDate = dateStr.replace(
                                /^(\d{2})-(\d{2})-(\d{4})/,
                                function (match, day, month, year) {
                                    var months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                        "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

                                    return day + "-" + months[parseInt(month, 10) - 1] + "-" + year;
                                }
                            );
                            $("#endTime" + item.ID).html("<b>" + formattedDate + "</b>");
                            $("#evEndTime" + i).val(formattedDate);
                            // Update End Time only if changed

                        }

                    });

                    $("#AuctionGrid tbody tr[id^='row_']").each(function () {

                        var id = $(this).attr("id").replace("row_", "");

                        if ($.inArray(Number(id), serverIds) === -1) {
                            $(this).remove();
                        }

                    });
                    });

                }
            });

        }

        function BidDetails(serverIds) {

            return $.ajax({
                type: "POST",
                url: "Inspection.aspx/GetData",
                data: "{'SubeventID':" + JSON.stringify(serverIds) + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                timeout: 10000
            });
        }

        function get_paisa(number) {

            var tn = Math.floor(number / 10);
            number -= tn * 10;
            var one = Math.floor(number % 10);
            number -= one;
            var res = "";
            var ones = Array("", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eightteen", "Nineteen");
            var tens = Array("", "", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eigthy", "Ninety");
            if (tn > 0 || one > 0) {
                if (!(res == "")) {
                    res += " and ";
                }
                if (tn < 2) {
                    res += ones[tn * 10 + one];
                }
                else {

                    res += tens[tn];
                    if (one > 0) {
                        res += ("-" + ones[one]);
                    }
                }
            }

            if (res == "") {
                res = "zero";
            }
            return " And " + res + " Paise ";
        }
        function convert_number(number) {
            var ActualNumber = number;

            if ((number < 0) || (number > 999999999)) {
                return "Number is out of range";
            }
            var Gn = Math.floor(number / 10000000);  /* Crore */
            number -= Gn * 10000000;
            ActualNumber -= Gn * 10000000;
            var kn = Math.floor(number / 100000);     /* lakhs */
            number -= kn * 100000;
            ActualNumber -= kn * 100000;
            var Hn = Math.floor(number / 1000);      /* thousand */
            number -= Hn * 1000;
            ActualNumber -= Hn * 1000;
            var Dn = Math.floor(number / 100);       /* Tens (deca) */
            number -= Dn * 100;
            ActualNumber -= Dn * 100;
            /* Ones */
            var tn = Math.floor(number / 10);
            number -= tn * 10;
            ActualNumber -= tn * 10;

            var one = Math.floor(number % 10);
            number -= one;
            ActualNumber -= one;

            var res = "";

            if (Gn > 0) {
                res += (convert_number(Gn) + " Crore");
            }
            if (kn > 0) {
                res += (((res == "") ? "" : " ") +
                    convert_number(kn) + " Lakhs");
            }
            if (Hn > 0) {
                res += (((res == "") ? "" : " ") +
                    convert_number(Hn) + " Thousand");
            }

            if (Dn) {
                res += (((res == "") ? "" : " ") +
                    convert_number(Dn) + " hundred");
            }
            var ones = Array("", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eightteen", "Nineteen");
            var tens = Array("", "", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eigthy", "Ninety");
            if (tn > 0 || one > 0) {
                if (!(res == "")) {
                    res += " and ";
                }
                if (tn < 2) {
                    res += ones[tn * 10 + one];
                }
                else {

                    res += tens[tn];
                    if (one > 0) {
                        res += ("-" + ones[one]);
                    }
                }
            }

            if (res == "") {
                res = "zero";
            }
            if (ActualNumber != 0)
                res = res + get_paisa(ActualNumber * 100);
            return res;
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
        function padstringdata(A) {
            if (A.length < 2)
                return "0" + A;
            else
                return A;
        }

        // Reuse the existing AuctionHub used by grid_details.aspx.
        // Inspection joins the same event group using the encrypted Event ID.
        var inspectionRefreshTimer = null;
        var inspectionSignalRStarted = false;
        var inspectionReconnectTimer = null;

        function refreshInspectionFromSignalR() {
            if (inspectionRefreshTimer) {
                clearTimeout(inspectionRefreshTimer);
            }
            // Coalesce multiple bid/auto-bid broadcasts into one refresh.
            inspectionRefreshTimer = setTimeout(function () {
                LoadData();
            }, 150);
        }

        function startInspectionSignalR() {
            if (!window.jQuery || !$.connection || !$.connection.auctionHub) {
                console.error("SignalR client/AuctionHub proxy is not available on Inspection.aspx.");
                return;
            }

            var auctionHub = $.connection.auctionHub;

            auctionHub.client.auctionUpdated = function (data) {
                if (!data) return;
                // AuctionHub group membership already scopes this event to this Event.
                refreshInspectionFromSignalR();
            };

            auctionHub.client.subItemTimeChanged = function (data) {
                if (!data) return;
                refreshInspectionFromSignalR();
            };

            // Refresh Inspection when the auction is explicitly closed from the server.
            auctionHub.client.auctionClosed = function (data) {
                refreshInspectionFromSignalR();
            };

            // Personal event is available from the same hub. Refresh the row if
            // Inspection displays user-specific bid/rank information.
            auctionHub.client.auctionMyBidUpdated = function (data) {
                if (!data) return;
                refreshInspectionFromSignalR();
            };

            $.connection.hub.logging = false;
            $.connection.hub.reconnecting(function () {
                console.warn("Inspection SignalR reconnecting...");
            });
            $.connection.hub.reconnected(function () {
                auctionHub.server.joinAuction($("#txtEvent").val());
                refreshInspectionFromSignalR();
            });
            $.connection.hub.disconnected(function () {
                if (inspectionReconnectTimer) clearTimeout(inspectionReconnectTimer);
                inspectionReconnectTimer = setTimeout(function () {
                    $.connection.hub.start().done(function () {
                        auctionHub.server.joinAuction($("#txtEvent").val());
                        refreshInspectionFromSignalR();
                    }).fail(function (err) {
                        console.error("Inspection SignalR restart failed:", err);
                    });
                }, 5000);
            });

            if (inspectionSignalRStarted) return;
            inspectionSignalRStarted = true;
            $.connection.hub.start().done(function () {
                auctionHub.server.joinAuction($("#txtEvent").val()).done(function () {
                    console.log("Inspection connected to existing AuctionHub.");
                }).fail(function (err) {
                    console.error("AuctionHub JoinAuction failed:", err);
                });
            }).fail(function (err) {
                inspectionSignalRStarted = false;
                console.error("Inspection SignalR connection failed:", err);
            });
        }

        // Start only after the page markup and hidden encrypted Event ID exist.
        $(function () {
            startInspectionSignalR();
        });

        var allLotsClosed = false;

        // Parses the date formats used by this page (dd-MMM-yyyy and dd-MM-yyyy).
        function parseInspectionDate(value) {
            if (!value) return null;
            value = $.trim(String(value));

            var aspDate = /\/Date\((\d+)\)\//.exec(value);
            if (aspDate) return new Date(parseInt(aspDate[1], 10));

            var match = /^(\d{1,2})[-\/]([A-Za-z]{3}|\d{1,2})[-\/](\d{4})\s+(\d{1,2}):(\d{2})(?::(\d{2}))?\s*(AM|PM)?$/i.exec(value);
            if (match) {
                var monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
                    "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
                var month = isNaN(parseInt(match[2], 10))
                    ? $.inArray(match[2].substr(0, 3).toLowerCase(),
                        $.map(monthNames, function (m) { return m.toLowerCase(); }))
                    : parseInt(match[2], 10) - 1;

                var hour = parseInt(match[4], 10);
                var ampm = (match[7] || "").toUpperCase();
                if (ampm === "PM" && hour < 12) hour += 12;
                if (ampm === "AM" && hour === 12) hour = 0;

                var parsed = new Date(
                    parseInt(match[3], 10), month, parseInt(match[1], 10),
                    hour, parseInt(match[5], 10), parseInt(match[6] || "0", 10)
                );
                return isNaN(parsed.getTime()) ? null : parsed;
            }

            var nativeDate = new Date(value);
            return isNaN(nativeDate.getTime()) ? null : nativeDate;
        }

        function showAuctionEndedMessage() {
            // Use the existing sorrypan instead of opening a separate modal popup.
            $("#sorrypan").show();
            $("#bidpan").hide();
        }

        var EventEndTime = setInterval(function () {
            var count = parseInt($("#eventCount").val(), 10) || 0;
            if (count <= 0) return;

            var dtCur = parseInspectionDate($("#divclock").text());
            if (!dtCur) dtCur = new Date();

            var closedCount = 0;

            for (var i = 0; i < count; i++) {
                var dtSt = parseInspectionDate($("#evEndTime" + i).val());
                var $row = $("#evEndTime" + i).closest("tr");

                if (!dtSt) continue;

                var diff = dtSt.getTime() - dtCur.getTime();

                if (diff <= 0) {
                    closedCount++;
                    $("#leftTime" + i).text("CLOSED");
                    $row.addClass("auction-closed-row");
                } else {
                    $row.removeClass("auction-closed-row");
                    var totalSeconds = Math.floor(diff / 1000);
                    var hours = Math.floor(totalSeconds / 3600);
                    var minutes = Math.floor((totalSeconds % 3600) / 60);
                    var seconds = totalSeconds % 60;
                    $("#leftTime" + i).text(
                        (hours < 10 ? "0" : "") + hours + ":" +
                        (minutes < 10 ? "0" : "") + minutes + ":" +
                        (seconds < 10 ? "0" : "") + seconds
                    );
                }
            }

            // When every displayed lot is closed, show the existing sorrypan.
            allLotsClosed = (closedCount === count);
            if (allLotsClosed) {
                showAuctionEndedMessage();
            } else {
                $("#sorrypan").hide();
                $("#bidpan").show();
            }
        }, 1000);

        function dateDiff(datepart, diff) {
            datepart = datepart.toLowerCase();
            var divideBy = {
                w: 604800000,
                d: 86400000,
                h: 3600000,
                n: 60000,
                s: 1000
            };

            return (Math.floor(diff / divideBy[datepart]) < 10 ? "0" + Math.floor(diff / divideBy[datepart]) : Math.floor(diff / divideBy[datepart]));
        }


    </script>
    <!-- end footert -->
</body>

</html>


