<%@ Page Title="" Language="C#" MasterPageFile="~/InvigilatorPage.master" AutoEventWireup="true" CodeFile="eventstatus.aspx.cs" Inherits="eventstatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.6.2/js/bootstrap.min.js"></script>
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
                    <h5>Live Auctions status <span class="text-right"><a href="javascript:window.location.reload(true);" class="btn btn-sm btn-success">Refresh</a></span></h5>
                    <%--<ul class="links">
                                    <li><a href="#" target="_self">See All</a></li>
                                </ul>--%>
                </div>
                <div style="border: 2px solid #336699;">
                    <asp:GridView ID="gvAddUser" runat="server" ShowHeader="true" AutoGenerateColumns="false" OnRowDataBound="GridView1_RowDataBound" OnRowCommand="gvAddUser_RowCommand"   AllowPaging="true"  PagerSettings-Mode="Numeric" PagerStyle-CssClass="pager" PagerStyle-BorderStyle="None" PagerStyle-BorderColor="White" PageSize="15" PagerSettings-PageButtonCount="5">
                        <Columns>
                            <asp:BoundField HeaderText="ID" DataField="id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                             <asp:TemplateField HeaderText="Sr.No" ItemStyle-HorizontalAlign="Right">
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %> <!-- Displays row number starting from 1 -->
            </ItemTemplate>
        </asp:TemplateField>
                           
                            <asp:BoundField HeaderText="Event Name" DataField="EventName" />
                            <asp:BoundField HeaderText="Sub Event Name" DataField="SubEventName" />
                            <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
                             <asp:BoundField HeaderText="Unit" DataField="Unit" />
                             <asp:BoundField HeaderText="Start Price" DataField="StartValue" />
                             <asp:BoundField HeaderText="Highest Bid"  />
                             <asp:BoundField HeaderText="Min Increment" DataField="Increment" />
                            
                            <asp:BoundField HeaderText="Starts On" ItemStyle-HorizontalAlign="Center" DataField="Start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                             <asp:BoundField HeaderText="Ends On" ItemStyle-HorizontalAlign="Center" DataField="End" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                           
                             <asp:ButtonField ItemStyle-HorizontalAlign="Center" HeaderText="View Status"  CommandName="View" Text="<i class='fa fa-2x fa-eye'></i>" />
                                       
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
        </div>

    <div id="showusers" class="modal" tabindex="-1" role="dialog">
  <div class="modal-dialog" role="document">
    <div class="modal-content">
       <div class="modal-header" style="background-color: #00ffff;">
        <h5 class="modal-title">Bidder online Status for <span id="itemno" runat="server"></span></h5>
        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
          <span aria-hidden="true">×</span>
        </button>
      </div>
      <div class="modal-body">
	 
        <table class=" table table-bordered table-responsive" style="display: inline-table !important;"><thead>
            <tr>
                <th>User Name</th>
                <th>Status</th>
            </tr>
               </thead>
            <tbody runat="server" id="tbody">
                <tr>
                    <td>sunny</td>
                    <td><i class="fa fa-circle" style=" font-size:20px;color:green"></i></td>
                </tr>
                <tr>
                    <td>sunny1</td>
                    <td><i class="fa fa-circle" style="font-size:20px;color:red"></i></td>
                </tr>
            </tbody>
        </table>
      </div>
      
    </div>
  </div>
</div>
    <script>
        function showmodal() {
            $('#showusers').modal('show');
        }
    </script>
</asp:Content>



