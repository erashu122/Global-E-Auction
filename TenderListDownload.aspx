<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="TenderListDownload.aspx.cs" ClientIDMode="Static" Inherits="TenderListDownload" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="mask" runat="server" style="display: none; position: absolute; width: 100%; height: 100%; top: 0; left: 0; background-color: rgba(0, 0, 0,0.5);">
        <div class="box" style="width: 40%; margin-left: 30%; margin-top: 100px;">
            <div class="title">
                <h4>Please Enter Password</h4>
                <a href="javascript:close()" style="padding: 10px; float: right; color: white; font-weight: bolder;">X</a>
            </div>
            <div class="form">
                <div class="fields">
                    <div class="field row field-first">
                        <div class="label col-md-2" style="left:auto">
                            <label for="input-large">Password For Private Key:</label>
                        </div>
                        <div class="input col-md-6">
                            <input type="password" id="txtPassword" runat="server" />
                            <asp:CheckBox ID="chkOtp" runat="server" class="medium" Text="Login with OTP" />
                        </div>
                        <br />
                        <div class="button col-md-2">
                            <asp:Button ID="lnkPassSubmit" OnClientClick="Encrypt();"  runat="server" Text="Submit" OnClick="lnkPassSubmit_Click"></asp:Button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="box">
        <div class="title">
            <h5>Tender Documents Status</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field field-first">
                    <div class="label">
                        <label>Select Event</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlEvent" runat="server" OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlUsers" runat="server"></asp:DropDownList>
                    </div>
                </div>                
                <div class="field">
                    <div class="label">
                        <label>Sort</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlSort" runat="server">
                            <asp:ListItem Value="EventName">Event Name</asp:ListItem>
                            <asp:ListItem Value="SubEventName">Sub Event Name</asp:ListItem>
                            <asp:ListItem Value="UserName">User Name</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlORder" runat="server">
                            <asp:ListItem Value="ASC">Ascending</asp:ListItem>
                            <asp:ListItem Value="DESC">Descending</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="buttons">
                        <asp:Button ID="btnFind" runat="server" Text="Search" OnClick="btnFind_Click"  />
                    </div>
                </div>                
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false" OnRowCommand ="gvdocument_RowCommand"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:BoundField HeaderText="#"  />
                        <asp:BoundField HeaderText="Min. Increment" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Min. Increment" DataField="NewFilePath" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                        <asp:BoundField HeaderText="Sub Event Name" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Organisation" DataField="UserName" />
                        
                        <asp:TemplateField HeaderText="Download Tender File" >
                            <ItemTemplate>
                                <asp:HyperLink ID="hlDownload" runat="server" target="_blank"  rel="noopener noreferrer" NavigateUrl='<%# Eval("NewFilePath")%>'><i class="fa fa-download fa-2x"></i></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="File Size"/>                        
                        <asp:BoundField HeaderText="File Size" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" DataField="Userid"/>                        
                        <asp:BoundField HeaderText="Min. Increment" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Min. Increment" DataField="SubEventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>

                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
                <asp:Label ID="lblEventID" runat="server" Visible="false" Text="20"></asp:Label>
            </div>
            <div class="field">
                <div class="buttons"><br />
                </div>
            </div>
        </div>
    </div>
    <script src="resources/scripts/rollups/aes.js"></script>
    <script src="resources/scripts/rollups/sha1.js"></script>
     <script type="text/javascript" lang="javascript">

         function close() {
             document.getElementById("<%= mask.ClientID %>").style.display = "none";
         }
         function Encrypt() {
             var msg = document.getElementById("<%= txtPassword.ClientID%>").value;
             var key1 = "<% = key1%>";
             var key2 = "<% = key2%>";
  
                var encrypted = CryptoJS.AES.encrypt(
                    CryptoJS.enc.Utf8.parse(msg),
                    CryptoJS.enc.Utf8.parse(key1),
                    {
                        mode: CryptoJS.mode.CBC,
                        padding: CryptoJS.pad.Pkcs7,
                        iv: CryptoJS.enc.Utf8.parse(key2)
                    });
                if (!$("#chkOtp").is(":checked"))
                    document.getElementById("<%= txtPassword.ClientID%>").value = encrypted;            
        }
        </script>
</asp:Content>

