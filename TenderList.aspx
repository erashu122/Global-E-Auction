<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="TenderList.aspx.cs" Inherits="TenderList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>Auction Document Upload</h5>
        </div>
        <div class="form">
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false" OnRowCommand ="gvdocument_RowCommand"
                    OnRowDataBound="gvdocument_RowDataBound" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />--%>
                        <asp:BoundField HeaderText="#"  />
                        <asp:BoundField HeaderText="Min. Increment" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"/>
                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                        <asp:BoundField HeaderText="Sub Event Name" DataField="SubEventName" />
                        <asp:TemplateField HeaderText="Download Auction Document" >
                            <ItemTemplate>
                                <asp:HyperLink ID="hlDownload" runat="server" target="_blank"  rel="noopener noreferrer" NavigateUrl='<%#Eval("ImagePath")%>'><i class="fa fa-download fa-2x"></i></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField HeaderText="Upload a File" Text="<i class='fa fa-upload fa-2x'></i>" CommandName="Upload"/>
                        <asp:TemplateField HeaderText="File Name" >
                            <ItemTemplate>
                                <asp:HyperLink ID="hlkFile" runat="server" download Text='File Not Available'></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:ButtonField HeaderText="Remove File" Text="<i class='fa fa-trash fa-2x'></i>" CommandName="Remove"/>
                        
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
                <asp:Label ID="lblEventID" runat="server" Visible="false" Text="0"></asp:Label>
            </div>
            <div class="field hide">
                <div class="buttons"><br />
                    <asp:Button ID="lbutSAve" runat="server" title="Save" OnClick="lbutSAve_Click" Text ="Save" />
                </div>
            </div>
        </div>
    </div>

</asp:Content>

