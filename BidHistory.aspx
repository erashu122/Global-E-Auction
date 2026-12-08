<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="BidHistory.aspx.cs"  Inherits="BidHistory" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Bid History</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label><asp:CheckBox ID="chkDate" runat="server" Text="Date Range:" /> </label>
                    </div>
                    <div class="input col-md-3" >
                        <input id="txtFromDate" type="text" runat="server" class="newdate " readonly style="float:none;" />
                    </div>
                    <div class="input col-md-4">
                        <input id="txtToDate" type="text" runat="server" class="newdate " readonly style="float:none;" />
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Show" OnClick="btnfind_Click" />
                    </div>
                    
                </div>
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:TemplateField HeaderText="SL No">
                            <ItemTemplate>
                                <%# Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Event No" DataField="EventNo"/>
                        <asp:BoundField HeaderText="Auction Name" DataField="EventName"/>
                        <asp:BoundField HeaderText="Auction No" DataField="SubeventNo"/>
                        <asp:BoundField HeaderText="Item/ Destination" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Specifications" DataField="Specifications" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Mail ID"  />
                        <asp:BoundField HeaderText="Company Name" />
                        <asp:BoundField HeaderText="Amount" DataField="Amount" />
                        <asp:BoundField HeaderText="Date & Time" DataField="BidDateTime" />
                        <asp:BoundField HeaderText="IP Address" DataField="usersystem" />
                        <asp:BoundField HeaderText="BidType" DataField="bidStatus" />
                        <asp:BoundField HeaderText="BidType"  DataField="userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="BidType"  DataField="EventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <%# Eval("Delete").ToString()!="0"?"Deleted":"" %>
                            </ItemTemplate>
                        </asp:TemplateField> 
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" runat="server" id="printbtn" visible="false" style="float:right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i> <span style="font-size: 14px;">Print Data : </span></label>
                
                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClick="btnexcel_Click" ><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClick="btnpdf_Click" ><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
    <script>
$(".newdate").datepicker({
       showOn: 'both',
       buttonImage: 'resources/images/ui/calendar.png',
       buttonImageOnly: true,
    dateFormat: "dd-M-yy"
});
        
    </script>
</asp:Content>

