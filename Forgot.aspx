<%@ page title="" language="C#" autoeventwireup="true" masterpagefile="~/NewFrontPage.master" inherits="Forgot" CodeFile="forgot.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="resources/scripts/rollups/aes.js"></script>
    <script src="resources/scripts/rollups/sha1.js"></script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">Forgot Password</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
                <div class="col-md-12 align-self-center order-1">
                    <ul class="breadcrumb breadcrumb-light d-block text-center">
                        <li><a href="#">Home</a></li>
                        <li class="active">Forgot Password</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    <div class="row">
        <div class="col-md-3"></div>
        <div class="col-md-6" style="border: 2px solid #1AA7D2;">
            <br />
            <h3 style="width: 100%;" class="badge badge-primary badge-md">Forgot Password</h3>
            <div class="row">
                <div class="col-md-12">
                    <h5>Forgot Password?? No Problem.. We are here to help you. </h5>
                </div>
            </div>
            <asp:MultiView ID="MV1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    <p><b>Please Enter your Registered Email-Id. We will sent OTP to your registered Email-Id and Mobile No.</b></p>
                    <div class="row">
                        <div class="col-md-3">
                            <label for="input">Registered Email-Id : </label>
                        </div>
                        <div class="col-md-6">
                            <input type="text" id="txtUser" runat="server" placeholder="Input Email Address" class="form-control" maxlength="200"  />
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtUser" ValidationGroup="submit" Display="Dynamic" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
 <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" Display="Dynamic" 
     ErrorMessage="Please Insert a Valid Email-ID" ValidationGroup="submit"  ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$"
     ControlToValidate="txtUser"></asp:RegularExpressionValidator>
                            <span id="msg" style="color:red"></span> </div>
                        <div class="col-md-3">
                             <asp:LinkButton ID="btnsend" OnClick="btnSend_Click" UseSubmitBehavior="true" ValidationGroup="submit" CssClass="btn btn-primary btn-small" runat="server">Reset Password</asp:LinkButton>

               
                           
                        </div>
                    </div>
                    <div class="row">
                        <p class="col-md-12" style="color: #0052CC;">
                            &gt;
                            <asp:LinkButton ID="btnanother" ForeColor="#0052CC" runat="server" OnClick="btnanother_Click">No More Access To Registered ID?</asp:LinkButton>
                        </p>
                        <br />
                        <p class="col-md-12" style="color: #0052CC;">
                            &gt;
                            <asp:HyperLink ID="btnanother0" ForeColor="#0052CC" runat="server" NavigateUrl="~/OTP.aspx">I have One-Time Password?</asp:HyperLink>
                        </p>
                    </div>
                </asp:View>
                <asp:View ID="View2" runat="server">
                    <p>
                        <b>No more Access to Registered Email Id? No Problem..<br />
                            Let the Administartor Know About the Problem. Administrator will reset the password for you.</b>
                    </p>
                    <div class="row">
                        <div class="col-md-3">
                            <label for="input">Registered  Email-Id : </label>
                        </div>
                        <div class="col-md-9">
                            <input type="text" id="txtemail" runat="server" placeholder="Input Email Address" class="form-control" maxlength="200"  />
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtemail" ValidationGroup="reg" Display="Dynamic" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" Display="Dynamic" 
    ErrorMessage="Please Insert a Valid Email-ID" ValidationGroup="reg"  ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$"
    ControlToValidate="txtemail"></asp:RegularExpressionValidator>
                            </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <label for="input">Message For Administrator</label>
                        </div>
                        <div class="col-md-9">
                            <textarea cols="80" rows="5" id="txtmsg" runat="server" placeholder="Input Message" class="form-control" style="height: 100px;" maxlength="500"></textarea>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtmsg" ValidationGroup="reg" Display="Dynamic" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                           </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                        </div>
                        <div class="col-md-9">
                            <asp:LinkButton ID="LinkButton1" OnClick="btnNewPwd_Click" UseSubmitBehavior="true" ValidationGroup="reg"   CssClass="btn btn-primary btn-small" runat="server">Request New Password</asp:LinkButton>

                             </div>
                    </div>
                    <br />
                </asp:View>
            </asp:MultiView>
            <script>
                function emailvalid() {
                    var ii = document.getElementById("txtUser");
                    if (ii.value == '') {
                        document.getElementById("msg").innerText = "Email Required";
                        return false;
                    }
                }
				
				function validate() {
                    var ii = document.getElementById("txtemail");
					var msg = document.getElementById("txtmsg");
					
                    if (ii.value == '') {
                        alert("Email Required");
                        return false;
                    }
					if (msg.value == '') {
                        alert("Description Required");
                        return false;
                    }
                }
                
            </script>
            
        </div>
    </div>
</asp:Content>



