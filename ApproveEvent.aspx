<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="ApproveEvent.aspx.cs" Inherits="ApproveEvent" %>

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
            <h5>Approve Events</h5>
          
<asp:HiddenField ID="HiddenField2" runat="server" />
        </div>

        <div class="form">

            <div id="tab2">
                <div class="fields">
                    <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDetails_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                        <Columns>
                            <asp:ButtonField HeaderText="Approve/Reject" Text="Approve/Reject" CommandName="Approve/Reject" />
                            <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                            <asp:TemplateField HeaderText="Type">
                                <ItemTemplate>
                                    <%# Eval("EventType").ToString() == "Tenders" ? "One Bid Auction" : Eval("EventType") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Event No" DataField="EventNo" />
                            <asp:BoundField HeaderText="Event" DataField="EventName" />
                            <asp:BoundField HeaderText="Company" DataField="Onbehalf" />
                            <asp:BoundField HeaderText="Starts On" DataField="Start" />
                            <asp:BoundField HeaderText="Ends On" DataField="End" />
                            <asp:BoundField HeaderText="Lot Count" DataField="LotCount" />
                            <asp:BoundField HeaderText="Auto Extension" DataField="AutoExtension" />
                            <asp:BoundField HeaderText="Created By" DataField="Event_DSC" />
<asp:BoundField HeaderText="Created Date" DataField="CreationDate" />
                            <asp:ButtonField HeaderText="View SubEvent" Text="View" CommandName="View" />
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
                  <h5 class="modal-title" style="font-size:15px;line-height:1.5;text-transform:capitalize">For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank" rel="noopener noreferrer">Browser Signing solution</a> and open it for now. </h5>
                 
              </div>
              <div class="modal-body" >
                  <div class="col-md-12 text-center" hidden>
                      <a id="lButton1" href="javascript:void(0);" class="btn sunny btn-primary" onclick="return getData();">Get DSC</a>
                      <div id="showdc" style="display:none;font-size:15px;line-height:1.5;text-transform:capitalize">
                          <h5>Name:- <span id="Aname"></span></h5>
                          <h5>Expire Date:- <span id="expdt"></span></h5>
                      </div>
                  </div>
                  <div class="col-md-12 text-center" >
   <input type="text" id="message" runat="server"  name="input.medium"  placeholder="Input Description" class="form-control mt-4 mb-4" maxlength="500" style="display:none" />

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
      async function getdscdata(token) {

          var settings = {
              "url": "http://127.0.0.1:1620",
              "method": "POST",
              "timeout": 0,
              "headers": {
                  "Content-Type": "application/json"
              },
              "data": JSON.stringify({
                  "request": {
                      "command": "pkiNetworkCertAuth",
                      "ts": "",
                      "txn": "",
                      "token": token,
                      "certificate": {
                          "attribute": [
                              "AP=1",
                              "CN=",
                              "SN=",
                              "TC=SG"
                          ]
                      }
                  }
              }),
          };

          try {
              let response = await $.ajax(settings);
              console.log("AJAX Response:", response);
              document.getElementById("<%=HiddenField2.ClientID%>").value = response.response.data;
              readDSC1(response.response.data);
              $('.sunny').hide();// Returning the response to be used later
          } catch (error) {
              console.error("AJAX Error:", error);
              $('.sunny').text('Get DSC');
              $('.sunny').removeClass('disabled');
              $("#showdc").hide();

              alert("DSC Not Found. please make sure that Browser Signing Solution is running in background.");

          }
      }
      function getData() {


          $('.sunny').text('Please wait........');
          $('.sunny').addClass('disabled');
          $.ajax({
              url: "/index.aspx/GetdscToken",
              type: "Post",
              contentType: "application/json; charset=utf-8",
              beforeSend: function (xhr) {
                  xhr.setRequestHeader("X-CSRF-Token", '<%=Session["CSRFToken"]%>');
              },
              success: function (data) {
                  if (data.d == "Invalid Request") {
                      alert(data.d);
                  }
                  else {
                      getdscdata(data.d);
                  }
              },
              error: function (xhr, status, error) {
                  alert('Token Expired. Please try Again');

              }
          });
      }
      async function readDSC1(data) {
          $.ajax({
              url: "/index.aspx/ReadDSC",
              type: "Post",
              "data": '{base64String: "' + data + '" }',
              contentType: "application/json; charset=utf-8",
              beforeSend: function (xhr) {
                  xhr.setRequestHeader("X-CSRF-Token", '<%=Session["CSRFToken"]%>');
              },
              success: function (data) {
                  $("#Aname").text(data.d.MyString);
                  $("#expdt").text(data.d.expiredate);

                  $("#showdc").show();
                  document.getElementById('<%= Button1.ClientID %>').style.display = 'inline-block';
                  document.getElementById('<%= Button2.ClientID %>').style.display = 'inline-block';
                  $('.sunny').text('Get DSC');
                  $('.sunny').removeClass('disabled');
              },
              error: function (xhr, status, error) {
                  $('.sunny').text('Get DSC');
                  $('.sunny').removeClass('disabled');
                  $("#showdc").hide();
                  alert("Not Found");
                  window.location.reload();

              }
          });
      }
  </script>

</asp:Content>
















