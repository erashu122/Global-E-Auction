<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="EMDtransaction.aspx.cs" Inherits="EMDtransaction" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>EMD Transaction</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Auction</label>
                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true"></asp:DropDownList>
                    </div>
                    <div class="select col-md-4" style="margin: 0px;">
                        
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Show" OnClick="btnfind_Click" />
                    </div>
                    
                </div>
                
                
            </div>
            <div>
               
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false" OnRowCommand="gvdocument_RowCommand" >
                    <Columns>
                        <asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                      
                       
                        <asp:BoundField HeaderText="Event Detail" DataField="EventName" />
                        <asp:BoundField HeaderText="Sub Event Details" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Order Id" DataField="OrderId" />

 <asp:BoundField HeaderText="Transaction ID" DataField="GatewayTransactionId" />

 <asp:BoundField HeaderText="Amount" DataField="Amount" />
                             <asp:BoundField HeaderText="Status" DataField="PaymentStatus" />
                        <asp:BoundField HeaderText="Transaction Date" DataField="CreatedOn" />
                      <asp:TemplateField HeaderText="Status Confirmation"> 
    <ItemTemplate>

        <!-- Approved -->
       <asp:Label ID="lblApproved" runat="server"
    Text="SUCCESS"
    CssClass="text-success fw-bold"
    Visible='<%# Eval("PaymentStatus").ToString().ToUpper() == "CAPTURED" %>'>
</asp:Label>

<asp:Label ID="lblRejected" runat="server"
    Text="FAILED"
    CssClass="text-danger fw-bold"
    Visible='<%#  Eval("PaymentStatus").ToString().ToUpper() == "FAILED" %>'>
</asp:Label>

        <!-- Approve -->
        <asp:Button ID="btnConfirm" runat="server"
            Text="Approve"
            CssClass="btn btn-primary btn-sm m-1"
            CommandName="CAPTURED"
            CommandArgument='<%# Eval("id") %>'
            CausesValidation="false"
            OnClientClick="return ConfirmSend(true);"
            Visible='<%# Eval("PaymentStatus").ToString()== "" ||Eval("PaymentStatus").ToString()== "Pending" %>' />

        <!-- Reject -->
        <asp:Button ID="Button1" runat="server"
            Text="Reject"
            CssClass="btn btn-danger btn-sm"
            CommandName="FAILED"
            CommandArgument='<%# Eval("id") %>'
            CausesValidation="false"
            OnClientClick="return ConfirmSend(false);"
            Visible='<%# Eval("PaymentStatus").ToString()==""||Eval("PaymentStatus").ToString()== "Pending" %>' />

    </ItemTemplate>
</asp:TemplateField>
                        <asp:BoundField HeaderText="Refund ID" DataField="RefundTransactionId"  />

<asp:BoundField HeaderText="Refund Amount" DataField="RefundAmount" />
                            <asp:BoundField HeaderText="Refund Status" DataField="RefundStatus" />
                       <asp:BoundField HeaderText="Refund Date" DataField="RefundedOn" />
                                               
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            
        </div>
    </div>
   
     
   
</asp:Content>

