<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/AdminPage.master" CodeFile="viewsddetails.aspx.cs" Inherits="viewsddetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        /*.input, .select, .textarea, buttons {
            margin-left: 125px !important;
        }*/
        div.form div.fields div.field {
            height: auto;
        }

            div.form div.fields div.field div.label {
                left: unset;
            }
    </style>
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="box">
        <div class="title">
            <h5>SD Details</h5>
                                <ul class="links">
    <li><a href="index-invi.aspx" target="_self">Back</a></li>
</ul>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Event</label>
                    </div>
                    <div class="select col-md-3">
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="select col-md-4">
                        <asp:DropDownList ID="ddsubecent" runat="server"></asp:DropDownList>
                    </div>
                </div>
                <div class="field">

                    <div class="select col-md-3">
                        <asp:Button ID="btnfind" runat="server" class="btn-Primary" Text="Find" OnClientClick="return emailvalid()" OnClick="btnfind_Click" />
                    </div>
                </div>
            </div>


            <asp:HiddenField ID="HiddenField2" runat="server" />


            <div class="fields">
                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                    <Columns>

                        <asp:BoundField HeaderText="ID" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />

                        <asp:BoundField HeaderText="Event No" DataField="EventNo" />
                        <asp:BoundField HeaderText="Event" DataField="EventName" />
                        <asp:BoundField HeaderText="Item Name" DataField="subeventname" />
                        <asp:BoundField HeaderText="Party Name" DataField="username" />
                        <asp:BoundField HeaderText="Amount" DataField="amount" />
                        <asp:BoundField HeaderText="Transaction Id" DataField="transactionid" />
                        <asp:BoundField HeaderText="Transaction Date" DataField="date" />
                        <asp:BoundField HeaderText="Type" DataField="type" />
                        <asp:BoundField HeaderText="Acc Holder Name" DataField="name" />
                        <asp:BoundField HeaderText="Bank Name" DataField="bankname" />
                        <asp:BoundField HeaderText="Status" DataField="status" />

                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <img src='<%#  Eval("image") %>' width="50" height="50" />
                            </ItemTemplate>
                        </asp:TemplateField>


                    </Columns>
                    <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                </asp:GridView>
            </div>
        </div>
    </div>

   
  
  

  
  

</asp:Content>

