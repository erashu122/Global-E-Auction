<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="addEmails.aspx.cs" Inherits="addEmails" %>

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
            <h5>Add Email IDs</h5>
            
        </div>
        
        <div class="form row" >
            <div class="fields col-md-7" id="tab1" >
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">Person Name</label>
                    </div>
                    <div class="input col-md-7">
                        <input type="text" id="txtPersonName" name="input.medium" class="medium" runat="server"/>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-3">
                        <label for="input-medium">Email ID</label>
                    </div>
                    <div class="input col-md-7">
                        <input type="text" id="txtemaildID" name="input.medium" class="medium" runat="server"/>
                    </div>
                </div>
                <div class="field row ">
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
            <div style="border:2px solid #336699; overflow:auto; padding:0px;" class="col-md-5">
                <div class="title" id="Div1" >
                    <h5>Email IDs</h5>
                </div>
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Select"/>
                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Person" DataField="PersonName" />
                        <asp:BoundField HeaderText="Email ID" DataField="EmailID" />
                        <asp:BoundField HeaderText="In Use" DataField="Default" />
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

