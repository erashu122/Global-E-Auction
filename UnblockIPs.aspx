<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="UnblockIPs.aspx.cs" Inherits="CreateEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Unblock IPs</h5>
        </div>
        
        <div class="form">
            <p>Following IPs are Blocked. Click Unblock to free them.</p>
            <div class="fields" id="tab1">
                <asp:GridView ID="gvblock" runat="server" AutoGenerateColumns="false" OnRowCommand="gvblock_RowCommand" OnRowDataBound="gvblock_RowDataBound" OnRowDeleting="gvblock_RowDeleting" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvblock_PageIndexChanging">
                    <Columns>
                        <asp:CommandField  ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-unlock'></i>" HeaderText="Unblock" ShowSelectButton="true"/>
                        <asp:BoundField HeaderText="IP" DataField="UserSystem" />
                        <asp:BoundField HeaderText="IP" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="IP" DataField="UserID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="User Name"/>                        
                        <asp:BoundField HeaderText="Blocked since" DataField="ModificationDate" />
                        <asp:CommandField  ItemStyle-HorizontalAlign="Center" DeleteText="<i class='fa fa-2x fa-trash'></i>" HeaderText="Delete" ShowDeleteButton="true"/>

                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

