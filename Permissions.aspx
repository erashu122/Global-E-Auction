<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="Permissions.aspx.cs" Inherits="Permissions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        div.form div.fields div.field {
            height: auto;
        }

            div.form div.fields div.field div.label {
                left: unset;
            }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box" id="win">
        <div class="title" id="tabs">
            <h5>Manage Event Permission</h5>
        </div>
        <style>
            tr {
                border: 1px solid #CDCDCD;
            }
        </style>
        <div class="form row">
            <div class="fields col-md-6" id="tab1" style="border-right: solid 1px #b1b1b1;" >
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">Event Type:</label>
                    </div>
                    <div class="select col-md-7">
                        <asp:DropDownList ID="ddlEvent" runat="server" CssClass="medium" AutoPostBack="true" OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <asp:TextBox id="evtDate" runat="server" Visible="false"></asp:TextBox>
                <asp:Label ID="lblEventType" runat="server" Text="" Visible="false"></asp:Label>
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">User Name:</label>
                    </div>
                    <div class="select col-md-7">
                        <asp:DropDownList ID="ddlUser" runat="server" CssClass="medium" OnSelectedIndexChanged="ddlUser_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    </div>
                </div>

                <div class="buttons">
                    <asp:Button ID="btnSubmit" runat="server" UseSubmitBehavior="true" Text="Submit" OnClientClick="return emailvalid()" OnClick="btnSubmit_Click" />
                    <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click" />
                </div>
                <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>
                <br />

                <asp:CheckBox ID="chkALL" runat="server" Text="Select All Subevents" AutoPostBack="true" OnCheckedChanged="chkALL_CheckedChanged" Style="float: left;" />&nbsp;
                <asp:CheckBox ID="chkDocument" runat="server" Text="Allow Document Download" Visible="false" AutoPostBack="true" OnCheckedChanged="chkDocument_CheckedChanged" Style="float: right;" />
                <asp:CheckBox ID="chkReserve" runat="server" Text="Allow Reserve Permit" Visible="false" AutoPostBack="true" OnCheckedChanged="chkReserve_CheckedChanged" Style="float: right;" />
                <hr />
                <br />
                <div id="divmain" style="border: 2px solid #336699; overflow: auto;">
                    
                    <div class="title" id="Div2" style="margin-bottom: 0px;">
                        <h5>Sub Events</h5>
                    </div>

                    <asp:GridView ID="gvAddUser" runat="server" ShowHeader="false" AutoGenerateColumns="false" >
                        <Columns>
                            <asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkPermit" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="Sub Event" DataField="SubEventName" />
                            <asp:TemplateField HeaderText="Reserved Price" Visible="false">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkPrice" runat="server" text="Permit Reserved Price"/>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Document Download" Visible="false">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkDownload" runat="server" text="Permit Document Download"/>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                </div>
                
            </div>
            <div id="divpert" class="col-md-6" style="padding:10px;">
                <br />
                &nbsp;
                <div class="title" style="text-align:center !important; margin-bottom:10px;">
                    <center>
                        <h5>
                            <asp:LinkButton id="lnkWithdraw" ForeColor="White" runat="server" OnClientClick="return confirm('Are you sure to withdraw the permissions');" OnClick="lnkWithdraw_Click" CssClass="title">Click To Withdraw Permission</asp:LinkButton>
                        </h5>
                    </center>
                </div>
                <div class="title" id="Div1" style="border: 2px solid #336699; margin-bottom: 0;">
                    <h5>Permitted Users</h5>
                    <%--<ul class="links">
		                <li><asp:LinkButton ID="btnRemove" runat="server" OnClick="bntAdd_Click" >Remove Users</asp:LinkButton></li>
                    </ul>--%>
                </div>
                <asp:Button ID="btnWithdrawSelected" runat="server" Text="Withdraw Selected Lots"
                    CausesValidation="false" OnClientClick="if (!confirmSelectedWithdrawal()) return false;"
                    OnClick="btnWithdrawSelected_Click" />
                <div id="gv" style="overflow: auto; border: 2px solid #336699;">

                <asp:GridView ID="gvRemUser" runat="server" ShowHeader="false" AutoGenerateColumns="false"
                    DataKeyNames="ID" OnRowCommand="gvRemUser_RowCommand">
                    <Columns>
                        <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="ID" DataField="subEventId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="Sub-Event Name" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Users" DataField="Username" />
                        <asp:BoundField HeaderText="ID" DataField="userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="ID" DataField="ReservePrice" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:CommandField SelectText="<i class ='fa fa-times fa-2x'></i>" ShowSelectButton="True" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkWithdraw" runat="server" CssClass="withdraw-permission" />
                                <asp:Label runat="server" AssociatedControlID="chkWithdraw" CssClass="sr-only"
                                    Text='<%#: "Select " + Eval("SubEventName") + " for " + Eval("UserName") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
                    </div>
            </div>
        </div>
    </div>

    <script>
        function confirmSelectedWithdrawal() {
            var count = document.querySelectorAll("#gv .withdraw-permission input:checked").length;
            if (!count) {
                alert("Select at least one lot permission to withdraw.");
                return false;
            }
            return confirm("Withdraw " + count + (count === 1 ? " selected lot permission?" : " selected lot permissions?"));
        }

        win.style.minHeight = (screen.availHeight - 270) + "px";
        divmain.style.height = screen.availHeight - 500 + "px";
        gv.style.height = screen.availHeight - 415 + "px";
        settab1();
        function settab1() {
            tab1.style.display = "block";
            tab2.style.display = "none";
        }
        function settab2() {
            tab1.style.display = "none";
            tab2.style.display = "block";
        }
		function emailvalid() {
                    var ii = document.getElementById("<%=ddlEvent.ClientID%>");
					var usr = document.getElementById("<%=ddlUser.ClientID%>");
					
                    if(ii.value=="0")
					{
                        alert( "Select  event");
                        return false;
						
					}
					 if(usr.value=="0")
					{
                        alert( "Select User");
                        return false;
						
					}
                    var grid = document.getElementById('<%= gvAddUser.ClientID %>');
                    var selectedRowIndex = -1;
                    for (var i = 0; i < grid.rows.length; i++) { // Start from 1 to skip the header row
                        var checkbox = grid.rows[i].cells[0].getElementsByTagName('input')[0]; // Assuming checkbox is in the first cell
                        if (checkbox.checked) {
                            selectedRowIndex = i;
                            break; // Exit loop after finding the first checked row
                        }
                    }

                    if (selectedRowIndex <0) {
                        alert("Please select a subevent.");
                        return false;
                    } 
                }
    </script>
</asp:Content>



