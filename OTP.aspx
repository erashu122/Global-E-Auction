<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="OTP" CodeFile="otp.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="resources/scripts/rollups/aes.js"></script>
    <script src="resources/scripts/rollups/sha1.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">OTP Login</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
                <div class="col-md-12 align-self-center order-1">
                    <ul class="breadcrumb breadcrumb-light d-block text-center">
                        <li><a href="#">Home</a></li>
                        <li class="active">OTP Login</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    <div class="row">
        <div class="col-md-3"></div>
        <div class="col-md-6" style="border: 2px solid #1AA7D2;">
            <br />
            <h3 style="width: 100%;" class="badge badge-primary badge-md">One Time Password Generate</h3>
            <p style="padding-left: 15px; font-weight:bold;">Welcome User! Please Fill Details Below</p>
            <div class="row" style="margin-bottom:20px">
                <div class="col-md-4">
                    <label for="input">Registered Email-ID : </label>
                </div>
                <div class="col-md-8">
                    <input type="text" id="txtUser" runat="server" class="form-control" maxlength="100"  />
                     <span id="emsg" style="color:red"></span>
                    </div>
            </div>
            <div class="row" style="margin-bottom:20px">
                <div class="col-md-4">
                    <label for="input">One-Time Password</label>
                </div>
                <div class="col-md-8">
                    <input type="text" id="txtpwd" runat="server" class="form-control" maxlength="15" />
                    <span id="msg" style="color:red"></span>
                   </div>
            </div>
            <div class="row">
                <div class="col-md-3"></div>
                <div class="col-md-9">
                    <asp:LinkButton ID="btnSend" runat="server" CssClass="btn btn-primary btn-small" Text="Request Unblock" OnClientClick="return validotp()"  OnClick="btnLogin_Click"></asp:LinkButton>
                    <asp:Label ID="defaultpwd" runat="server" Style="margin-left: 150px;" Visible="false">&nbsp;</asp:Label>
                    <asp:Label ID="lbluserid" runat="server" Style="margin-left: 150px;" Visible="false">&nbsp;</asp:Label>
                    <br />
                </div>
            </div>
            <div class="row">
                <div class="col-md-3">&nbsp;</div>
            </div>
        </div>
    </div>  
    <script>
                function validotp() {
                    var ii = document.getElementById("txtUser");
                    var otp = document.getElementById("txtpwd");
                    if (ii.value == '') {
                        document.getElementById("emsg").innerText = "Email Required";
                        return false;
                    }
                    if(otp.value=='')
                    {
                        document.getElementById("msg").innerText = "OTP Required";
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                
            </script>
</asp:Content>