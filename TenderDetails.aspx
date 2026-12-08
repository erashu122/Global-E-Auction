<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="TenderDetails.aspx.cs" Inherits="TenderDetails" %>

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
        function numericValidation(txtvalue) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;

            if (!(document.getElementById(txtvalue.id).value)) {
                if (charCode > 31 && (charCode < 48 || charCode > 57))
                    return false;
                return true;
            }
            else {
                var val = document.getElementById(txtvalue.id).value;
                if (charCode == 46 || (charCode > 31 && (charCode > 47 && charCode < 58))) {
                    var points = 0;
                    points = val.indexOf(".", points);
                    if (points >= 1 && charCode == 46) {
                        return false;
                    }
                    if (points == 1) {
                        var lastdigits = val.substring(val.indexOf(".") + 1, val.length);
                        if (lastdigits.length >= 2) {
                            return false;
                        }
                    }
                    return true;
                }
                else {
                    return false;
                }
            }
        }
        style_path = "resources/css/colors";

        $("#date-picker").datepicker();

        $("#box-tabs, #box-left-tabs").tabs();
    </script>
    <style>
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
    <link rel="stylesheet" href="resources/css/TableCSSCode.css" type="text/css" />
    <link rel="stylesheet" href="resources/css/auction-portal.css?v=4" media="screen" />
</head>
<body class="auction-standalone">
    <form id="Form1" runat="server" method="post">
    <div id="header" style="border-bottom:2px solid #039DCD">
        <!-- logo -->
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:Timer ID="Timer1" runat="server" OnTick="Timer1_Tick" Interval="15000"></asp:Timer>
        <script>
            /*var st = '+';
            var diff;
            getServerTime();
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
                        $("#clck").html(r.d);
                    }
                });
            }*/
            
            function CheckConfirm(a) {                
                return confirm("You have Entered Amount Rs. " + a.parentNode.parentNode.childNodes[6].childNodes[1].value + ". Are You sure that you want to quote this Amount");
            }
            setInterval(function () {
                var a = new Date();
                var weeks = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
                var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                if(a.getSeconds()==0){
                    location.href = location;
                }
                clck.innerHTML = weeks[a.getDay()] + ", " + padstring(a.getDate()) + "-" + months[a.getMonth()] + "-" + a.getFullYear() + " " + padstring(a.getHours()) + ":" + padstring(a.getMinutes()) + ":" + padstring(a.getSeconds());
                divclockDate.innerHTML = weeks[a.getDay()] + ", " + padstring(a.getDate()) + "-" + months[a.getMonth()] + "-" + a.getFullYear();// + " " + padstring(a.getHours()) + ":" + padstring(a.getMinutes()) + ":" + padstring(a.getSeconds());
                divclockTime.innerHTML = padstring(a.getHours()) + ":" + padstring(a.getMinutes()) + ":" + padstring(a.getSeconds());
            }, 1000);
          /*  function setDivClock() {
                var n = new Date();
                var d, h, s, m, ms;
                d = parseInt(diff / 86400000);
                diff = diff % 86400000;
                h = parseInt(diff / 3600000);
                diff = diff % 3600000;
                m = parseInt(diff / 60000);
                diff = diff % 60000;
                s = parseInt(diff / 1000);
                diff = diff % 1000;
                ms = diff;
                
                if (st == '+') {
                    if (!isNaN(d))
                        n.setDate(n.getDate() + d);
                    if (!isNaN(h))
                        n.setHours(n.getHours() + h);
                    if (!isNaN(m))
                        n.setMinutes(n.getMinutes() + m);
                    if (!isNaN(s))
                        n.setSeconds(n.getSeconds() + s);
                    if (!isNaN(ms))
                        n.setMilliseconds(n.getMilliseconds() + ms);                    
                }
                else {
                    if (!isNaN(d))
                        n.setDate(n.getDate() - d);
                    if (!isNaN(h))
                        n.setHours(n.getHours() - h);
                    if (!isNaN(m))
                        n.setMinutes(n.getMinutes() - m);
                    if (!isNaN(s))
                        n.setSeconds(n.getSeconds() - s);
                    if (!isNaN(h))
                        n.setMilliseconds(n.getMilliseconds() - h);
                }
                var month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
                alert(n);
                $("#clck").html(padstring(n.getDate()) + '-' + month[n.getMonth()] + '-' + n.getFullYear() + ' ' + ((n.getHours() > 12) ? padstring(n.getHours() - 12) : padstring(n.getHours())) + ':' + padstring(n.getMinutes()) + ':' + padstring(n.getSeconds()) + ' ' + ((n.getHours() > 12) ? "PM" : "AM"));
                
            }*/
            function padstring(A) {
                if (A < 10)
                    return "0" + A;
                else
                    return A;
            }
            
            
        </script>
        <style>
            #header ul#user li {
                float:right;
                
            }
            #header ul#user li a {
                color:#5FADC5 ;
            }
            #header ul#user li.last {
                border-left: none;
                border-right: 1px solid #b4b4b4;
            }
            #header ul#user li.first {
                border-right: none;
            }
            #header ul#user p {
                padding-bottom: 5px;
                font-size: 12px;
                font-weight: bold;
            }
                #header ul#user p a {
                    color:#5FADC5 ;
                }
        </style>
        <div id="logo">
            <h1><a href="#" title="Global E-Auction">
                <img src="resources/images/logo.png" style="height:50px;" alt="Global E-Auction" /></a></h1>
        </div>
        <!-- end logo -->
        <!-- user -->
        <ul id="user" style="">
            <p>Welcome, <a href="#"><asp:Label ID="lbluser" runat="server">asfsd</asp:Label></a></p>
            <li class="first"><a href="logout.aspx">Logout</a></li>
            <li class="last " ><a href="login.aspx"><i class="fa fa-home fa-2x"></i></a></li>            
        </ul>
        <!-- end user -->
        <div id="header-inner" style="height: 0px; " >
            <ul id="quick"style="display:none;">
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
    <!-- end header -->
    <!-- content -->
                <style>
                    .green_head th {
                        color: white;
                        background-color: #012b02 !important;
                        font-size:15px;
                    }
                    #content div.box h1, #content div.box h2, #content div.box h3, #content div.box h4, #content div.box h5, #content div.box h6 {
                        border-bottom: none;
                    }
                </style>
        <div id="content" >
             <div class="box" style="background:#faffde; border: 3px solid #336699;">
                <center>
                    <div class="title">
                       <h4 style="color:white;font-family:time new roman;font-size: 27px; float:none;"><b>Bidding Window</b></h4>
                    </div> 
                </center>
                <h1 style="text-align:center; padding:0px;"> <p style="font-family:time new roman;font-size: 35px;color:black">Welcome to Global E-Auctions and E-Procurement for Bidding</p></h1>
                <h4 style="text-align:right;font-family:time new roman;font-size: 23px;color:black">Bidder Helpline : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br> Phone No.&nbsp;&nbsp;: <span style="color:blue">+91-11-47087983</span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br>Mobile No.&nbsp;: <span style="color:blue">+91-9667739997<span style="color:black;font-size: 25px;">&nbsp;/&nbsp;</span>+91-9717894635</span>&nbsp;&nbsp;&nbsp;&nbsp;</h4>
                <h4 style="text-align:left;font-family:time new roman;font-size: 23px;color:black">  
                        Today’s Date &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: <span id="divclockDate" style="color:blue">&nbsp;04-May-2021</span><br>&nbsp;
                    <br>Indian Standard Time : <span id="divclockTime" style="color:blue">11:01:41 AM </span><!--</h4--></h4>
                <h4 style="text-align:left;font-family:time new roman;font-size: 23px;color:black">     Company Name &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: <asp:Label ID="lblonbehalf" ForeColor="Blue" runat="server"></asp:Label><br>&nbsp;<br>         Event &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; : <asp:Label ID="lblEvent" ForeColor="Blue" runat="server"></asp:Label><!--</h4--></h4>
                <h4 style="text-align:left;font-family:time new roman;font-size: 23px;color:black; display:none;">  Message for Bidders &nbsp;&nbsp; : <span id="auctionmessage" style="color:blue;"> &nbsp;E-Auction is in progress.......!</span></h4>

                <div id="clck" style="width: 100%; display:none; text-align: center; padding: 10px; font-weight: bold; color: #BD423E; font-size: 16px;"></div>
                <div class="table">
                    <asp:GridView ID="gvData" AutoGenerateColumns="false" CssClass="CSSTableGenerator" runat="server" AlternatingRowStyle-CssClass="Odd" RowStyle-CssClass="Even">
                        <HeaderStyle CssClass="green_head" />
                        <Columns>
                            <asp:TemplateField HeaderText="S. No." ><ItemTemplate> <%# Eval("SerialNo") %>  </ItemTemplate></asp:TemplateField>
                            <asp:BoundField HeaderText="Auction No." DataField="SubeventNo" />
                            <asp:BoundField HeaderText="Items" DataField="SubEventName" />
                            <asp:TemplateField HeaderText="Item Name" Visible="false">
                                <ItemTemplate>
                                    <b><asp:Label ID="lblEvent" runat="server" Text='<% #Eval("EventName") %>'></asp:Label> </b>
                                    <br/><hr /> 
                                    <b><span style='color:blue;'><asp:Label ID="lblSubevent" runat="server" Text='<% #Eval("SubEventName") %>'></asp:Label><span></b>
                                    <input value="SubEventName" type='text' id="1" style='display:none;'/>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Image" Visible="false">
                                <ItemTemplate>
                                    <asp:Image ID="img1" runat="server" ImageUrl='<% #Eval("ImagePath") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Quantity" DataField="Quantity"/>
                            <asp:BoundField HeaderText="Unit" DataField="Unit"/>
                            <asp:TemplateField HeaderText="Details" Visible="false" ItemStyle-Font-Bold="true" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide">
                                <ItemTemplate>
                                    Start Value<br/>
                                    <span style='color:blue;'>
                                        <a href='#' class='tooltip'>
                                            <%# Eval("StartValue") %> <span><%# Eval("ActiveUser") %></span>
                                        </a>
                                    </span><br/><hr />
                                    Minimum Increment<br/>
                                    <span style='color:blue;'>
                                        <a href='#' class='tooltip'>
                                            <%# Eval("Increment") %> <span>Rs. <%# Eval("UserSystem") %></span>
                                        </a>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Amount (Rs)">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtBid"  CssClass='ingrid' runat="server" Text='<%# Eval("ActiveUser") %>' MaxLength="10" style="text-align: right; padding: 3px 5px;" onkeypress='return numericValidation(this);'></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Quotation">
                                <ItemTemplate>
                                    <asp:Button ID="btnSubmit" runat="server" CssClass='btm btn-Primary ' Font-Bold="true" Text="Submit Quotation" OnClick="btnSubmit_Click" OnClientClick="return CheckConfirm(this);"/>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Timing">
                                <ItemTemplate>
                                    Start Time<br /><b><span style='color:blue;'><asp:Label ID="lblEvent1" runat="server" Text='<% #Eval("Start") %>'></asp:Label></span></b>
                                    <br/><hr /> 
                                    End Time<br /><b><span style='color:blue;'><asp:Label ID="lblSubevent1" runat="server" Text='<% #Eval("End") %>'></asp:Label><span></b>
                                    <input value="SubEventName" type='text' id="1" style='display:none;'/>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Left Time" DataField="UserSystem"/>
                            <asp:BoundField HeaderText="Id" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        </Columns>
                    </asp:GridView>
                    <h1><asp:Label ID="lblNoEvent" runat="server" Visible="false">Thanks for the Bidding.</asp:Label></h1>
                </div>
            </div>
        </div>    
    </form>

    <div id="footer">
       <div id="copyright">
                <p style="float:left;">
                    COPYRIGHT &copy; 2015 - Global E-Auction.  ALL RIGHTS RESERVED 
                    
                </p>
                <p style="float: right;">Design & Developed by <a href="https://globaleauction.com" target="_blank"  rel="noopener noreferrer" style="color: #009dcd;">Global E Auction Pvt. Ltd.</a></p>
            </div>
    </div>
    <script>
        content.style.minHeight = ($("body").innerHeight() - (footer.clientHeight + header.clientHeight + 20)) + "px";
    </script>
</body>    
</html>

