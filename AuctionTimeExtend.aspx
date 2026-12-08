<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="~/AuctionTimeExtend.aspx.cs"  Inherits="AuctionTimeExtend" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Auction Time Extend</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Auction</label>
                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="select col-md-4" style="margin: 0px;">
                        <asp:DropDownList ID="ddsubecent" runat="server"></asp:DropDownList>&nbsp;
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Show" OnClick="btnfind_Click" />
                    </div>
                    
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Add Time (in Minutes)</label>
                    </div>
                    <div class="input col-md-4">
                        <asp:TextBox ID="txtTime" type="number" oninput="this.value = this.value.slice(0, 7)" placeholder="input time in minutes" runat="server" ></asp:TextBox>
                    </div>
                    
                    <div class="radios col-md-4" style="margin:0px;">
                        <asp:RadioButton ID="rdoStart" runat="server" Text="Start Time" GroupName="AA" />&nbsp;
                        <asp:RadioButton ID="rdoEnd" runat="server" Text="End Time" GroupName="AA"/>
                        &nbsp;
                        <asp:Button ID="btnAdd" runat="server" class="btn-Primary" OnClientClick="return emailvalid();" OnClick="btnAdd_Click" Text="Add Time" />
                    </div>
                    
                </div>
                
            </div>
            <div>
                <asp:CheckBox ID="chkAll" runat="server" Text="Select All" AutoPostBack="true" OnCheckedChanged="chkReserve_CheckedChanged"/>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField HeaderText="ID" DataField="Id" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                        <asp:TemplateField HeaderText="Select">
                            <ItemTemplate>
                                <asp:CheckBox id="chkSelect" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="#" DataField="EventId" />
                        <asp:BoundField HeaderText="Sub Lot No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Sub Event" DataField="SubLotName" />
                        <asp:BoundField HeaderText="Start Value" DataField="StartValue" />
                        <asp:BoundField HeaderText="Increment" DataField="IncrementStr" />
                        <asp:BoundField HeaderText="Starts At" DataField="Start" />
                        <asp:BoundField HeaderText="Closes At" DataField="End" />
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" style="float:right; display:none;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i> <span style="font-size: 14px;">Print Data : </span></label>
                
                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClick="btnexcel_Click" ><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClick="btnpdf_Click" ><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="HiddenField2" runat="server" />
    <div id="showusers" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
    <div class="modal-dialog" role="document">
        <div class="modal-content">
            <div class="modal-header" style="background-color: #00ffff;">
                <h5 class="modal-title" style="font-size: 15px; line-height: 1.5; text-transform: capitalize">For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank"  rel="noopener noreferrer">Browser Signing solution</a> and open it for now.</h5>

            </div>
            <div class="modal-body">
                <div class="col-md-12 text-center">
                    <a id="lButton1" href="javascript:void(0);" class="btn sunny btn-primary" onclick="return getData();">Get DSC</a>
                    <div id="showdc" style="display: none; font-size: 15px; line-height: 1.5; text-transform: capitalize">
                        <h5>Name:- <span id="Aname"></span></h5>
                        <h5>Expire Date:- <span id="expdt"></span></h5>
                    </div>
                </div>
                <div class="col-md-12 text-center">
                    <asp:Button ID="Button1" CssClass="btn btn-success" runat="server" Text="Submit" Style="display: none" OnClick="btnAdd_Click" />

                </div>
            </div>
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
                 // dataType: "json",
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
          function readDSC1(data) {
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
                     document.getElementById('<%= Button1.ClientID %>').style.display = 'block';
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
    <script>
	function emailvalid() {
	    var kk = document.getElementById("<%=txtTime.ClientID%>");
	  
                    if(kk.value=="")
					{
                        alert( "please Input time ");
                        return false;
						
                    }
                    else if (kk.value.indexOf("-") != -1) {
                        alert("please Input correct time ");
                        return false;

                    }
                    else
                    {
                        var radios = document.getElementsByName("ctl00$ctl00$ContentPlaceHolderMain$ContentPlaceHolder1$AA");
                        var isChecked = false;
                        for (var i = 0; i < radios.length; i++) {
                            if (radios[i].checked) {
                                isChecked = true;
                                break;
                            }
                        }
                        if (!isChecked) {
                            alert("Please select a time option (Start Time or End Time).");
                            return false; // Prevent form submission
                        }
                        var grid = document.getElementById('<%= gvdocument.ClientID %>');
                        var selectedRowIndex = -1;

                        // Loop through the rows of the GridView
                        for (var i = 1; i < grid.rows.length; i++) { // Start from 1 to skip the header row
                            var checkbox = grid.rows[i].cells[1].getElementsByTagName('input')[0]; // Assuming checkbox is in the first cell
                            if (checkbox.checked) {
                                selectedRowIndex = i;
                                break; // Exit loop after finding the first checked row
                            }
                        }

                        if (selectedRowIndex <0) {
                            alert("Please select a subevent.");
                            return false;
                        } 
                       
                    }
					}</script>
</asp:Content>



