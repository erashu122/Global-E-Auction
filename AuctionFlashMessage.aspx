<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true"  CodeFile="AuctionFlashMessage.aspx.cs" Inherits="AuctionFlashMessage" %>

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
            <h5>Auction Flash Message</h5>
        </div>
        
        <div class="form row">
            <div class="fields col-md-8" id="tab1">
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Event</label>
                    </div>
                    <div class="select col-md-8">
                        <asp:DropDownList ID="ddlEvents" runat="server" OnSelectedIndexChanged="ddlUser_SelectedIndexChanged"  AutoPostBack="true"></asp:DropDownList>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Flash Message</label>
                    </div>
                    <div class="input col-md-8">
                        <asp:TextBox ID="txtMessage" TextMode="MultiLine" placeholder="input Flash Message" style="width:100%" Rows="5" CssClass="medium" runat="server" MaxLength="500"/>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="submit" runat="server" ControlToValidate="txtMessage"  ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="buttons">
                    <asp:Button ID="btnSubmit" runat="server" UseSubmitBehavior="true" ValidationGroup="submit"  Text="Submit" OnClientClick="return emailvalid()" OnClick="btnSubmit_Click" />
                    <asp:Button ID="Button1" runat="server" Text="Reset" OnClick="Button1_Click"/>
                    
                </div>
                <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>
                <br />&nbsp;
            </div>
            <div style="border:2px solid #336699; padding:0px;" class="col-md-4">
                <div class="title" id="Div1" >
                    <h5>Event Wise Flash Message</h5>
                </div>
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Select"/>
                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Events" DataField="EventName" />
                        <asp:BoundField HeaderText="Mesage" DataField="Message" />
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
    <script>
	function emailvalid() {
                    var ii = document.getElementById("<%=ddlEvents.ClientID%>");
                    if(ii.value=="0")
					{
                        alert( "Select select event");
                        return false;
						
                    }
        var dd = document.getElementById("<%=txtMessage.ClientID%>");
        if (dd.value.trim() =="")
					{
                        alert( "Input message");
                        return false;
						
					}
                }
    </script>
</asp:Content>

