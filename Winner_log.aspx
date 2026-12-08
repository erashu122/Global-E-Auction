<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="Winner_log.aspx.cs" Inherits="Winner_log" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>Bid Results</h5>
                                <ul class="links">
    <li><a href="index-invi.aspx" target="_self">Back</a></li>
</ul>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field">
                    <div class="label">
                        <label>Select Event</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>&nbsp;<asp:CheckBox ID="chkLandscape" runat="server" Text="Print on Landscappe" />
                    </div>
                    <asp:Button ID="btnfind" runat="server" class="btn-Primary" OnClientClick="return emailvalid()" Text="Find" OnClick="btnfind_Click" />
                </div>
            </div>
            <div>
                <asp:Label ID="lblmsg" runat="server" Text="You are not the Highest Bidder in Any of the LOTS of this Auction."></asp:Label>

                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false" OnRowCommand="gvdocument_RowCommand"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:BoundField HeaderText="SL NO" DataField="EventId" />
                        <%--<asp:BoundField HeaderText="Auction No" DataField="EventNo" />--%>
                        <asp:BoundField HeaderText="Auction No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Items" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
                        <asp:BoundField HeaderText="UOM" DataField="unit" />
                        <asp:BoundField HeaderText="Start Bid/Unit (Rs.)" DataField="StartAmt" />
                        <asp:BoundField HeaderText="Highest Bid (Rs.)" DataField="Amount" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField HeaderText="Company" DataField="OrgName" />
                        <asp:BoundField HeaderText="Contact No" DataField="MobileNo" />
                        <asp:BoundField HeaderText="Email ID" DataField="UserName" />
                        <asp:BoundField HeaderText="IP Address" DataField="UserSystem" ItemStyle-HorizontalAlign="Right" />
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server"
                                    Text='<%# Eval("BidStatus") %>' />

                                
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status Confirmation">
    <ItemTemplate>

        <!-- Approved -->
       <asp:Label ID="lblApproved" runat="server"
    Text="Approved By BHEL"
    CssClass="text-success fw-bold"
    Visible='<%# Eval("status") != null && Eval("status").ToString() == "True" %>'>
</asp:Label>

<asp:Label ID="lblRejected" runat="server"
    Text="Rejected By BHEL"
    CssClass="text-danger fw-bold"
    Visible='<%# Eval("status") != null && Eval("status").ToString() == "False" %>'>
</asp:Label>

        <!-- Approve -->
        <asp:Button ID="btnConfirm" runat="server"
            Text="Approve"
            CssClass="btn btn-primary btn-sm m-1"
            CommandName="Send"
            CommandArgument='<%# Eval("SubEventID") %>'
            CausesValidation="false"
            OnClientClick="return ConfirmSend(true);"
            Visible='<%# Eval("status") == null %>' />

        <!-- Reject -->
        <asp:Button ID="Button1" runat="server"
            Text="Reject"
            CssClass="btn btn-danger btn-sm"
            CommandName="Reject"
            CommandArgument='<%# Eval("SubEventID") %>'
            CausesValidation="false"
            OnClientClick="return ConfirmSend(false);"
            Visible='<%# Eval("status") == null  %>' />

    </ItemTemplate>
</asp:TemplateField>
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>

            </div>
            <div class="field" runat="server" id="printbtn" visible="false" style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>

                    <asp:LinkButton ID="btnexcel" runat="server" title="Print in Excel" OnClientClick="return emailvalid()" OnClick="btnexcel_Click"><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                    <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClientClick="return emailvalid()" OnClick="btnpdf_Click"><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hfConfirm" runat="server" Value="0" />
    <script>

        function emailvalid() {
            var ii = document.getElementById("<%=ddlevent.ClientID%>");
            if (ii.value == "0") {
                alert("Select select event");
                return false;

            }
        }
        function ConfirmSend(status) {
            var sts = status ? "approve" : "reject";
            if (confirm("Are you sure you want to " + sts + " this lot?")) {
                document.getElementById("<%=hfConfirm.ClientID%>").value = "1";
            return true;
        }
        else {
                document.getElementById("<%=hfConfirm.ClientID%>").value = "0";
                return false;
            }
        }
    </script>
</asp:Content>



