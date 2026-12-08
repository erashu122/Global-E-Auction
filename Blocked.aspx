<%@ Page Title="" Language="C#" MasterPageFile="~/FrontPage.master" AutoEventWireup="true" CodeFile="Blocked.aspx.cs" Inherits="Blocked" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="box-left-tabs" class="box box-padding">
        <!-- box / title -->
        <div class="title">
            <h5>Login Panel</h5>
        </div>
        <p>Your IP has been Blocked By <b>Globa E-Auction</b> due to invalid login 3 Times. Please Request Site Administrator to Unblock Your IP.</p>
        <!-- end box / title -->
        <div class="form">
            <div class="field">
                <div class="lable"></div>
                <div class="input"></div>
            </div>                    
            <div class="fields">
                <div class="field">
                    <div class="lable">
                        <label for="input">Registered  Email-Id : </label>
                    </div>
                    <div class="input">
                        <input type="text" id="txtUser" runat="server" class="small" placeholder="Please input Email Address" maxlength="100" />
                        
                        <asp:LinkButton ID="btnSend" runat="server" CssClass="btn-Primary" Text="Request Unblock" ValidationGroup="ABC" OnClick="btnLogin_Click"></asp:LinkButton>
                        <asp:Label ID="doc1" runat="server" Style="margin-left: 150px;">&nbsp;</asp:Label>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtUser" ValidationGroup="ABC" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                   <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" Display="Dynamic" 
    ErrorMessage="Please Insert a Valid Email-ID" ValidationGroup="ABC"  ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$"
    ControlToValidate="txtUser"></asp:RegularExpressionValidator>

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

