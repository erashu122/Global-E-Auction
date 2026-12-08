<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="createListing.aspx.cs" Inherits="createListing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="box">
        <div class="title" id="tabs">
            <h5>Manage Listings</h5>
            <ul class="links">
                <li><a href="javascript:void(0);" onclick="settab1();">New Listings</a></li>
                <li><a href="javascript:void(0);" onclick="settab2();">Edit Listings</a></li>
            </ul>
        </div>
        <div class="form">
            <div class="fields" id="tab1" runat="server" style="display: block;">
                <div class="field row field-first">
                    <div class="label col-md-2">
                        <label for="input-small" style="display: inline-flex">Category:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtCategory" runat="server" placeholder="input Category" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate="txtCategory" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>

                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Listing Name:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtListingName" runat="server" name="input.medium" class="small" placeholder="input Listing Name" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtListingName" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Description:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <asp:TextBox ID="txtDescription" runat="server" oninput="enforceMaxLength(this, 1000)" TextMode="MultiLine" placeholder="input Descrription" MaxLength="1000" cols="50" Rows="5" CssClass="editor"></asp:TextBox>
                        <ajaxToolkit:HtmlEditorExtender ID="txthtmDescription" ClientIDMode="Static" DisplayPreviewTab="true" DisplaySourceTab="true" runat="server" EnableSanitization="false" TargetControlID="txtDescription">
                        </ajaxToolkit:HtmlEditorExtender>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Listing Date:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtListingDate" runat="server" name="input.date" class="date" readonly />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Specification:</label>
                    </div>
                    <div class="textarea col-md-8 textarea-editor">
                        <asp:TextBox ID="txtSpecification" runat="server" oninput="enforceMaxLength(this, 500)" TextMode="MultiLine" placeholder="input Specification" MaxLength="500" cols="50" Rows="5" CssClass="editor"></asp:TextBox>
                        <ajaxToolkit:HtmlEditorExtender ID="HtmlEditorExtender1" ClientIDMode="Static" DisplayPreviewTab="true" DisplaySourceTab="true" runat="server" EnableSanitization="false" TargetControlID="txtSpecification">
                        </ajaxToolkit:HtmlEditorExtender>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Approx Weight:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtApproxWeight" runat="server" name="input.medium" class="small" placeholder="input Weight" maxlength="50" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtApproxWeight" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Location:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtLocation" runat="server" name="input.medium" placeholder="input Location" maxlength="50" class="small" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtLocation" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label label-textarea col-md-2">
                        <label for="textarea">Condition:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <asp:TextBox ID="txtCondition" runat="server" oninput="enforceMaxLength(this, 500)" TextMode="MultiLine" placeholder="input Condition" MaxLength="500" cols="50" Rows="5" CssClass="editor"></asp:TextBox>
                        <ajaxToolkit:HtmlEditorExtender ID="HtmlEditorExtender2" ClientIDMode="Static" DisplayPreviewTab="true" DisplaySourceTab="true" runat="server" EnableSanitization="false" TargetControlID="txtCondition">
                        </ajaxToolkit:HtmlEditorExtender>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Listed By:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtListedBy" runat="server" name="input.medium" placeholder="input Listed by Name" maxlength="50" class="small" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtListedBy" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Contact Number:</label>
                    </div>
                    <div class="textarea col-md-8 textarea-editor">
                        <asp:TextBox ID="txtConDetails" runat="server" textmode="number" min="0" placeholder="input Contact no" oninput="this.value = this.value.slice(0, 10)" MaxLength="50" ></asp:TextBox>

                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Expected Price:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">

                        <input type="text" id="txtExpectedPrice" pattern="[0-9]+([\.,][0-9]+)?" runat="server" placeholder="input Price" maxlength="10" title="Please input numeric value" name="input.medium" class="small" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtExpectedPrice" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex">Quantity:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtQty" runat="server" name="input.medium" placeholder="input Quantity" maxlength="30"  class="small" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtQty" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">

                        </asp:RequiredFieldValidator>
                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ValidationGroup="Event" Display="Dynamic"
ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-/()]+$"
ControlToValidate="txtQty"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Notes:</label>
                    </div>
                    <div class="textarea col-md-8 textarea-editor">
                        <asp:TextBox ID="txtNotes" runat="server" oninput="enforceMaxLength(this, 500)" TextMode="MultiLine" placeholder="input Notes" MaxLength="500" cols="50" Rows="5"></asp:TextBox>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Sale/Purchase Starts On:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtDatestart" runat="server" name="input.date" class="date" readonly />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Sale/Purchase Ends On:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtDateEnd" runat="server" class="date" readonly />
                    </div>
                </div>
                <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
                <div class="buttons">
                    <asp:Button UseSubmitBehavior="true" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" OnClientClick="return validate();" Text="Submit" ValidationGroup="Event" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />

                </div>
            </div>

            <div id="tab2" runat="Server" style="display: none;">
                <div class="fields" id="Div1" runat="server" style="display: block;">
                    <div class="field  field-first">
                        <div class="label">
                            <label for="input-small">Search</label>
                        </div>
                        <div class="input">
                            <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by Listing/Location" CssClass="large"></asp:TextBox>
                        </div>
                        <div class="button">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                        </div>
                    </div>

                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                        <Columns>
                            <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Modify" />
                            <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="Listing No" DataField="ListingNo" />
                            <asp:BoundField HeaderText="Listing" DataField="SaleName" />
                            <asp:BoundField HeaderText="Starts On" DataField="StartDate" />
                            <asp:BoundField HeaderText="Ends On" DataField="EndDate" />
                            <asp:BoundField HeaderText="Location" DataField="Location" />
                            <asp:BoundField HeaderText="Expected Price" DataField="ExpectedPrice" />
                            <asp:ButtonField HeaderText="Listing Images" Text="<i class='fa fa-plus'></i>" CommandName="Select" />
                            <asp:ButtonField HeaderText="Delete" Text="<i class='fa fa-trash'></i>" CommandName="Remove" />
                        </Columns>
                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                </div>
            </div>
        </div>


    </div>
    <script type="text/javascript">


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
        function validate() {
            var isValid = Page_ClientValidate('Event');
            if (!isValid) {

                return false;

            }
            var data = document.getElementById("<%=txtDatestart.ClientID%>").value;
            var data1 = document.getElementById("<%=txtDateEnd.ClientID%>").value;
            if (new Date(data) > new Date(data1)) {
                alert('Sale/Purchase end date time should be greater than start Sale/Purchase date & time ');
                return false;
            }
        }
        function enforceMaxLength(el, max) {
            if (el.value.length > max) {
                el.value = el.value.substring(0, max);
            }
        }
    </script>

</asp:Content>







