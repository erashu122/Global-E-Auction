<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="viewdocdownldr.aspx.cs" Inherits="viewdocdownldr" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <!-- box / title -->
        <div class="title">
            <h5>View Document Downloader</h5>
        </div>
        <!-- end box / title -->
        <div class="form">
            <div class="fields">
                <div class="field row field-first">
                    <div class="label col-md-2">
                        <label for="input">Event Name: </label>
                    </div>
                    <div class="select col-md-8">
                        <asp:DropDownList ID="ddlEvents" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlEvents_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
            </div>
            <div class="table">
            <asp:GridView ID="gvdocdwnldr" runat="server" AutoGenerateColumns="false"
                OnRowDataBound="gvdocdwnldr_RowDataBound">
                <Columns>
                    <asp:BoundField HeaderText="Name" ItemStyle-HorizontalAlign="Center" DataField="Name" />
                    <asp:BoundField HeaderText="Email ID" ItemStyle-HorizontalAlign="Center" DataField="EmailId" />
                    <asp:BoundField HeaderText="Phone Number" ItemStyle-HorizontalAlign="Center" DataField="PhoneNumber" />
                    <asp:BoundField HeaderText="Event Name" ItemStyle-HorizontalAlign="Center" DataField="EventName" />
                    <asp:BoundField HeaderText="Registered" ItemStyle-HorizontalAlign="Center" DataField="UserId" />
                    <asp:BoundField HeaderText="Source" ItemStyle-HorizontalAlign="Center" DataField="LoginType" />
                    <asp:BoundField HeaderText="Creation Date" ItemStyle-HorizontalAlign="Center" DataField="creationdate" />
                </Columns>
            </asp:GridView>
                </div>
            <div class="field" style="float: right;">
                <div class="label">
                    <label><i class="fa fa-print fa-2x"></i><span style="font-size: 14px;">Print Data : </span></label>

                    <asp:LinkButton ID="btnexcel" Visible="false"  runat="server" title="Print in Excel" OnClick="btnexcel_Click"><i class="fa fa-file-excel-o fa-2x" ></i></asp:LinkButton>
                    &nbsp;
                     <asp:LinkButton ID="btnpdf" runat="server" title="Print in Pdf" OnClick="btnpdf_Click"><i class="fa fa-file-pdf-o fa-2x"></i></asp:LinkButton>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

