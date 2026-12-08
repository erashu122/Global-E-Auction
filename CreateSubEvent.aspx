<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="CreateSubEvent.aspx.cs" Inherits="CreateSubEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        /*.input, .select, .textarea, buttons {
            margin-left: 125px !important;
        }*/
        div.form div.fields div.field {
            height: auto;
        }

            div.form div.fields div.field div.label {
                left: unset;
            }
    </style>
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Manage Sub-Events</h5>
            <ul class="links" style="display: none;">
                <li><a href="javascript:void(0);" onclick="settab1();">New Sub Events</a></li>
            </ul>
        </div>

        <div class="form portal-split-form">
            <div class="fields" id="tab1">
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Event Name:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="select col-md-8">
                        <asp:DropDownList ID="ddlEvent" runat="server" CssClass="medium" AutoPostBack="true" OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged"></asp:DropDownList>
                   <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate="ddlEvent" InitialValue="0" ErrorMessage="Field Cant be Empty" ValidationGroup="SubEvent" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <asp:Label ID="lblEventType" runat="server" Text="" Visible="false"></asp:Label>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">
                            <asp:Label ID="lblSubEventName" runat="server">Sub Event / Destination:</asp:Label>
                            <span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtSubEvent"  name="input.medium" placeholder="Input subevent name" class="medium" runat="server" maxlength="200" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtSubEvent" ErrorMessage="Field Cant be Empty" ValidationGroup="SubEvent" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                                                                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ValidationGroup="SubEvent" Display="Dynamic"
ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-/()]+$"
ControlToValidate="txtSubEvent"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Location:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtlocation" name="input.medium"  placeholder="Input Location" class="medium" runat="server" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtlocation" ErrorMessage="Field Cant be Empty" ValidationGroup="SubEvent" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                                                                                                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ValidationGroup="SubEvent" Display="Dynamic"
ErrorMessage="Only letters, numbers, commas, and & are allowed." ValidationExpression="[A-Za-z0-9,& ]*"
ControlToValidate="txtlocation"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field  row ">
                    <div class="label col-md-2">
                        <label for="input-medium">Sub Event Type:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtSubType" name="input.medium" class="medium" placeholder="Input sun event type" runat="server" readonly />
                    </div>
                </div>
                <div class="field  row ">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">
                            <asp:Label ID="lblQty" runat="server">Quantity/Types of Trunk:</asp:Label><span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                         <asp:TextBox ID="txtQty" type="text" runat="server" placeholder="Input Quantity" class="medium" MaxLength="50"></asp:TextBox>
                       
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtQty" ErrorMessage="Field Cant be Empty" ValidationGroup="SubEvent" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                                                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ValidationGroup="Event" Display="Dynamic"
ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-/()]+$"
ControlToValidate="txtQty"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field  row ">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Unit:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtUnit" name="input.medium"  runat="server" placeholder="Input Unit Name" class="medium" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtUnit" ErrorMessage="Field Cant be Empty" ValidationGroup="SubEvent" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                                                                                                                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ValidationGroup="SubEvent" Display="Dynamic"
ErrorMessage="Only letters, numbers, commas, and & are allowed." ValidationExpression="[A-Za-z0-9,& ]*"
ControlToValidate="txtUnit"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field  row ">
                    <div class="label col-md-2">
                        <label for="input-medium">Rule:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtSubRule" name="input.medium" pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." placeholder="Input any rules" class="medium" runat="server" maxlength="100" />
                    </div>
                </div>
                <div class="field  row">
                    <div class="label col-md-2">
                        <label for="input-medium">Serial No:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtSerial" name="input.medium" runat="server" class="medium" readonly />
                    </div>
                </div>
                <div class="field  row ">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Start Value:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtStartVal" runat="server" placeholder="Input start price" name="input.medium" pattern="[0-9]+([\.,][0-9]+)?" class="medium" title="please input numeric value" maxlength="20" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtStartVal" ErrorMessage="Field Cant be Empty" ValidationGroup="SubEvent" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="field  row ">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">
                            <asp:Label ID="lblIncreDecre" runat="server">Increment/ Decrement:</asp:Label><span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtIncrement" runat="server" placeholder="Input Increment/ Decrement price" name="input.medium" pattern="[0-9]+([\.,][0-9]+)?" class="medium" title="please input numeric value" maxlength="20" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtIncrement" ErrorMessage="Field Cant be Empty" ValidationGroup="SubEvent" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                 <div class="field  row ">
     <div class="label col-md-2">
         <label for="input-medium" style="display: inline-flex">
             <asp:Label ID="Label2" runat="server">Event No:</asp:Label><span style="color: Red;">*</span></label>
     </div>
     <div class="input col-md-8">
         <input type="text" id="txteventnn" runat="server" placeholder="Input Event No" name="input.medium"  class="medium"  maxlength="20" />
         <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txteventnn" ErrorMessage="Field Cant be Empty" ValidationGroup="SubEvent" ForeColor="Red">
         </asp:RequiredFieldValidator>
     </div>
 </div>
                <div class="field  row ">
    <div class="label col-md-2">
        <label for="input-medium" style="display: inline-flex">
            <asp:Label ID="Label3" runat="server">L1 User Email:</asp:Label></label>
    </div>
    <div class="input col-md-8">
        <input type="text" id="txtusermail" runat="server" placeholder="Input L1 User Email" name="input.medium"  class="medium"  maxlength="70" />
      
    </div>
</div>
                <div class="field  row " runat="server" id="selectdecrement" visible="false">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Select Decrement Type:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <asp:DropDownList ID="selecttype" runat="server" class="medium" AutoPostBack="true" OnSelectedIndexChanged="selecttype_SelectedIndexChanged">
                            <asp:ListItem Value="0">Fixed Value</asp:ListItem>
                            <asp:ListItem Value="1">Continue Decrement</asp:ListItem>
                        </asp:DropDownList>

                    </div>
                </div>
                <div class="field  row " runat="server" id="selectfixedval" visible="false">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Fixed Value:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                         <asp:TextBox ID="txtfixed" type="number" runat="server" placeholder="Input min Amount" oninput="this.value = this.value.slice(0, 10)" class="small"></asp:TextBox>
                    </div>
                </div>
                <div class="field  row " runat="server" id="selectdecrementtime" visible="false">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">
                            <asp:Label ID="Label1" runat="server">Decrement Time (In Minutes) :<span style="color: Red;">*</span></asp:Label></label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtdecrtime" type="number" runat="server" placeholder="Input Decrement Time in minutes" oninput="this.value = this.value.slice(0, 10)" class="small"></asp:TextBox>

                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Event Starts On:</label>
                    </div>
                    <div class="input col-md-4">
                        <input type="text" id="txtDatestart" runat="server" name="input.date" class="date" readonly />

                    </div>
                    <div class="input  col-md-4" style="margin: 0px;">
                        <input type="text" id="txtTimeStart" runat="server" style="margin-left: 30px;" readonly />
                    </div>

                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Event Ends On:</label>
                    </div>
                    <div class="input col-md-4" style="min-height: 39px; min-width: 200px;">
                        <input type="text" id="txtDateEnd" runat="server" class="date" readonly />
                    </div>
                    <div class="input col-md-4" style="margin: 0px;">
                        <input type="text" id="txtTimeEnd" runat="server" style="margin-left: 30px;" readonly />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Details:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtDetails" class="large" pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." placeholder="Input details" runat="server" maxlength="250" />
                    </div>
                </div>
                <asp:Label ID="lblLotNo" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblEndTime" runat="server" Visible="false"></asp:Label>
                <div class="field row">
                    <div class="label label-textarea col-md-2">
                        <label for="textarea">Specification:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <textarea id="txtDescription" runat="server" name="textarea"  pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." placeholder="Input specification" cols="50" rows="5" class="editor" style="height: 100px;" maxlength="500"></textarea>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid">Upload Image:</label>
                    </div>
                    <div class="input col-md-8">
                        <asp:FileUpload ID="flImage" runat="server" />
                        <asp:Image ID="img" runat="server" Height="30px" accept=".png,.jpg,.jpeg" />
                    </div>
                </div>

                <div class="buttons">
                    <asp:Button ID="btnSubmit" runat="server" UseSubmitBehavior="true" Text="Submit" ValidationGroup="SubEvent" OnClientClick="return emailvalid(this)" OnClick="btnSubmit_Click" />
                    <asp:Button UseSubmitBehavior="true" ID="Button3" runat="server" Visible="false" OnClientClick="return emailvalid(this);" Text="Modify" OnClick="btnSubmit_Click" ValidationGroup="Event"/>
                    <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click" />

                </div>
                <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>
                <br />
                &nbsp;
            </div>
            <div class="portal-related-panel">
                <div class="title" id="Div1">
                    <h5>Associated Sub-Events</h5>
                </div>
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Select" />
                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:BoundField HeaderText="Sub Event  No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Sub Event" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Serial" DataField="SerialNo" />
                        <asp:ButtonField HeaderText="Delete" Text="<i class='fa fa-trash'></i>" CommandName="Remove" />
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
        </div>
        <div id="showusers" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
         <asp:HiddenField ID="HiddenField2" runat="server" />
     <div class="modal-dialog" role="document">
         <div class="modal-content">
             <div class="modal-header" style="background-color: #00ffff;">
                 <h5 class="modal-title" style="font-size:15px;line-height:1.5;text-transform:capitalize">For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank"  rel="noopener noreferrer">Browser Signing solution</a> and open it for now.</h5>
                
             </div>
             <div class="modal-body">
                 <div class="col-md-12 text-center">
                     <a id="lButton1" href="javascript:void(0);" class="btn sunny btn-primary" onclick="return getdcsData();">Get DSC</a>
                     <div id="showdc" style="display:none;font-size:15px;line-height:1.5;text-transform:capitalize">
                         <h5>Name:- <span id="Aname"></span></h5>
                         <h5>Expire Date:- <span id="expdt"></span></h5>
                     </div>
                 </div>
                 <div class="col-md-12 text-center">
                     <asp:Button ID="Button2" CssClass="btn btn-success" runat="server" Text="Submit" Style="display: none" OnClick="btnSubmit_Click" />

                 </div>
             </div>
         </div>
     </div>
            </div>
    </div>

    <script type="text/javascript">
        $("#tabs").tabs();
        $(".date").datepicker({
            showOn: 'both',
            buttonImage: 'resources/images/ui/calendar.png',
            buttonImageOnly: true,
            dateFormat: "dd-M-yy",
            minDate: 0
        });

        ng.ready(function () {

            var tp = new ng.TimePicker({
                input: '<% =txtTimeStart.ClientID %>'
            });

            var tp1 = new ng.TimePicker({
                input: '<% =txtTimeEnd.ClientID %>'
            });
            // the input field id
            //start: '9:00 am',  // what's the first available hour
            //end: '6:00 pm',  // what's the last avaliable hour
            //top_hour: 12  // what's the top hour (in the clock face, 0 = midnight)
        });

  
        settab1();
        function settab1() {
            tab1.style.display = "block";
        }
        
        function emailvalid(button) {
            var text = button.innerText || button.value;
            var isValid = Page_ClientValidate('SubEvent');
            if (!isValid) {

                return false;

            }
            var data = document.getElementById("<%=txtDatestart.ClientID%>").value + " " + document.getElementById("<%=txtTimeStart.ClientID%>").value;
            var data1 = document.getElementById("<%=txtDateEnd.ClientID%>").value + " " + document.getElementById("<%=txtTimeEnd.ClientID%>").value;
            if (new Date(data) >= new Date(data1)) {
                alert('End Event date time should be greater than start event date & time ');
                return false;
            }
            else if (document.getElementById("<%=txtSubType.ClientID%>").value == "Dutch Auction") {
                var dd = document.getElementById("<%=txtdecrtime.ClientID%>");
                var ddd = document.getElementById("<%=selecttype.ClientID%>");
                var fix = document.getElementById("<%=txtfixed.ClientID%>");
                if (ddd.value == "0" && fix.value == "") {
                    alert("Please Input fixed value");
                    return false;

                }
                if (dd.value == "") {
                    alert("Please Input Decrement Time");
                    return false;

                }
                
            }
            //if (text == "Modify") {
            //    const modal = new bootstrap.Modal(document.getElementById('showusers'), {
            //        backdrop: 'static',
            //        keyboard: true
            //    });
            //    modal.show();
            //}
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
 function getdcsData() {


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
    </script>
</asp:Content>















