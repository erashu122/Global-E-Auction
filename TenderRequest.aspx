<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="TenderRequest.aspx.cs" Inherits="TenderRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <!-- box / title -->
        <div class="title">
            <h5>Auction Request</h5>
        </div>
        <div class="form">
            <asp:GridView ID="gdtndrreq" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gdtndrreq_PageIndexChanging"
                OnRowCommand="gdtndrreq_RowCommand">
                <Columns>
                    <asp:BoundField HeaderText="EventID" DataField="EventId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                    <asp:BoundField HeaderText="UserID" DataField="Userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                    <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                    <asp:BoundField HeaderText="Event Name" DataField="UserName" />
                    <asp:BoundField HeaderText="Date Of Request" DataField="CreationDate" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                    <asp:BoundField HeaderText="Delete" DataField="Delete" Visible="false" />
                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Delete" CommandName="Remove" Text="<i class='fa fa-trash'></i>" />
                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Permit User" CommandName="Request" Text="<i class='fa fa-key'></i>" />
                </Columns>
                <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
            </asp:GridView>
        </div>
    </div>


</asp:Content>

