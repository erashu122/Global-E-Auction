<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="EMDPayment.aspx.cs" Inherits="EMDPayment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <style>
      div.form div.fields div.field {
    height: auto;
    overflow: visible !important;
}
      
/* Form layout */
div.form div.fields div.field {
    height: auto !important;
    overflow: visible !important;
}

div.form div.fields div.field div.label {
    left: unset;
}

/* Fix multiselect dropdown overlapping */
.emd-tab-content,
.emd-tab-content .tab-pane,
.emd-tab-content .form,
.emd-tab-content .fields,
.emd-tab-content .field,
.emd-tab-content .row,
.emd-tab-content .select {
    overflow: visible !important;
}

.emd-tab-content {
    position: relative !important;
    z-index: 10 !important;
}

#singleTab,
#bulkTab {
    position: relative !important;
    z-index: 20 !important;
}
.nav-tabs .nav-item.show .nav-link, .nav-tabs .nav-link.active{background:#babcb9f7!important;}
.multiselect-native-select {
    position: relative !important;
    z-index: 9999 !important;
}
.multiselect{
    border: 1px solid #000!important;
}
.multiselect-native-select .btn-group {
    position: relative !important;
    width: 100% !important;
}

.multiselect-container.dropdown-menu {
    position: absolute !important;
    top: 100% !important;
    left: 0 !important;
    width: 100% !important;
    max-height: 250px !important;
    overflow-y: auto !important;
    overflow-x: hidden !important;
    z-index: 99999 !important;
    transform: none !important;
}

div.form div.fields div.field div.label span {
    display: contents;
}

/* Tabs */
.emd-tabs {
    display: flex;
    gap: 5px;
    border-bottom: 2px solid #ddd;
    margin-bottom: 20px;
}

.emd-tabs .nav-link {
    cursor: pointer;
    font-size: 14px;
    font-weight: 600;
    color: #555;
    padding: 12px 22px;
    border: 1px solid #ddd;
    border-bottom: none;
    background: #f5f5f5;
}

.emd-tabs .nav-link.active {
    background: #fff;
    color: #007bff;
    border-top: 3px solid #007bff;
}

.emd-tab-content {
    padding: 15px 5px;
}

/* Prevent dropdown clipping */
.box,
.form,
.fields,
.field,
.field.row,
.select,
.row {
    overflow: visible !important;
}

.multiselect-native-select {
    position: relative !important;
    display: block !important;
    width: 100%;
}

.multiselect-native-select .btn-group {
    width: 100% !important;
}

.multiselect-native-select .multiselect {
    width: 100% !important;
    text-align: left;
    background: #fff;
    border: 1px solid #ced4da;
    font-size: 12px;
}

.multiselect-selected-text {
    font-size: 12px !important;
}

/* Dropdown options */
.multiselect-container.dropdown-menu {
    position: absolute !important;
    top: 100% !important;
    left: 0 !important;
    width: 100% !important;
    max-height: 250px !important;
    overflow-y: auto !important;
    overflow-x: hidden !important;
    z-index: 99999 !important;
    background: #fff !important;
    border: 1px solid #ccc;
}

.multiselect-container > li > a > label {
    padding: 5px 12px !important;
    font-size: 12px;
}

.multiselect-container input[type="checkbox"] {
    margin-right: 7px;
}

div.form div.fields div.field div.label {
    left: unset;
}

div.form div.fields div.field div.label span {
    display: contents;
}

/* Sub Event dropdown */
.multiselect-native-select {
    position: relative !important;
    display: block;
    z-index: 1050;
}
.multiselect-selected-text{
    font-size:12px !important;
}

.multiselect-native-select .btn-group {
    width: 100%;
}

.multiselect-native-select .multiselect {
    width: 100%;
    text-align: left;
}

.multiselect-container {
    position: absolute !important;
    z-index: 2000 !important;
    width: 100%;
    max-height: 250px;
    overflow-y: auto;
    overflow-x: hidden;
}

div.select {
    overflow: visible !important;
}
  </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-multiselect/0.9.13/css/bootstrap-multiselect.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-multiselect/0.9.13/js/bootstrap-multiselect.js"></script>
   
        <script src="https://checkout.razorpay.com/v1/checkout.js"></script>

<script>
    function openRazorpay() {

        var orderId = document.getElementById('<%= hfOrderId.ClientID %>').value;
                var amount = document.getElementById('<%= hfAmount.ClientID %>').value;

    var options = {
        "key": "<%= ConfigurationManager.AppSettings["RazorpayKeyId"] %>",
        "amount": amount,
        "currency": "INR",
        "name": "Global E-Auction",
        "description": "Payment",
        "order_id": orderId,
        "prefill": {
            name: customerName,
            email: customerEmail,
            contact: customerMobile
        },
        "handler": function (response) {

            var form = document.createElement("form");
            form.method = "POST";
            form.action = "PaymentReturn.aspx";

            var fields = {
                razorpay_payment_id: response.razorpay_payment_id,
                razorpay_order_id: response.razorpay_order_id,
                razorpay_signature: response.razorpay_signature
            };

            for (var key in fields) {
                var input = document.createElement("input");
                input.type = "hidden";
                input.name = key;
                input.value = fields[key];
                form.appendChild(input);
            }

            document.body.appendChild(form);
            form.submit();
        },

        "modal": {
            "ondismiss": function () {
                console.log("Payment window closed");
                __doPostBack('<%= ddlsubevent.UniqueID %>', '');
                }
            },

            "theme": {
                "color": "#009dcd"
            }
        };

        var razorpay = new Razorpay(options);

        razorpay.on('payment.failed', function (response) {
            alert(response.error.description);
        });

        razorpay.open();
    }
</script>
    <asp:HiddenField ID="hfActiveTab" runat="server" Value="#bulkTab" />

    <div class="box">

        <div class="title" id="tabs">
            <h5>EMD Payment</h5>
        </div>

        <!-- TAB HEADERS -->
        <ul class="nav nav-tabs emd-tabs" id="emdTabs">
             <li class="nav-item">
     <a class="nav-link active" data-toggle="tab" href="#bulkTab">
          EMD Payment Manual
     </a>
 </li>
            <li class="nav-item">
                <a class="nav-link " data-toggle="tab" href="#singleTab">
                     EMD Payment Online
                </a>
            </li>

           

        </ul>

        <div class="tab-content emd-tab-content">

            <!-- TAB 1 : SINGLE EMD PAYMENT -->
            <div class="tab-pane fade " id="singleTab">

                <div class="form" id="tab1">

                    <div class="fields row">

                        <div class="col-md-7">

                            <div class="field row">

                                <div class="label col-md-3">
                                    <label>Event Name:<span style="color:Red;">*</span></label>
                                </div>

                                <div class="select col-md-8">
                                    <asp:DropDownList ID="ddlEvent" runat="server"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged">
                                    </asp:DropDownList>
 <span runat="server" id="company" style="color:red;font-weight:600"></span>
                                   
                                   
                                </div>

                            </div>

                            <div class="field row">

                                <div class="label col-md-3">
                                    <label>Sub Event Name:<span style="color:Red;">*</span></label>
                                </div>

                                <div class="select col-md-8">

                                    <asp:ListBox ID="ddlsubevent" runat="server"
                                        SelectionMode="Multiple"
                                        AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlsubevent_SelectedIndexChanged">
                                    </asp:ListBox>

                                    

                                </div>

                            </div>

                            <div class="field row">

                                <div class="label col-md-3">
                                    <label>Amount:<span style="color:Red;">*</span></label>
                                </div>

                                <div class="input col-md-8">

                                    <input type="text"
                                        id="txtDepositedAmt"
                                        runat="server"
                                        pattern="[0-9]+([\.,][0-9]+)?"
                                        class="medium"
                                        value="0"
                                        title="Please input numeric value"
                                        maxlength="20" />

                                    
                                  

                                </div>

                            </div>

                            <div class="buttons">
                                <asp:HiddenField ID="hfOrderId" runat="server" />
                                <asp:HiddenField ID="hfAmount" runat="server" />
                                <asp:Button ID="btnSubmit"
                                    runat="server"
                                    
                                    Text="Submit EMD"
                                    OnClick="btnSearch_Click" />

                            </div>

                        </div>

                    </div>

                </div>
                <div class="fields">

    <asp:GridView ID="gvDetails"
        runat="server"
        AutoGenerateColumns="false"
        AllowPaging="true"
        PageSize="15"
        PagerSettings-PageButtonCount="5"
        OnPageIndexChanging="gvDetails_PageIndexChanging">

        <Columns>

            <asp:BoundField HeaderText="ID" DataField="ID"
                ItemStyle-CssClass="hide"
                HeaderStyle-CssClass="hide" />

            <asp:BoundField HeaderText="Event Name" DataField="EventName" />

            <asp:BoundField HeaderText="Subevent Name" DataField="SubEventName" />

            <asp:BoundField HeaderText="Order Id" DataField="OrderId" />

            <asp:BoundField HeaderText="Transaction ID" DataField="GatewayTransactionId" />

            <asp:BoundField HeaderText="Amount" DataField="Amount" />

            <asp:BoundField HeaderText="Status" DataField="PaymentStatus" />

            <asp:BoundField HeaderText="Transaction Date" DataField="CreatedOn" />

        </Columns>

        <PagerStyle BorderColor="White"
            BorderStyle="None"
            CssClass="pagination" />

    </asp:GridView>

</div>
            </div>


            <!-- TAB 2 : MULTIPLE EMD PAYMENT -->
            <div class="tab-pane fade show active" id="bulkTab">

                <div class="form">

                    <div class="fields row">

                                    <div class="fields row">
                <div class=" col-md-7">
                    <div class="field row">
                        <div class="label col-md-3">
                             <asp:HiddenField ID="HiddenField1" runat="server" />
 <asp:HiddenField ID="HiddenField2" runat="server" />
                            <label for="input">Event Name:<span style="color: Red;">*</span></label>
                        </div>
                        <div class="select col-md-8">
                            <asp:DropDownList ID="dpdevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="dpdevent_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="dpdevent" InitialValue="0" ValidationGroup="emdsubmit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Bank Name:<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtBankName" runat="server" class="medium" maxlength="100" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtBankName" ValidationGroup="emdsubmit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                                          <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" Display="Dynamic" 
ErrorMessage="Input Valid Bank Name" ValidationGroup="emdsubmit"  ValidationExpression="^[A-Za-z\s&.,'-]{1,100}$"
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
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator18" ValidationGroup="emdsubmit" runat="server" ControlToValidate="txtAccountName"  ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                                          <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" Display="Dynamic" 
ErrorMessage="Input Valid Account Holder Name" ValidationGroup="emdsubmit"  ValidationExpression="^[A-Za-z\s.'-]{1,50}$"
ControlToValidate="txtAccountName"></asp:RegularExpressionValidator>

                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Transaction Date<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtTxtDate" runat="server" class="newrangedate" maxlength="100" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate="txtTxtDate" ValidationGroup="emdsubmit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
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
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate="ddlPayMethod" InitialValue="0" ValidationGroup="emdsubmit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Transaction ID<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="txtTransactionID" runat="server" class="medium" maxlength="100" />
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtTransactionID" ValidationGroup="emdsubmit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label col-md-3">
                            <label for="input">Deposited Amount<span style="color: Red;">*</span></label>
                        </div>
                        <div class="input col-md-8">
                            <input type="text" id="Text1" runat="server" pattern="[0-9]+([\.,][0-9]+)?" class="medium" title="please input numeric value" maxlength="20"/>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="Text1" ValidationGroup="emdsubmit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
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
                        <asp:Button ID="Button1" runat="server" ValidationGroup="emdsubmit"  UseSubmitBehavior="true" Text="Submit EMD" OnClick="btnSubmit_Click" />
                        <asp:Button ID="Button2" runat="server" Text="Reset" OnClick="Button1_Click" />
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
                    <div class="fields">
   

    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" OnRowCommand="GridView1_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="GridView1_PageIndexChanging" >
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
            </div>
        </div>
    <script>
        $(".newrangedate").datepicker({
            showOn: 'both',
            buttonImage: 'resources/images/ui/calendar.png',
            buttonImageOnly: true,
            dateFormat: "dd-M-yy",
            maxDate: new Date()
        });
        $(document).ready(function () {

            // Initialize both multiselect dropdowns
            $('#<%= ddlsubevent.ClientID %>').multiselect({
                includeSelectAllOption: true,
                enableFiltering: true,
                maxHeight: 250,
                buttonWidth: '100%',
                dropUp: true,
                nonSelectedText: 'Select Sub Events'
            });

            // Remember active tab after postback
            var activeTab = $('#<%= hfActiveTab.ClientID %>').val();

            if (activeTab) {
                $('#emdTabs a[href="' + activeTab + '"]').tab('show');
            }

            // Save selected tab
            $('#emdTabs a').on('shown.bs.tab', function (e) {
                $('#<%= hfActiveTab.ClientID %>').val($(e.target).attr('href'));
    });

        });
    </script>
</asp:Content>




