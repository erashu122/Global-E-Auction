<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="contactquery.aspx.cs" Inherits="contactquery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
        <style>
        #content div.box table td {
            padding: 5px;
        }

        #content div.box table th {
            padding: 10px 6px;
        }

        #content div.box table td a {
            font-size: 15px;
        }
        .form-control{
            height:auto!important;
            font-size:13px!important;
            padding: .175rem .75rem;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  <div class="box">
        <!-- box / title -->
        <div class="title">
            <h5>Contact Query List</h5>
        </div>
        <!-- end box / title -->
        <div class="form">
            
                    <div style="overflow-x: scroll;">
                        <asp:GridView ID="gdeditform" runat="server" AutoGenerateColumns="False"  AllowPaging="true" PageSize="25" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gdeditform_PageIndexChanging" >
                            <Columns>
                                
                                <asp:BoundField HeaderText="Name" DataField="name" />
                                <asp:BoundField HeaderText="Email ID" DataField="email" />
                                <asp:BoundField HeaderText="Subject" DataField="subject" />
                                <asp:BoundField HeaderText="Message" DataField="description" />
                                <asp:BoundField HeaderText="Date" DataField="datetime" />
                               
                            </Columns>
                            <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                        </asp:GridView>
                    </div>
               

            
        </div>
    </div> 
</asp:Content>



