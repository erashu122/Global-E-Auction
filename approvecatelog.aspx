<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/AdminPage.master" CodeFile="approvecatelog.aspx.cs" Inherits="approvecatelog" %>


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
    <span>Approve Event Catalogue</span>
    <a href="index-invi.aspx" class="btn btn-primary btn-sm">Back</a>
</div>
            

            <div class="card-body">
                <div class="form-row align-items-end">
                    <div class="col-md-4 col-sm-4">
                        <label for="eventSelect">Select Event</label>
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" CssClass="form-control"></asp:DropDownList>


                    </div>

                    <div class="col-md-2 col-sm-4 search-button-wrap">
                        <asp:Button ID="btnfind" runat="server" class="btn btn-search" Text="Search" OnClientClick="return emailvalid();" OnClick="btnfind_Click" />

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
                                    <asp:Label runat="server" ID="lbleventid"></asp:Label></div>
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
                                <span class="detail-label">Approval Status</span>
                                <div class="detail-value">
                                    <span class="badge-status" id="eventStatus" runat="server">
                             </span>
                                </div>
                            </div>

                            <div class="col-md-3 col-sm-6">
                                <span class="detail-label">Total Subitems</span>
                                <div class="detail-value" id="totalItems">
                                    <asp:Label runat="server" ID="lblcount"></asp:Label></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Subitems Details -->
            <div class="custom-card">
                <div class="card-heading">
                    Subitems Details
        
                </div>

                <div class="table-responsive">
                    <table class="table table-bordered table-hover">
                        <thead>
                            <tr>
                                <th>Sr. No.</th>
                                <th>Subitem Code</th>
                                <th>Subitem Name</th>
                                <th>Quantity</th>
                                <th>Unit</th>
                                <th>Start Price (₹)</th>
                            </tr>
                        </thead>

                        <tbody id="subitemTable">

                            <asp:Repeater ID="rptdata" runat="server">
                                <ItemTemplate>
                                    <tr>

                                       <td><%# Container.ItemIndex  + 1 %></td>
                                        <td><%# Eval("SubeventNo") %></td>
                                        <td><%# Eval("SubeventName") %></td>
                                        <td><%# Eval("Quantity") %></td>
                                        <td><%# Eval("Unit") %></td>
                                        <td><%# Eval("StartValue") %></td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>


                        </tbody>
                    </table>
                </div>
               
            </div>

            <!-- Uploaded Documents -->
            <div class="custom-card">
                <div class="card-heading">
                    Uploaded Documents
        
                </div>

                <div class="table-responsive">
                    <table class="table table-hover">
                        <thead>
                            <tr>
                                <th>Sr. No.</th>
                                <th>Document Name</th>
                                <th>Upload Date</th>
                                <th class="text-center">Action</th>
                            </tr>
                        </thead>

                        <tbody id="documentTable">
                           
                             <asp:Repeater ID="rptdocument" runat="server">
     <ItemTemplate>
         <tr>
               <td><%# Container.ItemIndex  + 1 %></td>
   <td>
       <span class="document-icon">PDF</span>
       <span class="document-name"><%# Eval("NameOfDocument") %>
</span>
   </td>
   <td><%# Eval("CreationDate") %></td>
   <td class="text-center">
       <a href="javascript:void(0);"
           onclick="window.open('<%# ResolveUrl(Eval("Link").ToString()) %>', '_blank'); return false;" class="btn btn-outline-primary btn-action">View
        </a>
      
       <a href="<%# Eval("link") %>" target="_blank"
           download
           class="btn btn-outline-secondary btn-action">Download
</a>
   </td>
            
            
         </tr>
     </ItemTemplate>
 </asp:Repeater>
                        </tbody>
                    </table>
                </div>

                 <div class="action-card" style="padding:20px;text-align:end">
     <button onclick="openpopup();return false" class="btn btn-primary btn-sm" runat="server" id="btnapprove" visible="false">Approve/Reject</button>
 </div>
            </div>
        </div>
    </div>


    <div id="showusers" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #00ffff;">
                    <h5 class="modal-title" style="font-size: 15px; line-height: 1.5; text-transform: capitalize">Approve / Reject </h5>
                     <button type="button"
     class="close"
     data-dismiss="modal" onclick="closesubeventModal();">
     &times;
 </button>

                </div>
                <div class="modal-body">

                    <div class="col-md-12 text-center">
                        <input type="text" id="message" runat="server" name="input.medium" placeholder="Input Description" class="form-control mt-4 mb-4" maxlength="100" style="display: none" />

                    </div>
                    <div class="col-md-12 text-center">
                        <asp:Button ID="Button1" CssClass="btn btn-success" runat="server" Text="Approve" OnClick="btnLogin_Click" />
                        <asp:Button ID="Button2" CssClass="btn btn-success" runat="server" Text="Reject" OnClientClick="return checkstatus();" OnClick="btnLogin_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        function closesubeventModal() {
            $('#showusers').modal('hide');
        }
        function openpopup() {
            // ✅ Bootstrap 5 modal show (prevent close on outside click/ESC)
            const modal = new bootstrap.Modal(document.getElementById('showusers'), {
                backdrop: 'static',
                keyboard: true
            });
            modal.show();
        }
        function emailvalid() {
            var ii = document.getElementById("<%=ddlevent.ClientID%>");
            if (ii.value == "0") {
                alert("Select select event");
                return false;

            }
        }
        function checkstatus() {
            var inputField = document.getElementById("<%=message.ClientID%>");

          if (inputField.style.display === "none") {
              inputField.style.display = "block"; // Show input field
              document.getElementById('<%= Button1.ClientID %>').style.display = 'none';
                inputField.focus();
                return false;// Set focus on input
            } else {
                if (inputField.value.trim() === "") {
                    alert("Input cannot be empty!");
                    inputField.focus();
                    return false;
                }
            }
        }
    </script>


</asp:Content>


















