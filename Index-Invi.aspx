<%@ Page Title="" Language="C#" MasterPageFile="~/InvigilatorPage.master" AutoEventWireup="true" CodeFile="Index-Invi.aspx.cs" Inherits="Index_Cust" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function SetTarget() {
            //alert(document.forms[0].get_children("a").length);
            document.forms[0].target = "_blank";
        }
        function closesubeventModal() {
            $('#subeventModal').modal('hide');
        }
        
        
        function showsubeventmodal() {
            const modal = new bootstrap.Modal(document.getElementById('subeventModal'), {
                backdrop: 'static',
                keyboard: true
            });
            modal.show();
        }
    </script>
      <style>
          #content div.box li {
    padding: 4px 0 4px 0;
    font-size: 11px !important;
}
      #dashboard li {
          float: left;
          margin: 20px;
          /*border: 1px solid grey;*/
          border-radius: 5px;
          padding: 12px 15px !important;height: 75px;
width: 75px;
border-left: 1px solid black;
border-right: 1px solid black;
           }

          #dashboard li a {
              font-weight: bolder;
          }

              #dashboard li a:hover {
                  text-decoration: none;
              }

          

          #dashboard li img {
              width: 50px;
              margin-bottom: 5px;
          }
  </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
     <div class="box">
     <div class="title">
         <h4>Welcome, <span id="invgname" runat="server"></span></h4>
     </div>
     <div class="form">
         <ul id="dashboard">
             <center >
    <li>
        <a href="approvecatelog.aspx">
            <img src="resources/images/catelog.png" /><br />
            Approve Catelog
        </a>
    </li>
</center>
             <center>
     <li>
         <a href="setreserveprice.aspx">
            <img src="resources/images/reserve.png" /><br />
            Reserve Price
         </a>
     </li>
</center>
             <center>
                 <li>
                     <a href="CompletedAuction.aspx">
                         <img src="resources/images/completed.png" /><br />
                         Completed Auction
                     </a>
                 </li>
             </center>
             
            
            
             
             
             <center>                
                 <li>
                     <a href="winner_log.aspx">
                         <img src="resources/images/report.png" /><br />
                         Report Approval
                     </a>
                 </li>
             </center>
             <center>                
                 <li>
                     <a href="sdDetails.aspx">
                         <img src="money-deposit.png" /><br />
                         Approve SD
                     </a>
                 </li>
             </center>
             
            
         </ul>
     </div>
 </div>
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
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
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
                                        <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide">
                                            <HeaderStyle CssClass="hide" />
                                            <ItemStyle CssClass="hide" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Sr" ItemStyle-HorizontalAlign="Right">
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                                        <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                                                        <asp:TemplateField HeaderText="Department">
    <ItemTemplate>
        <%# Eval("onbehalf") %> - <%# Eval("Address") %>
    </ItemTemplate>
</asp:TemplateField>
                                        <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right">
                                            <ItemStyle HorizontalAlign="Right" />
                                        </asp:BoundField>
                                        <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details"  CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>">
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:ButtonField>
                                        <asp:TemplateField HeaderText="Join Auction" ShowHeader="False">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="LinkButton1" runat="server" Target="_blank" rel="noopener noreferrer" CausesValidation="False" OnClick="LinkButton1_Click" OnClientClick="SetTarget();" CommandName="Select" Text="<i class='fa fa-2x fa-legal'></i>"></asp:HyperLink>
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
                                                                    <asp:TemplateField HeaderText="Department">
    <ItemTemplate>
        <%# Eval("onbehalf") %> - <%# Eval("Address") %>
    </ItemTemplate>
</asp:TemplateField>
                                    <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                    <asp:BoundField HeaderText="Item Count" ItemStyle-HorizontalAlign="Right" />
                                     <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Details"  CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>">
     <ItemStyle HorizontalAlign="Center" />
 </asp:ButtonField>
                                    <asp:CommandField ShowSelectButton="true" HeaderText="Join Auction" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-2x fa-legal'></i>" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>
                <br />
    <hr />
    <br />
    <div style=" overflow: auto;">
        <div class="title" style="margin-bottom: 0;">
            <h5> Auction For Approval</h5>

        </div>

        
        <div style="border: 2px solid #336699; overflow-y: auto; overflow-x: auto;">
            <asp:GridView ID="GridView2" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="GridView1_RowDataBound" OnRowCommand="GridView2_RowCommand">
                <Columns>
                    <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                    <asp:BoundField HeaderText="Sr" ItemStyle-HorizontalAlign="Right" />
                    <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                    <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                                                    <asp:TemplateField HeaderText="Department">
    <ItemTemplate>
        <%# Eval("onbehalf") %> - <%# Eval("Address") %>
    </ItemTemplate>
</asp:TemplateField>
                    <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                     <asp:TemplateField HeaderText="Action">
            <ItemTemplate>
                                           <asp:LinkButton ID="lnkReport"
                                runat="server" CssClass="btn btn-info btn-sm"
                                CommandName="detail"
                                CommandArgument='<%# Eval("id") %>'
                                ToolTip="Review">

    Review Details

</asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
           <%-- <br />
            <hr />
            <br />
            <div id="completeauc" style="/*width: 48%; float: right; */ overflow: auto;">
                <div class="title" id="comauc" style="margin-bottom: 0;">
                    <h5>Completed Auctions</h5>

                </div>

                <div class="row " style="padding: 10px">
                    <div class="col-md-3">
                        <input id="txtitem" runat="server" class="form-control" placeholder="input Event No" maxlength="100" />
                    </div>
                    <div class="col-md-3">
                        <input id="txtfrom" runat="server" class="newdate form-control" placeholder="From" />
                    </div>
                    <div class="col-md-3">
                        <input id="txtto" runat="server" class="newdate form-control" placeholder="To" />
                    </div>
                    <div class="col-md-3">
                        <asp:Button ID="Button1" CssClass="btn btn-primary" OnClick="btnsearch_Click" runat="server" Text="Search" />
                    </div>
                </div>
                <div style="border: 2px solid #336699; height: 300px; overflow-y: auto; overflow-x: auto;">
                    <asp:GridView ID="GridView1" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="GridView1_RowDataBound" OnRowCommand="GridView1_RowCommand">
                        <Columns>
                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="Sr" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                            <asp:BoundField HeaderText="Event Type" DataField="EventType" />
                            <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                            <asp:TemplateField HeaderText="See Report"
                                ItemStyle-HorizontalAlign="Center">

                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkReport"
                                        runat="server"
                                        CommandName="SeeReport"
                                        CommandArgument='<%# Eval("id") %>'
                                        OnClientClick="showReportLoading();"
                                        ToolTip="See Report">

            <i class="fa fa-2x fa-eye"></i>

        </asp:LinkButton>
                                </ItemTemplate>

                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>--%>
        </div>
    </div>
    
    
    
    <div id="subeventModal"
        class="modal "
        tabindex="-1"
        role="dialog"
        aria-hidden="true">
        <div class="modal-dialog modal-lg" role="document">

        <div class="modal-content">

            <div class="modal-header">
                <button type="button"
                    class="close"
                    data-dismiss="modal" onclick="closesubeventModal();">
                    &times;
                </button>

                <h4 class="modal-title">Subevent Details</h4>
            </div>

            <div class="modal-body">
                <asp:HiddenField ID="eventid" runat="server" ></asp:HiddenField>

                <asp:Label ID="Label3"
                    runat="server"
                    Font-Bold="true">
                </asp:Label>

                <br />
                <br />

                <div style="overflow-x: auto; max-height: 500px;">

                    <table class="table table-bordered table-striped">
                        <thead>
                            <tr>
                                <th>Sub Event No</th>
                                <th>Sub Event</th>
                                <th>Quantity</th>
                                <th>Start Price</th>
                               
                                <th>Intimation Letter</th>
                                <th>Sale Order</th>
                            </tr>
                        </thead>

                        <tbody id="subeventbody" runat="server">
                        </tbody>

                    </table>

                </div>

            </div>
            <div class="modal-footer">

            <button type="button" class="btn btn-sm btn-primary"
                    onclick="redirectonclick('R');">
                <i class="fa fa-eye"></i>
                Rank Report
            </button>

            <button type="button" class="btn btn-sm btn-info" onclick="redirectonclick('B');">
                <i class="fa fa-eye"></i>
                Bid Report
            </button>

            <button type="button"
                    class="btn btn-sm btn-secondary"
                    onclick="redirectonclick('P');">
                <i class="fa fa-eye"></i>
                Participant Report
            </button>
                </div>
    </div>
    </div>
</div>
    <script>
        $(".newdate").datepicker({
            showOn: 'both',
            buttonImage: 'resources/images/ui/calendar.png',
            buttonImageOnly: true,
            dateFormat: "dd-M-yy"
        });


        function redirectonclick(text) {
            var url = "";
            var id = $("#<%= eventid.ClientID %>").val().trim();
            if (text === "R") {
                url = "RankwiseReport.aspx?EventID=" + encodeURIComponent(id);
            }
            else if (text === "B") {
                url = "bid_sequence.aspx?EventID=" + encodeURIComponent(id);
            }
            else if (text === "P") {
                url = "Bid_Participant.aspx?EventID=" + encodeURIComponent(id);
            }

            if (url !== "") {
                window.open(url, "_blank");
            }
        }
    </script>
</asp:Content>

