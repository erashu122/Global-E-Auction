<%@ Page Title="" Language="C#" MasterPageFile="~/ClientPage.master" AutoEventWireup="true" CodeFile="Index-Client.aspx.cs" Inherits="Index_Client" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type = "text/javascript">
    function SetTarget() {
        //alert(document.forms[0].get_children("a").length);
        document.forms[0].target = "_blank";
    }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <%--<asp:Timer id-="timer1" runat="server" disa OnTick="Unnamed_Tick"></asp:Timer>--%>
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
                                <ul class="links">
                                    <li><a href="Auctions.aspx" target="_self">See All</a></li>
                                </ul>
                            </div>
                            <div style="border: 2px solid #336699;">
                                <asp:GridView ID="gvAddUser" runat="server" AutoGenerateColumns="False" OnRowDataBound="gvRemUser_RowDataBound" OnRowCommand="gvLiveTender_RowCommand">
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" >
                                        <HeaderStyle CssClass="hide" />
                                        <ItemStyle CssClass="hide" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Sr" ItemStyle-HorizontalAlign="Right" >
                                        <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                        <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                        <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" >
                                        <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" >
                                        <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" >
                                        <ItemStyle HorizontalAlign="Center" />
                                        </asp:ButtonField>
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
                            <ul class="links">
                                <li><a href="Auctions.aspx" target="_self">See All</a></li>
                            </ul>
                        </div>
                        <div style="border: 2px solid #336699;">
                            <asp:GridView ID="gvRemUser" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" OnRowCommand="gvLiveTender_RowCommand">
                                <Columns>
                                    <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="Sr" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                    <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                    <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                    <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                      </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

