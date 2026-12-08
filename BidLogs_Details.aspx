<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="BidLogs_Details.aspx.cs"  Inherits="BidLogs_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Bid Logs</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Event</label>
                    </div>
                    <div class="select col-md-3">
                        
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddsubecent" runat="server"></asp:DropDownList>
                        <asp:CheckBox ID="chkType" runat="server" Text="Hide Type" />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Sort By</label>
                    </div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddsortby" runat="server">
                            <asp:ListItem Value="Amount" Text="Amount"></asp:ListItem>
                            <asp:ListItem Value="SubEventName" Text="Sub Event"></asp:ListItem>
                            <asp:ListItem Value="UserName" Text="User"></asp:ListItem>
                            <asp:ListItem Value="BidDate" Text="Date"></asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddorderby" runat="server">
                            <asp:ListItem Text="Ascending" Value="Asc"></asp:ListItem>
                            <asp:ListItem Text="Descending" Value="Desc"></asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;
                            <asp:Button ID="btnfind" runat="server" class="btn-Primary" OnClientClick="return emailvalid()" Text="Find" OnClick="btnfind_Click" />
                    </div>
                </div>
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:BoundField HeaderText="SL No" DataField="SerialNo" />
                        <%--<asp:BoundField HeaderText="Auction" DataField="EventName" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>--%>
                        <asp:BoundField HeaderText="Auction No." DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Item" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
                        <asp:BoundField HeaderText="Amount (Rs.)" DataField="Amount" />
                        <asp:BoundField HeaderText="Company" DataField="" />
                        <asp:BoundField HeaderText="Email Id" DataField="" />
                        <asp:BoundField HeaderText="Date & Time" DataField="BidDateTime" />                        
                        <asp:BoundField HeaderText="IP Address" DataField="usersystem" />
                        <asp:BoundField HeaderText="BidType" DataField="bidStatus" />
                        <asp:BoundField HeaderText="BidType"  DataField="userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="BidType"  DataField="EventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />

                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" runat="server" id="printbtn" visible="false" style="float:right;">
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
                    var ii = document.getElementById("<%=ddlevent.ClientID%>");
                    if(ii.value=="0")
					{
                        alert( "Select event");
                        return false;
						
					}
                }
				</script>
</asp:Content>



