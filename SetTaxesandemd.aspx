<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="SetTaxesandemd.aspx.cs" Inherits="SetTaxesandemd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        div.form div.fields div.field {
            height: auto;
        }
            div.form div.fields div.field div.label {
                left: unset;
            }
            div.form div.fields div.field div.select select {
    margin: 0;
    padding: 4px 2px;
    width: 200px;
}
            div.form div.fields div.field div.label span {
    margin: 0;
    padding: 2px 0 0 0;
    height: 1%;
    display: inline-block;
    color: #363636;
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Set Taxes and EMD</h5>
        </div>
        
        <div class="form row">
            <div class="fields col-md-6" id="tab1">
               <div class="fields row">
    <div class=" col-md-12">
        <div class="field row">
            <div class="label col-md-3">
                 
                <label for="input">Event Name:<span style="color: Red;">*</span></label>
            </div>
            <div class="select col-md-8">
                <asp:DropDownList ID="ddlEvent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged"></asp:DropDownList>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlEvent" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
            </div>
        </div>
                          <div class="field row">
           <div class="label col-md-3">
               <label for="input">Sub Event Name:<span style="color: Red;">*</span></label>
           </div>
           <div class="select col-md-8">
               <asp:DropDownList ID="ddlsubevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsubevent_SelectedIndexChanged"></asp:DropDownList>
               <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlsubevent" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
           </div>
       </div>
        
        <div class="field row">
            <div class="label col-md-3">
                <label for="input"> GST(%)<span style="color: Red;">*</span></label>
            </div>
            <div class="input col-md-8">
                <input type="text" id="txtgst" runat="server" pattern="[0-9]+([\.,][0-9]+)?" class="medium" title="please input numeric value" maxlength="20"/>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtgst" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
            </div>
        </div>
        <div class="field row">
    <div class="label col-md-3">
        <label for="input"> CGST (%)<span style="color: Red;">*</span></label>
    </div>
    <div class="input col-md-8">
        <input type="text" id="txtcgst" runat="server" pattern="[0-9]+([\.,][0-9]+)?" class="medium" title="please input numeric value" maxlength="20"/>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtcgst" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
    </div>
</div>
        <div class="field row">
    <div class="label col-md-3">
        <label for="input"> Min EMD Amount<span style="color: Red;">*</span></label>
    </div>
    <div class="input col-md-8">
        <input type="text" id="txtemdamt" runat="server" pattern="[0-9]+([\.,][0-9]+)?" class="medium" title="please input numeric value" maxlength="20"/>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtemdamt" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
    </div>
</div>
       
       <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>
        <div class="buttons">
            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="submit" UseSubmitBehavior="true" Text="Submit" OnClick="btnSubmit_Click" />
        </div>
        
    </div>
    
</div>
            </div>
            <div style="border:2px solid #336699; padding:0px;" class="col-md-6">
                <div class="title" id="Div1" >
                    <h5>Event EMD and Taxes</h5>
                </div>
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>
                        <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-edit'></i>" CommandName="Select"/>
                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="EventName" DataField="EventName" />
                         <asp:BoundField HeaderText="SubEvent Name" DataField="SubEventName" />
                        <asp:BoundField HeaderText="GST(%)" DataField="GST" />
                        <asp:BoundField HeaderText="CGST(%)" DataField="CGST" /><asp:BoundField HeaderText="Min. EMD" DataField="EmdAmount" />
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
                    var ii = document.getElementById("<%=ddlEvent.ClientID%>");
                    if(ii.value=="0")
					{
                        alert( "Select select event");
                        return false;
						
                    }
       <%-- var dd = document.getElementById("<%=txtMessage.ClientID%>");
        if (dd.value.trim() =="")
					{
                        alert( "Input message");
                        return false;
						
					}
                }--%>
    </script>
</asp:Content>

