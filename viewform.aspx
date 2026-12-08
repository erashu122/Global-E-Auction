<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true"
    CodeFile="viewform.aspx.cs" Inherits="viewform" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <!-- box / title -->
        <div class="title">
            <h5>View Profile</h5>
        </div>
        <!-- end box / title -->
        <div class="form">
            <asp:MultiView ID="MV1" runat="server" ActiveViewIndex="0">
                <asp:View ID="View1" runat="server">
                    <div class="fields">
                        <div class="field row">
                            <div class="label col-md-2">
                                <label>Sort By</label>
                            </div>
                            <div class="select col-md-4">
                                <asp:DropDownList ID="ddlSort" runat="server">
                                    <asp:ListItem Value="UserID">Userid</asp:ListItem>
                                    <asp:ListItem Value="OrganisationName">Organisation Name</asp:ListItem>
                                    <asp:ListItem Value="Name">User Name</asp:ListItem>
                                    <asp:ListItem Value="EmailId">Email ID</asp:ListItem>
                                    <asp:ListItem Value="CreationDate">Registration Date</asp:ListItem>
                                </asp:DropDownList>
                                
                            </div>
                            <div class="select col-md-4">
                                <asp:DropDownList ID="ddlOrder" runat="server">
                                    <asp:ListItem Value="asc">Ascending</asp:ListItem>
                                    <asp:ListItem Value="desc">Descending</asp:ListItem>
                                </asp:DropDownList>
                                 
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label>Search</label>
                            </div>
                            <div class="input col-md-6">
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="large" MaxLength="200" placeholder="input search Organization Name/User Name/EmailId"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                <br />
                                <asp:LinkButton ID="btnSort" OnClick="btnSort_Click" runat="server" CssClass="btn-Primary" Text="Sort"></asp:LinkButton>
                            </div>
                        </div>
                        <div class="table row">
                            <asp:GridView ID="gdeditform" runat="server" AutoGenerateColumns="false" OnRowCommand="gdeditform_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gdeditform_PageIndexChanging">
                                <Columns>
                                    <asp:CommandField HeaderText="View" ItemStyle-HorizontalAlign="Center" SelectText="<i class='fa fa-eye'></i>" ShowSelectButton="true" />
                                    <asp:BoundField HeaderText="User ID" DataField="UserId" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                    <asp:BoundField HeaderText="Organisation Name" DataField="OrgName" />
                                    <asp:BoundField HeaderText="User Name" DataField="Name" />
                                    <asp:BoundField HeaderText="Email ID" DataField="EmailId" />
                                    <asp:BoundField HeaderText="Registration Date" DataField="creationdate" DataFormatString="{0:dd-MMM-yyyy hh:mm:ss}" />
                                    <asp:ButtonField HeaderText="Print KYC" ItemStyle-HorizontalAlign="Center" Text="<i class='fa fa-print'></i>" CommandName="KYC" />
                                    <asp:ButtonField HeaderText="Bank Details" ItemStyle-HorizontalAlign="Center" Text="<i class='fa fa-money'></i>" CommandName="Bank" />
                                </Columns>
                                <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                            </asp:GridView>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="View2" runat="server">
                    <div class="fields">
                        <div class="field row" hidden>
                            <div class="label col-md-2">
                                <label for="input">Documents: </label>
                            </div>
                            <div class="input col-md-3">
                                <asp:HyperLink ID="link1" CssClass="button" runat="server"><b>Address Proof</b></asp:HyperLink>
                            </div>
                            <div class="input col-md-3">
                                <asp:HyperLink ID="link2" runat="server" CssClass="button"> <b>Passport Photo</b></asp:HyperLink>
                            </div>
                            <div class="input col-md-3">
                                <asp:HyperLink ID="link3" runat="server" CssClass="btn-link"><b>Pan Card</b></asp:HyperLink>
                            </div>
                        </div>

                        <div class="field row">
                            <div class="label col-md-2">
                                <label for="input">
                                    Organization Name:
                                </label>
                            </div>
                            <div class="input col-md-8">
                                <asp:Label ID="lblOrgName" runat="server" Font-Bold="True" ForeColor="Black" />
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label for="input">
                                    Type:</label>
                            </div>
                            <div class="input col-md-8">
                                <asp:Label ID="lbltype" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label for="input">Product You supply/Purchase:</label>
                            </div>
                            <style>
                                .list {
                                    padding: 10px;
                                }

                                    .list li {
                                        float: left;
                                        width: 225px;
                                    }
                            </style>
                            <asp:CheckBoxList ID="ChkService" runat="server" RepeatLayout="UnorderedList"
                                CssClass="list" Enabled="False">
                                <asp:ListItem>Machinary and Equipment</asp:ListItem>
                                <asp:ListItem>Automobile</asp:ListItem>
                                <asp:ListItem>Idle Assests</asp:ListItem>
                                <asp:ListItem>Steel</asp:ListItem>
                                <asp:ListItem>Non Ferrous</asp:ListItem>
                                <asp:ListItem>Defective Hot Rolled Products</asp:ListItem>
                                <asp:ListItem>HR Coil</asp:ListItem>
                                <asp:ListItem>HR Plate/Sheets</asp:ListItem>
                                <asp:ListItem>HR Coil Ends</asp:ListItem>
                                <asp:ListItem>HR Side Trimming</asp:ListItem>
                                <asp:ListItem>HR Slab</asp:ListItem>
                                <asp:ListItem>Others</asp:ListItem>
                                <asp:ListItem>Plant, Land and Building</asp:ListItem>
                                <asp:ListItem>Consumables</asp:ListItem>
                                <asp:ListItem>Project Items</asp:ListItem>
                                <asp:ListItem>Metals</asp:ListItem>
                                <asp:ListItem>Non-Metals</asp:ListItem>
                                <asp:ListItem>Defective Cold Rolled Products</asp:ListItem>
                                <asp:ListItem>CR Coil</asp:ListItem>
                                <asp:ListItem>CR Sheets</asp:ListItem>
                                <asp:ListItem>CR Full Hard Material</asp:ListItem>
                                <asp:ListItem>CR Sheet Cutting</asp:ListItem>
                                <asp:ListItem>CR Side Trimming</asp:ListItem>
                                <asp:ListItem>Others</asp:ListItem>
                                <asp:ListItem>Cargo</asp:ListItem>
                                <asp:ListItem>Plastic</asp:ListItem>
                                <asp:ListItem>Electrical Equipments</asp:ListItem>
                                <asp:ListItem>Old Machinary</asp:ListItem>
                                <asp:ListItem>Spares</asp:ListItem>
                                <asp:ListItem>Galvanized Products</asp:ListItem>
                                <asp:ListItem>GP Coil</asp:ListItem>
                                <asp:ListItem>GP Sheets</asp:ListItem>
                                <asp:ListItem>GC Sheets</asp:ListItem>
                                <asp:ListItem>Others</asp:ListItem>
                                <asp:ListItem>Electronics</asp:ListItem>
                                <asp:ListItem>Services</asp:ListItem>
                                <asp:ListItem>Surplus/Non Moving Items</asp:ListItem>
                                <asp:ListItem>Coal Chemicals/By Products</asp:ListItem>
                                <asp:ListItem>Scrap</asp:ListItem>
                                <asp:ListItem>Defactive Long Products</asp:ListItem>
                                <asp:ListItem>Billets/Blooms</asp:ListItem>
                                <asp:ListItem>Rails</asp:ListItem>
                                <asp:ListItem>TMT</asp:ListItem>
                                <asp:ListItem>Angles/Channels</asp:ListItem>
                                <asp:ListItem>Merchant Bars</asp:ListItem>
                                <asp:ListItem>Tubes/Pipes</asp:ListItem>
                                <asp:ListItem>Others</asp:ListItem>
                            </asp:CheckBoxList>

                        </div>
                        <div class="field">
                            <div class="label">
                                <label for="input">
                                    Category:</label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblcategory" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    First Name:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblFirstName" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Last Name:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblLastName" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Designation:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblDesignation" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Cell Number:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblCellNumber" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Landline Number:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblLandlineNumber" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Fax Number:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblFaxNumber" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Email ID:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblEmailId" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Address Line 1:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblAddress1" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Address Line 2:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblAddress2" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    City:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblCity" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Country:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblCountry" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    State:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblState" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <div class="field ">
                            <div class="label">
                                <label for="input">
                                    Pin:
                                </label>
                            </div>
                            <div class="input">
                                <asp:Label ID="lblPin" runat="server" Font-Bold="true" />
                            </div>
                        </div>
                        <h3>User's Uploaded Documents</h3>
                        <div class="table">
                            <asp:GridView ID="gvData" runat="server" AutoGenerateColumns="false">
                                <Columns>
                                    <asp:BoundField HeaderText="Document Type" DataField="docType" />
                                    <asp:TemplateField HeaderText="Document File">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="hlDocs" runat="server" NavigateUrl='<%# Eval("docFile") %>' Text='Show Document' target="_blank"  rel="noopener noreferrer"></asp:HyperLink>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Document Status" DataField="docStatus" />
                                    <asp:BoundField HeaderText="Document Status" DataField="ID" HeaderStyle-CssClass="hide" ItemStyle-CssClass="hide" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="fields">
                            <div class="button">
                                <asp:Button ID="btnback" runat="server" Text="Back" OnClick="btn_Back_Click" />
                            </div>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="View3" runat="server">
                    <h3>Bank Details</h3>
                    <div class="fields" id="tab1" style="width: 59%; float: left;">
                        <div class="field">
                            <div class="label">
                                <label for="input" style="display:inline-flex">Bank Name:<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtBankName" runat="server" class="medium" readonly />
                            </div>
                        </div>
                        <div class="field">
                            <div class="label">
                                <label for="input" style="display:inline-flex">Account No<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtAccountNo" runat="server" class="medium" readonly />
                            </div>
                        </div>
                        <div class="field">
                            <div class="label">
                                <label for="input" style="display:inline-flex">IFS Code<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtIFSC" runat="server" class="medium" readonly/>
                            </div>
                        </div>
                        <div class="field">
                            <div class="label">
                                <label for="input" style="display:inline-flex">Account Holder<br />
                                    Name<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input">
                                <input type="text" id="txtAccountName" runat="server" class="medium" value="India" readonly />
                            </div>
                        </div>
                        <div class="buttons">
                            <asp:Button ID="btnBankBack" runat="server" Text="Back" OnClick="btnBack_Click" />
                        </div>
                        <asp:Label ID="lblid" runat="server" Text="" Visible="false"></asp:Label>

                    </div>
                    <div style="border: 2px solid #336699; width: 39%; float: right;">
                        <div class="title" id="Div1">
                            <asp:Image ID="imgCheque" runat="server" Width="100%" />
                        </div>

                    </div>
                </asp:View>
            </asp:MultiView>
        </div>
    </div>
</asp:Content>
