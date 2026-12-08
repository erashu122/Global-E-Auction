<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="addsddetails.aspx.cs" Inherits="addsddetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <style>
      div.form div.fields div.field {
          height: auto;
      }
          div.form div.fields div.field div.label {
              left: unset;
          } 
          div.form div.fields div.field div.label span {
                  display: contents;
              }
  </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <div class="box">
        <div class="title" id="tabs">
            <h5>Add SD Details</h5>
            <ul class="links">
		        <li><a href="javascript:void(0);" onclick="settab1();">New </a></li>
		        <li><a href="javascript:void(0);" onclick="settab2();">View All</a></li>
	        </ul>
        </div>
        <div class="form " id="tab1">
            <div class="fields row">
                <div class=" col-md-7">
                    <div class="field row">
                        <div class="label col-md-3">
                             <asp:HiddenField ID="HiddenField1" runat="server" />
 <asp:HiddenField ID="HiddenField2" runat="server" />
                            <label for="input">Event Name:<span style="color: Red;">*</span></label>
                        </div>
                        <div class="select col-md-8">
                            <asp:DropDownList ID="ddlEvent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlEvent" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                                       <div class="field row">
                       <div class="label col-md-3">
                           <label for="input">Sub Event Name:<span style="color: Red;">*</span></label>
                       </div>
                       <div class="select col-md-8">
                           <asp:DropDownList ID="dpdsubevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dpdsubevent_SelectedIndexChanged"></asp:DropDownList>
                           <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="dpdsubevent" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                       </div>
                   </div>
                                        <div class="field row">
    <div class="label col-md-3">
        <label for="input">Submitted By:<span style="color: Red;">*</span></label>
    </div>
    <div class="select col-md-8">
        <asp:DropDownList ID="dpduser" runat="server" AutoPostBack="true" ></asp:DropDownList>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="dpduser" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
    </div>
</div>

                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Bank Name:<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtBankName" runat="server" class="medium" maxlength="100" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtBankName" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                                          <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" Display="Dynamic" 
ErrorMessage="Input Valid Bank Name" ValidationGroup="submit"  ValidationExpression="^[A-Za-z\s&.,'-]{1,100}$"
ControlToValidate="txtBankName"></asp:RegularExpressionValidator>

                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Account Holder<br />
                                Name<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtAccountName" runat="server" class="medium" maxlength="200" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator18" ValidationGroup="submit" runat="server" ControlToValidate="txtAccountName"  ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                                          <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" Display="Dynamic" 
ErrorMessage="Input Valid Account Holder Name" ValidationGroup="submit"  ValidationExpression="^[A-Za-z\s.'-]{1,50}$"
ControlToValidate="txtAccountName"></asp:RegularExpressionValidator>

                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Transaction Date<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtTxtDate" runat="server" class="newrangedate" maxlength="100" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate="txtTxtDate" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Payment Method<span style="color: Red;">*</span></label>
                        </div>
                        <div class="select col-md-8">
                            <asp:DropDownList ID="ddlPayMethod" runat="server">
                                <asp:ListItem Value="0">Select</asp:ListItem>
                                <asp:ListItem Value="NEFT">NEFT</asp:ListItem>
                                <asp:ListItem Value="RTGS">RTGS</asp:ListItem>
                                <asp:ListItem Value="IMPS">IMPS</asp:ListItem>
                                <asp:ListItem Value="Draft">Demand Draft  </asp:ListItem>
                                <asp:ListItem Value="Cheque">Cheque</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate="ddlPayMethod" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Transaction ID<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtTransactionID" runat="server" class="medium" maxlength="100" />
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtTransactionID" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Deposited Amount<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtDepositedAmt" runat="server" pattern="[0-9]+([\.,][0-9]+)?" class="medium" title="please input numeric value" maxlength="20"/>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtDepositedAmt" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input-large">Screenshot<br />
                                Transaction Photo</label>
                        </div>
                        <div class="input col-md-8">
                            <asp:FileUpload ID="flCheque" runat="server" accept=".jpg,.png,.jpeg,.bmp" style="width:auto !important;"/>
                            <asp:LinkButton ID="lnkCheque" Style="margin: 3px 0px 0px 260px; padding: 5px 4px; background: #336699; color: White;" runat="server" Text="Upload" OnClick="LinkButton2_Click" ValidationGroup="XYZ1"></asp:LinkButton>
                            <asp:LinkButton ID="lnkChequeRemove" Style="margin: 3px 0px; padding: 5px 4px; background: #336699; color: White;" runat="server" Text="Remove" OnClick="lnkCheque_Click"></asp:LinkButton>
                            <br /><asp:Label ID="lblcheque" runat="server" Style="margin-left: 105px;"></asp:Label>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Remarks</label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtRemarks" runat="server" class="medium" maxlength="200" />
                        
                        </div>
                    </div>
                    <asp:Label ID="lblEventID" runat="server"></asp:Label>
                    <div class="buttons">
                        <asp:Button ID="btnSubmit" runat="server" ValidationGroup="submit" OnClientClick="return validdata();" OnClick="btnSubmit_Click" UseSubmitBehavior="true" Text="Submit SD" />
                        <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click" />
                    </div>
                    <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>
                </div>
                <div style="border: 2px solid #336699; " class="col-md-5">
                    <div class="title" id="Div1">
                        <asp:Image ID="imgCheque" runat="server" Width="100%" />
                    </div>
                </div>
            </div>
        </div>
        <div id="tab2" runat="Server">
                <div class="fields" id="Div2" runat="server" style="display:block;">
                    <div class="field  field-first" hidden>
                        <div class="label">
                            <label for="input-small">Search</label>
                        </div>
                        <div class="input">
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="large"></asp:TextBox>
                        </div>
                        <div class="button">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                        </div>
                    </div>

                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging" >
                        <Columns>
                            <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Modify"/>
                            <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                            <asp:BoundField HeaderText="event No" DataField="EventID" />
                            <asp:BoundField HeaderText="event Name" DataField="EventName" />
                            <asp:BoundField HeaderText="Item Name" DataField="SubEventName" />
                            <asp:BoundField HeaderText="Org Name" DataField="username" />
                            
                            <asp:BoundField HeaderText="Bank Name" DataField="BankName" />
                            <asp:BoundField HeaderText="AccountHolder" DataField="AccountHolderName" />
                            <asp:BoundField HeaderText="TransactionDate" DataField="TransactionDate" />
                            <asp:BoundField HeaderText="Transaction ID" DataField="TransactionID" />
                            <asp:BoundField HeaderText="Pay Method" DataField="DepositMethod" />
                            <asp:BoundField HeaderText="Amount" DataField="AmountDeposit" />
                            <asp:TemplateField HeaderText="Status">
    <ItemTemplate>
        <%# Convert.ToInt32(Eval("status")) == 0 ? "Pending" :
            Convert.ToInt32(Eval("status")) == 1 ? "Approved" :
            Convert.ToInt32(Eval("status")) == 2 ? "Reject" : "Pending" %>
    </ItemTemplate>
</asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
    <ItemTemplate>
        <asp:LinkButton 
            ID="btnDelete" 
            runat="server"
            CommandName="Remove"
            CssClass="btn btn-danger btn-sm"
            Visible='<%# Convert.ToInt32(Eval("status")) != 1 %>'>
            <i class="fa fa-trash"></i>
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>
                        </Columns>
                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                </div>
            </div>
        
    </div>
</asp:Content>

