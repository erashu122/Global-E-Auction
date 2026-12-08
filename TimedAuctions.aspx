<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="TimedAuctions.aspx.cs" Inherits="TimedAuctions" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="box" id="win">
                <div class="title" id="tabs">
                    <h5>Events</h5>
                </div>
                <style>
                    tr {
                        border: 1px solid #CDCDCD;
                    }
                </style>
                <div class="form">
                    <div class="fields" id="tab1" style="/*width: 48%; float: left; border-right: solid 1px #b1b1b1; padding-right: 17px; */">
                        <div id="divmain" style="overflow: auto;">
                            <div class="title" id="Div2" style="margin-bottom: 0px;">
                                <h5>Live Auctions</h5>
                                <%--<ul class="links">
                                    <li><a href="#" target="_self">See All</a></li>
                                </ul>--%>
                            </div>
                            <div style="border: 2px solid #336699;">
                                <asp:GridView ID="gvAddUser" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowCommand="gvRemUser_RowCommand" OnRowDataBound="gvAddUser_RowDataBound" AllowPaging="true" OnPageIndexChanging="gvAddUser_PageIndexChanging" PagerSettings-Mode="Numeric" PagerStyle-CssClass="pager" PagerStyle-BorderStyle="None" PagerStyle-BorderColor="White" PageSize="15" PagerSettings-PageButtonCount="5">
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                        <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                        <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                        <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                        <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" />
                                        <asp:TemplateField HeaderText="Join Auction" ShowHeader="False">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="LinkButton1" runat="server" target="_blank"  rel="noopener noreferrer" CausesValidation="False" OnClick="LinkButton1_Click" OnClientClick="SetTarget();" CommandName="Select" Text="<i class='fa fa-2x fa-legal'></i>"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <br />
                    <hr />
                    <br />
                    <div id="divpert" style="/*width: 48%; float: right; */ overflow: auto;">
                        <div class="title" id="Div1" style="margin-bottom: 0;">
                            <h5>Upcoming Auctions</h5>
                            <%--<ul class="links">
                                <li><a href="#" target="_self">See All</a></li>
                            </ul>--%>
                        </div>
                        <div style="border: 2px solid #336699;">
                            <asp:GridView ID="gvRemUser" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvAddUser_RowDataBound" OnRowCommand="gvRemUser_RowCommand" AllowPaging="true" PagerSettings-Mode="Numeric" PagerStyle-BorderColor="White" PagerStyle-CssClass="pagination" PageSize="15" PagerSettings-PageButtonCount="5">
                                <Columns>
                                    <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                    <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                    <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                    <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Insert Reserved Bid" CommandName="Reserve" Text="<i class='fa fa-2x fa-sort-amount-asc'></i>" />
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" />
                                    <asp:TemplateField HeaderText="Join Auction" ShowHeader="False">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="LinkButton1" runat="server" target="_blank"  rel="noopener noreferrer" CausesValidation="False" OnClick="LinkButton1_Click" OnClientClick="SetTarget();" CommandName="Select" Text="<i class='fa fa-2x fa-legal'></i>"></asp:HyperLink>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                    
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>



