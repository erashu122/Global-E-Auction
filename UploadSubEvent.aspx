<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="UploadSubEvent.aspx.cs" Inherits="UploadSubEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Manage Sub-Events</h5>
            <ul class="links" style="display:none;">
		        <li><a href="javascript:void(0);" onclick="settab1();">New Sub Events</a></li>
		        <li><a href="javascript:void(0);" onclick="settab2();">Edit Sub Events</a></li>
	        </ul>
        </div>
        
        <div class="form portal-split-form">
            <div class="fields" id="tab1">
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Event Type:</label>
                    </div>
                    <div class="select col-md-8">
                        <asp:DropDownList ID="ddlEvent" runat="server" CssClass="medium" AutoPostBack="true" OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="ddlEvent" ValidationGroup="ddlev" InitialValue="0" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <asp:Label ID="lblEventType" runat="server" Text="" Visible="false"></asp:Label>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Upload File</label>
                    </div>
                    <div class="input col-md-10 portal-upload">
                        <asp:FileUpload ID="flUpload" runat="server" accept=".csv,.xlsx" />
                        <a href="Subevent%20Data.csv">Download Sample File</a>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ValidationGroup="ddlev" ErrorMessage="Field is Empty" ControlToValidate="flUpload" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div style="display:none;">
                    <input type="text" id="txtSubEvent" name="input.medium" class="medium" runat="server"/>
                   <div class="field">
                    <div class="label">
                        <label for="input-medium">Location:</label>
                    </div>
                    <div class="input">
                        <input type="text" id="txtlocation" name="input.medium" class="medium" runat="server"/>
                    </div>
                </div>
                <div class="field  ">
                    <div class="label">
                        <label for="input-medium">Sub Event Type:</label>
                    </div>
                    <div class="input">
                        <input type="text" id="txtSubType" name="input.medium" class="medium" runat="server"/>
                    </div>
                </div>
                <div class="field  ">
                    <div class="label">
                        <label for="input-medium">Rule:</label>
                    </div>
                    <div class="input">
                        <input type="text" id="txtSubRule" name="input.medium" class="medium" runat="server" />
                    </div>
                </div>
                <div class="field  ">
                    <div class="label">
                        <label for="input-medium">Serial No:</label>
                    </div>
                    <div class="input">
                        <input type="text" id="txtSerial" name="input.medium" runat="server" class="medium" />
                    </div>
                </div>
                <div class="field  ">
                    <div class="label">
                        <label for="input-medium">Start Value:</label>
                    </div>
                    <div class="input">
                        <input type="text" id="txtStartVal" runat="server" name="input.medium" class="medium" />
                    </div>
                </div>
                <div class="field  ">
                    <div class="label">
                        <label for="input-medium">Increment:</label>
                    </div>
                    <div class="input">
                        <input type="text" id="txtIncrement" runat="server" name="input.medium" class="medium" />
                    </div>
                </div>

                <div class="field" style="height: 28px;">
                    <div class="label">
                        <label for="input-large">Event Starts On:</label>
                    </div>
                    <div class="input" style="min-height: 39px; min-width: 200px;">
                        <input type="text" id="txtDatestart" runat="server" name="input.date" class="date" />
                    </div>
                    <div class="input"  style="position: relative; top: -39px;width: 160px;float: right;margin-right: 60px;">
                        <input type="text" id="txtTimeStart" runat="server" style="margin-left: 30px;"/>
                    </div>
                    
                </div>
                <div class="field" style="height: 28px">
                    <div class="label">
                        <label for="input-large">Event Ends On:</label>
                    </div>
                    <div class="input" style="min-height: 39px; min-width: 200px;">
                        <input type="text" id="txtDateEnd" runat="server" class="date" />
                     </div>
                    <div class="input" style="position: relative; top: -39px;width: 160px;float: right;margin-right: 60px;">
                       <input type="text" id="txtTimeEnd"  runat="server" style="margin-left:30px;"/>
                    </div>
                </div>
                <asp:Label ID="lblLotNo" runat="server" Visible="false"></asp:Label>
                 <asp:Label ID="lblEndTime" runat="server" Visible="false"></asp:Label>
                <div class="field">
                    <div class="label label-textarea">
                        <label for="textarea">Specification:</label>
                    </div>
                    <div class="textarea textarea-editor">
                        <textarea id="txtDescription" runat="server" name="textarea" cols="50" rows="5" class="editor" style="height:100px;"></textarea>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input-valid">Upload Image:</label>
                    </div>
                    <div class="input">
                        <asp:FileUpload ID="flImage" runat="server" />
                        <asp:image ID="img" runat="server" Height="30px" />
                    </div>
                </div>
               </div>
                <div class="buttons">
                    <asp:Button ID="btnSubmit" runat="server" UseSubmitBehavior="true" ValidationGroup="ddlev" Text="Upload Data" OnClick="btnSubmit_Click" />
                    <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click" Visible="false"/>
                    
                </div>
                <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>
                <br />
                &nbsp;
            </div>
            <div class="portal-related-panel">
                <div class="title" id="Div1" >
                    <h5>Associated Sub-Events</h5>
                </div>
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" OnRowEditing="gvDetails_RowEditing" OnRowDeleting="gvDetails_RowDeleting" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Select" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Sub Event" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Serial" DataField="SerialNo" />
                        <asp:CommandField HeaderText="Delete" DeleteText="<i class='fa fa-trash'></i>" ShowDeleteButton="true"/>
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
                </div>
        </div>

    </div>

    <script type="text/javascript">
        $("#tabs").tabs();
        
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

    </script>
    <script>
        settab1();
        function settab1()
        {
            tab1.style.display = "block";
            tab2.style.display = "none";
        }
        function settab2()
        {
            tab1.style.display = "none";
            tab2.style.display = "block";
        }
		function emailvalid() {
                    var ii = document.getElementById("<%=ddlEvent.ClientID%>");
					var usr = document.getElementById("<%=flImage.ClientID%>");
					
                    if(ii.value=="0")
					{
                        alert( "Select select event");
                        return false;
						
					}
					 if(usr.value=="")
					{
                        alert( "Please upload file");
                        return false;
						
					}
                }
	</script>
</asp:Content>



