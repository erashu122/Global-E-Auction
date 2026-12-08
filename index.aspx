<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            
            <div class="box row" id="win" style="background-color: transparent;">
                <style>
                    tr {
                        border: 1px solid #CDCDCD;
                    }
                </style>
                    <div class="fields col-md-6" id="tab1" style="border-right: solid 1px #b1b1b1; margin-bottom:10px;">
                        <div id="divmain">
                            <div class="title" id="Div2" style="margin-bottom: 0px;">
                                <h5>IPs Unblock Requests</h5>
                                <ul class="links">
                                    <li><a href="BlockRequest.aspx" target="_self">See All</a></li>
                                </ul>
                            </div>
                            <div style="border: 2px solid #336699; height: 200px; overflow: auto; background-color: white">
                                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" >
                                    <Columns>
                                        <asp:CommandField HeaderText="UnBlock" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-unlock'></i>" ShowSelectButton="true" />
                                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="ID" DataField="UserID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="IP" DataField="UserSystem" />
                                        <asp:BoundField HeaderText="User Name" DataField="ActiveUser" />
                                        <asp:BoundField HeaderText="Requested At" DataField="ModificationDate" />
                                    </Columns>
                                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
					<div id="div8" class="col-md-6" style=" margin-bottom:10px;">
                        <div class="title" id="Div9" style="margin-bottom: 0;">
                            <h5>New Customers</h5>
                            <ul class="links">
                                <li><a href="InactiveUser.aspx" target="_self">See All</a></li>
                            </ul>
                        </div>
                        <div style="border: 2px solid #336699; height:200px; overflow: auto; background-color: white">
                            <asp:GridView ID="gdeditform" runat="server" AutoGenerateColumns="False" OnRowCommand="gdeditform_RowCommand">
                                <Columns>
                                    <asp:ButtonField HeaderText="Inactive" ItemStyle-HorizontalAlign="Center" CommandName="Inactive" Text="Active" />
                                    <asp:BoundField HeaderText="Type" DataField="Type" />
                                    <asp:BoundField HeaderText="Email ID" DataField="EmailId" />
                                    <asp:BoundField HeaderText="Organisation" DataField="OrgName" />
                                    <asp:BoundField HeaderText="Name" DataField="Name" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />                            
                                    <asp:BoundField HeaderText="Contact No" DataField="CellNumber"/>
                                    <asp:BoundField HeaderText="Contact No" DataField="UserId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="Contact No" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />                            
                                </Columns>                                
                            </asp:GridView>
                        </div>
                    </div>
                    <div id="divpert" class="col-md-6" style="margin-bottom:10px;" hidden>
                        <div class="title" id="Div1" style="margin-bottom: 0;">
                            <h5>Auction Permission Request</h5>
                            <ul class="links">
                                <li><a href="TenderRequest.aspx" target="_self">See All</a></li>
                            </ul>
                        </div>
                        <div style="border: 2px solid #336699; height: 200px; overflow: auto; background-color: white">
                            <asp:GridView ID="gdtndrreq" runat="server" AutoGenerateColumns="false" OnRowCommand="gdtndrreq_RowCommand">
                                <Columns>
                                    <asp:BoundField HeaderText="EventID" DataField="EventId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="UserID" DataField="Userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                    <asp:BoundField HeaderText="User Name" DataField="UserName" />
                                    <asp:BoundField HeaderText="Date Of Request" DataField="CreationDate" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                    <asp:BoundField HeaderText="Delete" DataField="Delete" Visible="false" />
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Permit User" CommandName="Request" Text="<i class='fa fa-key'></i>" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
            </div>
            <hr style="margin-bottom: 15px!important;"/>
            <div class="box row" id="Div3" style="background-color: transparent;">
                <style>
                    tr {
                        border: 1px solid #CDCDCD;
                    }
                </style>
                    <div class="fields col-md-6" id="Div5" style="border-right: solid 1px #b1b1b1; margin-bottom:10px;">
                        <div id="div6">
                            <div class="title" id="Div7" style="margin-bottom: 0px;">
                                <h5>Password Reset Request</h5>
                                <ul class="links">
                                    <li><a href="ResetRequest.aspx" target="_self">See All</a></li>
                                </ul>
                            </div>
                            <div style="border: 2px solid #336699; overflow: auto; height:200px; background-color: white">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvDetails1_RowDataBound">
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="ID" DataField="UserID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="Message" DataField="Messgae" />
                                        <asp:BoundField HeaderText="User Name"  />
                                        <asp:BoundField HeaderText="Requested At" DataField="ModificationDate" />
                                    </Columns>
                                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>



