<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="Rank_Analysis.aspx.cs"  Inherits="Rank_Analysis" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Rank Analysis</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Event</label>
                    </div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="submit" ControlToValidate="ddlevent" InitialValue="0" Display="Dynamic" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddsubecent" runat="server"></asp:DropDownList>                        
                    </div>
                    &nbsp;
                    <asp:Button ID="btnfind" runat="server" UseSubmitBehavior="true" ValidationGroup="submit" class="btn-Primary" Text="Find" OnClick="btnfind_Click" />
                </div>
                <%--<div class="field">
                    <div class="label">
                        <label>Sort By</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddsortby" runat="server">
                            <asp:ListItem Value="ID" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="SubEventName" Text="Sub Event"></asp:ListItem>
                            <asp:ListItem Value="UserName" Text="User"></asp:ListItem>
                            <asp:ListItem Value="BidDate" Text="Date"></asp:ListItem>
                            <asp:ListItem Value="Amount" Text="Amount"></asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddorderby" runat="server">
                            <asp:ListItem Text="Sort Order" Value="Asc"></asp:ListItem>
                            <asp:ListItem Text="Ascending" Value="Asc"></asp:ListItem>
                            <asp:ListItem Text="Descending" Value="Desc"></asp:ListItem>
                        </asp:DropDownList>
                        
                    </div>
                </div>--%>
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:BoundField HeaderText="Sl No" DataField="SlNo" />
                        <asp:BoundField HeaderText="Auction No" DataField="Auctionno" />
                        <asp:BoundField HeaderText="Item" DataField="Item" />
                        <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
                        <asp:BoundField HeaderText="Bidder Name" DataField="BidderName" />
                        <asp:BoundField HeaderText="Rank"  DataField="Rank" />
                        <asp:BoundField HeaderText="Price" DataField="Price" />
                        <asp:BoundField HeaderText="IP Address" DataField="IPAddress" />
                        <asp:BoundField HeaderText="ID" DataField="UserId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="ID" DataField="EventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                     

                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" runat="server" id="printbtn" visible="false"  style="float:right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i> <span style="font-size: 14px;">Print Data : </span></label>
                
                   <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClientClick="return emailvalid()" OnClick="btnexcel_Click" ><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClientClick="return emailvalid()" OnClick="btnpdf_Click" ><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
	<script>
	function emailvalid() {
            var kk = document.getElementById("<%=ddlevent.ClientID%>");
                    if(kk.value=="0")
					{
                        alert( "please select Event ");
                        return false;
						
                    }
					}</script>
</asp:Content>

