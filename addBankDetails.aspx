<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="addBankDetails.aspx.cs" Inherits="addEmails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Add Bank Details</h5>
        </div>

        <div class="form row">
            <div class="fields col-md-7" id="tab1">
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
                        <label for="input">Account No<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                         <input type="text" id="txtAccountNo" runat="server"  class="medium" maxlength="20" pattern="[0-9\/]*" title="Please input numeric value" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate="txtAccountNo" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input">IFSC Code<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtIFSC" runat="server" class="medium" maxlength="20"  />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate="txtIFSC" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                     <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" Display="Dynamic" 
     ErrorMessage="Input Valid IFSC code" ValidationGroup="submit"  ValidationExpression="^[A-Z]{4}0[A-Z0-9]{6}$"
     ControlToValidate="txtIFSC"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row ">
                    <div class="label col-md-3">
                        <label for="input">Account Holder<br />
                            Name<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtAccountName" runat="server" class="medium" maxlength="200" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate="txtAccountName" ValidationGroup="submit"  ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                   <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" Display="Dynamic" 
ErrorMessage="Input Valid Account Holder Name" ValidationGroup="submit"  ValidationExpression="^[A-Za-z\s.'-]{1,50}$"
ControlToValidate="txtAccountName"></asp:RegularExpressionValidator>

                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-large">Upload&nbsp;Cancelled<br />
                            Cheque Photo</label>
                    </div>
                    <div class="input col-md-8">
                        <asp:FileUpload ID="flCheque" runat="server" />
                        <asp:LinkButton ID="lnkCheque"
                            Style="margin: 3px 0px 0px 40px; padding: 8px 9px; background: #336699; position: absolute; color: White;"
                            runat="server" Text="Upload" UseSubmitBehavior="true" OnClick="LinkButton2_Click" ValidationGroup="XYZ1"></asp:LinkButton>
                        <asp:Label ID="lblcheque" runat="server" Style="margin-left: 105px;" >cheque photo</asp:Label>
                        <asp:LinkButton ID="lnkChequeRemove" Style="margin: 3px 0px 0px 0px; padding: 8px 9px; background: #336699; position: absolute; color: White;" runat="server" Text="Remove" OnClick="lnkCheque_Click"></asp:LinkButton>
                        <br /><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ValidationGroup="XYZ1" ErrorMessage="Field is Empty" ControlToValidate="flCheque" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="buttons">
                    <asp:Button ID="btnSubmit" runat="server" UseSubmitBehavior="true" ValidationGroup="submit" Text="Submit" OnClick="btnSubmit_Click" />
                    <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click" />
                </div>
                <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>

            </div>
            <div style="border: 2px solid #336699; padding:0px;" class="col-md-5">
                <div class="title" id="Div1">
                    <asp:Image ID="imgCheque" runat="server" Width="100%" />
                </div>

            </div>
        </div>

    </div>

    <script>
        settab1();
        function settab1() {
            tab1.style.display = "block";
            tab2.style.display = "none";
        }
        function settab2() {
            tab1.style.display = "none";
            tab2.style.display = "block";
        }
    </script>
</asp:Content>



