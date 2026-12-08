<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="viewTNCAccept.aspx.cs" EnableEventValidation="false" Inherits="viewTNCAccept" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>T & C Accept Report</h5>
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
                    OnRowCommand= "gvdocument_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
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
                        <asp:ButtonField ButtonType="Link" Text="Download Tnc" HeaderText="Action" CommandName="Show" />
                        <asp:BoundField HeaderText="#" DataField="Userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Accept Time" DataField="CreationDate" />
                        <asp:BoundField HeaderText="IP Address" DataField="UserSystem" />
                        <asp:BoundField HeaderText="DSC" DataField="DSC_Name" />
<asp:BoundField HeaderText="Serial Number" DataField="DSC_Snumber" />
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>

            </div>
            <br /><br />
            <div class="field" runat="server" id="printbtn" visible="false" style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>

                     <asp:LinkButton ID="btnexcel" Visible="false"   runat="server" title="Print in Excel" OnClientClick="return emailvalid()" OnClick="btnexcel_Click" ><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClientClick="return emailvalid()" OnClick="btnpdf_Click" ><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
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



