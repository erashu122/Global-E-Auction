    <%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="loggout.aspx.cs" Inherits="loggout" %>

<!DOCTYPE html>
<html>
<head>
    <title>Global e-Auction</title>
    <meta http-equiv="Content-Type" content="text/html;charset=utf-8" />
    <!-- stylesheets -->
    <link href="resources/font-awesome-4.3.0/css/font-awesome.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="resources/css/reset.css" />
    <link rel="stylesheet" type="text/css" href="resources/css/style.css" media="screen" />
    <link rel="stylesheet" type="text/css" href="resources/css/style_full.css" />
    <link id="color" rel="stylesheet" type="text/css" href="resources/css/colors/blue.css" />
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
    <style>
        .btn {
            background: #1AA7D2;
            border-top: 1px solid #1AC8F2;
            border-left: 1px solid #1AC8F2;
            border-right: 1px solid #1AC8F2;
            border-bottom: 1px solid #1AC8F2;
            color: #ffffff;
            padding: 6px 12px 6px 12px;
            margin:0 10px;
        }
    </style>
    <script type="text/javascript">

        style_path = "resources/css/colors";

        $("#date-picker").datepicker();

        $("#box-tabs, #box-left-tabs").tabs();
    </script>
    <script src="resources/scripts/rollups/aes.js"></script>
    <script src="resources/scripts/rollups/sha1.js"></script>
    <style>
        .btn-Primary {
            position: absolute;
        }

        #content div.box div.title {
            background: #1AA7D2 url("../../images/colors/blue/title.png") repeat-x;
        }
    </style>
</head>
<body style="background: #FFFFFF url('../images/background.png') repeat;">
    <form id="Form1" runat="server" method="post">
        <div id="content" style="margin: 0px;">
            <div id="box-left-tabs" class="box box-padding" style="border: 2px solid #1AA7D2;">
                <!-- box / title -->
                <div class="title">
                    <h5>Log Out</h5>
                </div>
                <h1>
  You have successfully log out from your account. 
  <a href="javascript:void();" onclick="callURL('login.aspx');">Login Now</a>
</h1>

                <%--<p>You have successfully log out from your account. </p>--%>
                <!-- end box / title -->
                <div id="box-left-forms" class="box box-left" style="display:none; width: 46%; margin-left: 25px; border: 2px solid #1AA7D2;">
                    <p style="padding-top: 15px;">
                        <b>Global e-Auction</b> Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.
                    </p>
                    <script>
                        function callURL(a){
                           parent.location.href = a;   
                        }
                    </script>
                    <a href="javascript:void();" onclick="callURL('login.aspx');" class="btn pull-right">Login</a>
                    
                </div>

                <div id="Div1" class="box box-right" style="width: 46%;display:none; margin-right: 25px; border: 2px solid #1AA7D2;">
                    <p style="padding-top: 15px;">
                        <b>Global e-Auction</b> Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.
                    </p>
                        
                    <a href="javascript: void(0);" onclick="callURL('registration.aspx');" class="btn pull-right">Register Now</a>
                    
                </div>
            </div>
        </div>
    </form>
</body>
</html>
