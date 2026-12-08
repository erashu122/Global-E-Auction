<%@ Page Title="Auctions" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="~/Auctions.aspx.cs" Inherits="Auctions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="resources/css/auction-market.css?v=3" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <main id="win" class="auction-market" aria-labelledby="auction-title">
                <header class="auction-heading">
                    <h1 id="auction-title">Auctions</h1>
                    <p>Find live auctions and see what opens next.</p>
                </header>
                <section class="auction-section" aria-labelledby="live-auctions">
                    <div class="auction-section-heading">
                        <span class="auction-section-icon" aria-hidden="true"><i class="fa fa-gavel"></i></span>
                        <div>
                            <h2 id="live-auctions">Live Auctions</h2>
                            <p>Auctions currently open for bidding.</p>
                        </div>
                    </div>
                    <div class="auction-table-wrap" role="region" aria-labelledby="live-auctions" tabindex="0">
                        <asp:GridView ID="gvAddUser" runat="server" CssClass="auction-grid" ShowHeader="true" AutoGenerateColumns="false" OnRowCommand="gvRemUser_RowCommand" OnRowDataBound="gvAddUser_RowDataBound" AllowPaging="true" OnPageIndexChanging="gvAddUser_PageIndexChanging" PagerSettings-Mode="Numeric" PagerStyle-CssClass="pager" PagerStyle-BorderStyle="None" PagerStyle-BorderColor="White" PageSize="15" PagerSettings-PageButtonCount="5">
                            <Columns>
                                <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                <asp:TemplateField HeaderText="Department">
                                    <ItemTemplate>
                                        <%# Eval("onbehalf") %> - <%# Eval("Address") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-eye' aria-hidden='true'></i><span class='auction-action-label'>View details</span>" />
                                <asp:TemplateField HeaderText="Join Auction" ShowHeader="False">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="LinkButton1" runat="server" target="_blank"  rel="noopener noreferrer" CausesValidation="False" OnClick="LinkButton1_Click" OnClientClick="SetTarget();" CommandName="Select" Text="<i class='fa fa-gavel' aria-hidden='true'></i><span class='auction-action-label'>Join</span>"></asp:HyperLink>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="auction-empty">
                                    <i class="fa fa-gavel" aria-hidden="true"></i>
                                    <p class="auction-empty-title">No live auctions available</p>
                                    <p>Auctions open to you will appear here when bidding starts.</p>
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </section>
                <section class="auction-section" aria-labelledby="upcoming-auctions">
                    <div class="auction-section-heading">
                        <span class="auction-section-icon" aria-hidden="true"><i class="fa fa-calendar-o"></i></span>
                        <div>
                            <h2 id="upcoming-auctions">Upcoming Auctions</h2>
                            <p>Scheduled auctions and their start times.</p>
                        </div>
                    </div>
                    <div class="auction-table-wrap" role="region" aria-labelledby="upcoming-auctions" tabindex="0">
                        <asp:GridView ID="gvRemUser" runat="server" CssClass="auction-grid" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvAddUser_RowDataBound" OnRowCommand="gvRemUser_RowCommand" AllowPaging="true" PagerSettings-Mode="Numeric" PagerStyle-BorderColor="White" PagerStyle-CssClass="pagination" PageSize="15" PagerSettings-PageButtonCount="5">
                            <Columns>
                                <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                <asp:TemplateField HeaderText="Department">
                                    <ItemTemplate>
                                        <%# Eval("onbehalf") %> - <%# Eval("Address") %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-eye' aria-hidden='true'></i><span class='auction-action-label'>View details</span>" />
                                <asp:TemplateField HeaderText="Join Auction" ShowHeader="False">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="LinkButton1" runat="server" target="_blank"  rel="noopener noreferrer" CausesValidation="False" OnClick="LinkButton1_Click" OnClientClick="SetTarget();" CommandName="Select" Text="<i class='fa fa-gavel' aria-hidden='true'></i><span class='auction-action-label'>Join</span>"></asp:HyperLink>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="auction-empty">
                                    <i class="fa fa-calendar-o" aria-hidden="true"></i>
                                    <p class="auction-empty-title">No upcoming auctions scheduled</p>
                                    <p>Scheduled auctions will appear here as they are published.</p>
                                </div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </section>
            </main>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
