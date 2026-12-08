<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="Index-New.aspx.cs" ClientIDMode="Static" Inherits="Index_New" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type = "text/javascript">
    function SetTarget() {
        alert(document.forms[0].get_children("a").length);
        //document.forms[0].target = "_blank";
    }
</script>
    <meta http-equiv="refresh" content="20">
    <script type="text/javascript">
        
        
        
        
        $(".Pager .page").live("click", function () {
            GetCustomers(parseInt($(this).attr('page')));
        });
        function GetCustomers(pageIndex) {
            $.ajax({
                type: "POST",
                url: "Index-Cust.aspx/getLiveAuctions",
                //data: '{pageIndex: ' + pageIndex + '}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: OnSuccess,
                failure: function (response) {
                    alert(response.d);
                },
                error: function (response) {
                    alert(response.d);
                }
            });
        }

        function OnSuccess(response) {
           
            var row = $("#gvAddUser tr").clone(true);
            $("#gvAddUser tr").not($("#gvAddUser tr ")).remove();
            //$.each(customers, function () {
            //    var customer = $(this);
            //alert(row.html());
            for(var i=0;i<response.d.length;i++)
            {
                
                $("td", row).eq(0).html(response.d[i].ID);
                $("td", row).eq(1).html(i + 1);
                $("td", row).eq(2).html(response.d[i].EventName);
                $("td", row).eq(3).html(response.d[i].EventType);
                var dt = new Date(parseInt(response.d[i].Start));
                $("td", row).eq(4).html(dt); 
                $("td", row).eq(5).html(response.d[i].LotCount);
                //alert($("td", row).eq(0).html());
                //alert($("td", row).eq(1).html());
                //alert($("td", row).eq(2).html());
                //alert($("td", row).eq(3).html());
                //alert($("td", row).eq(4).html());
                //alert($("td", row).eq(5).html());
                $("#gvAddUser").append(row);
                alert(response.d.length);
                row = $("#gvAddUser tr:last-child").clone(true);
            }
            //var pager = xml.find("Pager");
            //$(".Pager").ASPSnippets_Pager({
            //    ActiveCssClass: "current",
            //    PagerCssClass: "pager",
            //    PageIndex: parseInt(pager.find("PageIndex").text()),
            //    PageSize: parseInt(pager.find("PageSize").text()),
            //    RecordCount: parseInt(pager.find("RecordCount").text())
            //});
        };
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Timer id-="timer1" runat="server" OnTick="Unnamed_Tick"></asp:Timer>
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
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" />
                                    <asp:CommandField ShowSelectButton="true" HeaderText="Join Auction" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-legal'></i>" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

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
                    <div class="fields" id="Div5" style="width: 48%; float: left; border-right: solid 1px #b1b1b1; padding-right: 17px;">
                        <div id="div6" style="overflow: auto;">
                            <div class="title" id="Div7" style="margin-bottom: 0px;">
                                <h5>Live Auctions</h5>
                                <ul class="links">
                                    <li><a href="Tenders.aspx" target="_self">See All</a></li>
                                </ul>
                            </div>
                            <div style="border: 2px solid #336699;">
                                <asp:GridView ID="gvLiveTender" runat="server" ShowHeader="true" 
                                    AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" 
                                    onrowcommand="gvLiveTender_RowCommand">
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:BoundField HeaderText="Sr" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                        <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                        <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField HeaderText="y_Delete" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                        <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" />
                                        <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Request To Participate"  CommandName="Request" Text="<i class='fa fa-2x fa-hand-o-up'></i>" />
                                        <asp:CommandField ShowSelectButton="true" ItemStyle-HorizontalAlign="Center" HeaderText="Upload Document" SelectText="<i class='fa fa-2x fa-upload'></i>" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <div id="div8" style="width: 48%; float: right; overflow: auto;">
                        <div class="title" id="Div9" style="margin-bottom: 0;">
                            <h5>Upcoming Auctions</h5>
                            <ul class="links">
                                <li><a href="Tenders.aspx" target="_self">See All</a></li>
                            </ul>
                        </div>
                        <div style="border: 2px solid #336699;">
                            <asp:GridView ID="gvUpCTender" runat="server" ShowHeader="true" 
                                AutoGenerateColumns="false" OnRowDataBound="gvRemUser_RowDataBound" 
                                onrowcommand="gvLiveTender_RowCommand">
                                <Columns>
                                    <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="Sr" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                    <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                    <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                    <asp:BoundField HeaderText="y_Delete" DataField="Delete" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details" CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" />
                                    <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="Request For Participation" CommandName="Request" Text="<i class='fa fa-2x fa-hand-o-up'></i>" />
                                    <%--<asp:CommandField ShowSelectButton="true" HeaderText="Join Auction" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-legal'></i>" />--%>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

