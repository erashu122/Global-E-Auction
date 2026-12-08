<%@ Page Title="" Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="WriteUps.aspx.cs" ClientIDMode="Static" Inherits="WriteUps" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="box">
        <div class="title">
            <h5>Write Up's</h5>
            <ul class="links">
                <li>
                    <asp:LinkButton ID="lButToggle" runat="server" Text="New Write Ups" OnClick="lButToggle_Click"></asp:LinkButton></li>
            </ul>
        </div>

        <div class="form">
            <asp:MultiView ID="MV1" runat="server" ActiveViewIndex="1">
                <asp:View ID="View1" runat="server">
                    <div class="fields">
                        <div class="field row">
                            <div class="label col-md-2">
                                <label style="display:inline-flex">Title<span style="color: Red;">*</span></label></div>
                            <div class="input col-md-10">
                                <asp:TextBox ID="txtTitle" runat="server" placeholder="input title" CssClass="medium" MaxLength="100"></asp:TextBox>
                                <asp:RequiredFieldValidator ValidationGroup="country" ID="req1" runat="server" ControlToValidate="txtTitle" Display="Dynamic" ErrorMessage="Field cannot left Empty" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label style="display:inline-flex">Subtitle<span style="color: Red;">*</span></label></div>
                            <div class="input col-md-10">
                                <asp:TextBox ID="txtSubTitle" runat="server" placeholder="input Subtitle" CssClass="medium" MaxLength="100"></asp:TextBox>
                                <asp:RequiredFieldValidator ValidationGroup="country" ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtSubTitle" Display="Dynamic" ErrorMessage="Field cannot left Empty" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label style="display:inline-flex">Type<span style="color: Red;">*</span></label>
                            </div>
                            <div class="select col-md-10">
                                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="medium">
                                    <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="News" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Article" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Seminar/Conference" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ValidationGroup="country" ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlCategory" Display="Dynamic" InitialValue="0" ErrorMessage="Field cannot left Empty" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="field row">
                            <div class="label col-md-2">
                                <label>Author</label>
                            </div>
                            <div class="input col-md-10">
                                <asp:TextBox ID="txtAuthor" runat="server" placeholder="input Author" CssClass="medium" MaxLength="100"></asp:TextBox>
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label style="display:inline-flex">Date<span style="color: Red;">*</span></label>
                            </div>
                            <div class="input col-md-10">
                                <asp:TextBox ID="txtDate" runat="server" ReadOnly placeholder="input date" CssClass="date"></asp:TextBox>
                                <asp:RequiredFieldValidator ValidationGroup="country" ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtDate" Display="Dynamic" ErrorMessage="Field cannot left Empty" ForeColor="Red"></asp:RequiredFieldValidator>

                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label>Refrence Link</label>
                            </div>
                            <div class="input col-md-10">
                                <asp:TextBox ID="txtLink" runat="server" placeholder="input Refrence link" CssClass="medium" MaxLength="100"></asp:TextBox>
                            </div>
                        </div>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label style="display:inline-flex">Image / Video<span style="color: Red;">*</span></label>
                            </div>
                            <div class="select col-md-10">
                                <asp:DropDownList ID="ddlContentType" runat="server" CssClass="medium" AutoPostBack="true" OnSelectedIndexChanged="ddlContentType_SelectedIndexChanged">
                                    <asp:ListItem Text="Image" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Video" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <asp:Panel ID="pnlImage" runat="server">
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label style="display:inline-flex">Upload Image<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-10">
                                    <asp:FileUpload ID="FileUploadControl" placeholder="select image" runat="server" accept=".jpg,.jpeg,.png" />
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlVideo" runat="server" Visible="false">
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label style="display:inline-flex">Video Code<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-10">
                                    <label>https://www.youtube.com/embed/
                                        <asp:TextBox ID="txtVideoLink" runat="server"  CssClass="medium" PlaceHolder="Video Code"></asp:TextBox></label><br />
                                </div>
                            </div>
                        </asp:Panel>
                        <div class="field row">
                            <div class="label col-md-2">
                                <label>Description</label>
                            </div>
                            <div class="textarea textarea-editor col-md-10">
                                <asp:TextBox ID="txtDescription" runat="server" placeholder="input Description" Style="width: 97%; height: 200px;" MaxLength="500" CssClass="large editor" TextMode="MultiLine"></asp:TextBox>
                                <ajaxToolkit:HtmlEditorExtender ID="txtDescription_HtmlEditorExtender" runat="server" BehaviorID="txtDescription_HtmlEditorExtender" EnableSanitization="false" TargetControlID="txtDescription">
                                </ajaxToolkit:HtmlEditorExtender>
                            </div>
                        </div>
                        <div class="field row">
                            <div class="buttons col-md-10">
                                <asp:Label ID="lblid" runat="server" Visible="false" Text="0"></asp:Label>
                                <asp:Button ID="btnSave" ValidationGroup="country" runat="server" OnClientClick="return emailvalid();" OnClick="btnSave_Click" Text="Submit" UseSubmitBehavior="true" />
                            </div>
                        </div>
                    </div>
                </asp:View>
                <asp:View ID="View2" runat="server">
                    <div class="fields">
                        <div class="field row">
                            <div class="label col-md-2">
                                <label>Search</label></div>
                            <div class="input col-md-6">
                                <asp:TextBox ID="txtSearch" runat="server" CssClass="large" placeholder="input search by Title/Sub Title" MaxLength="200"></asp:TextBox></div>
                            <div class="button col-md-2">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" /></div>
                        </div>
                    </div>
                    <div class="table">
                        <asp:GridView ID="gvData" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvData_RowDataBound" OnRowCommand="gvData_RowCommand" AllowPaging="true" PageSize="15" PagerSettings-PageButtonCount="5" OnPageIndexChanging="gvDetails_PageIndexChanging">
                            <Columns>
                                <asp:ButtonField HeaderText="Edit" Text="<i class='fa fa-2x fa-edit'></i>" CommandName="Select" />
                                <asp:BoundField DataField="Type" HeaderText="Category" />
                                <asp:BoundField DataField="Title" HeaderText="Title" />
                                <asp:BoundField DataField="SubTitle" HeaderText="Sub Title" />
                                <asp:BoundField DataField="WriteUpDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                                <asp:BoundField DataField="Author" HeaderText="Author" />
                                <asp:BoundField DataField="ContentType" HeaderText="Content Type" />
                                <asp:BoundField DataField="RefLink" HeaderText="Refrence Link" />
                                <asp:BoundField DataField="ID" HeaderText="TaxName" HeaderStyle-CssClass="hide" ItemStyle-CssClass="hide" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Image ID="Image1" runat="server" Height="80px" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" Text="<i class='fa fa-2x fa-trash'></i>" CommandName="Remove" />
                                <asp:BoundField DataField="RefImages" HeaderStyle-CssClass="hide" ItemStyle-CssClass="hide" />
                            </Columns>
                            <PagerStyle BorderColor="White" BorderStyle="None" CssClass="pagination" />
                        </asp:GridView>
                    </div>
                </asp:View>
            </asp:MultiView>
        </div>
    </div>
    <script type="text/javascript" src="http://code.jquery.com/jquery-1.7.2.min.js"></script>
    <script type="text/javascript" src="http://code.jquery.com/ui/1.10.4/jquery-ui.js"></script>
    <script>
        function emailvalid() {
            var isValid = Page_ClientValidate('country');
            if (!isValid) {

                return false;

            }
            
        var dd = document.getElementById("<%=FileUploadControl.ClientID%>");
        var ddd = document.getElementById("<%=txtVideoLink.ClientID%>");
        var fix = document.getElementById("<%=ddlContentType.ClientID%>");
                if (fix.value == "1" && dd.value == "") {
                    alert("Please Input Image");
                    return false;
                }
                if (ddd.value == "") {
                    alert("Please Input Embded URL");
                    return false;
                }
            }
    </script>
</asp:Content>

