<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="careerlist.aspx.cs" Inherits="careerlist" %>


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
            <h5>Career Query List</h5>
        </div>
        <!-- end box / title -->
        <div class="form">
            
                    <div style="overflow-x: scroll;">
                        <asp:GridView ID="gdeditform" runat="server" AutoGenerateColumns="False"  AllowPaging="true" PageSize="25" PagerSettings-PageButtonCount="5"  >
                            <Columns>
                                
                                <asp:BoundField HeaderText="Name" DataField="name" />
                                <asp:BoundField HeaderText="Email ID" DataField="email" />
                                <asp:BoundField HeaderText="Mobile Number" DataField="mobile" />
                                <asp:TemplateField HeaderText="Resume" ItemStyle-HorizontalAlign="Center">
            <ItemTemplate>
                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%# Eval("resume") %>' Text="<i class='fa fa-file-o'></i>" />
            </ItemTemplate>
        </asp:TemplateField>
                                
                                <asp:BoundField HeaderText="Date" DataField="datetime" />
                               
                            </Columns>
                            <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                        </asp:GridView>
                    </div>
               

            
        </div>
    </div> 
</asp:Content>



