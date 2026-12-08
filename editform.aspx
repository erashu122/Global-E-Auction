<%@ Page Title="" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="editform.aspx.cs" Inherits="editform" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
        <asp:View ID="Tab1" runat="server">
            <style>
                div.form div.fields div.field div.label span {
                    display: contents;
                }
            </style>
            <script lang="javascript" type="text/javascript">
                function onlyNumbers(evt) {
                    var e = event || evt; // for trans-browser compatibility
                    var charCode = e.which || e.keyCode;
                    if (charCode > 31 && (charCode < 48 || charCode > 57))
                        return false;
                    return true;
                }
            </script>

            <div class="box" style="border: 2px solid #336699;">
                <!-- box / title -->
                <div class="title">
                    <h5>Edit Profile</h5>
                </div>
                <!-- end box / title -->
                <form action="#" method="post">
                    <div class="form">
                        <div class="fields">
                            <asp:Label ID="lblid" runat="server" Style="margin-left: 100px;" visible="false">0</asp:Label>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Organization Name:<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtOrganization" runat="server" class="medium" maxlength="100" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtOrganization" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">
                                        Type:<span style="color: Red;">*</span></label>
                                </div>
                                <div class="select col-md-8">
                                    <asp:DropDownList ID="ddltype" runat="server" CssClass="medium">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem>Buyer</asp:ListItem>
                                        <asp:ListItem>Seller</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Product You supply/Purchase:<span style="color: Red;">*</span></label>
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
                                <br />
                                <asp:CheckBoxList ID="ChkService" runat="server" RepeatLayout="UnorderedList" CssClass="list">
                                    <asp:ListItem Value="Angles/Channels">Angles/Channels</asp:ListItem>
                                    <asp:ListItem Value="Automobile">Automobile</asp:ListItem>
                                    <asp:ListItem Value="Bank acquired property / assets">Bank acquired property / assets</asp:ListItem>
                                    <asp:ListItem Value="Billets/Blooms">Billets/Blooms</asp:ListItem>
                                    <asp:ListItem Value="Coal Chemicals/By Products">Coal Chemicals/By Products</asp:ListItem>
                                    <asp:ListItem Value="Consumables">Consumables</asp:ListItem>
                                    <asp:ListItem Value="CR Coil">CR Coil</asp:ListItem>
                                    <asp:ListItem Value="CR Full Hard Material">CR Full Hard Material</asp:ListItem>
                                    <asp:ListItem Value="CR Sheet Cutting">CR Sheet Cutting</asp:ListItem>
                                    <asp:ListItem Value="CR Sheets">CR Sheets</asp:ListItem>
                                    <asp:ListItem Value="CR Side Trimming">CR Side Trimming</asp:ListItem>
                                    <asp:ListItem Value="Defactive Long Products">Defactive Long Products</asp:ListItem>
                                    <asp:ListItem Value="Defective Cold Rolled Products">Defective Cold Rolled Products</asp:ListItem>
                                    <asp:ListItem Value="Defective Hot Rolled Products">Defective Hot Rolled Products</asp:ListItem>
                                    <asp:ListItem Value="E-Waste items">E-Waste items</asp:ListItem>
                                    <asp:ListItem Value="Electrical Equipments">Electrical Equipments</asp:ListItem>
                                    <asp:ListItem Value="Electronics">Electronics</asp:ListItem>
                                    <asp:ListItem Value="Galvanized Products">Galvanized Products</asp:ListItem>
                                    <asp:ListItem Value="GC Sheets">GC Sheets</asp:ListItem>
                                    <asp:ListItem Value="GP Coil">GP Coil</asp:ListItem>
                                    <asp:ListItem Value="GP Sheets">GP Sheets</asp:ListItem>
                                    <asp:ListItem Value="HR Coil">HR Coil</asp:ListItem>
                                    <asp:ListItem Value="HR Coil Ends">HR Coil Ends</asp:ListItem>
                                    <asp:ListItem Value="HR Plate/Sheets">HR Plate/Sheets</asp:ListItem>
                                    <asp:ListItem Value="HR Side Trimming">HR Side Trimming</asp:ListItem>
                                    <asp:ListItem Value="HR Slab">HR Slab</asp:ListItem>
                                    <asp:ListItem Value="Idle Assests">Idle Assests</asp:ListItem>
                                    <asp:ListItem Value="Machinary and Equipment">Machinary and Equipment</asp:ListItem>
                                    <asp:ListItem Value="Merchant Bars">Merchant Bars</asp:ListItem>
                                    <asp:ListItem Value="Metals">Metals</asp:ListItem>
                                    <asp:ListItem Value="Misc items">Misc items</asp:ListItem>
                                    <asp:ListItem Value="Non Ferrous">Non Ferrous</asp:ListItem>
                                    <asp:ListItem Value="Non-Metals">Non-Metals</asp:ListItem>
                                    <asp:ListItem Value="Office Equipment and Furniture">Office Equipment and Furniture</asp:ListItem>
                                    <asp:ListItem Value="Old Machinary">Old Machinary</asp:ListItem>
                                    <asp:ListItem Value="Plant, Land and Building">Plant, Land and Building</asp:ListItem>
                                    <asp:ListItem Value="Plastic">Plastic</asp:ListItem>
                                    <asp:ListItem Value="Project Items">Project Items</asp:ListItem>
                                    <asp:ListItem Value="Rails">Rails</asp:ListItem>
                                    <asp:ListItem Value="Scrap">Scrap</asp:ListItem>
                                    <asp:ListItem Value="Services">Services</asp:ListItem>
                                    <asp:ListItem Value="Spares">Spares</asp:ListItem>
                                    <asp:ListItem Value="Steel">Steel</asp:ListItem>
                                    <asp:ListItem Value="Supply / purchase of items ">Supply / purchase of items </asp:ListItem>
                                    <asp:ListItem Value="Surplus/Non Moving Items">Surplus/Non Moving Items</asp:ListItem>
                                    <asp:ListItem Value="TMT">TMT</asp:ListItem>
                                    <asp:ListItem Value="Tubes/Pipes">Tubes/Pipes</asp:ListItem>
                                    <asp:ListItem Value="Unclaimed Cargo">Unclaimed Cargo</asp:ListItem>
                                    <asp:ListItem Value="Others"><b>Others</b></asp:ListItem>
                                </asp:CheckBoxList>

                            </div>
                            <br />
                            <p>**If you supply/purchase material other than the above category then please mention your product on following text area separated with comma.</p>

                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">
                                        Category:</label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtcategory" placeholder="input category" runat="server" class="medium" maxlength="100" />
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">
                                        Seller and/or Service Provider:</label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtProvider" runat="server" class="medium" maxlength="100" />
                                </div>
                            </div>
                            <h5 style="border-bottom: 2px solid #336699; color: #336699; padding: 0px; margin-left: 0px; font-size: 18px;">Personal Details</h5>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">First Name:<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtFirstName" runat="server" class="medium" maxlength="100" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtFirstName" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Last Name:<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtLastName" runat="server" class="medium" maxlength="100" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtLastName" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Designation:<span style="color: Red;">*</span> </label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtDesignation" runat="server" class="medium" maxlength="100" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtDesignation" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field  row">
                                <div class="label col-md-2">
                                    <label for="input">Cell Number:<span style="color: Red;">*</span> </label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtCellNumber" runat="server" class="medium" maxlength="100" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtCellNumber" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ErrorMessage="Please Insert a Valid Phone No." ValidationExpression="^(?:\+?[0-9]{1,3}[-. ]?)?\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$" ControlToValidate="txtCellNumber" ValidationGroup="submit"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Landline Number: </label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtLandline" runat="server" class="medium" maxlength="100" />
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ErrorMessage="Please Insert a Valid Phone No." ValidationExpression="^(?:\+?[0-9]{1,3}[-. ]?)?\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$" ControlToValidate="txtLandline" ValidationGroup="submit"></asp:RegularExpressionValidator>

                                </div>
                            </div>
                            <div class="field row   ">
                                <div class="label col-md-2">
                                    <label for="input">Fax Number:</label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtFax" runat="server" class="medium" maxlength="100" />

                                </div>
                            </div>
                            <div class="field row   ">
                                <div class="label col-md-2">
                                    <label for="input">Email ID:<span style="color: Red;">*</span> </label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtEmail" runat="server" class="medium" maxlength="100" />
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate="txtEmail" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                             
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ErrorMessage="Please Insert a Valid Email-ID" ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$" ControlToValidate="txtEmail" ValidationGroup="submit"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <h5 style="border-bottom: 2px solid #336699; color: #336699; padding: 0px; margin-left: 0px; font-size: 18px;">Address Details</h5>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Address Line 1:<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtAddLine1" runat="server" class="medium" maxlength="100" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtAddLine1" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Address Line 2:<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtAddLine2" runat="server" class="medium" maxlength="100" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtAddLine2" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">City<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtCity" runat="server" class="medium" maxlength="50" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtCity" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="lable col-md-2">
                                    <label for="input">Country<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                        <asp:DropDownList ID="txtCountry" runat="server" OnSelectedIndexChanged="txtCountry_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                                    </asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" InitialValue="0" ControlToValidate="txtCountry" Display="Dynamic"
                                        ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">State<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtState" runat="server" class="medium" value="India" maxlength="50" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtState"  ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Pin<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <input type="text" id="txtPin" runat="server" class="medium" maxlength="10" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="txtPin" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" ErrorMessage="Please Insert a Valid Pincode." ValidationExpression="^\d{6}$" ControlToValidate="txtPin" ValidationGroup="submit"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                             <div class="field row">
     <div class="label col-md-2">
         <label for="input">PAN No</label>
     </div>
     <div class="input col-md-8">
         <input type="text" id="txtpan" runat="server" class="medium" pattern="^[A-Z]{5}[0-9]{4}[A-Z]$" title="Please input correct PAN No" maxlength="50" />
         </div>
 </div> <div class="field row">
     <div class="label col-md-2">
         <label for="input">GST</label>
     </div>
     <div class="input col-md-8">
         <input type="text" id="txtgst" runat="server" class="medium" pattern="^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$" title="Input Valid GST No"  maxlength="50" />
         </div>
 </div>
                             <div class="field row">
                                <div class="label col-md-2">
                                    <label for="input">Currency<span style="color: Red;">*</span></label>
                                </div>
                                <div class="input col-md-8">
                                    <asp:DropDownList ID="DropDownList1" runat="server" class="medium" AutoPostBack="true">
                                        
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="DropDownList1" InitialValue="0" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                                    
                                </div>
                            </div>
                            <div class="buttons">
                                <asp:Button ID="btnsubmit" UseSubmitBehavior="true" runat="server" Text="Save" type="submit" OnClick="btnsubmit_Click" ValidationGroup="submit" />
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



