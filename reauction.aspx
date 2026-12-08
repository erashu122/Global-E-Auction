<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="reauction.aspx.cs" Inherits="reauction" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
      <style>
        div.form div.fields div.field {
            height: auto;
        }
            div.form div.fields div.field div.label {
                left: unset;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="box">
        <div class="title">
            <h5>Re-Auction Event</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2"><label>Select Event</label></div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                                                
                </div>
                <div class="field row">
                    <div class="label col-md-2"><label>Reauction Date</label></div>
                    <div class="select col-md-4">
                      <input type="text" id="txtDatestart" runat="server"  placeholder="Input start date" readonly name="input.date" class="date" />

                    </div>
                    <div class="select col-md-4" style="margin-left:0px;">
                                  <input type="text" id="txtTimeStart" runat="server"  placeholder="Input start time" readonly /> </div> 
                     <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary" style="display: inline-block; width: auto; padding: 6px 12px;" Text="Add" UseSubmitBehavior="true" ValidationGroup="Event" OnClick="Button1_Click" OnClientClick="return getdata();" />
                </div>
            </div>
            <div>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="6" >
            <Columns>
                
                <asp:TemplateField HeaderText="EventNo">
                    <ItemTemplate>
                        <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("subeventno") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Subevent Name">
                    <ItemTemplate>
                        <asp:Label ID="lbl_Name" runat="server" Text='<%#Eval("subeventname") %>'></asp:Label>
                    </ItemTemplate>
                   
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Start SubEvent Date">
                    <ItemTemplate>
                        <asp:Label ID="lbl_amount" runat="server" Text='<%#Eval("startdate") %>'></asp:Label>
                    </ItemTemplate>
                    
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="End SubEvent Date">
     <ItemTemplate>
         <asp:Label ID="lbl_amount" runat="server" Text='<%#Eval("enddate") %>'></asp:Label>
     </ItemTemplate>
     
 </asp:TemplateField>
            </Columns>
           <%-- <HeaderStyle BackColor="#663300" ForeColor="#ffffff"/>
            <RowStyle BackColor="#e7ceb6"/>--%>
        </asp:GridView>
            </div>
            
        </div>
    </div>
 <script>
     ng.ready(function () {
        
         var tp = new ng.TimePicker({
             input: '<% =txtTimeStart.ClientID %>'
         });
     });
     function getdata() {
         var isValid = Page_ClientValidate('Event');
         if (!isValid) {

             return false;

         }
         var data = document.getElementById("<%=txtDatestart.ClientID%>").value + " " + document.getElementById("<%=txtTimeStart.ClientID%>").value;
          if (new Date(data) <= new Date()) {
              alert('End Event date time should be greater than Current Date & Time ');
              return false;
          } 
        
      }
 </script>

    
</asp:Content>















