<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="AcceptEMDDetails.aspx.cs" ClientIDMode="Static" Inherits="AcceptEMDDetails" %>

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
                        <asp:Button ID="btnSubmit" runat="server" ValidationGroup="submit" OnClientClick="validdata();return false;" UseSubmitBehavior="true" Text="Submit EMD" />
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
                            <asp:BoundField HeaderText="event Name" DataField="EventName" />
                            <asp:BoundField HeaderText="Bank Name" DataField="BankName" />
                            <asp:BoundField HeaderText="AccountHolder" DataField="AccountHolderName" />
                            <asp:BoundField HeaderText="TransactionDate" DataField="TransactionDate" />
                            <asp:BoundField HeaderText="Transaction ID" DataField="TransactionID" />
                            <asp:BoundField HeaderText="Pay Method" DataField="DepositMethod" />
                            <asp:BoundField HeaderText="Amount" DataField="AmountDeposit" />
                            <asp:ButtonField HeaderText="Delete" Text="<i class='fa fa-trash'></i>" CommandName = "Remove"/>
                        </Columns>
                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                </div>
            </div>
        
    </div>
    <div id="showusers" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
    <div class="modal-dialog" role="document">
        <div class="modal-content">
            <div class="modal-header" style="background-color: #00ffff;">
                <h5 class="modal-title" style="font-size:15px;line-height:1.5;text-transform:capitalize">For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank"  rel="noopener noreferrer">Browser Signing solution</a> and open it for now.</h5>
               
            </div>
            <div class="modal-body">
                <div class="col-md-12 text-center">
                    <a id="lButton1" href="javascript:void(0);" class="btn sunny btn-primary" onclick="return getData();">Get DSC</a>
                    <div id="showdc" style="display:none;font-size:15px;line-height:1.5;text-transform:capitalize">
                        <h5>Name:- <span id="Aname"></span></h5>
                        <h5>Expire Date:- <span id="expdt"></span></h5>
                    </div>
                </div>
                <div class="col-md-12 text-center">
                    <asp:Button ID="Button2" CssClass="btn btn-success" runat="server" Text="Submit EMD" Style="display: none" OnClick="btnSubmit_Click" />

                </div>
            </div>
        </div>
    </div>
</div>
    <script>
        $(".newrangedate").datepicker({
            showOn: 'both',
            buttonImage: 'resources/images/ui/calendar.png',
            buttonImageOnly: true,
            dateFormat: "dd-M-yy",
            maxDate:new Date()
        });
        settab1();
        function settab1() {
            tab1.style.display = "block";
            tab2.style.display = "none";
        }
        function settab2() {
            tab1.style.display = "none";
            tab2.style.display = "block";
        }
   
         async function getdscdata(token) {

             var settings = {
                 "url": "http://127.0.0.1:1620",
                 "method": "POST",
                 "timeout": 0,
                 "headers": {
                     "Content-Type": "application/json"
                 },
                 "data": JSON.stringify({
                     "request": {
                         "command": "pkiNetworkCertAuth",
                         "ts": "",
                         "txn": "",
                         "token": token,
                         "certificate": {
                             "attribute": [
                                 "AP=1",
                                 "CN=",
                                 "SN=",
                                 "TC=SG"
                             ]
                         }
                     }
                 }),
             };

             try {
                 let response = await $.ajax(settings);
                 console.log("AJAX Response:", response);
                 document.getElementById("<%=HiddenField2.ClientID%>").value = response.response.data;
                 readDSC1(response.response.data);
                 $('.sunny').hide();// Returning the response to be used later
             } catch (error) {
                 console.error("AJAX Error:", error);
                 $('.sunny').text('Get DSC');
                 $('.sunny').removeClass('disabled');
                 $("#showdc").hide();

                 alert("DSC Not Found. please make sure that Browser Signing Solution is running in background.");

             }
         }
         function getData() {


             $('.sunny').text('Please wait........');
             $('.sunny').addClass('disabled');
             $.ajax({
                 url: "/index.aspx/GetdscToken",
                 type: "Post",
                 contentType: "application/json; charset=utf-8",
                 beforeSend: function (xhr) {
                     xhr.setRequestHeader("X-CSRF-Token", '<%=Session["CSRFToken"]%>');
                 },
                 success: function (data) {
                     if (data.d == "Invalid Request") {
                         alert(data.d);
                     }
                     else {
                         getdscdata(data.d);
                     }
                 },
                 error: function (xhr, status, error) {
                     alert('Token Expired. Please try Again');

                 }
             });
         }
     async function readDSC1(data) {
         $.ajax({
             url: "/index.aspx/ReadDSC",
             type: "Post",
             "data": '{base64String: "' + data + '" }',
             contentType: "application/json; charset=utf-8",
             beforeSend: function (xhr) {
                 xhr.setRequestHeader("X-CSRF-Token", '<%=Session["CSRFToken"]%>');
             },
             success: function (data) {
                 $("#Aname").text(data.d.MyString);
                 $("#expdt").text(data.d.expiredate);

                 $("#showdc").show();
                 document.getElementById('<%= Button2.ClientID %>').style.display = 'block';
                 $('.sunny').text('Get DSC');
                 $('.sunny').removeClass('disabled');
             },
             error: function (xhr, status, error) {
                 $('.sunny').text('Get DSC');
                 $('.sunny').removeClass('disabled');
                 $("#showdc").hide();
                 alert("Not Found");
                 window.location.reload();

             }
         });
         }
        function validdata() {
            var isValid = Page_ClientValidate('submit');
            if (!isValid) {

                return false;

            }
            $('#showusers').modal('show');
        }
    </script>
</asp:Content>



