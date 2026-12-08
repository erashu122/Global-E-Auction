<%@ Page Language="C#" MasterPageFile="~/AdminPage.master" AutoEventWireup="true" CodeFile="intimationletter.aspx.cs" Inherits="intimationletter" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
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
            <h5>Send Sale Intimation Letter</h5>
        </div>
        <div class="form">
            <div class="fields">
                <div class="field row">
                    <div class="label col-md-2">
                        <label>Select Event</label></div>
                    <div class="select col-md-4">
                        <input type="hidden" id="email" runat="server" />
                        <asp:DropDownList ID="ddlevent" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlevent_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate="ddlevent" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                    </div>
                    <div class="select col-md-4" style="margin-left: 0px;">
                        <asp:DropDownList ID="ddsubecent" runat="server"></asp:DropDownList>

                    </div>

                    </div>
                    <div class="field row">
                        
                        <div class="input col-md-4" style="margin-left: 0px;">
                            <input id="ccmail" class="medium" placeholder="Input cc mail" type="text" runat="server" />
                        </div>
                        <div class="col-md-2">
                            <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Load" OnClick="Button2_Click" />
                        </div>
                    </div>
                    <div class="field row">
                        <div class="label label-textarea col-md-2">
                            <label for="textarea">Message</label>
                        </div>
                        <div class="textarea textarea-editor col-md-10">
                            <asp:TextBox ID="txtmessage" runat="server" TextMode="MultiLine" cols="50" Rows="8" CssClass="editor" MaxLength="1000"></asp:TextBox>
                            <ajaxToolkit:HtmlEditorExtender ID="HtmlEditorExtender1" ClientIDMode="Static" DisplayPreviewTab="true" DisplaySourceTab="true" runat="server" EnableSanitization="false" TargetControlID="txtmessage">
                            </ajaxToolkit:HtmlEditorExtender>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtmessage" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                            <%--<asp:TextBox ID="txtmessage" runat="server" TextMode="MultiLine" cols="5" rows="5" CssClass="editor"></asp:TextBox>--%>
                        </div>
                    </div>
                    <div class="field row">

                        <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary" Style="display: inline-block; width: auto; padding: 6px 12px;" ValidationGroup="submit" UseSubmitBehavior="true" Text="Send Order" OnClick="Button1_Click" />
                    </div>
                </div>
                <div>
                </div>

            </div>
        </div>
</asp:Content>




