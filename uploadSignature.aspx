<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="uploadSignature.aspx.cs" Inherits="uploadSignature" %>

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
            <h5>Upload Signature</h5>            
        </div>
        
        <div class="form row">
            <div class="fields col-md-7" id="tab1">
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">Signature Person</label>
                    </div>
                    <div class="input col-md-7">
                        <input type="text" id="txtPersonName" name="input.medium" class="large" runat="server"/>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">Upload Signature</label>
                    </div>
                    <div class="input col-md-7">
                        <asp:FileUpload ID="flSignature" runat="server" CssClass="large" />&nbsp;
                        <asp:Image ID="imgSignature" runat="server" Height="100px" />
                    </div>
                </div>
                <div class="field  row ">
                    <div class="label col-md-3">
                        <label for="input-medium">Use this:</label>
                    </div>
                    <div class="input col-md-7">
                        <asp:CheckBox ID="chkDefault" runat="server" Text="Make this signature as default"/>
                    </div>
                </div>
                <div class="buttons">
                    <asp:Button ID="btnSubmit" runat="server" UseSubmitBehavior="true" Text="Submit" OnClick="btnSubmit_Click" />
                    <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click"/>
                    
                </div>
                <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>
                <br />
            </div>
            <div style="border:2px solid #336699; padding:0px; overflow:auto" class="col-md-5">
                <div class="title" id="Div1" >
                    <h5>Uploaded Signatures</h5>
                </div>
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Select"/>
                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Person" DataField="PersonName" />
                        <asp:TemplateField HeaderText="Signature">
                            <ItemTemplate>
                                <img src="<%# Eval("Signature") %>" height="150px" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Default" DataField="Default" />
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

