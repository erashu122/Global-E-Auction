<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="approveListing.aspx.cs" Inherits="approveListing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="box">
        <div class="title" id="tabs">
            <h5>Approve Listings</h5>
            <!-- <ul class="links"> -->
		        <!-- <li><a href="javascript:void(0);" onclick="settab1();">New Listings</a></li> -->
		        <!-- <li><a href="javascript:void(0);" onclick="settab2();">Edit Listings</a></li> -->
	        <!-- </ul> -->
        </div>
        <div class="form">
            <div class="fields" id="tab1" runat="server" style="display:none;">
                <div class="field row field-first">
                    <div class="label col-md-2">
                        <label for="input-small">Category:</label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtCategory" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate="txtCategory" InitialValue="0" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Listing Name:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtListingName" runat="server" disabled="disabled" name="input.medium" class="small" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtListingName" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Description:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <asp:TextBox ID="txtDescription" Enabled="false" runat="server" TextMode="MultiLine" cols="50" rows="5" ></asp:TextBox>
                    </div>
                </div>
                <div class="field row">
                    <div class="label">
                        <label for="input-large">Listing Date:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtListingDate" runat="server" name="input.date" class="date" disabled="disabled" />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Specification:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <asp:TextBox ID="txtSpecification" Enabled="false" runat="server" TextMode="MultiLine" cols="50" rows="5" ></asp:TextBox>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Approx Weight:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtApproxWeight" runat="server" name="input.medium" class="small" disabled="disabled" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtApproxWeight" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Location:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtLocation" runat="server" name="input.medium" class="small" disabled="disabled" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtLocation" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Condition:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <asp:TextBox ID="txtCondition" runat="server" Enabled="false" TextMode="MultiLine" cols="50" rows="5" ></asp:TextBox>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">LIsted By:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtListedBy" runat="server" name="input.medium" class="small" disabled="disabled" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtLocation" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Contact Details:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <asp:TextBox ID="txtConDetails" runat="server" TextMode="MultiLine" Enabled="false" cols="50" rows="5" ></asp:TextBox>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Expected Price:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtExpectedPrice" runat="server" name="input.medium" class="small" disabled="disabled" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtExpectedPrice" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Quantity:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtQty" runat="server" name="input.medium" class="small" disabled="disabled" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtExpectedPrice" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
                        </asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Notes:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" cols="50" rows="5"  Enabled="false" ></asp:TextBox>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Sale Starts On:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtDatestart" runat="server" name="input.date" disabled="disabled" class="date" />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-large">Sale Ends On:</label>
                    </div>
                    <div class="input col-md-8">
                        <input type="text" id="txtDateEnd" runat="server" class="date" disabled="disabled"  />
                     </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2"><label>Listing Images</label></div>
                    <div class="input col-md-8" style="min-height:30px;">

                        <asp:Repeater ID="rptImages" runat="server">
                            <HeaderTemplate>
                                <ul>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <li style="float:right; padding-right:15px; padding-bottom:15px;">
                                    <asp:Image ID="imgListing" runat="server" Width="200px" Height="200px" src='<%# Eval("ImagePath")%>' />
                                </li>
                            </ItemTemplate>
                            <FooterTemplate>
                                </ul>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Remarks:</label>
                    </div>
                    <div class="textarea textarea-editor col-md-8">
                        <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" cols="50" rows="5" CssClass="editor"></asp:TextBox>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2 label-textarea">
                        <label for="textarea">Google Link:</label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtLink" runat="server" CssClass="large"></asp:TextBox>
                    </div>
                </div>

                <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
                <div class="buttons">
                    <asp:Button UseSubmitBehavior="true" ID="btnsSubmit" OnClientClick="return checkdate();" runat="server" OnClick="btnSubmit_Click" Text="Approve" ValidationGroup="Event"/>
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"/>
                </div>
            </div>
            
            <div id="tab2" runat="Server" style="display: block;">
                <div class="fields" id="Div1" runat="server" style="display:block;">
                    <%--<div class="field row field-first">
                        <div class="label col-md-2">
                            <label for="input-small">Search</label>
                        </div>
                        <div class="input col-md-6">
                            <asp:TextBox ID="txtsSearch" runat="server" placeholder="Search by Listing/Location" CssClass="large" ></asp:TextBox>
                        </div>
                        <div class="button col-md-2">
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                        </div>
                    </div>--%>

                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging" >
                        <Columns>
                            <asp:ButtonField HeaderText="View" Text="<i class='fa fa-eye'></i>" CommandName="Modify"/>
                            <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                            <asp:BoundField HeaderText="Listing No" DataField="ListingNo" />
                            <asp:BoundField HeaderText="Listing" DataField="SaleName" />
                            <asp:BoundField HeaderText="Starts On" DataField="StartDate" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField HeaderText="Ends On" DataField="EndDate" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:BoundField HeaderText="Location" DataField="Location" />
                            <asp:BoundField HeaderText="Expected Price" DataField="ExpectedPrice" />
                            <asp:BoundField HeaderText="Approved" DataField="Approved" />
                            <asp:ButtonField HeaderText="Delete" Text="<i class='fa fa-trash'></i>" CommandName = "Remove"/>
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
        function checkdate() {

            var data = document.getElementById("<%=txtDateEnd.ClientID%>").value;
            if (new Date(data) < new Date()) {
                alert('End Sale listing date should be greater than Current Date. ');
                return false;
            } 
        }
       
    </script>
    
</asp:Content>



