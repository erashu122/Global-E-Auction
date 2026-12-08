<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="userGroups.aspx.cs" Inherits="userGroups" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        #content div.box table td {
            padding: 5px;
        }

        #content div.box table th {
            padding: 10px 6px;
        }

        #content div.box table td a {
            font-size: 15px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <!-- box / title -->
        <div class="title">
            <h5>Users Groups</h5>
            <ul class="links">
                <li>
                    <asp:LinkButton ID="btnToggle" runat="server" Text="View Groups" OnClick="btnToggle_Click"></asp:LinkButton></li>
            </ul>
        </div>
        <!-- end box / title -->
        <div class="form">

            <asp:MultiView ID="MV1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    <asp:Panel ID="pnl1" runat="server">
                        <div class="fields">
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label>Filter By</label>
                                </div>
                                <div class="select col-md-3">
                                    <asp:DropDownList ID="DropDownList1" runat="server">
                                        <asp:ListItem Value="">All</asp:ListItem>
                                        <asp:ListItem Value="Buyer" Text="Buyer"></asp:ListItem>
                                        <asp:ListItem Text="Seller" Value="Seller"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="input col-md-4">
                                    <input id="txtSearch" runat="server" class="medium" placeholder="input search Organization Name/EmailId/Name" maxlength="200" />
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ValidationGroup="searchevnt" Display="Dynamic"
ErrorMessage="Only letters, numbers, commas, and & are allowed." ValidationExpression="[A-Za-z0-9,& ]*"
ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
                                    &nbsp;<asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" ValidationGroup="searchevnt" UseSubmitBehavior="true" OnClick="btnSearch_Click" />
                                </div>
                            </div>

                            <div class="field row">
                                <div class="label col-md-2">
                                    <label>Sort By</label>
                                </div>
                                <div class="select col-md-3">
                                    <asp:DropDownList ID="ddlSort" runat="server">
                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                        <asp:ListItem Value="Type" Text="Type"></asp:ListItem>
                                        <asp:ListItem Text="Email ID" Value="EmailID"></asp:ListItem>
                                        <asp:ListItem Text="Organisation" Value="OrgName"></asp:ListItem>
                                        <asp:ListItem Text="Name" Value="Name"></asp:ListItem>
                                        <asp:ListItem Text="Contact No" Value="CellNumber"></asp:ListItem>
                                        <asp:ListItem Text="Designation" Value="Designation"></asp:ListItem>
                                        <asp:ListItem Text="Registration Date" Value="CreationDate"></asp:ListItem>
                                    </asp:DropDownList>
                                    
                                </div>
                                <div class="select col-md-4">
                                    <asp:DropDownList ID="ddlOrder" runat="server">
                                        <asp:ListItem Value="0">Sort Order</asp:ListItem>
                                        <asp:ListItem Value="asc">Ascending</asp:ListItem>
                                        <asp:ListItem Value="desc">Descending</asp:ListItem>
                                    </asp:DropDownList>

                                    &nbsp;<asp:LinkButton ID="btnSort" OnClick="btnSort_Click" runat="server" OnClientClick="return checksorting();" CssClass="btn-Primary" Text="Sort"></asp:LinkButton>
                                    
                                </div>
                            </div>

                        </div>
                        <div style="overflow-y: scroll; height: 350px;">
                            <asp:GridView ID="gdeditform" runat="server" AutoGenerateColumns="False" OnRowCommand="gdeditform_RowCommand" AllowPaging="true" PageSize="25" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gdeditform_PageIndexChanging">
                                <Columns>
                                    <asp:BoundField HeaderText="Contact No" DataField="UserId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="Contact No" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />

                                    <asp:TemplateField HeaderText="Select" ShowHeader="False">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Type" DataField="Type" />
                                    <asp:BoundField HeaderText="Email ID" DataField="EmailId" />
                                    <asp:BoundField HeaderText="Organisation" DataField="OrgName" />
                                    <asp:BoundField HeaderText="Name" DataField="Name" />
                                    <asp:BoundField HeaderText="Contact No" DataField="CellNumber" />
                                    <asp:BoundField HeaderText="Designation" DataField="Designation" />
                                    <asp:BoundField HeaderText="Address" DataField="City" />
                                    <asp:BoundField HeaderText="Registration Date" DataField="RegistrationDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                                    <asp:BoundField HeaderText="Expiry Date" DataField="ExpiryDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                                    <asp:ButtonField HeaderText="Add User" ItemStyle-HorizontalAlign="Center" CommandName="Add" Text="<i class='fa fa-plus'></i>">
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:ButtonField>
                                </Columns>
                                <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                            </asp:GridView>

                        </div>
                        <asp:Button ID="btnAddUser" runat="server" Text="Add Users" OnClientClick="return emailvalid();" OnClick="btnAddUser_Click" />
                    </asp:Panel>
                    <div class="fields">
                        <asp:GridView ID="gvAddUser" runat="server" OnRowCommand="gvAddUser_RowCommand" AutoGenerateColumns="false">
                            <Columns>
                                <asp:BoundField HeaderText="Contact No" DataField="UserId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                <asp:BoundField HeaderText="Contact No" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                <asp:BoundField HeaderText="Type" DataField="Type" />
                                <asp:BoundField HeaderText="Email ID" DataField="EmailId" />
                                <asp:BoundField HeaderText="Organisation" DataField="OrgName" />
                                <asp:BoundField HeaderText="Name" DataField="Name" />
                                <asp:BoundField HeaderText="Contact No" DataField="CellNumber" />
                                <asp:BoundField HeaderText="Designation" DataField="Designation" />
                                <asp:BoundField HeaderText="Address" DataField="City" />
                                <asp:BoundField HeaderText="Registration Date" DataField="RegistrationDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                                <asp:BoundField HeaderText="Expiry Date" DataField="ExpiryDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                                <asp:ButtonField HeaderText="Remove" ItemStyle-HorizontalAlign="Center" CommandName="Remove" Text="<i class='fa fa-times'></i>">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>

                        <div class="field row">
                            <div class="label col-md-2" style="display:inline-flex">
                                Group Name<span style="color: Red;">*</span>
                            </div>
                            <div class="input col-md-8">
                                <asp:TextBox ID="txtGroupName" runat="server" CssClass="medium" MaxLength="50"></asp:TextBox>
                                 <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtGroupName" ValidationGroup="groupname" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ValidationGroup="groupname" Display="Dynamic"
ErrorMessage="Only letters, numbers, commas, and & are allowed." ValidationExpression="[A-Za-z0-9,& ]*"
ControlToValidate="txtGroupName"></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                Group Description
                            </div>
                            <div class="input col-md-8">
                                <asp:TextBox ID="txtDescription" runat="server" CssClass="medium" MaxLength="200"></asp:TextBox>
                            </div>
                        </div>
                        <div class="buttons">
                            <asp:Button ID="btnSaveGroup" runat="server" ValidationGroup="groupname" OnClientClick="return adduservalid();"  UseSubmitBehavior="true" OnClick="btnSaveGroup_Click" Text="Save Group" /></div>
                    </div>
                    <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>
                </asp:View>

                <asp:View ID="View2" runat="server">
                    <div class="fields">
                        <asp:GridView ID="gvGroups" runat="server" OnRowCommand="gvGroups_RowCommand" AutoGenerateColumns="false">
                            <Columns>
                                <asp:ButtonField HeaderText="Edit" ItemStyle-HorizontalAlign="Center" CommandName="Select" Text="<i class='fa fa-pencil'></i>">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:ButtonField>
                                <asp:BoundField HeaderText="Contact No" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                <asp:BoundField HeaderText="Group Name" DataField="GroupName" />
                                <asp:BoundField HeaderText="Descriptions" DataField="Descriptions" />
                                <asp:ButtonField HeaderText="View" ItemStyle-HorizontalAlign="Center" CommandName="View" Text="<i class='fa fa-eye'></i>">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:ButtonField>
                                <asp:ButtonField HeaderText="Download" ItemStyle-HorizontalAlign="Center" CommandName="Download" Text="<i class='fa fa-download'></i>">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:ButtonField>
                                <asp:ButtonField HeaderText="Remove" ItemStyle-HorizontalAlign="Center" CommandName="Remove" Text="<i class='fa fa-times'></i>">
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:ButtonField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:View>
                <asp:View ID="View3" runat="server">
                    <p>Please choose Membership Plan for the Selected User</p>
                    <asp:Label ID="lblIDs" runat="server" Visible="false"></asp:Label>
                    <div class="fields">
                        <div class="field">
                            <div class="lable">
                                <label for="input">Membership Type: </label>
                            </div>
                            <div class="select">
                                <asp:DropDownList ID="ddlMembership" runat="server">
                                    <asp:ListItem Value="0">New Member</asp:ListItem>
                                    <asp:ListItem Value="1">One Year Membership</asp:ListItem>
                                    <asp:ListItem Value="2">Lifetime Membership</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlMembership" ValidationGroup="Mem" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">Registration Date: </label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtRegDate" runat="server" class="small" readonly="true" />
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">Old Expiry Date: </label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtOldExpiry" runat="server" class="small" readonly="true" />
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">New Expiry Date: </label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtNewExpiry" runat="server" class="date" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNewExpiry" ValidationGroup="Mem" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                            </div>
                        </div>
                        <div class="buttons" style="height: 25px">
                            <asp:LinkButton ID="lnkMembership" runat="server"  UseSubmitBehavior="true" CssClass="btn-Primary" Text="Back" OnClick="lnkMembership_Click" ValidationGroup="Mem"></asp:LinkButton>
                        </div>
                    </div>
                </asp:View>
            </asp:MultiView>

            <div class="field" runat="server" id="printdiv" visible="false" style="float: right;">
                <br />
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>
                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" Text="Print in Excel" OnClick="btnexcel_Click"><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                    <asp:LinkButton ID="btnpdf" runat="server" Text="Print in Pdf" OnClick="btnpdf_Click"><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
    <script>
        function checksorting() {
            var grid = document.getElementById('<%= ddlSort.ClientID %>');
            var grid1 = document.getElementById('<%= ddlOrder.ClientID %>');
            if (grid.value == "0" || grid1.value == "0") {
                alert('please select sorting order.');
                return;
            }
        }
        function emailvalid() {
            var grid = document.getElementById('<%= gdeditform.ClientID %>');
            var selectedRowIndex = -1;

            // Loop through the rows of the GridView
            for (var i = 1; i < grid.rows.length; i++) { // Start from 1 to skip the header row
                var checkbox = grid.rows[i].cells[2].getElementsByTagName('input')[0]; // Assuming checkbox is in the first cell
                if (checkbox.checked) {
                    selectedRowIndex = i;
                    break; // Exit loop after finding the first checked row
                }
            }

            if (selectedRowIndex < 0) {
                alert("Please select a Buyer/Seller.");
                return false;
            }
        }
        function adduservalid() {
            var isValid = Page_ClientValidate('groupname');
            if (!isValid) {

                return false;

            }
            var grid = document.getElementById('<%= gvAddUser.ClientID %>');
            
            if (grid==null || grid.rows.length < 2) {
                alert("Please select a Buyer/Seller.");
                return false;
            }
        }
    </script>
</asp:Content>
