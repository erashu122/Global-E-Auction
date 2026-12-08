<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="UploadSubEventImages.aspx.cs"  Inherits="UploadSubEventImages" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>Upload SubEvent Images</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2"><label>Select Event</label></div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="select col-md-4" style="margin:0px;">
                        <asp:DropDownList ID="ddsubecent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddsubecent_SelectedIndexChanged"></asp:DropDownList>
                        &nbsp;
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Find" OnClientClick="return emailvalid()" OnClick="btnfind_Click" />
                    </div>
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Upload Image</label>
                    </div>
                    <div class="input col-md-4">
                       <asp:FileUpload ID="flUpload" runat="server" multiple="multiple" />
                    </div>
                    <div class="buttons col-md-2" style="margin:0px;">
                        <asp:Button ID="btnUpload"  runat="server" Text="Upload Image" OnClientClick="return imagevalid()" OnClick="btnUpload_Click" />
                    </div>
                </div>
            </div>
            <style>
                #dlSlider th,td{width:50%;}
            </style>
            <div class="table">
                <asp:DataList ID="dlSlider" runat="server" GridLines="Both" RepeatColumns="2" RepeatDirection="Horizontal" RepeatLayout="Table" >
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkRemove" style="float:right;" runat="server" ToolTip="Remove" OnClick="lnkRemove_Click">X</asp:LinkButton>
                            <span style="float:left; font-size:small;">
                                <b>Event:</b> <asp:Label ID="lblPosition" runat="server" ForeColor="#336699" Text='<% #Eval("EventName") %>'></asp:Label><br /><br />
                                <b>SubEvent:</b> <asp:Label ID="lblBatch" ForeColor="#336699" runat="server" Text='<% #Eval("SubEventName") %>'></asp:Label>
                            </span>
                            <br />
                            <br />
                            <br />
                            <br />
                            <asp:Image ID="imgSlider" runat="server" Width="20%" ImageUrl='<% #Eval("ImagePath") %>' />
                            <asp:Label ID="lblid" runat="server" Visible="false" Text='<% #Eval("ID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:DataList>
            </div>
        </div>
    </div>
		<script>
	function emailvalid() {
            var kk = document.getElementById("<%=ddlevent.ClientID%>");
                    if(kk.value=="0")
					{
                        alert( "please select Event ");
                        return false;
						
                    }
					}
					
					function imagevalid() {
            var kkk = document.getElementById("<%=flUpload.ClientID%>");
                    if(kkk.value=="")
					{
                        alert( "please select image ");
                        return false;
						
                    }
					}</script>
</asp:Content>



