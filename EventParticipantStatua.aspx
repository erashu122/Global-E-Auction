<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="EventParticipantStatua.aspx.cs" Inherits="EventParticipantStatua" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Event Participant Status</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Event</label></div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddsubecent" runat="server"></asp:DropDownList>
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Show Users</label></div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddlUsers" runat="server">
                            <asp:ListItem Value="with" Text="With Subevents"></asp:ListItem>
                            <asp:ListItem Value="without" Text="Without Subevents"></asp:ListItem>
                        </asp:DropDownList>

                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Value="All" Text="All Type"></asp:ListItem>
                            <asp:ListItem Value="notlogin" Text="Not Joined"></asp:ListItem>
                            <asp:ListItem Value="login" Text="Joined"></asp:ListItem>
                            <asp:ListItem Value="loginbut" Text="Joined but not bided"></asp:ListItem>
                            <asp:ListItem Value="bided" Text="Bided"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" OnClientClick="return emailvalid(false)" Text="Find" OnClick="btnfind_Click" />
                    </div>
                </div>
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="15" OnRowCreated="gvdocument_RowCreated" PagerSettings-PageButtonCount="5" OnRowDataBound="gvdocument_RowDataBound" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <%# Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Auction No" DataField="SubEventNo" />
                        <asp:BoundField HeaderText="Items" DataField="SubEventName" />
                        <asp:BoundField HeaderText="Participant" DataField="Participant" />
                        <asp:BoundField HeaderText="Organization" DataField="Organization" />
                        <asp:BoundField HeaderText="Email" DataField="Email" />
                        <asp:BoundField HeaderText="Status" DataField="Status" />
                        <asp:BoundField HeaderText="IP Address" DataField="UserSystem" />
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" runat="server" visible="true" id="printbtn" style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>

                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" OnClientClick=" emailvalid();return false;" title="Print in Excel" ><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" OnClientClick="return emailvalid(false);" title="Print in Pdf" OnClick="btnpdf_Click" ><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
      <div id="showusers" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
      <div class="modal-dialog" role="document">
          <div class="modal-content">
              <div class="modal-header" style="background-color: #00ffff;">
                  <h5 class="modal-title" style="font-size:15px;line-height:1.5;text-transform:capitalize">For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank"  rel="noopener noreferrer">Browser Signing solution</a> and open it for now.</h5>
                 <asp:HiddenField ID="HiddenField2" runat="server" />
              </div>
              <div class="modal-body">
                  <div class="col-md-12 text-center">
                      <a id="lButton1" class="btn sunny btn-primary" onclick="getData();">Get DSC</a>
                      <div id="showdc" style="display:none;font-size:15px;line-height:1.5;text-transform:capitalize">
                          <h5>Name:- <span id="Aname"></span></h5>
                          <h5>Expire Date:- <span id="expdt"></span></h5>
                      </div>
                  </div>
                 
                  <div class="col-md-12 text-center">
                      <asp:Button ID="Button1" CssClass="btn btn-success" runat="server" Text="Download Excel" Style="display: none" OnClick="btnexcel_Click" />
                       <asp:Button ID="Button2" CssClass="btn btn-success" runat="server" Text="DOwnload PDF"  Style="display: none" OnClick="btnpdf_Click" />
                  </div>
              </div>
          </div>
      </div>
  </div>
    <script>
        function emailvalid(showpopup=true) {
            var ii = document.getElementById("<%=ddlevent.ClientID%>");
            if (ii.value == "0") {
                alert("Select select event");
                return false;

            }
            if (showpopup) {
                $('#showusers').modal('show');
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



