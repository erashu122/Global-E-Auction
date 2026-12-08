<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="ClientHistory.aspx.cs" Inherits="ClientHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Client Wise History of Auction</h5>
        </div>
        <div class="form">
            <div class="fields">
                
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Company</label>
                    </div>
                    <div class="select col-md-3">                        
                        <asp:DropDownList ID="ddlCompany" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="select col-md-3">
                       Select Event: <asp:DropDownList ID="ddlevent" runat="server"></asp:DropDownList>
                    </div>
                </div>
               
                <div class="buttons">
                    <asp:Button ID="btnfind" runat="server" ForeColor="White" class="btn-Primary" Text="Find" OnClientClick="return emailvalid()"  OnClick="btnfind_Click" />
                </div>
                              
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false" OnRowCommand="gvdocument_RowCommand"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl. No">
                            <ItemTemplate><asp:Label ID="lblsl" runat="server"><%# Eval("SL") %></asp:Label></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Auction No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Items" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Quantity" DataField="Quantity"/>
                        <asp:BoundField HeaderText="Start Price (Rs.)" DataField="Price" />                        
                        <asp:BoundField HeaderText="Bid Summary (Rs.)" DataField="bidAmt" />
                        <asp:BoundField HeaderText="Date" DataField="bidDate" />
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



