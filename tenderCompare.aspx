<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="tenderCompare.aspx.cs" Inherits="tenderCompare" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>
        .left-div {
            width: 48.5%;
            float: left;
        }
        .right-div {
            width: 48.5%;
            float: right;
        }
    </style>
    <div class="box">
        <div class="title">
            <h5>Bid & Auction Result Compare</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="col-md-6">
                        <div class="label col-md-2" style="left:0;">
                            <label>Select Event</label>
                        </div>
                        <div class="select col-md-8">
                            <asp:DropDownList ID="ddlevent" runat="server"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="label col-md-2" style="left:0;">
                            <label>Select Auction</label>
                        </div>
                        <div class="select col-md-8">
                            <asp:DropDownList ID="ddlTender" runat="server"></asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="field row">
                    <div class="col-md-6"></div>
                    <div class="col-md-6">
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Find" OnClick="btnfind_Click" />
                    </div>
                </div>
            </div>
      
            <div class="table" style="overflow-x:scroll;">
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:TemplateField HeaderText = "SRN" >
                            <ItemTemplate>
                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Lot" DataField="lot" />
                        <asp:BoundField HeaderText="Auction No" DataField="EventNo" />
                        <asp:BoundField HeaderText="Lot No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="SubEvent Name" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Highest Bid in E-Auction" DataField="AAmount" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField HeaderText="Highest Bidder Name(E-Auction)" DataField="AOrganisationName" />
                        <asp:BoundField HeaderText="H1 Buyer" DataField="AUserName" />
                        <asp:BoundField HeaderText="Last Bid Time" DataField="ALastBidTime"  ItemStyle-HorizontalAlign="Right"/>
                        <asp:BoundField HeaderText="Highest Bid in E- Auction" DataField="TAmount" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField HeaderText="Highest Bidder Name(E-Auction)" DataField="TOrganisationName" />
                        <asp:BoundField HeaderText="H1 Buyer" DataField="TUserName" />
                        <asp:BoundField HeaderText="Last Bid Time" DataField="TLastBidTime"  ItemStyle-HorizontalAlign="Right"/>
                        <asp:BoundField HeaderText="Winner" DataField="wUserName" />
                        <asp:BoundField HeaderText="Highest Bid for Approval" DataField="wAmount" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField HeaderText="IP Address" DataField="ActiveUser"  ItemStyle-HorizontalAlign="Right"/>
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>
                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClick="btnexcel_Click"><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                    <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClick="btnpdf_Click"><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>

</asp:Content>

