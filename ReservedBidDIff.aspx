<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="ReservedBidDIff.aspx.cs" Inherits="ReservedBidDIff" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>Reserved Bid Comparison</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field">
                    <div class="label">
                        <label>Select Event</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlevent" runat="server"></asp:DropDownList>
                         <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="submit" ControlToValidate="ddlevent" InitialValue="0" Display="Dynamic" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator></div>
                   
                    </div>
                    <asp:Button ID="btnfind" runat="server" ValidationGroup="submit" UseSubmitBehavior="true" class="btn-Primary" Text="Find" OnClick="btnfind_Click" />
                </div>
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:BoundField HeaderText="SL NO" DataField="EventId" />
                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                        <asp:BoundField HeaderText="Sub Event Name" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Inspector Name" DataField="UserName" />
                        <asp:BoundField HeaderText="Rank" />
                        <asp:BoundField HeaderText="Reserved Price"/>
                        <asp:BoundField HeaderText="Bid" DataField="Amount" />
                        <asp:BoundField HeaderText="Difference"/>
                        <asp:BoundField HeaderText="#" DataField="EventId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="#" DataField="SubEventId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="#" DataField="Userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>

            </div>
            <div class="field" runat="server" id="printbtn" visible="false" style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>

                   <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClientClick="return emailvalid()" OnClick="btnexcel_Click" ><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClientClick="return emailvalid()" OnClick="btnpdf_Click" ><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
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

