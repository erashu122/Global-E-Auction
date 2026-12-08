<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ManageUser.aspx.cs" Inherits="ManageUser" %>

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
            <h5>Manage Users</h5>
        </div>
        <!-- end box / title -->
        <div class="form">
            <div class="fields" runat="server" id="filterbox">
                 <div class="row">
                    <div class="form-group col-md-3">
                        <label>Type</label>
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">All</asp:ListItem>
                            <asp:ListItem Value="1">Buyer</asp:ListItem>
                            <asp:ListItem Value="2">Seller</asp:ListItem>
                            
                        </asp:DropDownList>
                    </div>
                    <div class="form-group col-md-3">
                        <label>State</label>
                        
                        <input id="txtstate" runat="server" class="form-control" placeholder="Input State" maxlength="100" />
                    </div>
                    <div class="form-group col-md-3">
                         <label>City</label>
                        
                        <input id="txtcity" runat="server" class="form-control" placeholder="Input city" maxlength="100" />
                    </div>
                    <div class="form-group col-md-3">
                         <label>Item Name</label>
                        
                        <input id="txtitem" runat="server" class="form-control" placeholder="input Item Name" maxlength="100" />
                    </div>
                     <div class="form-group col-md-3">
                         <label>user Name</label>
                        
                        <input id="txtuser" runat="server" class="form-control" placeholder="Input Name/Emailid" maxlength="100" />
                    </div>
                    <div class="form-group col-md-3">
                         <label>From</label>
                        
                        <input id="txtfrom" type="text" runat="server" class="newdate form-control" readonly />
                    </div>
                    <div class="form-group col-md-3">
                         <label>To</label>
                        
                        <input id="txtto" type="text" runat="server" class="newdate form-control" onchange="validate();" readonly />
                    </div>
                    <div class="form-group col-md-3">
                         <label>MemberShip</label>
                        
                        <asp:DropDownList ID="memberselect" runat="server" CssClass="form-control" >
                            <asp:ListItem selected="True" value="0">Select</asp:ListItem>
                            <asp:ListItem value="Bronze">BRONZE MEMBERSHIP</asp:ListItem>
                            <asp:ListItem value="Silver">SILVER MEMBERSHIP</asp:ListItem>
                            <asp:ListItem value="Golden">GOLD MEMBERSHIP</asp:ListItem>
                            <asp:ListItem value="SUPER GOLD">SUPER GOLD MEMBERSHIP</asp:ListItem>

                        </asp:DropDownList>
                    </div>
                    <div class="form-group col-md-3">
                         <label>Client Name</label>
                        
                        <input id="txtclient" runat="server" class="form-control" placeholder="input Client Name" maxlength="100" />
                    </div>
                </div>
                <div class="row ">
                    <div class=" col-md-6 pull-right">
                        <asp:Button ID="Button1" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" Font-Size="Small" />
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
                            <asp:ListItem Text="Email ID" Value="EmailId"></asp:ListItem>
                            <asp:ListItem Text="Organisation" Value="OrgName"></asp:ListItem>
                            <asp:ListItem Text="Name" Value="Name"></asp:ListItem>
                            <asp:ListItem Text="Contact No" Value="CellNumber"></asp:ListItem>
                            <asp:ListItem Text="Designation" Value="Designation"></asp:ListItem>
                            <asp:ListItem Text="Address" Value="Address"></asp:ListItem>
                            <asp:ListItem Text="Registration Date" Value="CreationDate"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate="ddlSort" InitialValue="0" ErrorMessage="select one sort by" ValidationGroup="filterEvent" ForeColor="Red">
</asp:RequiredFieldValidator>
                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlOrder" runat="server">
                            <asp:ListItem Value="0">Sort Order</asp:ListItem>
                            <asp:ListItem Value="asc">Ascending</asp:ListItem>
                            <asp:ListItem Value="desc">Descending</asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;
                        <asp:LinkButton ID="btnSort" OnClick="btnSort_Click" runat="server" UseSubmitBehavior="true" CssClass="btn-Primary" ValidationGroup="filterEvent" Text="Sort"></asp:LinkButton>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlOrder" InitialValue="0" ErrorMessage="select one order" ValidationGroup="filterEvent" ForeColor="Red">
</asp:RequiredFieldValidator>
                    </div>
                </div>

            </div>
            <asp:MultiView ID="MV1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    <div style="overflow-x:scroll;">
                    <asp:GridView ID="gdeditform" runat="server" AutoGenerateColumns="False" OnRowCommand="gdeditform_RowCommand" AllowPaging="true" PageSize="25" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gdeditform_PageIndexChanging">
                        <Columns>
                            <asp:ButtonField HeaderText="Edit" ItemStyle-HorizontalAlign="Center" CommandName="Select" Text="<i class='fa fa-pencil'></i>">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:ButtonField>
                            <asp:TemplateField HeaderText="Inactive" ShowHeader="False">
                                <ItemTemplate>
                                    <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" Font-Size="14px"  OnClick="LinkButton1_Click" CommandName="Inactive" Text='<%# Eval("Status") %>'>'></asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:ButtonField CommandName="Reset" HeaderText="Reset Password" ItemStyle-HorizontalAlign="Center" Text="<i class='fa fa-repeat'></i>">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:ButtonField>
                            <asp:BoundField HeaderText="Type" DataField="Type" />
                            <asp:BoundField HeaderText="Email ID" DataField="EmailId" />
                            <asp:BoundField HeaderText="Organisation" DataField="OrgName" />
                            <asp:BoundField HeaderText="Name" DataField="Name" />
                            <asp:BoundField HeaderText="Contact No" DataField="CellNumber" />
                            <asp:BoundField HeaderText="Designation" DataField="Designation" />
                            <asp:BoundField HeaderText="Address" DataField="City" />
                            <asp:BoundField HeaderText="Contact No" DataField="UserId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="Contact No" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="Reg. No" DataField="RegistrationNo" />
                            <asp:BoundField HeaderText="Reg. Type" DataField="RegStatus" />
                            <asp:BoundField HeaderText="Reg. Amt" DataField="MembershipAmount" />
                            <asp:BoundField HeaderText="Registration Date" DataField="RegistrationDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                            <asp:BoundField HeaderText="Expiry Date" DataField="ExpiryDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                            <asp:ButtonField HeaderText="Renew" ItemStyle-HorizontalAlign="Center" CommandName="Renew" Text="<i class='fa fa-refresh'></i>">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:ButtonField>
                            <asp:ButtonField HeaderText="Receipt" ItemStyle-HorizontalAlign="Center" CommandName="Receipt" Text="<i class='fa fa-print'></i>">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:ButtonField>
                            <asp:ButtonField HeaderText="Download" Visible="false" ItemStyle-HorizontalAlign="Center" CommandName="Download" Text="<i class='fa fa-file-word-o'></i>">
                                    <ItemStyle HorizontalAlign="Center"  />
                                </asp:ButtonField>
                            <asp:ButtonField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" CommandName="Remove" Text="<i class='fa fa-trash'></i>">
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:ButtonField>
                        </Columns>
                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                    </div>
                </asp:View>
                <asp:View ID="View2" runat="server">
                    <p>Password reset successfully. Please Find the OTP Below.</p>
                    <div class="fields">
                        <div class="field">
                            <div class="label">
                                <label for="input">One-Time Password : </label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtPwd" runat="server" class="small" readonly />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtPwd" ValidationGroup="ABC" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="buttons" style="height: 25px">
                            <asp:LinkButton ID="btnSend" runat="server" CssClass="btn-Primary" Text="Back" ValidationGroup="ABC" OnClick="btn_Back_Click"></asp:LinkButton>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="View3" runat="server">
                    <p>Please choose Membership Plan for the Selected User</p>
                    <asp:Label ID="lblID" runat="server" Visible="false"></asp:Label>
                    <div class="fields">
                        <div class="field">
                            <div class="label"><label for="input">Membership Type: </label></div>
                            <div class="select">
                                <asp:DropDownList ID="ddlMembership" runat="server">
                                    <asp:ListItem Value="0">New Member</asp:ListItem>
                                    <asp:ListItem Value="1">Silver</asp:ListItem>
                                    <asp:ListItem Value="2">Golden</asp:ListItem>
                                    <asp:ListItem Value="3">Bronze</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlMembership" ValidationGroup="Mem" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field">
                            <div class="label"><label for="input">Registration Date: </label></div>
                            <div class="input">
                                <input type="text" id="txtRegDate" runat="server" class="small" readonly="true"/>
                            </div>
                        </div>
                        <div class="field">
                            <div class="label"><label for="input">Old Expiry Date: </label></div>
                            <div class="input">
                                <input type="text" id="txtOldExpiry" runat="server" class="small" readonly="true" />
                            </div>
                        </div>
                        <div class="field">
                            <div class="label"><label for="input">New Expiry Date: </label></div>
                            <div class="input">
                                <input type="text" id="txtNewExpiry" runat="server" class="date" readonly />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNewExpiry" ValidationGroup="Mem" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                            </div>
                        </div>
                        <div class="buttons" style="height: 25px">
                            <asp:LinkButton ID="lnkMembership" runat="server" CssClass="btn-Primary" UseSubmitBehavior="true" Text="Renew Now" CausesValidation=false  OnClick="lnkMembership_Click" ValidationGroup="Mem" ></asp:LinkButton>
                        </div>
                    </div>
                </asp:View>
            </asp:MultiView>

            <div id="showprint" class="field" style="float: right;" runat="server" visible="false">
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
    $(".newdate").datepicker({
           showOn: 'both',
           buttonImage: 'resources/images/ui/calendar.png',
           buttonImageOnly: true,
        dateFormat: "dd-M-yy"
    });
        function validate() {
           
            var data = document.getElementById("<%=txtfrom.ClientID%>").value;
            var data1 = document.getElementById("<%=txtto.ClientID%>").value;
            if (new Date(data) > new Date(data1)) {
                alert('End Event date time should be greater than start event date & time ');
                document.getElementById("<%=txtto.ClientID%>").value = "";
                return false;
            }
        }
    </script>
</asp:Content>
