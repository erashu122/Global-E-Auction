<%@ Page Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="setreserveprice.aspx.cs" Inherits="setreserveprice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        div.form div.fields div.field {
            height: auto;
        }

            div.form div.fields div.field div.label {
                left: unset;
            }

        .hide {
            display: none;
        }

        .show {
            display: block;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>Update Reserve Price</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Event</label></div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>

                </div>

            </div>
            <div>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="6" OnRowCancelingEdit="GridView1_RowCancelingEdit"
                    OnRowEditing="GridView1_RowEditing" OnRowDataBound="GridView1_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="btn_Edit" runat="server" Text="Edit" CommandName="Edit" />
                                <asp:Button ID="Button1" runat="server" Text="View" CommandName="View" OnClientClick="return showPasswordPopup(this);" />
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Button ID="btn_Update"
                                    runat="server"
                                    Text="Update"
                                    CommandName="Update"
                                    OnClientClick="return showPasswordPopup(this);" />
                                <asp:Button ID="btn_Cancel" runat="server" Text="Cancel" Visible='<%# Convert.ToBoolean(Eval("ReservedBy")) ? true:false%>' CommandName="Cancel" />
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sub eventNo">
                            <ItemTemplate>

                                <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("SubEventID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="SubEvent Name">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Name" runat="server" Text='<%#Eval("subeventname") %>'></asp:Label>
                            </ItemTemplate>

                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reserve Price">
                            <ItemTemplate>
                                <label id="reservehide" class="">
                                    <%# Eval("reserve_price") == null || string.IsNullOrWhiteSpace(Eval("reserve_price").ToString())||Eval("reserve_price").ToString() == "0" 
    ?Eval("reserve_price").ToString() 
    : "*******"  %></label>
                                <asp:Label ID="lbl_amount" CssClass="hide" runat="server" Text='<%#  Eval("reserve_price").ToString() %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>

                                <asp:TextBox ID="txt_amount" type="text" pattern="[0-9]+([\.,][0-9]+)?" runat="server" Text='<%# Convert.ToBoolean(Eval("ReservedBy")) ? Eval("reserve_price").ToString() : "**" %>'></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Start Price">
                            <ItemTemplate>
                                <asp:HiddenField ID="rowpassword" runat="server" Value='<%#Eval("password") %>' />
                                <asp:Label ID="lbl_inc" runat="server" Text='<%#Eval("startvalue") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txt_start" type="text" min="0" runat="server" pattern="[0-9]+([\.,][0-9]+)?" Text='<%# Eval("reserve_price").ToString()%>'></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Increment">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%#Eval("increment") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txt_inc" type="text" min="0" runat="server" pattern="[0-9]+([\.,][0-9]+)?" Text='<%# Eval("increment").ToString()%>'></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="STA Price(%)">
                            <ItemTemplate>
                                <label id="stahide" class="">
                                    <%# Eval("STA") == null || string.IsNullOrWhiteSpace(Eval("STA").ToString())||Eval("STA").ToString() == "0" 
    ?Eval("STA").ToString()  
    : "*******" %></label>
                                <asp:Label ID="Label2" CssClass="hide" runat="server" Text='<%# Eval("STA").ToString() %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txt_STA" type="text" pattern="[0-9]+([\.,][0-9]+)?" runat="server" Text='<%# Convert.ToBoolean(Eval("ReservedBy")) ? Eval("STA").ToString() : "*******" %>'></asp:TextBox>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Start Date&Time ">
                            <ItemTemplate>
                                <asp:Label ID="lbl_start" runat="server" Text='<%#Eval("start") %>'></asp:Label>
                            </ItemTemplate>

                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="End Date&Time">
                            <ItemTemplate>
                                <asp:Label ID="lbl_end" runat="server" Text='<%#Eval("End") %>'></asp:Label>
                            </ItemTemplate>

                        </asp:TemplateField>
                    </Columns>
                    <%-- <HeaderStyle BackColor="#663300" ForeColor="#ffffff"/>
            <RowStyle BackColor="#e7ceb6"/>--%>
                </asp:GridView>
            </div>

        </div>
    </div>
    <style>
        .password-modal {
            display: none;
            position: fixed;
            z-index: 99999;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.5);
        }

        .password-box {
            width: 400px;
            background: #fff;
            padding: 25px;
            border-radius: 8px;
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            box-shadow: 0 5px 20px rgba(0,0,0,0.3);
        }

            .password-box h3 {
                margin-top: 0;
            }

        .password-input {
            width: 100%;
            padding: 10px;
            margin-top: 10px;
            box-sizing: border-box;
        }

        .password-buttons {
            margin-top: 20px;
            text-align: right;
        }

            .password-buttons button {
                padding: 8px 18px;
                margin-left: 8px;
                cursor: pointer;
            }
    </style>
    <asp:HiddenField ID="hdnRowIndex" runat="server" />
    <asp:HiddenField ID="hdnPassword" runat="server" />

    <asp:Button ID="btnConfirmPassword"
        runat="server"
        Text="Confirm"
        Style="display: none;"
        OnClick="btnConfirmPassword_Click" />
    <div id="passwordModal" style="display: none;">
        <div class="password-box">

            <h3>Input Password</h3>

            <asp:TextBox ID="txtPassword"
                runat="server"
                TextMode="Password"
                placeholder="Enter Password">
            </asp:TextBox>

            <br />
            <br />

            <button type="button" onclick="confirmPassword()">
                Confirm
            </button>

            <button type="button" onclick="closePasswordPopup()">
                Cancel
            </button>

        </div>
    </div>
    <script>
        var selectedUpdateButton = null;

        function showPasswordPopup(btn) {

            selectedUpdateButton = btn;

            // GridView row ka index
            var row = btn.closest("tr");

            document.getElementById('<%= hdnRowIndex.ClientID %>').value =
                row.rowIndex - 1;

            document.getElementById('<%= txtPassword.ClientID %>').value = '';

            document.getElementById('passwordModal').style.display = 'block';

            return false;
        }

        function closePasswordPopup() {

            document.getElementById('passwordModal').style.display = 'none';

            selectedUpdateButton = null;
        }

        function confirmPassword() {

            var password =
                document.getElementById('<%= txtPassword.ClientID %>').value;
            var rowIndex = parseInt(document.getElementById('<%= hdnRowIndex.ClientID %>').value, 10);
            var grid = document.getElementById('<%= GridView1.ClientID %>');
            var row = grid.rows[rowIndex + 1];
            if (password.trim() === '') {
                alert('Please enter password');
                return;
            }
            if (selectedUpdateButton.value == "View" && password.trim() !== row.querySelector('[id$="rowpassword"]').value) {
                alert('Wrong password');
                return;
            }
            document.getElementById('<%= hdnPassword.ClientID %>').value =
                password;

            // Popup close
            document.getElementById('passwordModal').style.display = 'none';
            if (selectedUpdateButton.value != "View") {
                // HIDDEN ASP.NET BUTTON CLICK
                document.getElementById('<%= btnConfirmPassword.ClientID %>').click();
            }
            else {

                row.querySelector('[id$="lbl_amount"]').classList.remove("hide");
                row.querySelector('[id$="reservehide"]').classList.add("hide");
                row.querySelector('[id$="Label2"]').classList.remove("hide");
                row.querySelector('[id$="stahide"]').classList.add("hide");
                if (selectedUpdateButton.value == "Edit") {
                    // HIDDEN ASP.NET BUTTON CLICK
                    selectedUpdateButton.click();
                }

            }
        }
    </script>
</asp:Content>




