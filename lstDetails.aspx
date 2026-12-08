<%@ page title="" language="C#" autoeventwireup="true" masterpagefile="~/NewFrontPage.master" inherits="lstDetails" CodeFile="lstdetails.aspx.cs" %>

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
            width: 100%;
        }

        button.owl-next {
            float: right;
        }
    </style>
    <link href="assets/font-awesome-4.4.0/css/font-awesome.css" rel="stylesheet" />
    <link rel="stylesheet" href="owlcarousel/owl.carousel.min.css" />
    <link rel="stylesheet" href="owlcarousel/owl.theme.default.min.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="modal">
        <div id="zomImg" >
            <span style="float:right; top:-20px; right: -20px; color:black; font-size:40px;" onclick="hidethis();">&times;</span>
            <center><img id="imgZoom" onclick="hidethis();"/></center>
        </div>
    </div>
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
                <h1 class="title">View Listing Details</h1>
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
        <div id="Div3" class="wpb_row animate_onoffset  vc_row-fluid  animate_onoffset row-dynamic-el section-style" style="margin-top: 20px; ">
            <div class="container  dark">
                <div class="section_clear">
                    <div class="vc_col-sm-12 wpb_column column_container"  style="border: 1px solid #1AA7D2;padding:0px;  margin-bottom: 25px;" data-animation="" data-delay="0">
                        <div class="wpb_wrapper">
                            <h5 style="background: #009dcd; border: none; color: #fff; padding-top: 5px; padding-left: 15px; padding-bottom: 5px; font-size: 14px;">Sale Listing Details</h5>
                            <div class="form" style="padding: 10px;">
                                <h2 style="width: 100%; border-bottom: 1px solid black; padding-bottom: 5px; margin-bottom: 10px;">
                                    <asp:Label ID="lblsubauction" runat="server" style="line-height:normal;"></asp:Label></h2>
                                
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
                                <div id="lbldescription" runat="server" style="padding: 5px; background-color: #f0f0f0; margin-bottom: 10px; color: black;overflow-x: scroll"></div>
                                <div style="width:100%">
                                    <div class="owl-carousel" runat="server" id="imgCar" style="margin: auto;"></div>
                                </div>

                                <h3>Description:</h3>
                                <div style="width: 100%;padding: 5px; background-color: #f0f0f0; margin-bottom: 10px;">
                                    <div id="lblinspectiondate" runat="server" style="font-weight: bold; color: black; overflow-x: scroll"></div>
                                </div>
                                
                                <h3>Specification:</h3>
                                <div style="width: 100%;padding: 5px; background-color: #f0f0f0; margin-bottom: 10px; overflow-x: scroll">
                                    <asp:Label ID="lblRule" runat="server" Font-Bold="True" ForeColor="Black" />
                                </div>
                                <div class='leftdiv'>
                                    <div class='lable'>Listing Date:</div>
                                    <div class="input" >
                                        <asp:Label ID="lblbehalf" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='rightdiv'>
                                    <div class='lable'>Category:</div>
                                    <div class="input" >
                                        <asp:Label ID="lblat" runat="server" Font-Bold="True" ForeColor="Black"></asp:Label>
                                    </div>
                                </div>
                                <div class='leftdiv'>
                                    <div class='lable'>Start Date:</div>
                                    <div class="input" >
                                        <asp:Label ID="lbldate" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='rightdiv'>
                                    <div class='lable'>End Date:</div>
                                    <div class="input" >
                                        <asp:Label ID="lblstrttime" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='leftdiv'>
                                    <div class='lable'>Approx Weight:</div>
                                    <div class="input" >
                                        <asp:Label ID="lblDetails" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='rightdiv'>
                                    <div class="lable">Expected Price</div>
                                    <div class="input" >
                                        <asp:Label ID="lbladdress" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='leftdiv'>
                                    <div class='lable'>Listed By:</div>
                                    <div class="input" >
                                        <asp:Label ID="lblListedby" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='rightdiv'>
                                    <div class="lable">Contact Details</div>
                                    <div class="input" >
                                        <asp:Label ID="lblContDetails" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='leftdiv'>
                                    <div class='lable'>Condition:</div>
                                    <div class="input" >
                                        <asp:Label ID="lblCondition" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='rightdiv'>
                                    <div class="lable">Location</div>
                                    <div class="input" >
                                        <asp:Label ID="lblLocation" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='leftdiv'>
                                    <div class='lable'>Remark:</div>
                                    <div class="input" >
                                        <asp:Label ID="lbkRemark" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <div class='rightdiv'>
                                    <div class="lable">Notes:</div>
                                    <div class="input" >
                                        <asp:Label ID="lblNotes" runat="server" Font-Bold="True" ForeColor="Black" />
                                    </div>
                                </div>
                                <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
                            </div>
                        </div>
                    </div>
                    <div id="mask" runat="server" style="display: none; position: absolute; height: 100%; top: 0; left: 0; width: 100%; background-color: rgba(0,0,0,0.5)">

                        <div class="box" style="border: 2px solid #336699; width: 50%; margin: auto; margin-top: 100px;">
                            <div class="title">
                                <h5><strong>1.</strong> <b>Information</b></h5>
                            </div>
                            <div class="form">
                                <div class="fields">
                                    <div class="field">
                                        <div class="lable">
                                            <label for="input">
                                                Name:</label>
                                        </div>
                                        <div class="input">
                                            <input type="text" id="txtName" runat="server" class="medium" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtName"
                                                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="field">
                                        <div class="lable">
                                            <label for="input">
                                                Email_Id:</label>
                                        </div>
                                        <div class="input">
                                            <input type="text" id="txtEmail" runat="server" class="medium" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtEmail"
                                                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red"
                                                ErrorMessage="Please Insert a Valid Email-ID" ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$"
                                                ControlToValidate="txtEmail"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="field">
                                        <div class="lable">
                                            <label for="input">
                                                Phone Number:</label>
                                        </div>
                                        <div class="input">
                                            <input type="text" id="txtNumber" runat="server" class="medium" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtNumber"
                                                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red"
                                                ErrorMessage="Please Insert a Valid Phone No." ValidationExpression="^(?:\+?[0-9]{1,3}[-. ]?)?\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$"
                                                ControlToValidate="txtNumber"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="buttons">
                                        <asp:Button ID="btnsubmit" UseSubmitBehavior="true" runat="server" Text="Save" type="submit"
                                            OnClick="btnsubmit_Click" ValidationGroup="submit" />
                                        <asp:Button ID="Button1" UseSubmitBehavior="true" runat="server" Text="Close"
                                            OnClick="Button1_Click" ValidationGroup="can" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <style>
        #modal {
            display:none;
            position:fixed;
            width:100%;
            height:100%;
            background:rgba(127,127,127, 0.7);
            top:0;
            left:0;
            z-index:99999;
        }
        #zomImg {
            width: 60%;
            margin: auto;
            height: 600px;
            background: white;
            padding: 15px;
            margin-top:50px;
        }
        #imgZoom {
           max-height:550px;
           cursor:zoom-out;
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
        function showthis(a)
        {
            modal.style["display"] = "block";
            imgZoom.src = a.src;
        }
        function hidethis(a) {
            modal.style["display"] = "none";
        }
    
    </script>

</asp:Content>
