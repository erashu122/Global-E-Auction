<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="UserLogs.aspx.cs" Inherits="CreateUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>User Logs</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field">
                    <div class="label">
                        <label>Sort By</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlSort" runat="server">
                            <asp:ListItem Value="UserType">User Type</asp:ListItem>
                            <asp:ListItem Value="UserName">UserId</asp:ListItem>
                            <asp:ListItem Value="ModificationDate">Time Stamp</asp:ListItem>
                            <asp:ListItem Value="UserSystem">IP</asp:ListItem>
                            <asp:ListItem Value="LogStatus">Status</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlOrder" runat="server">
                            <asp:ListItem Value="asc">Ascending</asp:ListItem>
                            <asp:ListItem Value="desc">Descending</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <asp:LinkButton ID="btnSort" Style="position: absolute;" OnClick="btnSort_Click" runat="server" CssClass="btn-Primary" Text="Sort"></asp:LinkButton>
                </div>
            </div>
            
            <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" OnRowEditing="gvDetails_RowEditing" OnRowDeleting="gvDetails_RowDeleting" OnRowDataBound="gvDetails_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                <Columns>
                    <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                    <asp:BoundField HeaderText="Type" DataField="UserType" />
                    <asp:BoundField HeaderText="UserId" DataField="UserName" />
                    <asp:BoundField HeaderText="Time Stamp" DataField="ModificationDate" DataFormatString="{0:MMM dd, yyyy hh:mm:ss tt}" />
                    <asp:BoundField HeaderText="IP" DataField="UserSystem" />
                    <asp:BoundField HeaderText="Status" DataField="LogStatus" />
                    <asp:BoundField HeaderText="DSC" DataField="DSC_Name" />
                    <asp:BoundField HeaderText="Serial Number" DataField="DSC_Snumber" />

                </Columns>
                <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
            </asp:GridView>
        </div>
    </div>

    <script type="text/javascript">

        $("#tabs").tabs();

        settab1();
        function settab1() {
            tab1.style.display = "block";
            tab2.style.display = "none";
        }
        function settab2() {
            tab1.style.display = "none";
            tab2.style.display = "block";
        }
    </script>
</asp:Content>

