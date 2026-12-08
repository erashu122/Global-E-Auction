<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="Tenders.aspx.cs" Inherits="Tenders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Timer ID="Timer1" id-="timer1" runat="server" OnTick="Timer1_Tick" Interval="15000"></asp:Timer>
            <div class="box" id="Div3">
                <div class="title" id="Div4">
                    <h5>Auctions</h5>
                </div>
                <style>
                    tr {
                        border: 1px solid #CDCDCD;
                    }
                </style>
                <div class="form">
                    <div class="fields" id="Div5" style="/*width: 48%; float: left; border-right: solid 1px #b1b1b1; padding-right: 17px;*/">
                        <div id="div6" style="overflow: auto;">
                            <div class="title" id="Div7" style="margin-bottom: 0px;">
                                <h5>Live Auctions</h5>
                                <%--<ul class="links">
                                    <li><a href="#" target="_self">See All</a></li>
                                </ul>--%>
                            </div>
                            <div style="border: 2px solid #336699;">
                                <asp:GridView ID="gvLiveTender" runat="server" ShowHeader="true" 
                                    AutoGenerateColumns="false" OnRowDataBound="gvUpCTender_RowDataBound" 
                                    AllowPaging="true" OnPageIndexChanging="gvAddUser_PageIndexChanging" 
                                    PagerSettings-Mode="Numeric" PagerStyle-CssClass="pager" 
                                    PagerStyle-BorderStyle="None" PagerStyle-BorderColor="White" PageSize="15" 
                                    PagerSettings-PageButtonCount="5" onrowcommand="gvLiveTender_RowCommand">
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                        <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                        <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField HeaderText="y_Delete" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" />
                                        <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Request To Participate" CommandName="Request" Text="<i class='fa fa-2x fa-hand-o-up'></i>" />
                                        <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Submit EMD" CommandName="EMDSubmit" Text="<i class='fa fa-2x fa-money'></i>" />
                                        <asp:CommandField ShowSelectButton="true" ItemStyle-HorizontalAlign="Center" HeaderText="Upload Document" SelectText="<i class='fa fa-2x fa-upload'></i>" />
                                        <asp:BoundField HeaderText="ID" DataField="TimeExtension" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:ButtonField CommandName="Tender" ItemStyle-HorizontalAlign="Center" HeaderText="Quote Now" Text="<i class='fa fa-2x fa-file-text'></i>" />
                                        
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <br />
                    <hr />
                    <br />
                    <div id="div8" style="/*width: 48%; float: right; overflow: auto;*/">
                        <div class="title" id="Div9" style="margin-bottom: 0;">
                            <h5>Upcoming Auctions</h5>
                            <%--<ul class="links">
                                <li><a href="#" target="_self">See All</a></li>
                            </ul>--%>
                        </div>
                        <div style="border: 2px solid #336699;">
                            <asp:GridView ID="gvUpCTender" runat="server" ShowHeader="true" 
                                AutoGenerateColumns="false" OnRowDataBound="gvUpCTender_RowDataBound" 
                                AllowPaging="true" OnPageIndexChanging="gvAddUser_PageIndexChanging" 
                                PagerSettings-Mode="Numeric" PagerStyle-CssClass="pager" 
                                PagerStyle-BorderStyle="None" PagerStyle-BorderColor="White" PageSize="15" 
                                PagerSettings-PageButtonCount="5" onrowcommand="gvLiveTender_RowCommand">
                                <Columns>
                                    <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                    <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                    <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="y_Delete" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" />
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Request For Participation" CommandName="Request" Text="<i class='fa fa-2x fa-hand-o-up'></i>" />
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Submit EMD" CommandName="EMDSubmit" Text="<i class='fa fa-2x fa-money'></i>" />
                                    <%--<asp:CommandField ShowSelectButton="true" HeaderText="Join Auction" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-legal'></i>" />--%>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UProgress1" runat="server">
        <ProgressTemplate>
            <div style="position: fixed; top:0; left:0; height: 100%; width: 100%; background-color: rgba(188,188,188, 0.5)">
                <center><i style="color: #336699; margin-top:25%; font-size: 60px;" class="fa fa-spin fa-spinner fa-3x"></i></center>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>

