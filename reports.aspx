<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/AdminPage.master" CodeFile="reports.aspx.cs" Inherits="reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .page-header {
            padding: 20px 25px;
            border-bottom: 1px solid #e5e8ec;
            margin-bottom: 25px;
        }

            .page-header h4 {
                margin: 0;
                font-weight: 600;
                color: #243b64;
            }

        .main-container {
            padding: 0 25px 30px;
        }

        .custom-card {
            background: #fff;
            border: 1px solid #e4e8ef;
            border-radius: 6px;
            margin-bottom: 22px;
            box-shadow: 0 2px 7px rgba(0,0,0,.035);
        }

        .card-heading {
            padding: 15px 20px;
            border-bottom: 1px solid #e9edf2;
            font-weight: 600;
            color: #243b64;
            font-size: 16px;
        }

        .card-body {
            padding: 20px;
        }

        .search-card {
            border-top: 3px solid #315da8;
        }
        .report-card {
    background: #fff;
    border: 1px solid #e1e7ef;
    border-radius: 8px;
    padding: 18px;
}

.nav-tabs .nav-link {
    font-weight: 600;
    color: #34445a;
}

    .nav-tabs .nav-link.active {
        color: #0d6efd;
        border-top: 3px solid #0d6efd;
    }
        .form-control {
            height: 40px !important;
            border-color: #d9dfe8 !important;
            font-size: 12px !important;
        }

        span {
            font-size: 12px !important;
        }

        .btn-search {
            height: 40px;
            background: #315da8;
            border-color: #315da8;
            color: #fff;
            padding: 0 28px;
        }

            .btn-search:hover {
                background: #24477f;
                color: #fff;
            }

        .detail-label {
            font-size: 12px;
            color: #7a8494;
            margin-bottom: 7px;
            display: block;
        }

        .detail-value {
            font-size: 14px;
            font-weight: 600;
            color: #303b4d;
            margin-bottom: 20px;
            overflow-wrap: anywhere;
        }

        .table {
            margin-bottom: 0;
        }

            .table thead th {
                background: #f3f6fa;
                color: #526078;
                font-size: 12px;
                text-transform: uppercase;
                border-top: 0;
                border-bottom: 1px solid #e4e8ef;
                padding: 13px 15px;
                white-space: nowrap;
            }

            .table tbody td {
                font-size: 13px;
                padding: 14px 15px;
                vertical-align: middle;
            }

        .badge-status {
            background: #e0f5e8;
            color: #20804b;
            padding: 6px 10px;
            border-radius: 20px;
            font-size: 11px;
        }

        .document-icon {
            display: inline-block;
            padding: 9px 11px;
            background: #fff0f0;
            color: #d9534f;
            border-radius: 5px;
            margin-right: 10px;
            font-weight: bold;
        }

        .document-name {
            font-weight: 600;
            color: #34445c;
        }

        .btn-action {
            font-size: 12px;
            padding: 5px 12px;
            margin: 2px;
        }

        .empty-message {
            padding: 25px;
            text-align: center;
            color: #7a8494;
        }

        @media (max-width: 767px) {
            .main-container {
                padding: 0 12px 20px;
            }

            .page-header {
                padding: 17px 15px;
            }

            .card-body {
                padding: 15px;
            }

            .search-button-wrap {
                margin-top: 10px;
            }

            .btn-search {
                width: 100%;
            }
        }
    </style>

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container-fluid main-container">

        <!-- Search Section -->
        <div class="custom-card search-card">
            
                       <div class="card-heading d-flex justify-content-between align-items-center">
    <span>Auction Reports</span>
    <a href="index-invi.aspx" class="btn btn-primary btn-sm">Back</a>
</div>
            <div class="card-body">
                <div class="form-row align-items-end">
                    <div class="col-md-4 col-sm-4">
                        <label for="eventSelect">Select Event</label>
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" CssClass=" bootstrap-select form-control"></asp:DropDownList>


                    </div>

                    <div class="col-md-2 col-sm-4 search-button-wrap">
                        <asp:Button ID="btnfind" runat="server" class="btn btn-search" Text="Search"  OnClick="btnfind_Click" />

                    </div>
                      <div class="col-md-2 col-sm-4 search-button-wrap">
      <asp:Button ID="Button2" runat="server" class="btn btn-search" Visible="false" Text="Export In Excel"  OnClick="btnExportExcel_Click" />

  </div>
                </div>
            </div>
        </div>
        <div runat="server" id="eventdetail" visible="false">
            <!-- Event Details -->
            <div class="custom-card">
                <div class="card-heading">
                    Event Information
        
                </div>

                <div class="card-body">
                    <div id="eventDetails">
                        <div class="row">
                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">Event ID</span>
                                <div class="detail-value" id="eventId">
                                    <asp:Label runat="server" ID="lbleventid"></asp:Label>
                                </div>
                            </div>

                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">Event Name</span>
                                <div class="detail-value" id="eventName">
                                    <asp:Label runat="server" ID="lblname"></asp:Label>
                                </div>
                            </div>

                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">Start Date</span>
                                <div class="detail-value" id="startDate">
                                    <asp:Label runat="server" ID="lblstart"></asp:Label>
                                </div>
                            </div>

                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">End Date</span>
                                <div class="detail-value" id="endDate">
                                    <asp:Label runat="server" ID="lblend"></asp:Label>
                                </div>
                            </div>

                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">Department</span>
                                <div class="detail-value" id="department">
                                    <asp:Label runat="server" ID="lblonbehalf"></asp:Label>
                                </div>
                            </div>

                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">Auction Type</span>
                                <div class="detail-value" id="auctionType">
                                    <asp:Label runat="server" ID="lbltype"></asp:Label>
                                </div>
                            </div>

                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">Event Status</span>
                                <div class="detail-value">
                                    <span class="badge-status" id="eventStatus">Completed
                             </span>
                                </div>
                            </div>

                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">Total Subitems</span>
                                <div class="detail-value" id="totalItems">
                                    <asp:Label runat="server" ID="lblcount"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
                <div class="report-card">
                    <ul class="nav nav-tabs mb-3" role="tablist">
                         <li class="nav-item">
     <button class="nav-link active" type="button" data-bs-toggle="tab" data-bs-target="#summaryTab">H1 Summary Report </button>
 </li>
                        <li class="nav-item">
                            <button class="nav-link " type="button" data-bs-toggle="tab" data-bs-target="#rankTab">Rank Report </button>
                        </li>
                        <li class="nav-item">
                            <button class="nav-link" type="button" data-bs-toggle="tab" data-bs-target="#bidTab">Bid Report </button>
                        </li>
                        <li class="nav-item">
                            <button class="nav-link" type="button" data-bs-toggle="tab" data-bs-target="#participantTab">Participant Report </button>
                        </li>
                        <li class="nav-item">
                            <button class="nav-link" type="button" data-bs-toggle="tab" data-bs-target="#h1Tab">H1 Report </button>
                        </li>
                         <li class="nav-item">
     <button class="nav-link" type="button" data-bs-toggle="tab" data-bs-target="#lastbidTab">Participant Last Bid Report </button>
 </li>
                    </ul>
                    <div class="tab-content">
                                                <div class="tab-pane fade show active" id="summaryTab">
                            <div class="table-responsive table table-bordered table-hover">
                               <asp:GridView ID="GridView4" runat="server" AutoGenerateColumns="false"  AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" >
    <Columns>
        <asp:TemplateField HeaderText="Sr. No" >
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField HeaderText="Lot No" DataField="SubEventNo" />
        <asp:BoundField HeaderText="Item Name" DataField="SubEventName" />
        <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
         <asp:BoundField HeaderText="UOM" DataField="unit" />
        <asp:BoundField HeaderText="Start Bid Price (Rs.)" DataField="StartPrice" />
        <asp:BoundField HeaderText="Reserve Price" DataField="ReservePrice" />
        <asp:BoundField HeaderText="STA Price(%)" DataField="STAPrice" />
        <asp:BoundField HeaderText="Winning bid Price (Rs.)" DataField="WinningBid" />
        <asp:BoundField HeaderText="H1 Party" DataField="Rank1" />
      <asp:BoundField HeaderText="Bidder Name" DataField="BidderName" />
        <asp:BoundField HeaderText="Bidder Email" DataField="BidderMail" />
        <asp:BoundField HeaderText="Status" DataField="status" />
        <asp:BoundField HeaderText="Payment Recieved Status" DataField="Paymentstatus" />
        <asp:BoundField HeaderText="Total Closing Price" DataField="TClosingPrice" />
        <asp:BoundField HeaderText="Amount of H1 Bid" DataField="FinalAmount" />
        <asp:BoundField HeaderText="Hold EMD Amount" DataField="HoldEMD" />
        <asp:BoundField HeaderText="GST(%)" DataField="GST" />
        <asp:BoundField HeaderText="GST Amount(Rs.)" DataField="GSTAmount" />
        <asp:BoundField HeaderText="TCS (%)" DataField="CGST" />
        <asp:BoundField HeaderText="TCS Amount(Rs.)" DataField="CGSTAmount" />
        <asp:BoundField HeaderText="Total Amount with Taxes(Rs.)" DataField="TAmountWithT" />
        <asp:BoundField HeaderText="Balance Amount After Reduction" DataField="BalanceAmount" />
        <asp:BoundField HeaderText="ID" DataField="UserId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
        <asp:BoundField HeaderText="ID" DataField="EventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
        
         
       
    </Columns>
   
</asp:GridView>
                            </div>
                        </div>
                        <!-- Rank Report -->
                        <div class="tab-pane fade" id="rankTab">
                            <div class="table-responsive table table-bordered table-hover">
                               <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"  AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnRowDataBound="gvdocument_RowDataBound" >
    <Columns>
        <asp:TemplateField HeaderText="Sl No" >
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField HeaderText="Lot No" DataField="SubEventNo" />
        <asp:BoundField HeaderText="Item" DataField="SubEventName" />
        <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
         <asp:BoundField HeaderText="UOM" DataField="unit" />
        <asp:BoundField HeaderText="Start Bid Price (Rs.)" DataField="StartPrice" />
        <asp:BoundField HeaderText="Winning bid Price (Rs.)" DataField="WinningBid" />
        <asp:BoundField HeaderText="H1 Party" DataField="Rank1" />
        <asp:BoundField HeaderText="H2 Party" DataField="Rank2" />
        <asp:BoundField HeaderText="H3 Party" DataField="Rank3" />
        <asp:BoundField HeaderText="H4 Party" DataField="Rank4" />
      
        <asp:BoundField HeaderText="ID" DataField="UserId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
        <asp:BoundField HeaderText="ID" DataField="EventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
        
          <asp:BoundField HeaderText="Nos of Bidders" DataField="totalbidders" />
        <asp:BoundField HeaderText="Nos. of Bids" DataField="totalbids" />
      
          <asp:BoundField HeaderText="Nos of Activated Bidders " DataField="activebidders" />
         <asp:BoundField HeaderText="Login Bidders" DataField="loginusers" />
        <asp:BoundField HeaderText="status confirmation" DataField="status" />
       
    </Columns>
   
</asp:GridView>
                            </div>
                        </div>
                        <!-- Bid Report -->
                        <div class="tab-pane fade" id="bidTab">
                            <div class="table-responsive table table-bordered table-hover">
                               <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" 
    OnRowDataBound="GridView1_RowDataBound" >
    <Columns>
         
       <asp:TemplateField HeaderText="Sl No" >
    <ItemTemplate>
        <%# Container.DataItemIndex + 1 %>
    </ItemTemplate>
</asp:TemplateField>
        <asp:BoundField HeaderText="Lot No" DataField="SubEventNo" />
        <asp:BoundField HeaderText="Item" DataField="SubEventName" />
        <asp:BoundField HeaderText="Amount" DataField="Amount" />
        <asp:BoundField HeaderText="Specifications" DataField="Specifications" Visible="false"/>
        <asp:BoundField HeaderText="Company" />
        <asp:BoundField HeaderText="Email ID" />
        <asp:BoundField HeaderText="Date & Time" DataField="BidDateTime" />                        
        <asp:BoundField HeaderText="IP Address" DataField="usersystem" />
        <asp:BoundField HeaderText="BidType" DataField="bidStatus" />
        <asp:BoundField HeaderText="BidType"  DataField="userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
        <asp:BoundField HeaderText="BidType"  DataField="EventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
       
    </Columns>
    
</asp:GridView>
                            </div>
                        </div>
                        <!-- Participant Report -->
                        <div class="tab-pane fade" id="participantTab">
                            <div class="table-responsive table table-bordered table-hover">
                                <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="false" OnRowDataBound="GridView3_RowDataBound">
    <Columns>
        
        <asp:TemplateField HeaderText="Sl No.">
            <ItemTemplate>
                <%# Container.DataItemIndex + 1 %>
            </ItemTemplate>
        </asp:TemplateField>
        
        <asp:BoundField HeaderText="Participant" DataField="Participant"/>
        <asp:BoundField HeaderText="Organization" DataField="Organization" />
        <asp:BoundField HeaderText="Email" DataField="Email" />
        <asp:BoundField HeaderText="Mobile No" DataField="Phone" />
        <asp:BoundField HeaderText="GST No" DataField="GSTNo" />
        <asp:BoundField HeaderText="State" DataField="State" />
         <asp:BoundField HeaderText="Address" DataField="Address" />
    </Columns>
   
</asp:GridView>
                            </div>
                        </div>
                        <!-- H1 Report -->
                        <div class="tab-pane fade" id="h1Tab">
                            <div class="table-responsive table table-bordered table-hover">
                                               <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" OnRowCommand="GridView2_RowCommand"
                    OnRowDataBound="GridView2_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl No" >
     <ItemTemplate>
         <%# Container.DataItemIndex + 1 %>
     </ItemTemplate>
 </asp:TemplateField>
                        <asp:BoundField HeaderText="Lot No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Items" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
                        <asp:BoundField HeaderText="UOM" DataField="unit" />
                        <asp:BoundField HeaderText="Start Bid/Unit (Rs.)" DataField="StartPrice" />
                        <asp:BoundField HeaderText="Highest Bid (Rs.)" DataField="WinningBid" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField HeaderText="Company" DataField="OrgName" />
                        <asp:BoundField HeaderText="Contact No" DataField="MobileNo" />
                        <asp:BoundField HeaderText="Email ID" DataField="UserName" />
                        <asp:BoundField HeaderText="IP Address" DataField="UserSystem" ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField HeaderText="status" DataField="BidStatus" />
                       
                                                <asp:TemplateField HeaderText="Lot Accepted / Rejected">
    <ItemTemplate>

       
       <asp:Label ID="lblApproved" runat="server"
    Text="Y"
    CssClass="text-success fw-bold"
    Visible='<%# Eval("status") != null && Eval("status").ToString() == "True" %>'>
</asp:Label>

<asp:Label ID="lblRejected" runat="server"
    Text="N"
    CssClass="text-danger fw-bold"
    Visible='<%# Eval("status") == null || Eval("status").ToString() == "False" %>'>
</asp:Label>

       
       

    </ItemTemplate>
</asp:TemplateField>
                         <asp:BoundField HeaderText="SD Submission Status (Y/N)" DataField="sdstatus" />
                         <asp:BoundField HeaderText="Sale Order No." DataField="SaleOrder" />
                         <asp:BoundField HeaderText="Sale Order Date" DataField="OrderDate" />
                        
                    </Columns>
                    
                </asp:GridView>   </div>
                        </div>
                                                <div class="tab-pane fade" id="lastbidTab">
                            <div class="table-responsive table table-bordered table-hover">
                               <asp:GridView ID="GridView5" runat="server" AutoGenerateColumns="false"  OnRowDataBound="GridView1_RowDataBound" >
    <Columns>
         
       <asp:TemplateField HeaderText="Sl No" >
    <ItemTemplate>
        <%# Container.DataItemIndex + 1 %>
    </ItemTemplate>
</asp:TemplateField>
        <asp:BoundField HeaderText="Lot No" DataField="SubEventNo" />
        <asp:BoundField HeaderText="Item" DataField="SubEventName" />
        <asp:BoundField HeaderText="Last Bid Amount" DataField="Amount" />
        <asp:BoundField HeaderText="Specifications" DataField="Specifications" Visible="false"/>
        <asp:BoundField HeaderText="Company" />
        <asp:BoundField HeaderText="Email ID" />
        <asp:BoundField HeaderText="Date & Time" DataField="BidDateTime" />                        
        <asp:BoundField HeaderText="IP Address" DataField="usersystem" />
        <asp:BoundField HeaderText="BidType" DataField="bidStatus" />
       <asp:BoundField HeaderText="BidType"  DataField="userid" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
 <asp:BoundField HeaderText="BidType"  DataField="EventID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
       
    </Columns>
    
</asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
           

        </div>
    </div>
    <script>
        
    </script>
</asp:Content>
