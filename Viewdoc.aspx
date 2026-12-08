<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="Viewdoc.aspx.cs" Inherits="Viewdoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <div class="box">
        <div class="title">
            <h5>Event Doc Download</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field">
                    <div class="label">
                        <label>Select Event</label>
                    </div>
                    <div class="select">
                        <asp:DropDownList ID="ddlevent" runat="server"></asp:DropDownList>
                        </div>
                    <asp:Button ID="btnfind" runat="server" class="btn-Primary" ValidationGroup="submit" UseSubmitBehavior="true" Text="Find" OnClick="btnfind_Click" />
                 <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="submit" ControlToValidate="ddlevent" InitialValue="0" Display="Dynamic" ForeColor="Red" ErrorMessage="Select Event "></asp:RequiredFieldValidator></div>
                   
                </div>
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                     AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:TemplateField HeaderText = "SRN" >
                            <ItemTemplate>
                                <asp:Label ID="lblRowNumber" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                        <asp:BoundField HeaderText="Accept By" DataField="UserName" />
                        <asp:BoundField HeaderText="Email ID" DataField="Email" />
                        <asp:BoundField HeaderText="Download Time" DataField="CreationDate" />
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>

            </div>
            <br /><br />
           
        </div>
   
	<script>
	function emailvalid() {
            var kk = document.getElementById("<%=ddlevent.ClientID%>");
                    if(kk.value=="0")
					{
                        alert( "please select Event ");
                        return false;
						
                    }
					}</script>

</asp:Content>

