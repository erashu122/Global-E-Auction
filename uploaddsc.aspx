<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="uploaddsc.aspx.cs" Inherits="uploaddsc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div class="box">
     <div class="title" id="tabs">
         <h5>Manage DSC</h5>
     </div>
     <div class="form ">
         <h3>For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank"  rel="noopener noreferrer">Browser Signing solution</a> and open it for now.</h3>
         <br />
         <div class="col-md-12 text-center">
         <a id="Button1"  class="btn sunny btn-primary" Onclick="getData();" >Get DSC</a></div>
          <asp:HiddenField ID="HiddenField2" runat="server" />
         <div class="fields" id="tab1">
            <div class="field row field-first" id="name" style=" display: none">
                 <div class="label col-md-2">
                     <label for="input-small">Alias Name:</label>
                 </div>
                 <div class="input col-md-8">
                     <asp:TextBox ID="txtalias" ReadOnly="true" runat="server"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Field Required" ForeColor="Red"
                         ControlToValidate="txtalias"></asp:RequiredFieldValidator>
                 </div>
             </div>
            
             
             <div class="field row field-first" id="expdt" style=" display: none">
                 <div class="label col-md-2">
                     <label for="input-small">Expiry Date:</label>
                 </div>
                 <div class="input col-md-8">
                     <input type="text" id="txtExpiry" ReadOnly="true" runat="server"  />
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Field Required" ForeColor="Red"
                         ControlToValidate="txtExpiry"></asp:RequiredFieldValidator>
                 </div>
             </div>
             <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
             <div class="buttons">
                 <asp:Button UseSubmitBehavior="true" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Submit" ValidationGroup="Event" Style="display: none;" />
                 <asp:Button ID="btnReset" runat="server" Text="Reset" Visible="false" OnClick="btnReset_Click" />
             </div>
         </div>
         <hr />
         <div class="fields">
             <asp:GridView ID="gvDigitalSignature" runat="server" AutoGenerateColumns="false" OnRowCommand="gvDigitalSignature_RowCommand">
                 <Columns>
                     <asp:BoundField HeaderText="Alias Name" DataField="ID" HeaderStyle-CssClass="hide" ItemStyle-CssClass="hide" />
                     <asp:BoundField HeaderText="Alias Name" DataField="Alias" />
                     <asp:BoundField HeaderText="Type" DataField="Type" />
                     <asp:BoundField HeaderText="Expiry Date" DataField="Expiry" />
                 </Columns>
             </asp:GridView>
         </div>
     </div>
 </div>
 <script>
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
                 $("#name").show();
                 $("#expdt").show();
                 document.getElementById('<%= btnSubmit.ClientID %>').style.display = 'block';
                 document.getElementById("<%=txtExpiry.ClientID%>").value = data.d.expiredate;
                 document.getElementById("<%=txtalias.ClientID%>").value = data.d.MyString;
                 $('.sunny').text('Get DSC');
                 $('.sunny').removeClass('disabled');
             },
             error: function (xhr, status, error) {
                 $('.sunny').text('Get DSC');
                 $('.sunny').removeClass('disabled');
                 $("#name").hide();
                 $("#expdt").hide();
                 alert("Not Found");
                 window.location.reload();
                 
             }
         });
     }
 </script>
</asp:Content>

