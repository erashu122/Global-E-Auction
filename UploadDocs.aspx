<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="UploadDocs.aspx.cs" EnableEventValidation="false" Inherits="UploadDocs" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
        <asp:View ID="Tab1" runat="server">

            <div class="box" style="border: 2px solid #336699;">
                <!-- box / title -->
                <div class="title">-
                    <h5>Upload Documents</h5>
                </div>
                <!-- end box / title -->
                <form action="#" method="post">
                    <div class="form">
                        <div class="fields">
                            <div class="field">
                                <div class="label">
                                    <label for="input">Document Type<span style="color: Red;float: right;">*</span></label>
                                </div>
                                <div class="select">
                                    <asp:DropDownList ID="ddltype" runat="server" CssClass="medium">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1">Item price</asp:ListItem>
                                        <asp:ListItem>Stamp Sign</asp:ListItem>
                                        <asp:ListItem>Letter Head</asp:ListItem>
                                        <asp:ListItem>PAN No</asp:ListItem>
                                        <asp:ListItem>GST No</asp:ListItem>
                                        <asp:ListItem>Aadhar No</asp:ListItem>
                                        <asp:ListItem>Metal Scrap (SPCB / CPCB)</asp:ListItem>
                                        <asp:ListItem>Waste Paper(SPCB / CPCB)</asp:ListItem>
                                        <asp:ListItem>Cut Tyres (MOEF & DGFT License )</asp:ListItem>
                                        <asp:ListItem>Petroleum Products (MOEF/Actual User)</asp:ListItem>
                                        <asp:ListItem>Plastic Scrap (MOEF & Special Import License)</asp:ListItem>
                                        <asp:ListItem>E- Waste (MOEF)/ CPCB, SPCB</asp:ListItem>
                                        <asp:ListItem>MOEF (Glass)</asp:ListItem>
                                        <asp:ListItem>MOEF (Lead)</asp:ListItem>
                                        <asp:ListItem>MOEF (Zinc)</asp:ListItem>
                                        <asp:ListItem>Marble (DGFT License)</asp:ListItem>
                                        <asp:ListItem>Liquor</asp:ListItem>
                                        <asp:ListItem>Used Clothes (DGFT/ Actual User)</asp:ListItem>
                                        <asp:ListItem>Petroleum and Explosives Safety Organisation</asp:ListItem>
                                        <asp:ListItem>Pesticides (Central Insecticide Board)</asp:ListItem>
                                        <asp:ListItem>Old Generator</asp:ListItem>
                                        <asp:ListItem>Petroleum Products (SPCB)</asp:ListItem>
                                        <asp:ListItem>Chemical</asp:ListItem>
                                        <asp:ListItem>Food Items</asp:ListItem>
                                        <asp:ListItem>Miscellenous 1</asp:ListItem>
                                        <asp:ListItem>Miscellenous - 2</asp:ListItem>
                                        <asp:ListItem>SPCB (Lead)</asp:ListItem>
                                        <asp:ListItem>SPCB (Zinc)</asp:ListItem>
                                        <asp:ListItem>Actual User (Tyrecord Fabrics)</asp:ListItem>
                                        <asp:ListItem>Plastic Scrap (SPCB / CPCB)</asp:ListItem>
                                        <asp:ListItem>Plastic Scrap Recycler (SPCB / CPCB)</asp:ListItem>
                                        <asp:ListItem>E- Waste (CPCB, SPCB)</asp:ListItem>
                                        <asp:ListItem>Wireless Planning & Coordination</asp:ListItem>
                                        <asp:ListItem>Batteries - SPCB/ CPCB</asp:ListItem>
                                        <asp:ListItem>All</asp:ListItem>
                                        <asp:ListItem>SPCB/Decontamination</asp:ListItem>
                                        <asp:ListItem>FSSAI Registration Certificate</asp:ListItem>
                                        <asp:ListItem>Required Document1</asp:ListItem>
                                        <asp:ListItem>Required Document 2</asp:ListItem>
                                        <asp:ListItem>Required Document 3</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddltype" InitialValue="Select" ForeColor="Red" ValidationGroup="ABC" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field">
                                <div class="label">
                                    <label for="input-large">Upload File<span style="color: Red; float: right;">*</span></label>
                                </div>
                                <asp:Label ID="lblid" runat="server" Style="margin-left: 100px;" Visible="false">0</asp:Label>
                                <div class="input portal-upload">
                                    <asp:FileUpload ID="flAddress" runat="server" accept=".pdf,.jpg,.jpeg,.png,.gif" />
                                    <asp:LinkButton ID="uploaddoc1" UseSubmitBehavior="true" CssClass="portal-upload-action" runat="server" Text="Upload" OnClick="uploaddoc1_Click" ValidationGroup="ABC"></asp:LinkButton>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator32" runat="server" ValidationGroup="ABC" ErrorMessage="Field is Empty" ControlToValidate="flAddress" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="table">
                                <asp:GridView ID="gvData" runat="server" AutoGenerateColumns="false" OnRowCommand="gvData_RowCommand">
                                    <Columns>
                                        <asp:ButtonField HeaderText="Remove" CommandName="Select" Visible="false" Text="Remove" />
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
                        </div>
                    </div>
                </form>



            </div>



        </asp:View>
        <asp:View ID="Tab2" runat="server">
        </asp:View>



    </asp:MultiView>
</asp:Content>

