<%@ Page Title="" Language="C#" MasterPageFile="~/InvigilatorPage.master" AutoEventWireup="true" CodeFile="ReservedBid.aspx.cs" Inherits="ReservedBid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>Bid Results</h5>
        </div>
        <div class="form">
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:BoundField HeaderText="#"  />
                        <asp:BoundField HeaderText="Min. Increment" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Sub Event Name" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Sub Event Type" DataField="SubEventType" />
                        <asp:BoundField HeaderText="Starts On" DataField="Start" />
                        <asp:BoundField HeaderText="Start Value" DataField="StartValue" />
                        <asp:BoundField HeaderText="Min. Increment" DataField="Increment" />
                        <asp:TemplateField HeaderText="Your Reserved Bid" >
                            <ItemTemplate>
                                <asp:TextBox ID="txtReserve" runat="server"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>                        
                        <asp:BoundField HeaderText="Min. Increment" DataField="delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
                <asp:Label ID="lblEventID" runat="server" Visible="false" Text="0"></asp:Label>
            </div>
            <div class="field">
                <div class="buttons"><br />
                    <asp:Button ID="lbutSAve" runat="server" title="Save" OnClick="lbutSAve_Click" Text ="Save" />
                </div>
            </div>
        </div>
    </div>

</asp:Content>

