<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="CreateUser.aspx.cs" Inherits="CreateUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Manage Users</h5>
            <ul class="links">
		        <li><a href="javascript:void(0);" onclick="settab1();">New Users</a></li>
		        <li><a href="javascript:void(0);" onclick="settab2();">View Users</a></li>
	        </ul>
        </div>
        
        <div class="form">
            <div class="fields" id="tab1" runat="server" style="display:block;">
                <div class="field row field-first">
                    <div class="label col-md-2">
                        <label for="input-small" style="display:inline-flex">User Type: <span style="color: Red;">*</span></label>
                    </div>
                    <div class="select col-md-8">
                        <asp:DropDownList ID="ddlEventType" runat="server" CssClass="medium">
                            <asp:ListItem Value="0">Select</asp:ListItem>
                            <asp:ListItem Value="administrator">Super Admin</asp:ListItem>
                            <asp:ListItem Value="invigilator">Invigilator/ Spectator</asp:ListItem>
                            <asp:ListItem Value="client">Client</asp:ListItem>
                             <asp:ListItem Value="SubAdmin">SubAdmin</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate="ddlEventType" InitialValue="0" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display:inline-flex">User Id: <span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtEventName" runat="server" placeholder="input Userid" name="input.medium" class="small" maxlength="50" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEventName" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display:inline-flex">User Name: <span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtUserName" runat="server" placeholder="input Username"  name="input.medium" class="small" maxlength="50" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtUserName" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display:inline-flex">Email ID:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtEmail" runat="server"  placeholder="input Email Address"  name="input.medium" class="small" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtEmail" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                         <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" Display="Dynamic" 
     ErrorMessage="Please Insert a Valid Email-ID" ValidationGroup="Event"  ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$"
     ControlToValidate="txtEmail"></asp:RegularExpressionValidator>
                    </div>
                </div>

                <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
               
                <div class="buttons">
                    <asp:Button UseSubmitBehavior="true" ID="btnSubmit" OnClientClick="return emailvalid()" runat="server" OnClick="btnSubmit_Click" Text="Submit" ValidationGroup="Event"/>
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"/>
                    
                </div>
            </div>
            <div id="tab2" runat="server" style="display: none;">
                <div class="fields">
                    <div class="field row">
                        <div class="label col-md-2">
                            <label for="input-medium">Search :</label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtSearch" runat="server" name="input.medium" class="large" placeholder="Input search by Email/Username/Userid" maxlength="200" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtEmail" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                            </asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-2">
                            <label>Sort By</label>
                        </div>
                        <div class="select col-md-4">
                            <asp:DropDownList ID="ddsortby" runat="server">
                                <asp:ListItem Value="ID" Text="ID"></asp:ListItem>
                                <asp:ListItem Value="UserType" Text="Type"></asp:ListItem>
                                <asp:ListItem Value="UserName" Text="UserId"></asp:ListItem>
                                <asp:ListItem Value="PersonName" Text="User Name"></asp:ListItem>
                                <asp:ListItem Value="Email" Text="Email"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="select col-md-2">
                            <asp:DropDownList ID="ddorderby" runat="server">
                                <asp:ListItem Text="Ascending" Value="Asc"></asp:ListItem>
                                <asp:ListItem Text="Descending" Value="Desc"></asp:ListItem>
                            </asp:DropDownList>&nbsp;
                            <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Find" OnClick="btnfind_Click" />
                        </div>
                    </div>
                </div>
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand"  OnRowDataBound="gvDetails_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Modify"/>
                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Type" DataField="UserType" />
                        <asp:BoundField HeaderText="UserId" DataField="UserName" />
                        <asp:BoundField HeaderText="User Name" DataField="PersonName" />
                        <asp:BoundField HeaderText="Email ID" DataField="EmailID" />
                        <asp:BoundField HeaderText="ID" DataField="LoginOnce" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:ButtonField HeaderText="Delete" Text="<i class='fa fa-trash'></i>"  CommandName="Remove"/>
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
        </div>

    </div>

    <script type="text/javascript">
   
        $("#tabs").tabs();
   
        //settab1();
        function settab1() {
            document.getElementById("<% =tab1.ClientID %>").style.display = "block";
            document.getElementById("<% =tab2.ClientID %>").style.display = "none";
        }
        function settab2() {
            document.getElementById("<% =tab1.ClientID %>").style.display = "none";
            document.getElementById("<% =tab2.ClientID %>").style.display = "block";
        }
        function emailvalid() {
            var isValid = Page_ClientValidate('Event');
            if (!isValid) {

                return false;

            }
                    var ii = document.getElementById("<%=txtEmail.ClientID%>");
                    if(ii.value=="")
					{
                        alert( "Input Email ");
                        return false;
						
                    }
                    else
                    {
                        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

                        if( !emailPattern.test(ii.value))
                        {
                            alert("Input Valid Email ");
                            return false;
                        }
                    }
                }
    </script>
</asp:Content>

