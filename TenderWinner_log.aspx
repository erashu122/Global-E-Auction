<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="TenderWinner_log.aspx.cs" Inherits="TenderWinner_log" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script>
        function intowhole(a) {
           /// alert(a);
            a = parseFloat(a)
            var num = a - Math.round(a);
           // alert(num);
            var d = a;
            var i = 0;
            while (num != 0) {
                a *= 10;
                i++;
                num = a - Math.trunc(a);
            }
            //alert((i == 0 ? 1 : i));
        }
        intowhole("1.252");
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Auction Results</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field">
                    <div class="label">
                        <label>Select Event</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Find" OnClientClick="return emailvalid()" OnClick="btnfind_Click" />
                </div>
            </div>
            <div>
                <asp:Label ID="lblmsg" runat="server" Text="You are not the Highest Bidder in Any of the LOTS of this Auction."></asp:Label>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:BoundField HeaderText="#" DataField="EventId" />
                        <asp:BoundField HeaderText="Auction No" DataField="EventNo" Visible="false" />
                        <asp:BoundField HeaderText="Auction No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Items Name" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
                        <asp:BoundField HeaderText="Winning Bid" DataField="Amount" />
                        <%--<asp:BoundField HeaderText="Specifications" DataField="Specifications" />--%>
                        <asp:BoundField HeaderText="Email ID" DataField="UserName" />
                        <asp:BoundField HeaderText="Company Name" DataField="OrgName" visible="true"/>
                        <asp:BoundField HeaderText="Time" DataField="QuoteTime" />
                        <asp:BoundField HeaderText="IP Address" DataField="Usersystem"  ItemStyle-HorizontalAlign="Right"/>
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>

            </div>
            <div class="field" runat="server" id="printbtn" visible="false"  style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>

                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClientClick="return emailvalid()" OnClick="btnexcel_Click"><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClientClick="return emailvalid()" OnClick="btnpdf_Click"><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
<script>
	function emailvalid() {
                    var ii = document.getElementById("<%=ddlevent.ClientID%>");
                    if(ii.value=="0")
					{
                        alert( "Select select event");
                        return false;
						
					}
                }
				</script>
</asp:Content>



