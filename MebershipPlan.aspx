<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true"  CodeFile="MebershipPlan.aspx.cs" Inherits="MebershipPlan" %>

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
            <h5>Membership Plan</h5>
            
        </div>
        
        <div class="form row">
            <div class="fields col-md-7" id="tab1">
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">Name</label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtMembershipType" runat="server" placeholder="Input Plan name" CssClass="medium" MaxLength="50" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate="txtMembershipType"  ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                                          <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" Display="Dynamic" 
ErrorMessage="Input Valid Plan Name" ValidationGroup="Event"  ValidationExpression="^[A-Za-z\s&.,'-]{1,100}$"
ControlToValidate="txtMembershipType"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">Membership Amount</label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtAmount" CssClass="medium" type="number" min="0"   placeholder="Input Plan Amount" runat="server" oninput="this.value = this.value.slice(0, 9)" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtAmount"   ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">Membership Tenure<br />(in months)</label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtMembershipTenure" CssClass="medium" type="number" min="0" placeholder="Input Plan Tenure in months" runat="server" oninput="this.value = this.value.slice(0, 9)" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtMembershipTenure"   ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="buttons">
                    <asp:Button ID="btnSubmit" runat="server"  ValidationGroup="Event" UseSubmitBehavior="true" Text="Submit" OnClick="btnSubmit_Click" />
                    <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click"/>
                    
                </div>
                <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>

            </div>
            <div style="border:2px solid #336699; padding:0px;" class="col-md-5">
                <div class="title" id="Div1" >
                    <h5>Event Wise Flash Message</h5>
                </div>
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Select"/>
                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Plan Name" DataField="MembershipPlan" />
                        <asp:BoundField HeaderText="Tenure" DataField="Tenure" />
                        <asp:BoundField HeaderText="Price" DataField="Price" />
                        <asp:ButtonField HeaderText="Delete" Text="<i class='fa fa-trash'></i>" CommandName="Remove"/>
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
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
	</script>
</asp:Content>



