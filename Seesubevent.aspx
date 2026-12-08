<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="Seesubevent.aspx.cs" Inherits="Seesubevent" %>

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

        #content div.box h1, #content div.box h2, #content div.box h3, #content div.box h4, #content div.box h5, #content div.box h6 {
            margin-top: -10px !important;
        }
    </style>
</asp:Content>





<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="box">
        <div class="title" id="tabs">
            <h5>View Sub-Events</h5>
        </div>

        <div class="form row">
            <div class="fields col-md-12">
                <div class="field row">
                    <div class="label col-md-2">
                        <label for="input-medium">Event Type:</label>
                    </div>
                    <div class="select col-md-8">
                        <asp:DropDownList ID="ddlEvent" runat="server" CssClass="medium" AutoPostBack="true"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="ddlEvent" ValidationGroup="ddlev" InitialValue="0" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>


                    <div class="col-md-2 buttons">
                        <asp:Button ID="btnSubmit" runat="server" UseSubmitBehavior="true" ValidationGroup="ddlev" Text="Search" OnClick="btnSubmit_Click" />

                    </div>
                </div>
            </div>

            <div class="top_wrapper   no-transparent" runat="server" id="showdt" visible="false">


                <div class="wpb_row animate_onoffset  vc_row-fluid  animate_onoffset row-dynamic-el section-style" style="margin-top: 20px;">
                    <div class="container  dark">
                        <div class="section_clear">
                            <div class="vc_col-sm-12 wpb_column column_container" style="border: 1px solid #1AA7D2; padding: 0px; margin-bottom: 25px;" data-animation="" data-delay="0">
                                <div class="wpb_wrapper">
                                    <h5 style="background: #009dcd; border: none; color: #fff; padding-top: 10px; padding-left: 15px; padding-bottom: 10px; font-size: 14px;">Details for
                                        <asp:Label ID="lblType" runat="server"></asp:Label></h5>
                                    <div class="form" style="padding: 10px; overflow: auto;">
                                        <h2 style="width: 100%; border-bottom: 1px solid black; padding-bottom: 5px; margin-bottom: 10px;">
                                            <asp:Label ID="lblauction" runat="server" /></h2>
                                        <div id="lbldescription" runat="server" style="padding: 5px; background-color: #f0f0f0; overflow: auto; margin-bottom: 10px; color: black;"></div>
                                        <style>
                                            .leftdiv {
                                                width: 45%;
                                                float: left;
                                                margin-right: 2%;
                                                margin-bottom: 10px;
                                            }

                                            .rightdiv {
                                                width: 45%;
                                                float: right;
                                                margin-left: 2%;
                                                margin-bottom: 10px;
                                            }

                                            .lable {
                                                font-weight: bold;
                                                width: 30%;
                                                padding: 10px;
                                                float: left;
                                                background-color: #7a7a7a;
                                                color: #f6f6f6;
                                            }

                                            .input {
                                                width: 60%;
                                                padding: 10px;
                                                float: right;
                                                background-color: #f0f0f0;
                                            }

                                            @media only screen and (max-width: 600px) {
                                                .leftdiv, .rightdiv {
                                                    width: 100%;
                                                }
                                            }

                                            @media only screen and (max-width:480px) {
                                                .lable {
                                                    width: 25%;
                                                }

                                                .input {
                                                    width: 60%;
                                                }
                                            }
                                        </style>
                                        <div class="leftdiv">
                                            <div class="lable">Start Date:</div>
                                            <div class="input">
                                                <asp:Label ID="lbldate" runat="server" Font-Bold="True" ForeColor="Black" />
                                            </div>
                                        </div>
                                        <div class="rightdiv">
                                            <div class="lable">Start Time:</div>
                                            <div class="input">
                                                <asp:Label ID="lblstrttime" runat="server" Font-Bold="True" ForeColor="Black" />
                                            </div>
                                        </div>
                                        <div class="leftdiv">
                                            <div class="lable">End Date:</div>
                                            <div class="input">
                                                <asp:Label ID="lblEndDate" runat="server" Font-Bold="True" ForeColor="Black" />
                                            </div>
                                        </div>
                                        <div class="rightdiv">
                                            <div class="lable">End Time:</div>
                                            <div class="input">
                                                <asp:Label ID="lblEndTime" runat="server" Font-Bold="True" ForeColor="Black" />
                                            </div>
                                        </div>
                                        <div class="leftdiv">
                                            <div class="lable">On Behalf Of</div>
                                            <div class="input">
                                                <asp:Label ID="lblbehalf" runat="server" Font-Bold="True" ForeColor="Black" />
                                            </div>
                                        </div>
                                        <div class="rightdiv">
                                            <div class="lable">AT:</div>
                                            <div class="input">
                                                <asp:Label ID="lblat" runat="server" Font-Bold="True" ForeColor="Black">globaleauction.com</asp:Label>
                                            </div>
                                        </div>
                                        <div class="leftdiv">
                                            <div class="lable">
                                                <asp:Label ID="lblinspection" runat="Server" for="input"> Inspection Date</asp:Label>
                                            </div>
                                            <div class="input">
                                                <asp:Label ID="lblinspectiondate" runat="server" Font-Bold="True" ForeColor="Black" />
                                            </div>
                                        </div>
                                        <div class="rightdiv">
                                            <div class="lable">Address</div>
                                            <div class="input">
                                                <asp:Label ID="lbladdress" runat="server" Font-Bold="True" ForeColor="Black" />
                                            </div>
                                        </div>
                                        <style>
                                            #gvSubEvent th {
                                                background: #7a7a7a;
                                                color: #f0f0f0;
                                            }

                                            #gvSubEvent td {
                                                color: #000;
                                                background: #f0f0f0;
                                            }
                                        </style>
                                    </div>
                                    <div class="form" style="padding: 10px; overflow: auto;">
                                        <asp:GridView ID="gvSubEvent" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvSubEvent_RowDataBound" Style="overflow: visible">
                                            <Columns>
                                                <asp:BoundField HeaderText="Min. Increment" DataField="ID" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                                <asp:BoundField HeaderText="#" />
                                                <asp:TemplateField HeaderText="Sub Lot">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkDetails" runat="server" Text='<%# Eval("subEventName") %>' OnClick="lnkDetails_Click"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Sub Lot Details" DataField="Specifications" />
                                                <asp:BoundField HeaderText="Starts on" DataField="start" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                                <asp:BoundField HeaderText="Ends on" DataField="end" DataFormatString="{0:MMM dd, yyyy hh:mm tt}" />
                                                <asp:BoundField HeaderText="Starts Value" DataField="StartValue" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                                <asp:BoundField HeaderText="Min. Increment" DataField="Increment" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide" />
                                                <asp:TemplateField HeaderText="Pictures" ItemStyle-Width="300px">
                                                    <ItemTemplate>
                                                        <div class="owl-carousel" runat="server" id="imgCar" style="width: 250px; margin: auto;"></div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>

                                        <div class="leftdiv">
                                            <div class="lable">Documents:</div>
                                            <asp:Repeater ID="rptdocument" runat="server">
                                                <HeaderTemplate>
                                                    <ol type="1">
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <li><a href='<%#Eval("Link") %>' download><%#Eval("NameOfDocument") %></a></li>
                                                </ItemTemplate>
                                                <FooterTemplate></ol></FooterTemplate>
                                            </asp:Repeater>

                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>


            </div>
        </div>

    </div>
    <div id="imgmodal" class="modal " data-backdrop="static" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
               
                <div class="modal-body">
                    <div id="zomImg">
                        <span style="float: right; top: -20px; right: -20px; color: black; font-size: 40px;" onclick="hidethis();">&times;</span>
                        <center>
                            <img id="imgZoom" height="400" width="400" onclick="hidethis();" /></center>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div id="showsubevent" class="modal " data-backdrop="static" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" OnClick="hidemodal();">&times;</button>
                </div>
                <div class="modal-body">
                    <div class="wpb_wrapper">
                        <h5 style="background: #009dcd; border: none; color: #fff; padding-top: 5px; padding-left: 15px; padding-bottom: 5px; font-size: 14px;">Sub Lot Details</h5>
                        <div class="form" style="padding: 10px;">
                            <h2 style="width: 100%; border-bottom: 1px solid black; padding-bottom: 5px; margin-bottom: 10px;">
                                <asp:Label ID="lblsubauction" runat="server" /></h2>

                            <style>
                                .leftdiv {
                                    width: 45%;
                                    float: left;
                                    margin-right: 2%;
                                    margin-bottom: 10px;
                                }

                                .rightdiv {
                                    width: 45%;
                                    float: right;
                                    margin-left: 2%;
                                    margin-bottom: 10px;
                                }

                                .lable {
                                    font-weight: bold;
                                    width: 30%;
                                    padding: 10px;
                                    float: left;
                                    background-color: #7a7a7a;
                                    color: #f6f6f6;
                                }

                                .input {
                                    width: 60%;
                                    padding: 10px;
                                    float: right;
                                    background-color: #f0f0f0;
                                }

                                @media only screen and (max-width: 600px) {
                                    .leftdiv, .rightdiv {
                                        width: 100%;
                                    }
                                }

                                @media only screen and (max-width:480px) {
                                    .lable {
                                        width: 25%;
                                    }

                                    .input {
                                        width: 60%;
                                    }
                                }
                            </style>
                            <div id="Div1" runat="server" style="padding: 5px; background-color: #f0f0f0; margin-bottom: 10px; color: black;"></div>
                            <div style="width: 100%">
                                <div class="owl-carousel" runat="server" id="imgCar" style="margin: auto;"></div>
                            </div>
                            <div class='leftdiv'>
                                <div class="lable">
                                    <asp:Label ID="Label1" runat="Server" for="input"> Lot Serial:</asp:Label>
                                </div>
                                <div class="input">
                                    <asp:Label ID="Label2" runat="server" Font-Bold="True" ForeColor="Black" />
                                </div>
                            </div>

                            <div class='rightdiv'>
                                <div class='lable'>Rule:</div>
                                <div class="input">
                                    <asp:Label ID="lblRule" runat="server" Font-Bold="True" ForeColor="Black" />
                                </div>
                            </div>

                            <div class='leftdiv'>
                                <div class='lable'>Start Date:</div>
                                <div class="input">
                                    <asp:Label ID="Label3" runat="server" Font-Bold="True" ForeColor="Black" />
                                </div>
                            </div>
                            <div class='rightdiv'>
                                <div class='lable'>End Date:</div>
                                <div class="input">
                                    <asp:Label ID="Label4" runat="server" Font-Bold="True" ForeColor="Black" />
                                </div>
                            </div>

                            <div class='leftdiv'>
                                <div class='lable'>Start Value:</div>
                                <div class="input">
                                    <asp:Label ID="Label5" runat="server" Font-Bold="True" ForeColor="Black" />
                                </div>
                            </div>
                            <div class='rightdiv'>
                                <div class='lable'>Min. Increment:</div>
                                <div class="input">
                                    <asp:Label ID="Label6" runat="server" Font-Bold="True" ForeColor="Black"></asp:Label>
                                </div>
                            </div>
                            <div class='leftdiv'>
                                <div class='lable'>Details:</div>
                                <div class="input">
                                    <asp:Label ID="lblDetails" runat="server" Font-Bold="True" ForeColor="Black" />
                                </div>
                            </div>
                            <div class='rightdiv'>
                                <div class="lable">Location</div>
                                <div class="input">
                                    <asp:Label ID="Label7" runat="server" Font-Bold="True" ForeColor="Black" />
                                </div>
                            </div>
                            <div style="width: 100%; float: left;">ALL THE BIDS ARE TAKEN UNDER STC AND ARE SUBJECT TO APPROVAL OF THE COMPETENT AUTHRORITY</div>
                            <asp:Label ID="lblid" runat="server" Visible="false" Text="Label"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        function showmodal() {

            $('#showsubevent').modal('show');
        }
		function hidemodal() {
            $('#showsubevent').modal('hide');

        }
        function showthis(a) {
            $('#imgmodal').modal('show');
            imgZoom.src = a.src;
        }
        function hidethis(a) {
            $('#imgmodal').modal('hide');
        }
    </script>
</asp:Content>







