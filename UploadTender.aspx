<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="UploadTender.aspx.cs" Inherits="UploadTender" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>Upload Document </h5>
        </div>
        <div class="form">
            <div class="fields" id="tab1">
                <div class="field  field-first">
                    <div class="label">
                        <label for="input-small">Event Name</label>
                    </div>
                    <div class="input">
                        <asp:TextBox Enabled="false" ID="lblEvent" runat="server"></asp:TextBox>
                    </div>
                </div>
                <div class="field  field-first">
                    <div class="label">
                        <label for="input-small">Sub Event Name</label>
                    </div>
                    <div class="input">
                        <asp:TextBox Enabled="false" ID="lblSubEvent" runat="server"></asp:TextBox>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input-small">Upload Auction Document:</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lblDSType" runat="server" Visible="false"></asp:Label>
                        <asp:FileUpload ID="flUploadFile" runat="server" />
                    </div>
                    &nbsp;
                    <a href="javascript:Validate();" id="asd" visible="false" runat="server" title="Sign Document"><i class="fa fa-pencil-square-o fa-2x"></i> Sign Document</a>
                </div>
                <asp:Label ID="lblid" runat="server" Visible="false" Text="0"></asp:Label>
                <asp:Label ID="lbluploadPath" runat="server" Visible="false" Text=""></asp:Label>
                <asp:Label ID="lblDownloadPath" runat="server" Visible="false" Text=""></asp:Label>
                <asp:Label ID="lblCertPath" runat="server" Visible="false" Text=""></asp:Label>
                <div class="buttons">
                    <asp:Button UseSubmitBehavior="true" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Submit" ValidationGroup="Event" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
                </div>
            </div>
        </div>
    </div>
    <script>
        function close() {
            document.getElementById("<%= mask.ClientID %>").style.display = "none";
        }
        function open() {
            document.getElementById("<%= mask.ClientID %>").style.display = "block";
        }
        var _validFileExtensions = ".pdf";
        function Validate() {
            a = document.getElementById("<%= flUploadFile.ClientID%>").value;
            
            sFileName = a;
            if (sFileName.length > 0) {
                
                var blnValid = false;
                var sCurExtension = _validFileExtensions;
                
                if (sFileName.substr(sFileName.length - sCurExtension.length, sCurExtension.length).toLowerCase() == sCurExtension.toLowerCase()) {
                    blnValid = true;
                }
                if (!blnValid) {
                    
                    alert("Only PDF format of Document is Supported. Please Try Again");
                    return false;
                }
            }

            open();
            return true;
        }
    </script>
    <div id="mask" runat="server" style="display: none; position: absolute; width: 100%; height: 100%; top: 0; left: 0; background-color: rgba(0, 0, 0,0.5);">
        <div class="box" style="width: 40%; margin-left: 30%; margin-top: 100px;">
            <div class="title">
                <h4>Please Enter Password</h4>
                <a href="javascript:close()" style="padding: 10px; float: right; color: white; font-weight: bolder;">X</a>
            </div>
            <div class="form">
                <div class="fields">
                    <div class="field  field-first">
                        <div class="lable">
                            <label for="input-large">Password For Private Key:</label>
                        </div>
                        <div class="input">
                            <input type="password" id="txtPassword" runat="server" />
                        </div>
                        <div class="button">
                            <asp:Button ID="lnkPassSubmit" runat="server" Text="Submit" OnClick="lnkPassSubmit_Click"></asp:Button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

