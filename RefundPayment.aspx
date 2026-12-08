<%@ Page Async="true" Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="RefundPayment.aspx.cs" Inherits="RefundPayment" %>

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
   
       
    <div class="box">

        <div class="title" id="tabs">
            <h5>EMD Refund</h5>
        </div>

        <!-- TAB HEADERS -->
        

        <div class="tab-content emd-tab-content">

            <!-- TAB 1 : SINGLE EMD PAYMENT -->
            <div class="tab-pane fade  active show">

                <div class="form">

                    <div class="fields row">

                        <div class="col-md-7">

                            <div class="field row">

                                <div class="label col-md-3">
                                    <label>Event Name:<span style="color:Red;">*</span></label>
                                </div>

                                <div class="select col-md-8">
                                    <asp:DropDownList ID="ddlEvent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged"></asp:DropDownList>
<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlEvent" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
       <br />           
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
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="ddlsubevent" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
   <br />
                                    Total EMD: <span runat="server" id="emdamount" style="color:red;font-weight:600"></span>
                                    

                                </div>

                            </div>

                                                              <div class="field row">
                   <div class="label col-md-3">
                       <label for="input">Party Name:<span style="color: Red;">*</span></label>
                   </div>
                   <div class="select col-md-8">
                       <asp:DropDownList ID="ddluser" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddluser_SelectedIndexChanged"></asp:DropDownList>
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddluser" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                   </div>
               </div>
                                   <div class="field row">
    <div class="label col-md-3">
        <label for="input">Transaction ID:<span style="color: Red;">*</span></label>
    </div>
    <div class="select col-md-8">
        <asp:DropDownList ID="ddlamount" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlamount_SelectedIndexChanged" ></asp:DropDownList>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlamount" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
    </div>
</div>   
                                   <div class="field row">
    <div class="label col-md-3">
        <label for="input">Transaction Amount:<span style="color: Red;">*</span></label>
    </div>
    <div class="select col-md-8">
        <input type="text"
    id="txtDepositedAmt"
    runat="server"
    pattern="[0-9]+([\.,][0-9]+)?"
    class="medium"
    value="0"
    title="Please input numeric value"
    maxlength="20" />
        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtDepositedAmt" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
    </div>
</div>   
                            <div class="buttons">
                               
                               <asp:Button ID="btnSubmit" runat="server" ValidationGroup="submit" UseSubmitBehavior="true" Text="Refund EMD" OnClick="btnSearch_Click" OnClientClick="return confirm('Are you sure you want to refund?');" />
              

                            </div>

                        </div>

                    </div>

                </div>
                <div class="fields">

    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false"  AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging" >
    <Columns>
        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
        <asp:BoundField HeaderText="event Name" DataField="EventName" />
        <asp:BoundField HeaderText="Subevent Name" DataField="SubEventName" />
        <asp:BoundField HeaderText="Order Id" DataField="OrderId" />
       
        <asp:BoundField HeaderText="Transaction ID" DataField="GatewayTransactionId" />

        <asp:BoundField HeaderText="Amount" DataField="Amount" />
                                    <asp:BoundField HeaderText="Status" DataField="PaymentStatus" />
         <asp:BoundField HeaderText="TransactionDate" DataField="CreatedOn" />
       </Columns>
    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
</asp:GridView>

</div>
            </div>

            
            </div>
        </div>
    <script>
        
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
           

        });
    </script>
</asp:Content>
