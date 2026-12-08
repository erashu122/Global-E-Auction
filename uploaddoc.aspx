<%@ Page Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="uploaddoc.aspx.cs" Inherits="uploaddoc" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box" runat ="server" id="formtab" visible="false" style="border: 2px solid #336699;">
        <div class="title">
            <h5><strong>Document </strong> <b>Information</b></h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field">
                    <div class="label">
                        <label for="input-large">Event Type:</label>
                    </div>
                    <div class="input">

                        <asp:TextBox ID="lbleventtype" runat="server" CssClass="large" Font-Bold="true" ></asp:TextBox>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input-large">Event Name:</label>
                    </div>
                    <div class="input">
                        <asp:TextBox ID="lbleventname" runat="server" CssClass="large" Font-Bold="true" ></asp:TextBox>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input-large">Event Starts On:</label>
                    </div>
                    <div class="input">
                        <asp:TextBox ID="LabelDatestart" runat="server" Font-Bold="true" ></asp:TextBox>
                        <asp:TextBox ID="LabelTimeStart" runat="server" Font-Bold="true" Style="margin-left: 50px;" ></asp:TextBox>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input-large">Event Ends On:</label>
                    </div>
                    <div class="input">
                        <asp:TextBox ID="LabelDateEnd" runat="server" Font-Bold="true" ></asp:TextBox>
                        <asp:TextBox ID="LabelTimeEnd" runat="server" Font-Bold="true" Style="margin-left: 50px;" ></asp:TextBox>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input-valid">Address</label>
                    </div>
                    <div class="input">

                        <asp:TextBox ID="lblAddress" runat="server" Font-Bold="true" TextMode="MultiLine" />
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input-large">Documents</label>
                    </div>
                    <asp:Label ID="lblevent" runat="server" Visible="false"></asp:Label>
                    <div class="input">

                        <input type="text" id="txtdocument" runat="Server" name="input.valid" class="small" placeholder="Document Name" />
                        <asp:FileUpload ID="fldocument" runat="server" />
                        <asp:LinkButton ID="uploaddoc1" Style="margin: 3px 5px; padding: 8px 9px; background: #336699; float:right; color: White;" runat="server" Text="Upload" OnClick="uploaddoc_Click" ValidationGroup="XYZ" CssClass="btn-Primary"></asp:LinkButton>
                        <asp:Label ID="doc" runat="server" Visible="false" Style="margin-left: 100px;">Doc</asp:Label>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="XYZ"
                            ErrorMessage="Field is Empty" ControlToValidate="fldocument" ForeColor="Red"></asp:RequiredFieldValidator>
                    </div>

                    <asp:Label ID="lblid" runat="server" Visible="False">0</asp:Label>
                </div>
                <style>
                    .hide {
                        display:none;
                    }
                </style>
                <div class="field">
                    <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                        OnRowCommand="gvdocument_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                        <Columns>
                            <asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText=" Event ID" DataField="EventId" />
                            <asp:BoundField HeaderText="Name Of Document" DataField="NameOfDocument" />
                            <asp:BoundField HeaderText="Link" DataField="Link" />
                            <asp:ButtonField HeaderText="Delete" Text="<i class='fa fa-trash'></i>" CommandName="Remove" />
                        </Columns>
                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>


