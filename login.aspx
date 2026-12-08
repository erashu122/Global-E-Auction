<%@ Page Title="" Language="C#" MasterPageFile="~/NewFrontPage.master" AutoEventWireup="true" Inherits="login" CodeFile="login.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">LOGIN</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
                <div class="col-md-12 align-self-center order-1">
                    <ul class="breadcrumb breadcrumb-light d-block text-center">
                        <li><a href="#">Home</a></li>
                        <li class="active">Login</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    <!-- .header -->
    <style>
        input[type="password"], input[type="text"], select {
            float: left;
            border-radius: 0;
            -webkit-border-radius: 0;
            -moz-border-radius: 0;
            background: #f6f6f6;
            border: 1px solid #fff;
            display: block !important;
            color: #444;
            font-size: 13px;
            padding: 8px;
            border: 1px solid #e1e1e1;
        }

        label {
            color: grey;
        }
    </style>
    <div class="row">
        <div class="col-md-2"></div>
        <div class="col-md-8" style="border: 2px solid #1AA7D2;">
            <br />
            <h3 style="width: 100%;" class="badge badge-primary badge-md">Login Panel</h3>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label ID="lblLoginFail" runat="server" Text="" ForeColor="Red"></asp:Label>
                    <asp:HiddenField ID="HiddenField2" runat="server" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-3">
                    Login ID : 
                </div>
                <div class="col-md-9">
                    <input type="text" id="txtUser" runat="server" name="no-autofill" maxlength="100" class="form-control" placeholder="Input Email Address" autocomplete="off" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtUser" ValidationGroup="ABC" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                </div>
            </div>
            <div class="row">
                <div class="col-md-3">
                    Password : 
                </div>
                <div class="col-md-9">
                    <input type="password" id="txtPwd" runat="server" name="no-autofill" class="form-control" maxlength="50" placeholder="Input Password" autocomplete="off" />
                    <span onclick="myfunction()"><i class="fa fa-eye esunny" id="show" style="margin: 8px 0 0 -28px;"></i></span>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtPwd" ValidationGroup="ABC" ForeColor="Red" Display="Dynamic" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                </div>
                
            </div>
            <div class="row" style="margin-top: 30px;">
                <div class="col-md-3">
                </div>
                <div class="col-md-9">
                    <asp:Image ID="imgCaptcha" ImageUrl="captcha.ashx" runat="server" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-3">
                    Insert Captcha  :
                </div>
                <div class="col-md-8" >
                    <input type="text" id="txtCaptcha" runat="server" autocomplete="off" class="form-control" maxlength="6" placeholder="Input captcha" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtCaptcha" ValidationGroup="ABC" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                </div>
                <div class="col-md-1">
                    <asp:LinkButton ID="btnrefresh" runat="server" Style="margin: 0px 5px; padding: 6px 9px; background: #1AA7D2; position: absolute; color: White; font-size: initial;" OnClick="btnrefresh_Click"><img src="refresh.png" alt="refresh" style="height:20px; padding: 3px ;" /> </asp:LinkButton>
                </div>

            </div>
            <div class="row mt-5">
                <div class="col-md-3"></div>
                <div class="col-md-9">
                   <asp:Button ID="btnLogin" OnClientClick="return Encrypt();" UseSubmitBehavior="true" ValidationGroup="ABC" CssClass="btn btn-success" runat="server" Text="Login" OnClick="btnLogin_Click" />
                    <asp:Button ID="btnreset" runat="server" Text="Reset" CssClass="btn btn-primary" OnClick="btnreset_Click" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-3">
                </div>
                <div class="col-md-9">
                    <br />
                    Forgot Password?? Dont worry.. We are happy to help. Please <a href="Forgot.aspx">Click Here</a>
                </div>
            </div>
        </div>

    </div>

    <div id="showusers" class="modal" tabindex="-1" role="dialog" data-backdrop="static" data-keyboard="false">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #00ffff;">
                    <h5 class="modal-title" style="font-size: 15px; line-height: 1.5; text-transform: capitalize">For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank" rel="noopener noreferrer">Browser Signing solution</a> and open it for now.</h5>

                </div>
                <div class="modal-body">
                    <div class="col-md-12 text-center">
                        <a id="lButton1" class="btn sunny btn-primary" onclick="getData();">Get DSC</a>
                        <div id="showdc" style="display: none; font-size: 15px; line-height: 1.5; text-transform: capitalize">
                            <h5>Name:- <span id="Aname"></span></h5>
                            <h5>Expire Date:- <span id="expdt"></span></h5>
                        </div>
                    </div>
                    <div class="col-md-12 text-center">
                        <asp:Button ID="Button1" CssClass="btn btn-success" runat="server" Text="Login" Style="display: none" OnClick="btnLogin_Click" />

                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        async function getdscdata(token) {

            var settings = {
                "url": "http://127.0.0.1:1620",
                "method": "POST",
                "timeout": 0,
                "headers": {
                    "Content-Type": "application/json"
                },
                "data": JSON.stringify({
                    "request": {
                        "command": "pkiNetworkCertAuth",
                        "ts": "",
                        "txn": "",
                        "token": token,
                        "certificate": {
                            "attribute": [
                                "AP=1",
                                "CN=",
                                "SN=",
                                "TC=SG"
                            ]
                        }
                    }
                }),
            };

            try {
                let response = await $.ajax(settings);
                console.log("AJAX Response:", response);
                document.getElementById("<%=HiddenField2.ClientID%>").value = response.response.data;
                readDSC1(response.response.data);
                $('.sunny').hide();// Returning the response to be used later
            } catch (error) {
                console.error("AJAX Error:", error);
                $('.sunny').text('Get DSC');
                $('.sunny').removeClass('disabled');
                $("#showdc").hide();

                alert("DSC Not Found. please make sure that Browser Signing Solution is running in background.");
                
            }
        }
            function getData() {


                $('.sunny').text('Please wait........');
                $('.sunny').addClass('disabled');
                $.ajax({
                    url: "/index.aspx/GetdscToken",
                    type: "Post",
                    contentType: "application/json; charset=utf-8",
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("X-CSRF-Token", '<%=Session["CSRFToken"]%>');
                    },
                    // dataType: "json",
                    success: function (data) {
                        if (data.d == "Invalid Request") {
                            alert(data.d);
                        }
                        else {
                            getdscdata(data.d);
                        }
                        
                    },
                    error: function (xhr, status, error) {
                        alert('Token Expired. Please try Again');

                    }
                });
            }
             function readDSC1(data) {
                $.ajax({
                    url: "/index.aspx/ReadDSC",
                    type: "Post",
                    "data": '{base64String: "' + data + '" }',
                    contentType: "application/json; charset=utf-8",
                    beforeSend: function (xhr) {
                        xhr.setRequestHeader("X-CSRF-Token", '<%=Session["CSRFToken"]%>');
                    },
                    success: function (data) {
                        $("#Aname").text(data.d.MyString);
                        $("#expdt").text(data.d.expiredate);

                        $("#showdc").show();
                        document.getElementById('<%= Button1.ClientID %>').style.display = 'block';
                    $('.sunny').text('Get DSC');
                    $('.sunny').removeClass('disabled');
                },
                error: function (xhr, status, error) {
                    $('.sunny').text('Get DSC');
                    $('.sunny').removeClass('disabled');
                    $("#showdc").hide();
                    alert("Not Found");
                    window.location.reload();

                }
            });
            }
    </script>

    <script type="text/javascript" lang="javascript">
            document.addEventListener("DOMContentLoaded", function () {
                const passwordField = document.getElementById("<%=txtPwd.ClientID %>");
            passwordField.setAttribute("autocomplete", "new-password");
        });
       
async function computeSha256(input) {
    const encoder = new TextEncoder();
    const data = encoder.encode(input); // same as Encoding.UTF8.GetBytes(input)
    const hashBuffer = await crypto.subtle.digest("SHA-256", data); // same as sha256.ComputeHash
    const hashArray = Array.from(new Uint8Array(hashBuffer)); // convert buffer to byte array
    const hashHex = hashArray.map(b => b.toString(16).padStart(2, '0')).join(''); // to hex string
    return hashHex.toLowerCase(); // same as ToLower()
}


           async function Encrypt() {
                var isValid = Page_ClientValidate('ABC');
                if (!isValid) {
                    return false;
                }
      
            var password = document.getElementById("<%= txtPwd.ClientID %>").value;
           const hash = await computeSha256(password);
            document.getElementById("<%= txtPwd.ClientID %>").value = hash;
                
               

            }

            function myfunction() {
                var z = document.getElementById("show");

                var x = document.getElementById("<%=txtPwd.ClientID%>");
                if (x.type === "password") {
                    z.classList.replace('fa-eye', 'fa-eye-slash');
                    x.type = "text";
                } else {
                    z.classList.replace('fa-eye-slash', 'fa-eye');
                    x.type = "password";
                }
            }


    </script>

</asp:Content>

