<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="BlockRequest.aspx.cs" Inherits="BlockRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Manage Events</h5>
        </div>
        <p>Following Users Has Requested to Unblock Their Account</p>
        <div class="form">
            <div class="fields" style="display:none;">
                <div class="field">
                    <div class="label">
                        <label>Sort By</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlSort" runat="server">
                            <asp:ListItem Value="ID">Select</asp:ListItem>  
                            <asp:ListItem Value="Type" Text="Type" ></asp:ListItem>
                            <asp:ListItem Text="Email ID" Value="EmailId"></asp:ListItem>
                            <asp:ListItem Text="Organisation" Value="OrgName"></asp:ListItem>
                            <asp:ListItem Text="Name" Value="Name" ></asp:ListItem>                   
                            <asp:ListItem Text="Contact No" Value="CellNumber" ></asp:ListItem>
                            <asp:ListItem Text="Designation" Value="Designation"></asp:ListItem> 
                            <asp:ListItem Text="Address" Value="Address"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlOrder" runat="server">
                            <asp:ListItem Value="asc">Sort Order</asp:ListItem>
                            <asp:ListItem Value="asc">Ascending</asp:ListItem>
                            <asp:ListItem Text="desc">Descending</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <asp:LinkButton ID="btnSort" style="position:absolute;" OnClick="btnSort_Click" runat="server" CssClass="btn-Primary" Text="Sort"></asp:LinkButton>
                </div>
            </div>
            <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" OnRowDeleting="gvDetails_RowDeleting" OnRowEditing="gvDetails_RowEditing" OnRowDataBound="gvDetails_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging" >
                <Columns>
                    <asp:CommandField HeaderText="UnBlock" ItemStyle-HorizontalAlign="Center" EditText="<i class='fa fa-2x fa-unlock'></i>" ShowEditButton="true"/>
                    <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                    <asp:BoundField HeaderText="ID" DataField="UserID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                    <asp:BoundField HeaderText="IP" DataField="UserSystem" />
                    <asp:BoundField HeaderText="User Name" />
                    <asp:BoundField HeaderText="Requested At" DataField="ModificationDate" />
                    <asp:CommandField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" DeleteText="<i class='fa fa-2x fa-trash'></i>" ShowDeleteButton="true"/>
                </Columns>
                <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
            </asp:GridView>
        </div>
    </div>

</asp:Content>

