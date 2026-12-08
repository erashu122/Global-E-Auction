<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="UploadListingImages.aspx.cs"  Inherits="UploadListingImages" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title">
            <h5>Upload Listing Images</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2"><label>Select Sale Name</label></div>
                    <div class="select col-md-8">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" ></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate="ddlevent" InitialValue="0"  ErrorMessage="Field Cant be Empty" ValidationGroup="Event" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>                    
                    <asp:Button ID="btnfind" UseSubmitBehavior="true" runat="server" class="btn-Primary" Text="Find" ValidationGroup="Event"   OnClick="btnfind_Click" />
                </div>
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Upload Image</label>
                    </div>
                    <div class="input col-md-6">
                       <asp:FileUpload ID="flUpload" runat="server"  multiple="multiple"  />
                    </div>
                    <br />
                    <div class="buttons  col-md-2" >
                        <asp:Button ID="btnUpload" style="margin:0 0 0 100px"  runat="server" Text="Upload Image" OnClientClick="return emailvalid()" OnClick="btnUpload_Click" />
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
                                <b>Listing Name:</b> <asp:Label ID="lblPosition" runat="server" ForeColor="#336699" Text='<% #Eval("SaleName") %>'></asp:Label><br /><br />
                                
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
                    var ii = document.getElementById("<%=ddlevent.ClientID%>");
                    if(ii.value=="0")
					{
                        alert( "Please select Event ");
                        return false;
						
					}
					                    var ii1 = document.getElementById("<%=flUpload.ClientID%>");
                    if(ii1.value=="")
					{
                        alert( "Please select Image ");
                        return false;
						
					}
                }
				</script>
</asp:Content>



