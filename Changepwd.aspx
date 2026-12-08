<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="Changepwd.aspx.cs" Inherits="Changepwd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 <script src="resources/scripts/rollups/aes.js"></script>
 <script src="resources/scripts/rollups/sha1.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="box-left-tabs" class="box box-padding">
        <!-- box / title -->
        <div class="title">
            <h5>Login Panel</h5>
        </div>
        <p>Welcome User! Please Enter Your new Password Below</p>
        <!-- end box / title -->
        <div class="form">
            <div class="field">
                <div class="lable"></div>
                <div class="input"></div>
            </div>                    
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input">Old Password : </label>
                    </div>
                    <div class="input col-md-8">
                        <input type="password" id="txtoldpwd" placeholder="Input Old Password" autocomplete="off" runat="server" class="small" maxlength="100"  />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"  ControlToValidate="txtoldpwd" ValidationGroup="ABC" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input">New Password : </label>
                    </div>
                    <div class="input col-md-8">
                        <input type="password" id="txtPwd" placeholder="Input New Password" autocomplete="off" runat="server" class="small" maxlength="100"  />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtPwd" ValidationGroup="ABC" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    

                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input">Confirm Password : </label>
                    </div>
                    <div class="input col-md-8">
                        <input type="password" id="txtCpwd" placeholder="Input Confirm Password" autocomplete="off"  runat="server" class="small" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCpwd" ValidationGroup="ABC" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                       
                        <asp:CompareValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtCpwd" ControlToCompare="txtPwd" Operator="Equal" ErrorMessage="Password Did not Matched" ValidationGroup="ABC"></asp:CompareValidator>
                    </div>
                </div>
                <div class="buttons"  style="height: 25px;  padding-top: 5px;">
                    <asp:LinkButton ID="btnSend" runat="server" CssClass="btn-Primary" Text="Change Password" UseSubmitBehavior="true" ValidationGroup="ABC" OnClick="btnLogin_Click" OnClientClick="return Encrypt();"></asp:LinkButton>
                    <asp:Label ID="defaultpwd" runat="server" Style="margin-left: 150px;" Visible="false">&nbsp;</asp:Label>                    
                    <asp:Label ID="lbluserid" runat="server" Style="margin-left: 150px;" Visible="false">&nbsp;</asp:Label>                    
                </div>

            </div>
        </div>
    </div>

     <script type="text/javascript" lang="javascript">
         async function Encrypt() {
             var regex = /^(?=.*[a-zA-Z])(?=.*\d)(?=.*[!@#$%^&*(),.?":{}|<>])[a-zA-Z\d!@#$%^&*(),.?":{}|<>]{8,}$/;
             var isValid = Page_ClientValidate('ABC');
             if (!isValid) {

                 return false;

             }
             if (!regex.test(document.getElementById("<%= txtPwd.ClientID%>").value) || !regex.test(document.getElementById("<%= txtCpwd.ClientID%>").value)) {
                 alert('Minimum eight characters, at least one letter, one number and one special character');
                 return false;
             }
             
             document.getElementById("<%= txtPwd.ClientID%>").value = await computeSha256(document.getElementById("<%= txtPwd.ClientID%>").value);
             document.getElementById("<%= txtCpwd.ClientID%>").value = await computeSha256(document.getElementById("<%= txtCpwd.ClientID%>").value);
             document.getElementById("<%= txtoldpwd.ClientID%>").value = await computeSha256(document.getElementById("<%= txtoldpwd.ClientID%>").value);

            }

         async function computeSha256(input) {
             const encoder = new TextEncoder();
             const data = encoder.encode(input); // same as Encoding.UTF8.GetBytes(input)
             const hashBuffer = await crypto.subtle.digest("SHA-256", data); // same as sha256.ComputeHash
             const hashArray = Array.from(new Uint8Array(hashBuffer)); // convert buffer to byte array
             const hashHex = hashArray.map(b => b.toString(16).padStart(2, '0')).join(''); // to hex string
             return hashHex.toLowerCase(); // same as ToLower()
         }

     </script>
</asp:Content>



