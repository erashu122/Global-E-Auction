<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="viewEMDSubmit.aspx.cs" EnableEventValidation="false" Inherits="viewEMDSubmit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>EMD Submit Report</h5>
        </div>
        <div class="form">
            <asp:MultiView ID="MV1" runat="server" ActiveViewIndex="0">
                <asp:View ID="view1" runat="server">
                    <div class="fields">
                        <div class="field">
                            <div class="label">
                                <label>Select Event</label>
                            </div>
                            <div class="select">
                                <asp:DropDownList ID="ddlevent" runat="server"></asp:DropDownList>
                            </div>
                            <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Find" OnClientClick="return emailvalid()"  OnClick="btnfind_Click" />
                        </div>
                    </div>
                    <div>
                        <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                            OnRowCommand= "gvdocument_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                            <Columns>
                                <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                                <asp:TemplateField HeaderText = "SRN" >
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                <asp:BoundField HeaderText="Submit By" DataField="UserName" />
                                <asp:BoundField HeaderText="Email ID" DataField="Email" />
                                <asp:BoundField HeaderText="TXN ID" DataField="TransactionID" />
                                <%--<asp:ButtonField ButtonType="Link" Text="Print Details" HeaderText="Action" CommandName="Print" />--%>
                                <asp:BoundField HeaderText="#" DataField="Userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                                <asp:BoundField HeaderText="#" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                                <asp:BoundField HeaderText="TXN Date" DataField="TransactionDate" />
                                <asp:BoundField HeaderText="Deposit AMT" DataField="AmountDeposit" />
                                <asp:BoundField HeaderText="Pay Mode" DataField="DepositMethod" />
                                <asp:BoundField HeaderText="Bank" DataField="BankName" />
                                <asp:ButtonField ButtonType="Link" Text="Show Details" HeaderText="Action" CommandName="Show" />
                            </Columns>
                            <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                        </asp:GridView>

                    </div>
                    <br /><br />
                    <div class="field" runat="server" id="printbtn" visible="false" style="float: right;">
                        <div class="label">
                            <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>

                            <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClientClick="return emailvalid()" OnClick="btnexcel_Click"><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                            &nbsp;
                                <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClientClick="return emailvalid()" OnClick="btnpdf_Click"><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="view2" runat="server">
                    <div class="fields">
                        <div class="field">
                            <div class="lable">
                                <label for="input">Bank Name:<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtBankName" disabled="disabled" runat="server" class="medium" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtBankName" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">Account Holder<br />
                                    Name<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtAccountName" disabled="disabled" runat="server" class="medium" value="India" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate="txtAccountName" InitialValue="Select" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">Transaction Date<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtTxtDate" disabled="disabled" runat="server" class="date" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate="txtTxtDate" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">Payment Method<span style="color: Red;">*</span></label>
                            </div>
                            <div class="select">
                                <asp:DropDownList ID="ddlPayMethod" runat="server" Enabled="false">
                                    <asp:ListItem>Select</asp:ListItem>
                                    <asp:ListItem>NEFT</asp:ListItem>
                                    <asp:ListItem>RTGS</asp:ListItem>
                                    <asp:ListItem>IMPS</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate="ddlPayMethod" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">Transaction ID<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtTransactionID" runat="server" disabled="disabled" class="medium" />
                                <!--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtTransactionID" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>-->
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">Deposited Amount<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtDepositedAmt" runat="server" disabled="disabled" class="medium" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtDepositedAmt" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field">
                            <div class="label">
                                <label for="input-large">Screenshot<br />
                                    Transaction Photo</label>
                            </div>
                            <div class="input" style="margin-left: 350px;">
                                <asp:Image ID="lblcheque" class="img-thumbnail" runat="server" Style="margin-left: 100px;" />
                            </div>
                        </div>
                        <div class="field">
                            <div class="lable">
                                <label for="input">Remarks</label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtRemarks" runat="server" class="medium" />
                            </div>
                        </div>
                        <div class="buttons">
                            <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
                        </div>

                    </div>
                </asp:View>
            </asp:MultiView>
            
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







