<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="AcceptTNC.aspx.cs" EnableEventValidation="false" Inherits="AcceptTNC" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
        <asp:View ID="Tab1" runat="server">
            <div class="box" style="border: 2px solid #336699;">
                <!-- box / title -->
                <div class="title">
                    <h5>Accept Terms And Condition</h5>
                    <asp:HiddenField ID="HiddenField2" runat="server" />
                </div>
                <!-- end box / title -->
                <form action="#" method="post">
                    <div class="form">
                        <div class="fields">
                            <div class="field row field-first">
                                <div class="label col-md-2">
                                    <label for="input">
                                        Event Name:<span style="color: Red; float: right;">*</span></label>
                                </div>
                                <div class="select col-md-8">
                                    <asp:DropDownList ID="ddlEvent" runat="server" CssClass="medium">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlEvent" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                    &nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnnShow" UseSubmitBehavior="true" ValidationGroup="submit" runat="server" Text="Show" OnClick="btnnShow_Click" />

                                </div>
                            </div>
                            <div class="field" style="padding: 15px; background: grey;">
                                <div id="tnc" runat="server" style="background: white;"></div>

                            </div>
                            <br />
                            <p>
                                <asp:CheckBox ID="chkAccept" runat="server" Text="I/We Accept Above Mentioned Conditions and want to join auction AT Global E-Auction." />

                            </p>
                            <div class="buttons">
                               <asp:Button ID="btnsubmit" UseSubmitBehavior="true" runat="server" Text="Accept" type="submit" ValidationGroup="submit" OnClientClick="return validate();" OnClick="btnsubmit_Click" />
                            </div>
                        </div>
                    </div>
                </form>
            </div>
        </asp:View>
        <asp:View ID="Tab2" runat="server">
        </asp:View>
    </asp:MultiView>
    <div id="showusers" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #00ffff;">
                    <h5 class="modal-title" style="font-size: 15px; line-height: 1.5; text-transform: capitalize">For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank"  rel="noopener noreferrer">Browser Signing solution</a> and open it for now.</h5>

                </div>
                <div class="modal-body">
                    <div class="col-md-12 text-center">
                        <a id="lButton1" href="javascript:void(0);"  class="btn sunny btn-primary" onclick="return getData();">Get DSC</a>
                        <div id="showdc" style="display: none; font-size: 15px; line-height: 1.5; text-transform: capitalize">
                            <h5>Name:- <span id="Aname"></span></h5>
                            <h5>Expire Date:- <span id="expdt"></span></h5>
                        </div>
                    </div>
                    <div class="col-md-12 text-center">
                        <asp:Button ID="Button1" CssClass="btn btn-success" runat="server" Text="Accept" Style="display: none" OnClick="btnsubmit_Click" />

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
    <script> function validate() {
            var isValid = Page_ClientValidate('submit');
            if (!isValid) {

                return false;

            }
            else if (!document.getElementById("<%=chkAccept.ClientID%>").checked) {

                alert("Please accept Terms & Conditions");
                return false;

            }
     

        }
    </script>
</asp:Content>

