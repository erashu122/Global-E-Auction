<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="InactiveUser.aspx.cs" Inherits="InactiveUser" %>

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
            <h5>Inactive Users</h5>
        </div>
        <!-- end box / title -->
        <div class="form">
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
                    <div class="select col-md-3">
                        <input id="txtSearch" runat="server" class="medium" placeholder="Search by Name/Org Name/EmailId" maxlength="200" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" OnClick="btnSearch_Click" />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Sort By</label>
                    </div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddlSort" runat="server">
                            <asp:ListItem Value="Type" Text="Type"></asp:ListItem>
                            <asp:ListItem Text="Email ID" Value="EmailId"></asp:ListItem>
                            <asp:ListItem Text="Organisation" Value="OrgName"></asp:ListItem>
                            <asp:ListItem Text="Name" Value="Name"></asp:ListItem>
                            <asp:ListItem Text="Contact No" Value="CellNumber"></asp:ListItem>
                            <asp:ListItem Text="Designation" Value="Designation"></asp:ListItem>
                            <asp:ListItem Text="Registration Date" Value="CreationDate"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddlOrder" runat="server">
                            <asp:ListItem Value="asc">Ascending</asp:ListItem>
                            <asp:ListItem Value="desc">Descending</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <br />
                    <asp:LinkButton ID="btnSort" OnClick="btnSort_Click" runat="server" CssClass="btn-Primary" Text="Sort"></asp:LinkButton>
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
                            <asp:BoundField HeaderText="Reg. Type" DataField="RegStatus" />
                            <asp:BoundField HeaderText="Reg. Amt" DataField="MembershipAmount" />
                            <asp:BoundField HeaderText="Registration Date" DataField="RegistrationDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                            <asp:BoundField HeaderText="Expiry Date" DataField="ExpiryDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                            <asp:ButtonField HeaderText="Renew" ItemStyle-HorizontalAlign="Center" CommandName="Renew" Text="<i class='fa fa-refresh'></i>">
                                <ItemStyle HorizontalAlign="Center" />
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
                            <div class="lable">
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
                            <div class="lable"><label for="input">Membership Type: </label></div>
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
                            <div class="lable"><label for="input">Registration Date: </label></div>
                            <div class="input">
                                <input type="text" id="txtRegDate" runat="server" class="small" readonly="true"/>
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable"><label for="input">Old Expiry Date: </label></div>
                            <div class="input">
                                <input type="text" id="txtOldExpiry" runat="server" class="small" readonly="true" />
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable"><label for="input">New Expiry Date: </label></div>
                            <div class="input">
                                <input type="text" id="txtNewExpiry" runat="server" class="date" readonly />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" UseSubmitBehavior="true"  ControlToValidate="txtNewExpiry" ValidationGroup="Mem" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                            </div>
                        </div>
                        <div class="buttons" style="height: 25px">
                            <asp:LinkButton ID="lnkMembership" runat="server" CssClass="btn-Primary" UseSubmitBehavior="true"  Text="Back" OnClick="lnkMembership_Click" ValidationGroup="Mem" ></asp:LinkButton>
                        </div>
                    </div>
                </asp:View>
            </asp:MultiView>

            <div class="field" id="printbtn" runat="server" style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>
                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" Text="Print in Excel" OnClick="btnexcel_Click"><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                    <asp:LinkButton ID="btnpdf" runat="server" Text="Print in Pdf" OnClick="btnpdf_Click"><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
