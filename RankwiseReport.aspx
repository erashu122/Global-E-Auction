<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="RankwiseReport.aspx.cs"  Inherits="RankwiseReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
   <style>       #HtmlEditorExtender1_ExtenderContentEditable {
           height:65%!important;
           text-align: justify;
       }
       .ajax__html_editor_extender_container{
           width:115%!important;
           height:250px!important;
       }
   </style>
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="box">
        <div class="title">
            <h5>Rank Wise Report</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Event</label>
                    </div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="submit" ControlToValidate="ddlevent" InitialValue="0" Display="Dynamic" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddsubecent" runat="server"></asp:DropDownList>                        
                    </div>
                    &nbsp;
                    <asp:Button ID="btnfind" runat="server" OnClientClick="return emailvalid()" class="btn-Primary" Text="Find" OnClick="btnfind_Click" />
                     &nbsp;
                    <a href="javascript:void(0);" Onclick="return openpopup()" class="btn-Primary"  >Send Mail</a>
                </div>
               
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false"  AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnRowDataBound="gvdocument_RowDataBound" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl No" >
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Auction No" DataField="SubEventNo" />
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
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" runat="server" id="printbtn" visible="false" style="float:right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i> <span style="font-size: 14px;">Print Data : </span></label>
                
                   <asp:LinkButton ID="btnexcel"   runat="server" title="Print in Excel" OnClientClick="return emailvalid()" OnClick="btnexcel_Click" ><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClientClick="return emailvalid()" OnClick="btnpdf_Click" ><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
        
	  <div id="showpopup" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
      <div class="modal-dialog" role="document">
          <div class="modal-content">
              <div class="modal-header" style="background-color: #00ffff;">
                  <h5 class="modal-title" style="font-size:15px;line-height:1.5;text-transform:capitalize">Send Mail To Client </h5>
                   <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                 
              </div>
              <div class="modal-body" >
                   <div class="select col-md-12 mb-2 text-center" >
                        <label>Select User</label>
                  <asp:DropDownList ID="ddluser" runat="server" ></asp:DropDownList>
<asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate="ddluser" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
            </div>               
                  <div class="col-md-12 text-center" >
                      <div class="textarea textarea-editor col-md-10">
    <asp:TextBox ID="txtmessage" runat="server" TextMode="MultiLine" cols="50" rows="5" CssClass="editor" MaxLength="1000" ></asp:TextBox>
    <ajaxToolkit:HtmlEditorExtender ID="HtmlEditorExtender1" ClientIDMode="Static" DisplayPreviewTab="true" DisplaySourceTab="true" runat="server" EnableSanitization="false" TargetControlID="txtmessage">
    </ajaxToolkit:HtmlEditorExtender>
     <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtmessage" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
    
    <%--<asp:TextBox ID="txtmessage" runat="server" TextMode="MultiLine" cols="5" rows="5" CssClass="editor"></asp:TextBox>--%>
   
</div>
                  </div>
                  
              </div>
          </div>
  </div>
          </div>

  <script>
      function openpopup() {
          // ✅ Bootstrap 5 modal show (prevent close on outside click/ESC)
          var kk = document.getElementById("<%=ddlevent.ClientID%>");
          if (kk.value == "0") {
              alert("please select Event ");
              return false;

          }
          const modal = new bootstrap.Modal(document.getElementById('showpopup'), {
              backdrop: 'static',
              keyboard: true
          });
          modal.show();
          return false;
      }
	function emailvalid() {
            var kk = document.getElementById("<%=ddlevent.ClientID%>");
                    if(kk.value=="0")
					{
                        alert( "please select Event ");
                        return false;
						
                    }
					}</script>
</asp:Content>







