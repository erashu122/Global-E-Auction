<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/InvigilatorPage.master"  CodeFile="CompletedAuction.aspx.cs" Inherits="CompletedAuction" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
    <script type="text/javascript">
        function SetTarget() {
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
      
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
     
    <%--<asp:Timer id-="timer1" runat="server" disa OnTick="Unnamed_Tick"></asp:Timer>--%>
 
        <style>
            tr {
                border: 1px solid #CDCDCD;
            }
        </style>
        <div class="box">
            
            <div id="completeauc" style=" overflow: auto;">
                <div class="title" id="comauc" style="margin-bottom: 0;">
                    <h5>Completed Auctions</h5>
                    <ul class="links">
    <li><a href="index-invi.aspx" target="_self">Back</a></li>
</ul>
                </div>

                <div class="row " style="padding: 10px">
                    <div class="col-md-3">
                        <input id="txtitem" runat="server" class="form-control-sm" placeholder="EventNo/EventName/Department" maxlength="100" />
                    </div>
                    <div class="col-md-3">
                        <input id="txtfrom" runat="server" class="newdate form-control-sm" placeholder="From" />
                    </div>
                    <div class="col-md-3">
                        <input id="txtto" runat="server" class="newdate form-control-sm" placeholder="To" />
                    </div>
                    <div class="col-md-1">
                        <asp:Button ID="Button1" CssClass="btn btn-primary btn-sm" OnClick="btnsearch_Click" runat="server" Text="Search" />
                    </div>
                     <div class="col-md-1">
     <asp:Button ID="Button2" CssClass="btn btn-primary btn-sm" OnClick="btnExportExcel_Click" runat="server" Text="Export" />
 </div>
                     <div class="col-md-1">
     <asp:DropDownList ID="dpdmax" runat="server" CssClass="form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="dpdmax_SelectedIndexChanged" style="padding:0">
         <asp:ListItem Value="10">10</asp:ListItem>
         <asp:ListItem Value="20">20</asp:ListItem><asp:ListItem Value="50">50</asp:ListItem><asp:ListItem Value="100">100</asp:ListItem><asp:ListItem>10</asp:ListItem>
     </asp:DropDownList>
 </div>
                </div>
                <div style="border: 2px solid #336699; height: 300px; overflow-y: auto; overflow-x: auto;">
                    <asp:GridView ID="GridView1" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="GridView1_RowDataBound" OnRowCommand="GridView1_RowCommand">
                        <Columns>
                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:BoundField HeaderText="Sr" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                            <asp:BoundField HeaderText="Department Name" DataField="Address" />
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
                 <h4 class="modal-title">Subevent Details</h4>
                <button type="button"
                    class="close"
                    data-dismiss="modal" onclick="closesubeventModal();">
                    &times;
                </button>

               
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
                    onclick="redirectonclick();">
                <i class="fa fa-eye"></i>
                View Report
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
        function redirectonclick() {
            
            var id = $("#<%= eventid.ClientID %>").val().trim();
            var url = "Reports.aspx?EventID=" + encodeURIComponent(id);
            

            if (url !== "") {
                window.open(url, "_blank");
            }
        }
    </script>
</asp:Content>
