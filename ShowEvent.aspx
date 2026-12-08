<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="ShowEvent.aspx.cs" Inherits="ShowEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row-fluid">
        <div class="span12">
            <div class="box box-bordered box-color">
                <div class="box-title">
                    <h3><i class="icon-th-list">manage</i>Store List</h3>
                </div>
                <div class="box-content">
                    <div class="form-horizontal">
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-datatable"
                            OnRowCommand="GridView1_RowCommand" OnRowDeleting="GridView1_RowDeleting">
                            <Columns>
                                <asp:BoundField HeaderText="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" DataField="ID" />
                                <asp:BoundField HeaderText="Upcoming Event" DataField="EventName" />
                                <asp:ImageField HeaderText="Image" DataImageUrlField="ImagePath" ItemStyle-Width="60px"></asp:ImageField>
                                <asp:BoundField HeaderText="Starts on" DataField="Start" />
                                <asp:BoundField HeaderText="Closes on" DataField="End" />
                                <asp:BoundField HeaderText="Start Value" DataField="StartValue" />
                                <asp:BoundField HeaderText="Minimum Increase" DataField="MinIncrement" />
                                <asp:CommandField HeaderText="" SelectText="Show Documents" ShowSelectButton="true" />
                                <asp:CommandField HeaderText="" EditText="Show Event" ShowEditButton="true" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

