<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="CreateEvent.aspx.cs" Inherits="CreateEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script>
        function changeDDL(a) {
            if (a == 3) {
                document.getElementById("<%=ddlExtension.ClientID%>").style.display = "block";
                document.getElementById("<%=ddlDSStatus.ClientID%>").style.display = "none";
            }
            else if (a == 4) {
                document.getElementById("<%=ddlDSStatus.ClientID%>").style.display = "block";
                document.getElementById("<%=ddlExtension.ClientID%>").style.display = "none";
            }
            else {
                document.getElementById("<%=ddlExtension.ClientID%>").style.display = "none";
                document.getElementById("<%=ddlDSStatus.ClientID%>").style.display = "none";
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="box">
        <div class="title" id="tabs">
            <h5>Manage Events</h5>
            <ul class="links">
		        <li><a href="javascript:void(0);" onclick="settab1();">New Events</a></li>
		        <li><a href="javascript:void(0);" onclick="settab2();">Edit Events</a></li>
	        </ul>
        </div>
        <div class="form">
            <div class="fields" id="tab1" runat="server" style="display:block;">
                <div class="field row field-first">
                    <div class="label col-md-2">
                        <label for="input-small" style="display: inline-flex;">Auction Type:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="select col-md-10 portal-select-group">
                        <asp:DropDownList ID="ddlEventType" runat="server" OnSelectedIndexChanged="ddlEventType_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Value="0">Select</asp:ListItem>
                            <asp:ListItem Value="1">Forward Auction</asp:ListItem>
                            <asp:ListItem Value="2">Reverse Auction</asp:ListItem>
                            <asp:ListItem Value="3">Timed Auction</asp:ListItem>
                            <asp:ListItem Value="4">One Bid Auction</asp:ListItem>
                            <asp:ListItem Value="5">Multicurrency Auction</asp:ListItem>
                            <asp:ListItem Value="6">Dutch Auction</asp:ListItem>
                            <asp:ListItem Value="7" Enabled="false">Japanese Auction</asp:ListItem>
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlDSStatus" runat="server">
                            <asp:ListItem Text="DS Status" Value="0" Enabled="false"></asp:ListItem>
                            <asp:ListItem Text="With DS" Value="1" Enabled="false"></asp:ListItem>
                            <asp:ListItem Text="Without DS" Value="2" Enabled="false"></asp:ListItem>
                            <asp:ListItem Text="For Quotation" Value="3"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:DropDownList ID="ddlExtension" runat="server">
                            <asp:ListItem Text="Each Event Duartion" Value="0"></asp:ListItem>
                            <asp:ListItem Text="1 Minutes" Value="1"></asp:ListItem>
                            <asp:ListItem Text="2 Minutes" Value="2"></asp:ListItem>
                            <asp:ListItem Text="3 Minutes" Value="3"></asp:ListItem>
                            <asp:ListItem Text="4 Minutes" Value="4"></asp:ListItem>
                            <asp:ListItem Text="5 Minutes" Value="5"></asp:ListItem>
                            <asp:ListItem Text="6 Minutes" Value="6"></asp:ListItem>
                            <asp:ListItem Text="7 Minutes" Value="7"></asp:ListItem>
                            <asp:ListItem Text="8 Minutes" Value="8"></asp:ListItem>
                            <asp:ListItem Text="9 Minutes" Value="9"></asp:ListItem>
                            <asp:ListItem Text="10 Minutes" Value="10"></asp:ListItem>                            
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate="ddlEventType" InitialValue="0" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="Event Sub Type" style="display: inline-flex;">Auction Behaviour<span style="color: Red;">*</span></label>
                    </div>
                    <div class="select col-md-10">
                        <asp:DropDownList ID="ddlSubType" runat="server">
                            <asp:ListItem>Select</asp:ListItem>
                            <asp:ListItem>Normal Auction</asp:ListItem>
                            <asp:ListItem>Rank Auction</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid" style="display: inline-flex;">On Behalf Of <span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-10">
                        <input type="text" id="txtbehalf" runat="Server"  
                placeholder="Input on Behalf of"  class="small" maxlength="200" />
                         <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtbehalf" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
 </asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ValidationGroup="Event" Display="Dynamic"
ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-/()]+$"
ControlToValidate="txtbehalf"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 ">
                        <label for="input-medium" style="display: inline-flex;">Auction Name:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-10">
                        <input type="text" id="txtEventName" runat="server"  name="input.medium"  placeholder="Input Auction Name" class="small" maxlength="190" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEventName" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ValidationGroup="Event" Display="Dynamic"
    ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-/()]+$"
    ControlToValidate="txtEventName"></asp:RegularExpressionValidator>
                    </div>
                </div>
                
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large" style="display: inline-flex;">Event Starts On:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-4">
                        <input type="text" id="txtDatestart" runat="server"  placeholder="Input start date" readonly name="input.date" class="date" />
                    </div>
                    <div class="input col-md-4" style="margin:0px;">
                        <input type="text" id="txtTimeStart" runat="server"  placeholder="Input start time" readonly />
                    </div>
                    
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large" style="display: inline-flex;">Event Ends On:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-4">
                        <input type="text" id="txtDateEnd" runat="server" class="date"   placeholder="Input End date" readonly />
                     </div>
                    <div class="input col-md-4" style="margin:0px;">
                       <input type="text" id="txtTimeEnd"  runat="server"  placeholder="Input End time" readonly />
                    </div>
                </div>
                <div class="field row">
                    <div class="label label-textarea col-md-2">
                        <label for="textarea">Auto Extension:</label>
                    </div>
                    <div class="select col-md-10">
                       <asp:DropDownList ID="ddlAutoExtension" runat="server" CssClass="large">
                            <asp:ListItem Text="Duration" Value="0"></asp:ListItem>
                            <asp:ListItem Text="1 Minute" Value="1"></asp:ListItem>
                            <asp:ListItem Text="2 Minutes" Value="2"></asp:ListItem>
                            <asp:ListItem Text="3 Minutes" Value="3"></asp:ListItem>
                            <asp:ListItem Text="4 Minutes" Value="4"></asp:ListItem>
                            <asp:ListItem Text="5 Minutes" Value="5"></asp:ListItem>
                            <asp:ListItem Text="6 Minutes" Value="6"></asp:ListItem>
                            <asp:ListItem Text="7 Minutes" Value="7"></asp:ListItem>
                            <asp:ListItem Text="8 Minutes" Value="8"></asp:ListItem>
                            <asp:ListItem Text="9 Minutes" Value="9"></asp:ListItem>
                            <asp:ListItem Text="10 Minutes" Value="10"></asp:ListItem>                            
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="field row">
                    <div class="label label-textarea col-md-2">
                        <label for="textarea">Description:</label>
                    </div>
                   

                         <div class="textarea textarea-editor col-md-10">
                        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine"  placeholder="Input Description" cols="50" rows="5" CssClass="editor" MaxLength="500"></asp:TextBox>
                        <ajaxToolkit:HtmlEditorExtender ID="txthtmDescription" ClientIDMode="Static" DisplayPreviewTab="true" DisplaySourceTab="true" runat="server" EnableSanitization="false" TargetControlID="txtDescription">
                        </ajaxToolkit:HtmlEditorExtender>
                    </div>
                       
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid">Currency</label>
                    </div>
                    <div class="input col-md-10">
                        <asp:DropDownList ID="dpdcurrency" runat="server" class="small" AutoPostBack="true" ></asp:DropDownList>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid" style="display: inline-flex;">Total No. of lot <span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-10">
                        <asp:TextBox ID="txtLotNo" type="number" min="0" runat="server" placeholder="Input total lot no" oninput="this.value = this.value.slice(0, 9)" class="small"></asp:TextBox>
                         <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtLotNo" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
</asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex;">Title Name:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-10">
                        <input type="text" id="txtTitle"  runat="server" name="input.medium"  placeholder="Input title name" class="small" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtTitle" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ValidationGroup="Event" Display="Dynamic"
ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-]+$"
ControlToValidate="txtTitle"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid">Inspection Date</label>
                    </div>
                    <div class="input col-md-10">
                        <input type="text" id="txtinpection" runat="Server"  placeholder="Input Inspection date" name="input.valid" class="small date" maxlength="200" readonly />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid">Address</label>
                    </div>
                    <div class="input col-md-10">
                        <input type="text" id="txtaddress"  runat="Server" name="input.valid"  placeholder="Input Address" class="small" maxlength="200" />
                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" ValidationGroup="Event" Display="Dynamic"
ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-]+$"
ControlToValidate="txtaddress"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label label-textarea col-md-2">
                        <label for="textarea">Terms & Condition</label>
                    </div>
                    <div class="textarea textarea-editor col-md-10">
                        <asp:TextBox ID="txtTnc" runat="server" TextMode="MultiLine" cols="50" rows="5"  placeholder="Input Conditions" CssClass="editor" MaxLength="500"></asp:TextBox>
                        <ajaxToolkit:HtmlEditorExtender ID="HtmlEditorExtender1" ClientIDMode="Static" DisplayPreviewTab="true" DisplaySourceTab="true" runat="server" EnableSanitization="false" TargetControlID="txtTnc">
                        </ajaxToolkit:HtmlEditorExtender>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid">Flag Message</label>
                    </div>
                    <div class="input col-md-10">
                        <input type="text" id="txtFlag" runat="Server" placeholder="Input Message" name="input.valid" class="small" maxlength="100" />
                                                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ValidationGroup="Event" Display="Dynamic"
ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-]+$"
ControlToValidate="txtFlag"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row" hidden>
                    <div class="label col-md-2">
                        <label for="input-valid">Invigilator Encrypt</label>
                    </div>
                    <div class="input col-md-10">
                        <asp:CheckBox ID="chkEncrypt" runat="server" />
                    </div>
                </div>
                <h3 hidden>Material Inspection Dates</h3>
                <div class="field row" hidden>
                    <div class="label col-md-2">
                        <label for="input-large">Starts On:</label>
                    </div>
                    <div class="input col-md-10">
                        <input type="text" id="txtMatInspStart" runat="server" name="input.date" class="date" />
                    </div>
                </div>
                <div class="field row" hidden>
                    <div class="label col-md-2">
                        <label for="input-large">Ends On:</label>
                    </div>
                    <div class="input col-md-10">
                        <input type="text" id="txtMatInspEnd" runat="server" class="date" />
                    </div>
                </div>
                <h3>Result Publish Dates</h3>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Starts On:</label>
                    </div>
                    <div class="input col-md-4">
                        <input type="text" id="txtResultStartDate"  placeholder="Input result publish date" runat="server" name="input.date" class="date" readonly />
                    </div>
                    <div class="input col-md-4"  style="margin:0px; ">
                        <input type="text" id="txtResultStartTime"  placeholder="Input result publish time" runat="server" readonly />
                    </div>
                    
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Ends On:</label>
                    </div>
                    <div class="input col-md-4">
                        <input type="text" id="txtResultEndDate" placeholder="Input result end date" runat="server" class="date" readonly />
                     </div>
                    <div class="input col-md-4" style="margin:0px">
                       <input type="text" id="txtResultEndTime" placeholder="Input result end time" runat="server" readonly/>
                    </div>
                </div>
                <div class="field row" hidden>
                    <div class="label col-md-2">
                        <label for="input-valid">Invigilator Doc Download</label>
                    </div>
                    <div class="input col-md-10">
                        <asp:CheckBox ID="chkDownload" runat="server" />
                    </div>
                </div>
                <div class="field row" hidden>
                    <div class="label col-md-2">
                        <label for="input-valid">Show Invigilator Status <br />(Participant Status)</label>
                    </div>
                    <div class="input col-md-10">
                        <asp:CheckBox ID="chkStatus" runat="server" />
                    </div>
                </div>
                <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
               
                <div class="buttons">
                   <asp:Button UseSubmitBehavior="true" ID="btnSubmit" runat="server" OnClientClick="return getdata();" Text="Submit" OnClick="btnSubmit_Click"  ValidationGroup="Event"/>
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"/>                    
                </div>
            </div>
            
            <div id="tab2" runat="Server" style="display: none;">
                <div class="fields" id="Div1" runat="server" style="display:block;">
                    <div class="field" >
                        <div class="label">
                            <label><asp:CheckBox ID="chkDate" runat="server" Text="Date Range:" /> </label>
                        </div>
                        <div class="input" style="float:left;">
                            From: <asp:TextBox ID="txtFromDate" runat="server" style="float:none;" CssClass="newdate" OnTextChanged="txtFromDate_TextChanged"></asp:TextBox>
                        </div>
                        <div class="input" style="float:left;">
                            To: 
                            <asp:TextBox ID="txtToDate" runat="server" style="float:none;" CssClass="newdate"  OnTextChanged="txtFromDate_TextChanged"></asp:TextBox>
                        </div>                    
                    </div>
                    <div class="field" >
                        <div class="label">
                            <label>Select Company</label>
                        </div>
                        <div class="select">                        
                            <asp:DropDownList ID="ddlCompany" runat="server" ></asp:DropDownList>
                        </div>
                        <div class="input">
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="large" placeholder="Search by Event Name/Event Type/on behalf/Event detail" MaxLength="200" ></asp:TextBox>
                        </div>
                        <div class="button">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClientClick="return validdate();" OnClick="btnSearch_Click" />
                        </div>
                    </div>

                   
                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging" >
                        <Columns>
                            <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Modify"/>
                            <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                            <asp:TemplateField HeaderText="Type">
            <ItemTemplate>
                <%# Eval("EventType").ToString() == "Tenders" ? "One Bid Auction" : Eval("EventType") %>
            </ItemTemplate>
        </asp:TemplateField>
                            <asp:BoundField HeaderText="Event No" DataField="EventNo" />
                            <asp:BoundField HeaderText="Event" DataField="EventName" />
                            <asp:BoundField HeaderText="Company" DataField="Onbehalf" />
                            <asp:BoundField HeaderText="Starts On" DataField="Start" />
                            <asp:BoundField HeaderText="Ends On" DataField="End" />
                            <asp:BoundField HeaderText="Lot Count" DataField="LotCount" />
                            <asp:BoundField HeaderText="Auto Extension" DataField="AutoExtension" />
                             <asp:BoundField HeaderText="Approved/Reject By" DataField="Approved_by" />
                            <asp:BoundField HeaderText="Approved/Reject Date" DataField="Approval_Date" />
                                                <asp:TemplateField HeaderText="Status">
    <ItemTemplate>
        <%# Convert.ToBoolean(Eval("Is_Active")) ? "Approved" : (string.IsNullOrEmpty(Eval("Approval_Message") as string) ? "Pending" : "Rejected (" + Eval("Approval_Message") + ")") %>


    </ItemTemplate>
</asp:TemplateField>
                            <asp:ButtonField HeaderText="Sub-Event" Text="<i class='fa fa-plus'></i>" CommandName = "Select"/>
                            <asp:ButtonField HeaderText="Documents" ItemStyle-Font-Size="6px" Text="<span class='fa-stack fa-lg'><i class='fa fa-file-o fa-stack-2x'></i><i class='fa fa-plus fa=stack-1x' style='margin-left: 5px; margin-top: 6px;'></i></span>" CommandName="Document"/>
                            <asp:ButtonField HeaderText="Delete" Text="<i class='fa fa-trash'></i>" CommandName = "Remove"/>
                        </Columns>
                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                </div>
            </div>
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
                     <asp:Button ID="Button1" CssClass="btn btn-success" runat="server" Text="Submit" Style="display: none" OnClick="btnSubmit_Click" />

                 </div>
             </div>
         </div>
     </div>
 </div>

 <script>
     $(".date").datepicker({
         showOn: 'both',
         buttonImage: 'resources/images/ui/calendar.png',
         buttonImageOnly: true,
         dateFormat: "dd-M-yy",
         minDate: 0
     });

    
 </script>
    <script type="text/javascript">
        ng.ready(function () {
            $('#ContentPlaceHolderMain_ContentPlaceHolder1_txtMatInspStart').val(new Date().format("dd-MMM-yyyy"));
            $('#ContentPlaceHolderMain_ContentPlaceHolder1_txtMatInspEnd').val(new Date().format("dd-MMM-yyyy"));
           
            var tp = new ng.TimePicker({
                input: '<% =txtTimeStart.ClientID %>'
            });

            var tp1 = new ng.TimePicker({
                input: '<% =txtTimeEnd.ClientID %>'
            });
            var tp2 = new ng.TimePicker({
                input: '<% =txtResultStartTime.ClientID %>'
            });
            var tp3 = new ng.TimePicker({
                input: '<% =txtResultEndTime.ClientID %>'
            });
            // the input field id
            //start: '9:00 am',  // what's the first available hour
            //end: '6:00 pm',  // what's the last avaliable hour
            //top_hour: 12  // what's the top hour (in the clock face, 0 = midnight)
        });

        function validdate() {
            var chk = document.getElementById("<%=chkDate.ClientID%>");
            var data = document.getElementById("<%=txtFromDate.ClientID%>").value;
            var data1 = document.getElementById("<%=txtToDate.ClientID%>").value;
            if (chk.checked) {
                if (data=="" || data1=="") {
                    alert('Start Event date and end date should be Mandatory');
                    return false;
                }
                if (new Date(data) > new Date(data1)) {
                    alert('Start Event date time should be smaller than End Date & Time ');
                    return false;
                }
            }
        }
        function getdata() {
            var isValid = Page_ClientValidate('Event');
            if (!isValid) {

                return false;

            }
            var data = document.getElementById("<%=txtDatestart.ClientID%>").value + " " + document.getElementById("<%=txtTimeStart.ClientID%>").value;
            var data1 = document.getElementById("<%=txtDateEnd.ClientID%>").value + " " + document.getElementById("<%=txtTimeEnd.ClientID%>").value;
            if (new Date(data) < new Date()) {
                alert('Start Event date time should be greater than Current Date & Time ');
                return false;
            } if (new Date(data) >= new Date(data1)) {
                alert('End Event date time should be greater than start event date & time ');
                return false;
            }
            var data2 = document.getElementById("<%=txtResultStartDate.ClientID%>").value + " " + document.getElementById("<%=txtResultStartTime.ClientID%>").value;
            var data3 = document.getElementById("<%=txtResultEndDate.ClientID%>").value + " " + document.getElementById("<%=txtResultEndTime.ClientID%>").value;
            if (new Date(data2) >= new Date(data3)) {
                alert('End Result date time should be greater than start result date & time ');
                return false;
            }
            if (new Date(data2) < new Date(data1) || new Date(data3) < new Date(data1)) {
                alert('Result publish date should be greater than or equal to event end time');
                return false;
            } 
            var data4 = document.getElementById("<%=txtDatestart.ClientID%>").value ;
            var data3 = document.getElementById("<%=txtinpection.ClientID%>").value;
            if (new Date(data3) > new Date(data4)) {
                alert('Inspection date should be smaller than or equal to Event Start Date');
                return false;
            } 
           
        }


        $("#tabs").tabs();
    </script>
    <script>
        //settab1();
        function settab1() {
            document.getElementById("<% =tab1.ClientID%>").style.display = "block";
            document.getElementById("<% =tab2.ClientID %>").style.display = "none";
        }
        function settab2() {
            document.getElementById("<% =tab1.ClientID%>").style.display = "none";
            document.getElementById("<% =tab2.ClientID %>").style.display = "block";
        }
        $(".newdate").datepicker({
            showOn: 'both',
            buttonImage: 'resources/images/ui/calendar.png',
            buttonImageOnly: true,
            dateFormat: "dd-M-yy"
        });
        
    </script>
    
</asp:Content>



