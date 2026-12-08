<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="ActiveParticipants.aspx.cs"  Inherits="Event_Participant" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="TableCSSCode.css" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="box">
        <div class="title">
            <h5>Event Wise Active Users</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2"><label>Select Event</label></div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="select col-md-4" style="margin-left:0px;">
                        <asp:DropDownList ID="ddsubecent" runat="server"></asp:DropDownList>                        
                    </div>                            
                </div>
                <div class="field row">
                    <div class="label col-md-2"><label>Show Users</label></div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlUsers" runat="server">
                            <asp:ListItem Value="with" Text="With Subevents"></asp:ListItem>
                            <asp:ListItem Value="without" Text="Without Subevents"></asp:ListItem>
                        </asp:DropDownList>

                    </div> 
                    <div class="select col-md-4">
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" OnClientClick="return emailvalid()" Text="Find" OnClick="btnfind_Click" />
                    </div>
                </div>
            </div>
            <div>
                <asp:GridView ID="gvdocument" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvdocument_PageIndexChanging">
                    <Columns>
                        <%--<asp:BoundField Header-Text="Event" DataField="EventName" />--%>
                        <asp:BoundField HeaderText="Sub Event" DataField="SubEventName"/>
                        <asp:BoundField HeaderText="Participant" DataField="Participant" Visible="false"/>
                        <asp:BoundField HeaderText="Email" DataField="Email" />
                        <asp:BoundField HeaderText="Organization" DataField="Organization" />
                        <asp:BoundField HeaderText="Phone" DataField="Phone" Visible="false"/>
                        <asp:BoundField HeaderText="IP Address" DataField="IPAddress" />
                        <asp:BoundField HeaderText="Bided" DataField="Bid" />
                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
            <div class="field" runat="server" visible="false" id="printbtn" style="float:right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i> <span style="font-size: 14px;">Print Data : </span></label>
                
                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" OnClientClick="return emailvalid()" title="Print in Excel" OnClick="btnexcel_Click" ><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" OnClientClick="return emailvalid()" title="Print in Pdf" OnClick="btnpdf_Click" ><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
	<script>
	function emailvalid() {
                    var ii = document.getElementById("<%=ddlevent.ClientID%>");
                    if(ii.value=="0")
					{
                        alert( "Select event");
                        return false;
						
					}
                }
				</script>
</asp:Content>



