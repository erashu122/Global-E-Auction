<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="QuoteSequence.aspx.cs" EnableEventValidation="false" Inherits="QuoteSequence" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Quote Sequence</h5>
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
                    <div class="select col-md-4">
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
                            <asp:ListItem Value="Amount" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="SubEventName" Text="Sub Event"></asp:ListItem>
                            <asp:ListItem Value="UserName" Text="User"></asp:ListItem>
                            <asp:ListItem Value="BidDate" Text="Date"></asp:ListItem>
                            <asp:ListItem Value="Amount" Text="Amount"></asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="select col-md-4" >
                        <asp:DropDownList ID="ddorderby" runat="server">
                            <asp:ListItem Text="Sort Order" Value="Asc"></asp:ListItem>
                            <asp:ListItem Text="Ascending" Value="Asc"></asp:ListItem>
                            <asp:ListItem Text="Descending" Value="Desc"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label><asp:CheckBox ID="chkDate" runat="server" Text="For Date"/></label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtDate" runat="server" style="float:none;" CssClass="newdate" ReadOnly></asp:TextBox>
                        &nbsp;
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Find" OnClientClick="return emailvalid()"  OnClick="btnfind_Click" />
                    </div>
                </div>
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false" OnRowCommand="gvdocument_RowCommand"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <asp:TemplateField HeaderText="Lot No">
                            <ItemTemplate><%# Container.DataItemIndex+1 %></ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField HeaderText="Auction" DataField="EventName" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>--%>
                        <asp:BoundField HeaderText="Auction No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Item" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Amount" DataField="Amount" />
                        <asp:BoundField HeaderText="Specifications" DataField="Specifications" Visible="false"/>
                        <asp:BoundField HeaderText="Company" />
                        <asp:BoundField HeaderText="Email ID" />
                        <asp:BoundField HeaderText="Date & Time" DataField="QuoteDateTime" />                        
                        <asp:BoundField HeaderText="IP Address" DataField="usersystem" />
                        <asp:BoundField HeaderText="BidType" DataField="" Visible="false"  />
                        <asp:BoundField HeaderText="BidType"  DataField="userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="BidType"  DataField="EventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:TemplateField HeaderText="Delete" Visible="false">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkRemove" CommandArgument='<%# Eval("ID") %>' 
                                    OnClientClick="return confirm('Once you delete a bid, it will not recover after deletion. Are Your Sure you want to delete this bid?');" 
                                    runat="server" CommandName="Remove" Text="<i class='fa fa-trash'></i>"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField> 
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
            var kk = document.getElementById("<%=ddlevent.ClientID%>");
                    if(kk.value=="0")
					{
                        alert( "please select Event ");
                        return false;
						
                    }
					}</script>
    <script>
        $(".newdate").datepicker({
            showOn: 'both',
            buttonImage: 'resources/images/ui/calendar.png',
            buttonImageOnly: true,
            dateFormat: "dd-M-yy"
        });
    </script>
</asp:Content>

