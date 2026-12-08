<%@ Page Title="" Language="C#" MasterPageFile="~/NewFrontPage.master" AutoEventWireup="true" Inherits="Reset" CodeFile="reset.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="resources/scripts/rollups/aes.js"></script>
    <script src="resources/scripts/rollups/sha1.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">Reset Password Panel</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
                <div class="col-md-12 align-self-center order-1">
                    <ul class="breadcrumb breadcrumb-light d-block text-center">
                        <li><a href="#">Home</a></li>
                        <li class="active">Reset Password</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    <div class="row">
        <div class="col-md-3"></div>
        <div class="col-md-6" style="border: 2px solid #1AA7D2;">
            <br />
            <h3 style="width: 100%;" class="badge badge-primary badge-md">Reset Password</h3>
            <p style="padding-left: 15px; font-weight: bold;">Welcome User! Please Enter Your new Password Below</p>
            <div class="row" style="margin-bottom: 20px">
                <div class="col-md-4">
                    <label for="input">New Password : </label>
                </div>
                <div class="col-md-8">
                    <input type="password" id="txtPwd" runat="server" class="form-control" />
                    <span id="msg" style="color: red;"></span>
                </div>
            </div>
            <div class="row" style="margin-bottom: 20px">
                <div class="col-md-4">
                    <label for="input">Confirm Password : </label>
                </div>
                <div class="col-md-8">
                    <input type="password" id="txtCpwd" runat="server" class="form-control" />
                    <span id="cmsg" style="color: red;"></span>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4"></div>
                <div class="col-md-8">
                    <asp:LinkButton ID="btnSend" OnClientClick="return Encrypt()" runat="server" CssClass="btn btn-primary btn-small" Text="Submit" OnClick="btnLogin_Click"></asp:LinkButton>
                    <asp:Label ID="defaultpwd" runat="server" Style="margin-left: 150px;" Visible="false">&nbsp;</asp:Label>
                    <asp:Label ID="lbluserid" runat="server" Style="margin-left: 150px;" Visible="false">&nbsp;</asp:Label>
                    <br />
                </div>
            </div>
            <div class="row">
                <div class="col-md-3">&nbsp;</div>
            </div>
            <script type="text/javascript" lang="javascript">
                async function computeSha256(input) {
                    const encoder = new TextEncoder();
                    const data = encoder.encode(input); // same as Encoding.UTF8.GetBytes(input)
                    const hashBuffer = await crypto.subtle.digest("SHA-256", data); // same as sha256.ComputeHash
                    const hashArray = Array.from(new Uint8Array(hashBuffer)); // convert buffer to byte array
                    const hashHex = hashArray.map(b => b.toString(16).padStart(2, '0')).join(''); // to hex string
                    return hashHex.toLowerCase(); // same as ToLower()
                }
                async function Encrypt() {
                    var i = document.getElementById("<%= txtPwd.ClientID%>");
                    var j = document.getElementById("<%= txtCpwd.ClientID%>");
                    var regex = /^(?=.*[a-zA-Z])(?=.*\d)(?=.*[!@#$%^&*(),.?":{}|<>])[a-zA-Z\d!@#$%^&*(),.?":{}|<>]{8,}$/;

                    if (i.value == '') {
                        document.getElementById("msg").innerText = "password required";
                        return false;
                    }
                    if (j.value == '') {
                        document.getElementById("cmsg").innerText = "password required";
                        return false;
                    }
                    if (i.value != j.value) {
                        document.getElementById("cmsg").innerText = "password does not match";
                        return false;
                    }
                    if (!regex.test(i.value)) {
                        alert('Minimum eight characters, at least one letter, one number and one special character');
                        return false;
                    }
                    else {
                        const hash = await computeSha256(i.value);
                        i.value = hash;
                        j.value = hash;
                        return true;
                    }
                }

                

            </script>

        </div>
    </div>
</asp:Content>


