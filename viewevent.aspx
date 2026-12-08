<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="viewevent.aspx.cs" Inherits="viewevent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="box">
        <div class="title" id="tabs">
            <h5>View Lot</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field">
                    <div class="label">
                        <label for="input">
                            Action:</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lblauction" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>
                </div>
                <div class="field">
                    <div class="label label-textarea">
                        <label for="textarea">
                            Description:</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lbldescription" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input">
                            On Date:</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lbldate" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>
                    <%-- <div class="input"  style="position: relative; float: left; margin-left: 33px; top: -17px;">
                        <asp:Label ID="lbltime" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>--%>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input">
                            Start Time:</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lblstrttime" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>
                    <%-- <div class="input"  style="position: relative; float: left; margin-left: 33px; top: -17px;">
                        <asp:Label ID="lbltime" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>--%>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input">
                            On Behalf Of</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lblbehalf" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input">
                            AT:</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lblat" runat="server" Font-Bold="True" ForeColor="Black">globaleauction.com</asp:Label>
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input">
                            Inspection Date</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lblinspectiondate" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>
                </div>
                <div class="field">
                    <div class="label">
                        <label for="input">
                            Address</label>
                    </div>
                    <div class="input">
                        <asp:Label ID="lbladdress" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>
                </div>
                <%--<div class="field">
                    <div class="label">
                        <label for="input-valid">terms:</label>
                    </div>
                    <div class="input">
                       <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="Black" />
                    </div>
                </div>--%>
                <div class="field ">
                    <div class="label">
                        <label for="input">Documents:</label>
                    </div>
                    <div class="input">
                        <asp:Repeater ID="rptdocument" runat="server" Visible="false">
                            <HeaderTemplate>
                                <ol type="1">
                            </HeaderTemplate>
                            <ItemTemplate>
                                <li><a href='<%#Eval("Link") %>'>
                                    <%#Eval("NameOfDocument") %></a></li>
                                <%--<asp:LinkButton runat="server" ID="lnkdocument" CommandArgument='<%#Eval("Link") %>' Text='<%# Bind("NameOfDocument") %>'  CommandName="download"></asp:LinkButton>--%>
                                </li>
                            </ItemTemplate>
                            <FooterTemplate>
                                </ol>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>

                </div>
                <div class="buttons">
                    <asp:Button ID="showdoc" UseSubmitBehavior="true" runat="server" Text="Show" type="submit"
                        OnClick="document_Click" ValidationGroup="ABC" />
                </div>
                <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
            </div>
        </div>
    </div>
    <div id="mask" runat="server" style="display: none; position: absolute; height: 100%; top: 0; left: 0; width: 100%; background-color: rgba(0,0,0,0.5)">

        <div class="box" style="border: 2px solid #336699; width: 50%; margin: auto; margin-top: 100px;">
            <div class="title">
                <h5>
                    <strong>1.</strong> <b>Information</b></h5>
            </div>
            <div class="form">
                <div class="fields">
                    <div class="field">
                        <div class="lable">
                            <label for="input">
                                Name:</label>
                        </div>
                        <div class="input">
                            <input type="text" id="txtName" runat="server" class="medium" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtName"
                                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="field">
                        <div class="lable">
                            <label for="input">
                                Email_Id:</label>
                        </div>
                        <div class="input">
                            <input type="text" id="txtEmail" runat="server" class="medium" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtEmail"
                                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red"
                                ErrorMessage="Please Insert a Valid Email-ID" ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$"
                                ControlToValidate="txtEmail"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="field">
                        <div class="lable">
                            <label for="input">
                                Phone Number:</label>
                        </div>
                        <div class="input">
                            <input type="text" id="txtNumber" runat="server" class="medium" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtNumber"
                                ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red"
                                ErrorMessage="Please Insert a Valid Phone No." ValidationExpression="^(?:\+?[0-9]{1,3}[-. ]?)?\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$"
                                ControlToValidate="txtNumber"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="buttons">
                        <asp:Button ID="btnsubmit" UseSubmitBehavior="true" runat="server" Text="Save" type="submit"
                            OnClick="btnsubmit_Click" ValidationGroup="submit" />
                        <asp:Button ID="Button1" UseSubmitBehavior="true" runat="server" Text="Close"
                            OnClick="Button1_Click" ValidationGroup="can" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        settab1();
        function settab1() {
            tab1.style.display = "block";
            tab2.style.display = "none";
        }
        function settab2() {
            tab1.style.display = "none";
            tab2.style.display = "block";
        }
    </script>
</asp:Content>
