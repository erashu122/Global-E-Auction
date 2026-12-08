<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="CreateAdvertisement.aspx.cs" Inherits="CreateAdvertisement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="box">
        <div class="title" id="tabs">
            <h5>Manage Advertisement</h5>
            <ul class="links">
                <li><a href="javascript:void(0);" onclick="settab1();">New Advertisement</a></li>
                <li><a href="javascript:void(0);" onclick="settab2();">Edit Advertisements</a></li>
            </ul>
        </div>
        <div class="form">
            <div class="fields" id="tab1" runat="server" style="display: block;">

                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium" style="display: inline-flex;">Ad Title:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtTitle" runat="server" placeholder="Input Title Name" name="input.medium" class="small" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtTitle" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large" style="display: inline-flex;">Ad Starts On:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtDatestart" runat="server" name="input.date" class="date" readonly />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large" style="display: inline-flex;">Ad Ends On:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtDateEnd" runat="server" class="date" readonly />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Description:</label>
                    </div>
                    <div class="textarea col-md-8 textarea-editor">
                        <asp:TextBox ID="txtDescription" runat="server" placeholder="Input Description" MaxLength="500" TextMode="MultiLine" cols="50" Rows="5" CssClass="editor" oninput="enforceMaxLength(this, 500)"></asp:TextBox>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid">Ad Link</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtLink" runat="Server" placeholder="input link" name="input.valid" maxlength="100" class="small" />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid">Contact Person</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtPerson" runat="Server" placeholder="input contact details" name="input.valid" class="small" maxlength="50" />

                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid">Contact Details</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtContactDetails" placeholder="input Contact no" runat="Server" name="input.valid" class="small" maxlength="12" />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ErrorMessage="Please Insert a Valid Phone No." ValidationExpression="^(?:\+?[0-9]{1,3}[-. ]?)?\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$" ControlToValidate="txtContactDetails" ValidationGroup="Event"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-valid" style="display: inline-flex;">Upload Image:<span style="color: Red;">*</span></label>
                    </div>
                    <div class="input col-md-8">
                        <asp:FileUpload ID="flImage" runat="server" />
                        <asp:Image ID="img" runat="server" Height="30px" />
                    </div>
                </div>

                <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>

                <div class="buttons">
                    <asp:Button UseSubmitBehavior="true" ID="btnSubmit" runat="server" OnClientClick="return validate();" OnClick="btnSubmit_Click" Text="Submit" ValidationGroup="Event" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />

                </div>
            </div>

            <div id="tab2" runat="Server" style="display: none;">
                <div class="fields" id="Div1" runat="server" style="display: block;">
                    <div class="field row field-first">
                        <div class="label col-md-2">
                            <label for="input-small">Search</label>
                        </div>
                        <div class="input col-md-6">
                            <asp:TextBox ID="txtSearch" runat="server" placeholder="input search by Contact person/Contact Details/Title" CssClass="large" MaxLength="200"></asp:TextBox>
                        </div>
                        <div class="button col-md-2">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                        </div>
                    </div>
                    <style>
                        .red td {
                            background-color: indianred !important;
                            color: white;
                        }

                        .blue td {
                            background-color: cornflowerblue !important;
                            color: white;
                        }

                        .green td {
                            background-color: green !important;
                            color: white;
                        }

                        .yellow td {
                            background-color: yellow !important;
                            color: black;
                        }
                    </style>
                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" OnRowDataBound="gvDetails_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                        <Columns>
                            <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Modify" />
                            <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="Position" DataField="AdPosition" />
                            <asp:BoundField HeaderText="Title" DataField="Title" />
                            <asp:BoundField HeaderText="Starts On" DataField="StartDate" DataFormatString="{0:dd-MMM-yyyy}" />
                            <asp:BoundField HeaderText="Ends On" DataField="EndDate" DataFormatString="{0:dd-MMM-yyyy}" />
                            <asp:BoundField HeaderText="Contact Person" DataField="ContactPerson" />
                            <asp:BoundField HeaderText="Contact Details" DataField="ContactDetails" />
                            <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlAd" runat="server" target="_blank"  rel="noopener noreferrer" NavigateUrl='<%# Eval("AdLink") %>'>
                                        <asp:Image ID="imgAd" runat="server" ImageUrl='<%# Eval("AdImage") %>' Height="150px" Width="150px" /></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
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

        function enforceMaxLength(el, max) {
            if (el.value.length > max) {
                el.value = el.value.substring(0, max);
            }
        }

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
                alert('End Event date time should be greater than start event date & time ');
                return false;
            }
        }
    </script>

</asp:Content>

