<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="ResetRequest.aspx.cs" Inherits="ResetRequest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Manage Events</h5>
        </div>
        <p>Following Users Has Requested to Reset Their Password</p>
        <div class="form">
            <asp:MultiView ID="MV1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" OnRowEditing="gvDetails_RowEditing" OnRowDataBound="gvDetails_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                        <Columns>
                            <asp:CommandField HeaderText="Reset" ItemStyle-HorizontalAlign="Center" EditText="<i class='fa fa-2x fa-repeat'></i>" ShowEditButton="true" />
                            <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="ID" DataField="UserID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="Message" DataField="Messgae" />
                            <asp:BoundField HeaderText="User Name" />
                            <asp:BoundField HeaderText="Requested At" DataField="ModificationDate" />
                        </Columns>
                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                </asp:View>
                <asp:View ID="View2" runat="server">
                    <p>Password reset successfully. Please Find the OTP Below.</p>
                    <div class="fields">
                        <div class="field">
                            <div class="lable">
                                <label for="input">One-Time Password : </label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtPwd" runat="server" class="small" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtPwd" ValidationGroup="ABC" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="buttons" style="height:25px">
                            <asp:LinkButton ID="btnSend" runat="server" CssClass="btn-Primary" Text="Back" ValidationGroup="ABC" OnClick="btnSend_Click"></asp:LinkButton>
                        </div>
                    </div>
                </asp:View>
            </asp:MultiView>
        </div>
    </div>

</asp:Content>

