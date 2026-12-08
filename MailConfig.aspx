<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="MailConfig.aspx.cs" Inherits="MailConfig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Configure Mail</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field  field-first">
                    <div class="label">
                        <label for="input01">Account Name</label>
                    </div>
                    <div class="input">                                                
                        <input id="txtAccount" runat="server" type="text" class="medium"/>
                        <asp:RequiredFieldValidator  ID="RequiredFieldValidator5" runat="server"  ErrorMessage="field is empty" ControlToValidate="txtAccount" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field">
                    <div class="label">                            
                        <label for="input01">UserName</label>
                    </div>
                    <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>
                    <div class="input">
                        <input id="txtuname" runat="server" type="text" class="medium"/>
                        <asp:RequiredFieldValidator  ID="RequiredFieldValidator1" runat="server"  ErrorMessage="field is empty" ControlToValidate="txtuname" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field">
                    <div class="label">                            
                        <label for="input01">Password</label>
                    </div>
                    <div class="input">
                        <input id="txtdcode" runat="server" type="password" class="medium"/>
                        <asp:RequiredFieldValidator  ID="RequiredFieldValidator2" runat="server"  ErrorMessage="field is empty" ControlToValidate="txtdcode" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input01">SMTP Hostname</label>
                    </div>
                    <div class="input">
                        <input id="smtphost" runat="server" type="text" class="medium"/>
                        <asp:RequiredFieldValidator  ID="RequiredFieldValidator3" runat="server"  ErrorMessage="field is empty" ControlToValidate="smtphost" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input01">Port</label>
                    </div>
                    <div class="input">
                        <input id="port" runat="server" type="text" class="medium"/>
                        <asp:RequiredFieldValidator  ID="RequiredFieldValidator4" runat="server"  ErrorMessage="field is empty" ControlToValidate="port" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </div>          
                <div class="field">
                    <div class="label">            
                        <label for="input01">Enable SSL</label>
                    </div>
                    <div class="input">
                        <input id="inpcheck" runat="server" type="checkbox" />
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input01">Primary Sender ID</label>
                    </div>
                    <div class="input">
                        <input id="txtsender" runat="server" type="text" class="medium"/>
                        <asp:RequiredFieldValidator  ID="RequiredFieldValidator6" runat="server"  ErrorMessage="field is empty" ControlToValidate="txtsender" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </div>                   
                <div class="buttons">
                    <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn-primary" onclick="btnSubmit_Click" />
                </div>                        
            </div>
        </div>
    </div>
</asp:Content>