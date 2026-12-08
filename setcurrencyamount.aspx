<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="setcurrencyamount.aspx.cs" Inherits="setcurrencyamount" %>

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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="box">
        <div class="title">
            <h5>Update Currency Amount</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2"><label>Select Event</label></div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                                                
                </div>
                <div class="field row">
                    <div class="label col-md-2"><label>set Currency</label></div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlcurrency" runat="server">
                           <asp:ListItem Value="0">Select</asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="select col-md-4" style="margin-left:0px;">
                        <asp:TextBox ID="txtamount" runat="server" type="number" min="0" placeholder="input amount" oninput="this.value = this.value.slice(0, 9)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtamount" ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red">
</asp:RequiredFieldValidator> </div> 
                     <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary" style="display: inline-block; width: auto; padding: 6px 12px;" Text="Add" UseSubmitBehavior="true" ValidationGroup="Event" OnClick="Button1_Click" />
                </div>
            </div>
            <div>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="6" OnRowCancelingEdit="GridView1_RowCancelingEdit"

OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating">
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:Button ID="btn_Edit" runat="server" Text="Edit" CommandName="Edit" />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Button ID="btn_Update" runat="server" Text="Update" CommandName="Update"/>
                        <asp:Button ID="btn_Cancel" runat="server" Text="Cancel" CommandName="Cancel"/>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ID">
                    <ItemTemplate>
                        <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("id") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Currency Name">
                    <ItemTemplate>
                        <asp:Label ID="lbl_Name" runat="server" Text='<%#Eval("currency_name") %>'></asp:Label>
                    </ItemTemplate>
                   
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Amount">
                    <ItemTemplate>
                        <asp:Label ID="lbl_amount" runat="server" Text='<%#Eval("amount") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txt_amount" type="number" min="0" runat="server" oninput="this.value = this.value.slice(0, 9)" Text='<%#Eval("amount") %>'></asp:TextBox>
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
           <%-- <HeaderStyle BackColor="#663300" ForeColor="#ffffff"/>
            <RowStyle BackColor="#e7ceb6"/>--%>
        </asp:GridView>
            </div>
            
        </div>
    </div>
 

    
</asp:Content>



