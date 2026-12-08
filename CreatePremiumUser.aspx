<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" ClientIDMode="Static" CodeFile="CreatePremiumUser.aspx.cs" Inherits="CreatePremiumUser" %>

<script runat="server">

    
</script>



<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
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
            <h5>Create E-Market Place User</h5>
            <ul class="links">
		        <li><a href="javascript:void(0);" onclick="settab1();">Add E-Market Place User</a></li>
		        <li><a href="javascript:void(0);" onclick="settab2();">Edit E-Market Place Users</a></li>
	        </ul>
        </div>
        
        <div class="form">
            <div id="tab1" runat="server">
                <div class="row">
                    <div class="fields col-md-7">
                        <div class="field row">
                            <div class="label col-md-3">
                                <label for="input-medium" style="display:inline-flex">User Email ID:<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input col-md-7">
                                <asp:TextBox ID="txtEmail"  runat="server" CssClass="medium" placeholder="input Email Address" MaxLength="200" ></asp:TextBox>
                                 
                                <asp:LinkButton ID="lnkVerify" OnClientClick="return emailvalid()" Style="margin: 3px 5px; padding: 8px 9px; background: #336699; position: absolute; color: White;" runat="server" Text="Fetch User Details" OnClick="lnkVerify_Click" ValidationGroup="ABC"></asp:LinkButton>
                               
                            </div>
                        </div>
                        <asp:Label ID="lblEventType" runat="server" Text="" Visible="false"></asp:Label>
                        <div class="field row">
                            <div class="label col-md-3">
                                <label for="input-medium">Starting From</label>
                            </div>
                            <div class="input col-md-7">
                                <input id="txtStartDate" type="text" runat="server" class="date form-control" readonly />
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-3">
                                <label for="input-medium">Ending Till</label>
                            </div>
                            <div class="input col-md-7">
                                <input id="txtEndDate" type="text" runat="server" class="date form-control" readonly />
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-3">
                                <label for="input-medium">Remark:</label>
                            </div>
                            <div class="input col-md-7">
                                <textarea type="" id="txtRemark" name="input.medium" class="medium" placeholder="Input remark" maxlength="300" runat="server"></textarea>
                                                                                                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ValidationGroup="remarkfield" Display="Dynamic"
ErrorMessage="please enter a valid input (letters, numbers, spaces, commas, periods, and hyphens only)" ValidationExpression="^[a-zA-Z0-9\s,.'-]+$"
ControlToValidate="txtRemark"></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="field">
                            <div class="buttons">
                                <asp:Button ID="btnSubmit" runat="server" UseSubmitBehavior="true" ValidationGroup="remarkfield" OnClientClick="return emailsubmitvalid()" Text="Create User" OnClick="btnSubmit_Click" />
                                <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click" Visible="false"/>                
                            </div>
                            <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>
                        </div>
                    </div>
                    <div style="border:2px solid #336699; padding:0px;" class="col-md-5">
                        <div class="title" id="Div1" style=" margin:0px;">
                            <h5>User Details</h5>
                        </div>
                        <table >
                            <tr>
                                <th style="width:40%;">Name</th>
                                <td><asp:Label ID="lblUsrName" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Organization</th>
                                <td><asp:Label ID="lblOrganization" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Designation</th>
                                <td><asp:Label ID="lblDesignation" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Mobile</th>
                                <td><asp:Label ID="lblMobile" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <th>Address</th>
                                <td><asp:Label ID="lblAddress" runat="server"></asp:Label></td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
            <div id="tab2" runat="server">
                <asp:GridView ID="gvData" runat="server" OnRowCommand="gvData_RowCommand" AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" HeaderText="User Email" />
                        <asp:ButtonField CommandName="Select" HeaderText="Edit" Text="<i class='fa fa-edit'></i>" />
                        <asp:BoundField DataField="EmailID" HeaderText="User Email" />
                        <asp:BoundField DataField="StartDate" HeaderText="Start Date" />
                        <asp:BoundField DataField="EndDate" HeaderText="End Date" />
                        <asp:BoundField DataField="Expired" HeaderText="Expired" />
                        <asp:ButtonField CommandName="Remove" HeaderText="Delete" Text="<i class='fa fa-trash'></i>" />
                    </Columns>
                </asp:GridView>
            </div>

        </div>

    </div>

    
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
           
                    var ii = document.getElementById("<%=txtEmail.ClientID%>");
                    if(ii.value=="")
					{
                        alert( "Input Email ");
                        return false;
						
                    }
                    else
                    {
                        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

                        if( !emailPattern.test(ii.value))
                        {
                            alert("Input Valid Email ");
                            return false;
                        }
                    }
        }
        function emailsubmitvalid() {
            var isValid = Page_ClientValidate('remarkfield');
            if (!isValid) {

                return false;

            }
            var ii = document.getElementById("<%=txtEmail.ClientID%>");
                     if (ii.value == "") {
                         alert("Input Email ");
                         return false;

                     }
                     else {
                         const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

                         if (!emailPattern.test(ii.value)) {
                             alert("Input Valid Email ");
                             return false;
                         }
            }
            var data = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var data1 = document.getElementById("<%=txtEndDate.ClientID%>").value;
            if (new Date(data) > new Date(data1)) {
                alert('End Event date time should be greater than start event date & time ');
                return false;
            }
                 }
    </script>
</asp:Content>


