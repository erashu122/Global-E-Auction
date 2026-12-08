<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/AdminPage.master" CodeFile="sddetails.aspx.cs" Inherits="sddetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        /*.input, .select, .textarea, buttons {
            margin-left: 125px !important;
        }*/
        div.form div.fields div.field {
            height: auto;
        }

            div.form div.fields div.field div.label {
                left: unset;
            }
    </style>
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="box">
        <div class="title" id="tabs">
            <h5>Approve SD Details</h5>
          
<asp:HiddenField ID="HiddenField2" runat="server" />
        </div>

        <div class="form">

            <div id="tab2">
                <div class="fields">
                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                        <Columns>
                            <asp:ButtonField HeaderText="" Text="Submitted/Not Submitted" CommandName="Approve/Reject" />
                           
                             <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                           
                            <asp:BoundField HeaderText="Event No" DataField="EventNo" />
                            <asp:BoundField HeaderText="Event" DataField="EventName" />
                            <asp:BoundField HeaderText="Item Name" DataField="subeventname" />
                            <asp:BoundField HeaderText="Party Name" DataField="username" />
                            <asp:BoundField HeaderText="Amount" DataField="amount" />
                            <asp:BoundField HeaderText="Transaction Id" DataField="transactionid" />
                            <asp:BoundField HeaderText="Transaction Date" DataField="date" />
                            <asp:BoundField HeaderText="Type" DataField="type" />
                            <asp:BoundField HeaderText="Acc Holder Name" DataField="name" />
                            <asp:BoundField HeaderText="Bank Name" DataField="bankname" />
<asp:TemplateField HeaderText="">
    <ItemTemplate>
       <img src='<%#  Eval("image") %>'  width="50" height="50" />
    </ItemTemplate>
</asp:TemplateField>
                            <asp:BoundField HeaderText="Status" DataField="status" />
                                                       
                        </Columns>
                        <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                    </asp:GridView>
                </div>
            </div>
        </div>

    </div>
  
  <div id="showusers" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
      <div class="modal-dialog" role="document">
          <div class="modal-content">
              <div class="modal-header" style="background-color: #00ffff;">
                  <h5 class="modal-title" style="font-size:15px;line-height:1.5;text-transform:capitalize">Approve / Reject </h5>
                 
              </div>
              <div class="modal-body" >
                  
                  <div class="col-md-12 text-center" >
   <input type="text" id="message" runat="server"  name="input.medium"  placeholder="Input Description" class="form-control mt-4 mb-4" maxlength="100" style="display:none" />

</div>
                  <div class="col-md-12 text-center">
                      <asp:Button ID="Button1" CssClass="btn btn-success" runat="server" Text="Approve"   OnClick="btnLogin_Click" />
                       <asp:Button ID="Button2" CssClass="btn btn-success" runat="server" Text="Reject"  OnClientClick="return checkstatus();"  OnClick="btnLogin_Click" />
                  </div>
              </div>
          </div>
      </div>
  </div>

  <script>
      function openpopup() {
          // ✅ Bootstrap 5 modal show (prevent close on outside click/ESC)
          const modal = new bootstrap.Modal(document.getElementById('showusers'), {
              backdrop: 'static',
              keyboard: true
          });
          modal.show();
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

















