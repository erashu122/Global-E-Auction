<%@ page title="" language="C#" autoeventwireup="true" masterpagefile="~/NewFrontPage.master" inherits="viewevt" CodeFile="viewevt.aspx.cs" %>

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

        .owl-nav {
            top: 50%;
            position: absolute;
            width: 285px;
            left: -27px;
        }

        button.owl-next {
            float: right;
        }
    </style>
    <!--<script src="https://apis.google.com/js/platform.js" async defer></script>-->
    <meta name="google-signin-client_id" content="323149048570-5abmu26rn5qme5knf1fuh4h6tc5icbhj.apps.googleusercontent.com">

    <script>
        //Y8OEPHiOBdXw8jtRceu3JBqC google client secret key 
        window.fbAsyncInit = function () {
            FB.init({
                appId: '611787796233317',
                cookie: true,
                xfbml: true,
                version: 'v5.0'
            });

            FB.AppEvents.logPageView();

        };

        (function (d, s, id) {
            var js, fjs = d.getElementsByTagName(s)[0];
            if (d.getElementById(id)) { return; }
            js = d.createElement(s); js.id = id;
            js.src = "https://connect.facebook.net/en_US/sdk.js";
            fjs.parentNode.insertBefore(js, fjs);
        }(document, 'script', 'facebook-jssdk'));

        FB.getLoginStatus(function (response) {
            statusChangeCallback(response);
        });
        function statusChangeCallback(a) {
            alert(JSON.stringify(a));
        }
    </script>
    <link href="assets/font-awesome-4.4.0/css/font-awesome.css" rel="stylesheet" />
    <link rel="stylesheet" href="owlcarousel/owl.carousel.min.css" />
    <link rel="stylesheet" href="owlcarousel/owl.theme.default.min.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="fb-root"></div>
    <script async defer crossorigin="anonymous" src="https://connect.facebook.net/en_US/sdk.js#xfbml=1&version=v5.0&appId=611787796233317&autoLogAppEvents=1"></script>
    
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
                <h1 class="title">View Lot Details</h1>
                <div class="breadcrumbss">
                    <ul class="page_parents pull-right">
                        <li class="breadcrumbs_c"><i class="moon-home-3"></i>&nbsp;&nbsp;&nbsp;You are here</li>
                        <li class="breadcrumbs_c"><a class="breadcrumbs_c" href="index.html">Home</a></li>
                        <li class="breadcrumbs_c"><a class="breadcrumbs_c" href="#">
                            <asp:Label ID="lblAuction1" runat="server" Font-Bold="false" /></a></li>
                    </ul>
                </div>
            </div>
        </div>
        <div id="Div3" class="wpb_row animate_onoffset  vc_row-fluid  animate_onoffset row-dynamic-el section-style" style="margin-top: 20px;">
            <div class="container  dark">
                <div class="section_clear">
                    <div class="vc_col-sm-12 wpb_column column_container" style="border: 1px solid #1AA7D2; padding: 0px; margin-bottom: 25px;" data-animation="" data-delay="0">
                        <div class="wpb_wrapper">
                            <h5 style="background: #009dcd; border: none; color: #fff; padding-top: 5px; padding-left: 15px; padding-bottom: 5px; font-size: 14px;">Details for <asp:Label ID="lblType" runat="server"></asp:Label></h5>
                            <div class="form" style="padding: 10px; overflow:auto;">
                                <h2 style="width: 100%; border-bottom: 1px solid black; padding-bottom: 5px; margin-bottom: 10px;">
                                    <asp:Label ID="lblauction" runat="server" /></h2>
                                <div id="lbldescription" runat="server" style="padding: 5px; background-color: #f0f0f0; overflow:auto; margin-bottom: 10px; color: black;"></div>
                                <style>
                                    .leftdiv {
                                        width: 45%;
                                        float: left;
                                        margin-right: 2%;
                                        margin-bottom: 10px;
                                    }

                                    .rightdiv {
                                        width: 45%;
                                        float: right;
                                        margin-left: 2%;
                                        margin-bottom: 10px;
                                    }

                                    .lable {
                                        font-weight: bold;
                                        width: 30%;
                                        padding: 10px;
                                        float: left;
                                        background-color: #7a7a7a;
                                        color: #f6f6f6;
                                    }

                                    .input {
                                        width: 60%;
                                        padding: 10px;
                                        float: right;
                                        background-color: #f0f0f0;
                                    }

                                    @media only screen and (max-width: 600px) {
                                        .leftdiv, .rightdiv {
                                            width: 100%;
                                        }
                                    }

                                    @media only screen and (max-width:480px) {
                                        .lable {
                                            width: 25%;
                                        }

                                        .input {
                                            width: 60%;
                                        }
                                    }
                                </style>
                                <div class="leftdiv">
                                    <div class="lable">Start Date:</div>
                                    <div class="input">
                                        <asp:Label ID="lbldate" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class="rightdiv">
                                    <div class="lable">Start Time:</div>
                                    <div class="input">
                                        <asp:Label ID="lblstrttime" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class="leftdiv">
                                    <div class="lable">End Date:</div>
                                    <div class="input">
                                        <asp:Label ID="lblEndDate" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class="rightdiv">
                                    <div class="lable">End Time:</div>
                                    <div class="input">
                                        <asp:Label ID="lblEndTime" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class="leftdiv">
                                    <div class="lable">On Behalf Of</div>
                                    <div class="input">
                                        <asp:Label ID="lblbehalf" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class="rightdiv">
                                    <div class="lable">AT:</div>
                                    <div class="input">
                                        <asp:Label ID="lblat" runat="server" Font-Bold="True" ForeColor="Black">globaleauction.com</asp:Label>
                                    </div>
                                </div>
                                <div class="leftdiv">
                                    <div class="lable">
                                        <asp:Label ID="lblinspection" runat="Server" for="input"> Inspection Date</asp:Label>
                                    </div>
                                    <div class="input">
                                        <asp:Label ID="lblinspectiondate" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class="rightdiv">
                                    <div class="lable">Address</div>
                                    <div class="input">
                                        <asp:Label ID="lbladdress" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <style>
                                    #gvSubEvent th {
                                        background: #7a7a7a;
                                        color: #f0f0f0;
                                    }

                                    #gvSubEvent td {
                                        color: #000;
                                        background: #f0f0f0;
                                    }
                                </style>

                                <asp:GridView ID="gvSubEvent" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvSubEvent_RowDataBound">
                                    <Columns>
                                        <asp:BoundField HeaderText="Min. Increment" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="#" />
                                        <asp:TemplateField HeaderText="Sub Lot">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkDetails" runat="server" Text='<%# Eval("subEventName") %>' OnClick="lnkDetails_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Sub Lot Details" DataField="Specifications" />
                                        <asp:BoundField HeaderText="Starts on" DataField="start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                        <asp:BoundField HeaderText="Ends on" DataField="end" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                        <asp:BoundField HeaderText="Starts Value" DataField="StartValue" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="Min. Increment" DataField="Increment" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:TemplateField HeaderText="Pictures" ItemStyle-Width="300px">
                                            <ItemTemplate>
                                                <div class="owl-carousel" runat="server" id="imgCar" style="width: 250px; margin: auto;"></div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                                <div class="leftdiv">
                                    <div class="lable">Documents:</div>
                                    <asp:Repeater ID="rptdocument" runat="server" Visible="false">
                                        <HeaderTemplate>
                                            <ol type="1">
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <li><a href='<%#Eval("Link") %>' download><%#Eval("NameOfDocument") %></a></li>
                                        </ItemTemplate>
                                        <FooterTemplate></ol></FooterTemplate>
                                    </asp:Repeater>
                                    <div class="buttons input">
                                        <asp:Button ID="showdoc" UseSubmitBehavior="true" runat="server" Text="Click Here to Download Documents" type="submit" ForeColor="Black"
                                            OnClick="document_Click" ValidationGroup="ABC" />
                                    </div>
                                </div>
                                <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
                            </div>
                        </div>
                    </div>
                    
                </div>
            </div>
        </div>
    </div>
    <div id="mask" runat="server" style="display: none; position: fixed; z-index:33; height: 100%; top: 0; left: 0; width: 100%; background-color: rgba(0,0,0,0.5)" >

        <div class="box" style="width: 500px; border-radius:5px; margin: auto; background:white; padding:15px; margin-top: 100px;">
            <div class="title" style="border-bottom:1px solid dimgray;">
                <a href="javascript:hidethis(1);" style="float:right;" >X</a>
            
                <h5 style="color: darkslategray;"><b>Enter Your Information Here</b></h5>
            </div><br />
            <span style="color:#7a7a7a">Name:</span> <br />
            <input type="text" id="txtName" runat="server" style="width:90%; border-radius:3px; box-shadow:none; border:1px solid #ccc;" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtName" Display="Dynamic"
                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                <br />
            <span style="color:#7a7a7a">Email_Id:</span><br />
            <input type="text" id="txtEmail" runat="server" class="medium" style="width:90%; border-radius:3px; box-shadow:none; border:1px solid #ccc;" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtEmail" Display="Dynamic"
                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" Display="Dynamic"
                ErrorMessage="Please Insert a Valid Email-ID" ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$"
                ControlToValidate="txtEmail"></asp:RegularExpressionValidator>
                <br />
            <span style="color:#7a7a7a">Phone Number:</span><br />
            <input type="text" id="txtNumber" runat="server" class="medium" style="width:90%; border-radius:3px; box-shadow:none; border:1px solid #ccc;" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtNumber" Display="Dynamic"
                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" Display="Dynamic"
                ErrorMessage="Please Insert a Valid Phone No." ValidationExpression="^(?:\+?[0-9]{1,3}[-. ]?)?\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$"
                ControlToValidate="txtNumber"></asp:RegularExpressionValidator>
                                                                 <br />
            <div style="display:none;">
                <input type="text" id="txtloginType" runat="server" />
                <input type="text" id="txtresponse" runat="server" />
            </div>
            <asp:Button ID="btnsubmit" UseSubmitBehavior="true" runat="server" Text="Save" type="submit" style="background-color: #0088cc; border-radius:3px; padding: 6px 14px; border: none; color: white;" OnClick="btnsubmit_Click" ValidationGroup="submit" />
            <asp:Button ID="btnsubmit1" runat="server" Text="Save" type="submit" style="visibility:hidden; background-color: #0088cc; border-radius:3px; padding: 6px 14px; border: none; color: white;" OnClick="btnsubmit_Click" />

                        <hr />
            <center>OR</center>
            <!--<fb:login-button scope="public_profile,email" onlogin="checkLoginState();"> </fb:login-button>-->
			<div style="width:100%;height:50px;">
    			<div style="width: 240px;padding:5px;float: left;"><div id="my-signin2"></div></div>
				<div style="width: 240px;padding:5px;float: right;">
					<div class="fb-login-button" data-width="190" data-size="large" data-button-type="continue_with" scope="public_profile,email" onlogin="checkLoginState();" data-layout="default" data-auto-logout-link="false" data-use-continue-as="true"></div>
				</div>
			</div>
			
            
            <script>
                function onSuccess(googleUser) {
                    //console.log('Logged in as: ' + googleUser.getBasicProfile().getName());
                    var profile = googleUser.getBasicProfile();
					/*alert('IDHI: ' + profile.getId()); // Do not send to your backend! Use an ID token instead.
					alert('Name: ' + profile.getName());
					alert('Image URL: ' + profile.getImageUrl());
					alert('Email: ' + profile.getEmail()); // This is null if the 'email' scope is not present.
					alert('Given Name: ' + profile.getGivenName());
					alert('Family Name: ' + profile.getFamilyName());
					alert('Image URL: ' + profile.getImageUrl());*/
                    document.getElementById("<%= txtName.ClientID %>").value = profile.getName();
                    document.getElementById("<%= txtEmail.ClientID %>").value = profile.getEmail();
                    document.getElementById("<%= txtloginType.ClientID %>").value = "Google";
                    document.getElementById("<%= txtresponse.ClientID %>").value = JSON.stringify(profile);
					signOut();
					document.getElementById("<%= btnsubmit1.ClientID %>").click();

                }
				function signOut() {
					var auth2 = gapi.auth2.getAuthInstance();
					auth2.signOut().then(function () {
					});
				}
                function onFailure(error) {
                    alert(error);
                }
                function renderButton(){
                    gapi.signin2.render('my-signin2', {
                    'scope': 'profile email',
                    'width': 240,
                    'height': 40,
                    'longtitle': true,
                    'theme': 'dark',
                    'onsuccess': onSuccess,
                    'onfailure': onFailure
                    });
                }
            </script>
			<script src="https://apis.google.com/js/platform.js?onload=renderButton" integrity="sha384-rKjzU5Q8gT7JxXgNY8XYOFynToKqPFW6OzHz1JrKUhmUW5LPcCBUMH8+sD3H9EYm" crossorigin="anonymous" async defer></script>
        </div>
    </div>
    <style>
        #modal {
            display: none;
            position: fixed;
            width: 100%;
            height: 100%;
            background: rgba(127,127,127, 0.7);
            top: 0;
            left: 0;
            z-index: 99999;
        }

        #zomImg {
            width: 60%;
            margin: auto;
            height: 600px;
            background: white;
            padding: 15px;
            margin-top: 50px;
        }

        #imgZoom {
            max-height: 550px;
            cursor: zoom-out;
        }
    </style>
    <script>
        $(document).ready(function () {
            $(".owl-carousel").owlCarousel({
                items: 1,
                loop: true,
                autoplay: true,
                autoplayTimeout: 3000,
                autoplayHoverPause: true,
                animateOut: 'fadeOut',
                nav: true,
                navText: ["<img style='width:25px;' src='myprevimage.png'>", "<img style='width:25px;' src='mynextimage.png'>"]
            });
        });
        function showthis(a) {
            modal.style["display"] = "block";
            imgZoom.src = a.src;
        }
        function hidethis(a) {
            modal.style["display"] = "none";
        }
        
        function checkLoginState() {
            FB.getLoginStatus(function (response) {
                if (response.status != "connected") {
				
                    FB.login(function (response) {
                        if (response.authResponse) {
                            saveData();
                        } 
                        else {
                            alert('User cancelled login or did not fully authorize.');
                        }
                    });
                }
                else {
                    saveData();
                }
            });
        }
        function saveData(){
            FB.api('/me', function (response) {
                FB.api('/' + response.id, 'GET', { "fields": "name,email,hometown" }, function (response) {
                    hidethis("1");
                    document.getElementById("<%= txtName.ClientID %>").value=response.name;
                    document.getElementById("<%= txtEmail.ClientID %>").value = response.email;
                    document.getElementById("<%= txtloginType.ClientID %>").value = "Facebook";
                    document.getElementById("<%= txtresponse.ClientID %>").value = JSON.stringify(response);
                    document.getElementById("<%=btnsubmit1.ClientID %>").click();
                });
            });
        }
    </script>
    <div id="modal">
        <div id="zomImg">
            <span style="float: right; top: -20px; right: -20px; color: black; font-size: 40px; cursor:pointer;" onclick="hidethis(1);">&times;</span>
            <center><img id="imgZoom" onclick="hidethis();"/></center>
        </div>
    </div>
</asp:Content>
