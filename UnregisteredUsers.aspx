<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="UnregisteredUsers.aspx.cs" Inherits="UnregisteredUsers" %>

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
            <h5>Unregistered Users</h5>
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
                        <input id="txtSearch" runat="server" placeholder="Search by Organization Name/Email/Name" class="medium" maxlength="200" />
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
                            <asp:ListItem Text="Address" Value="Address"></asp:ListItem>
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
            <div style="overflow-x: scroll;">
                <asp:GridView ID="gdeditform" runat="server" AutoGenerateColumns="False" OnRowCommand="gdeditform_RowCommand" AllowPaging="true" PageSize="25" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gdeditform_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" CommandName="Remove" Text="<i class='fa fa-trash'></i>">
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
                        <asp:BoundField HeaderText="Registration Date" DataField="CreationDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" runat="server" id="printbtn" style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>

                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClick="btnexcel_Click"><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClick="btnpdf_Click"><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
