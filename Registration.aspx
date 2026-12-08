<%@ Page Title="" Language="C#" MasterPageFile="~/NewFrontPage.master" AutoEventWireup="true" Inherits="Registration" CodeFile="registration.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="resources/scripts/rollups/aes.js"></script>
    <script src="resources/scripts/rollups/sha1.js"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">Registration</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
                <div class="col-md-12 align-self-center order-1">
                    <ul class="breadcrumb breadcrumb-light d-block text-center" style="display: none;">
                        <li><a href="#">Home</a></li>
                        <li class="active">Registration</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    <style>
        .row {
            margin-bottom: 10px;
        }

        .card {
            margin-bottom: 20px;
        }

        ul.list1 > li {
            float: left;
            width: 300px;
        }
    </style>
    <div class="container py-4">
        <div class="row">
            <div class="col-md-12">
                <h3 style="padding: 10px 15px;" class="text-light bg-color-primary">Registration</h3>
                <p>
                    The Registration Form is to be filled by the authorized person of the interested organization.(The authorized person can be the sole proprietor,the partner in case
                    of a partnership firm and the director in case of private and public limited companies.The document pertaining to authorized person to be submitted)
                </p>
                 <asp:HiddenField ID="HiddenField2" runat="server" />
            </div>
        </div>
        <div class="card card-border card-border-top bg-color-light">
            <div class="card-body">
                <h4 class="card-title mb-1 text-4 font-weight-bold"><strong>1.</strong> <b>Information</b></h4>
                <br />
                <div class="row">
                    <div class="col-md-4">Organization/ Individual Name:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtOrganization" pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." maxlength="100" runat="server" class="form-control" placeholder="Input Organization Name" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ControlToValidate="txtOrganization" ValidationGroup="submit" ForeColor="Red" Display="Dynamic" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Type:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddltype" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem>Buyer</asp:ListItem>
                            <asp:ListItem>Seller</asp:ListItem>
                            <asp:ListItem>Service Provider</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="submit" ControlToValidate="ddltype" InitialValue="0" Display="Dynamic" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">PAN No. :</div>
                    <div class="col-md-8">
                        <input type="text" id="txtPAN" runat="server" pattern="^[A-Z]{5}[0-9]{4}[A-Z]$" title="Please input correct PAN No" class="form-control" placeholder="Input Pan No" maxlength="10" /></div>
                </div>
                <div class="row">
                    <div class="col-md-4">GST No. :</div>
                    <div class="col-md-8">
                        <input type="text" id="txtGST" pattern="^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$" title="Input Valid GST No" runat="server" placeholder="Input GST No" class="form-control" maxlength="20" /></div>
                </div>
            </div>
        </div>
        <div class="card card-border card-border-top bg-color-light">
            <div class="card-body">
                <h4 class="card-title mb-1 text-4 font-weight-bold"><strong>2.</strong> <b>Product You Supply / Purchase</b></h4>
                <div class="row">
                    <asp:CheckBoxList ID="CheckBoxList1" runat="server" RepeatLayout="UnorderedList" CssClass="list1" Style="list-style: none;">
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
                        <asp:ListItem Value="Defective Long Products">Defective Long Products</asp:ListItem>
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
                        <asp:ListItem Value="Machinery and Equipment">Machinery and Equipment</asp:ListItem>
                        <asp:ListItem Value="Merchant Bars">Merchant Bars</asp:ListItem>
                        <asp:ListItem Value="Metals">Metals</asp:ListItem>
                        <asp:ListItem Value="Misc items">Misc items</asp:ListItem>
                        <asp:ListItem Value="Non Ferrous">Non Ferrous</asp:ListItem>
                        <asp:ListItem Value="Non-Metals">Non-Metals</asp:ListItem>
                        <asp:ListItem Value="Office Equipment and Furniture">Office Equipment and Furniture</asp:ListItem>
                        <asp:ListItem Value="Old Machinary">Old Machinery</asp:ListItem>
                        <asp:ListItem Value="Plant, Land and Building">Plant, Land and Building</asp:ListItem>
                        <asp:ListItem Value="Plastic">Plastic</asp:ListItem>
                        <asp:ListItem Value="Project Items">Project Items</asp:ListItem>
                        <asp:ListItem Value="Rails">Rails</asp:ListItem>
                        <asp:ListItem Value="Scrap">Scrap</asp:ListItem>
                        <asp:ListItem Value="Services">Services</asp:ListItem>
                        <asp:ListItem Value="Spares">Spares</asp:ListItem>
                        <asp:ListItem Value="Steel">Steel</asp:ListItem>
                        <asp:ListItem Value="Supply / purchase of items ">Supply / purchase of items </asp:ListItem>
                        <asp:ListItem Value="Surplus / Non Moving Items">Surplus / Non Moving Items</asp:ListItem>
                        <asp:ListItem Value="TMT">TMT</asp:ListItem>
                        <asp:ListItem Value="Tubes / Pipes">Tubes / Pipes</asp:ListItem>
                        <asp:ListItem Value="Unclaimed Cargo">Unclaimed Cargo</asp:ListItem>
                        <asp:ListItem Value="Others">Others</asp:ListItem>
                    </asp:CheckBoxList>
                </div>
                <p>**If you supply/purchase material other than the above category then please mention your product on following text area separated with comma.</p>
                <div class="row">
                    <div class="col-md-4">Category:</div>
                    <div class="col-md-8">
                        <input type="text" id="txtcategory" runat="server" pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." placeholder="Input Category" class="form-control" maxlength="100" /></div>
                </div>
                <div class="row">
                    <div class="col-md-4">Seller and/or Service Provider:</div>
                    <div class="col-md-8">
                        <input type="text" id="txtprovider" runat="server" pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." placeholder="Input Provider Name" class="form-control" maxlength="100" /></div>
                </div>
                <div class="row">
                    <div class="col-md-4">Membership Type:</div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="ddlMembership" runat="server" OnSelectedIndexChanged="ddlMembership_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                            <asp:ListItem Value="1">Silver</asp:ListItem>
                            <asp:ListItem Value="2">Golden</asp:ListItem>
                            <asp:ListItem Value="3">Bronze</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="ddlMembership" ValidationGroup="Mem" ForeColor="Red" Display="Dynamic" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row ">
                    <div class="col-md-4">Paid Amount :</div>
                    <div class="col-md-8">
                        <input type="text" id="txtAmount" runat="server" class="form-control" disabled="disabled" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" Display="Dynamic" ControlToValidate="txtAmount" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
            </div>
        </div>
        <div class="card card-border card-border-top bg-color-light">
            <div class="card-body">
                <h4 class="card-title mb-1 text-4 font-weight-bold"><strong>3.</strong> <b>Primary Contact Details.</b></h4>
                <div class="row">
                    <div class="col-md-4">First Name:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtFirstName" runat="server" pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." placeholder="Input First Name" class="form-control" maxlength="50" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtFirstName" ValidationGroup="submit" ForeColor="Red" Display="Dynamic" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Last Name:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtLastName" runat="server" pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." class="form-control" maxlength="50" placeholder="Input Last Name" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtLastName" Display="Dynamic" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Designation:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtDesignation" runat="server" pattern="[A-Za-z0-9,& ]*" title="Only letters, numbers, commas, and & are allowed." class="form-control" placeholder="Input Designation" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtDesignation" Display="Dynamic" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Cell Number:<span style="color: Red;">*</span></div>
                    <div class="col-md-4">
                        <input type="text" id="txtCellNumber" runat="server" class="form-control" placeholder="Input Cell Number" maxlength="15" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate="txtCellNumber" Display="Dynamic"
                            ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"
                            ErrorMessage="Please Insert a Valid Phone No." ValidationExpression="^[1-9]{1}[0-9]{9}"
                            ControlToValidate="txtCellNumber"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row" style="display: none;">
                    <div class="lable">
                        <label for="input">
                            Landline Number:
                        </label>
                    </div>
                    <div class="input">
                        <input type="text" id="txtLandline" runat="server" class="form-control" placeholder="Input Landline Number" maxlength="15" />

                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Fax Number:</div>
                    <div class="col-md-8">
                        <input type="text" id="txtFax" runat="server" class="form-control" placeholder="Input Fax Number" maxlength="20" />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" Display="Dynamic"
                            ErrorMessage="Please Insert a Valid Fax No." ValidationExpression="^(?:\+?[0-9]{1,3}[-. ]?)?\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$"
                            ControlToValidate="txtFax"></asp:RegularExpressionValidator>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">Email ID:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtEmail" runat="server" class="form-control" placeholder="Input Email Address" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtEmail" ValidationGroup="submit" Display="Dynamic" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" Display="Dynamic"
                            ErrorMessage="Please Insert a Valid Email-ID" ValidationGroup="submit" ValidationExpression="^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$"
                            ControlToValidate="txtEmail"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Password:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="password" id="txtPassword" autocomplete="off" runat="server" maxlength="100" class="form-control" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate="txtPassword" Display="Dynamic"
                            ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtPassword" Display="Dynamic"
                            ControlToCompare="txtconfirmPwd" Operator="Equal" ErrorMessage="Password Should Be same" ForeColor="Red"></asp:CompareValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Confirm Password:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="password" id="txtconfirmPwd" runat="server" autocomplete="off" maxlength="100" class="form-control" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ControlToValidate="txtconfirmPwd" Display="Dynamic"
                            ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>

                        <asp:CompareValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtPassword" Display="Dynamic"
                            ControlToCompare="txtconfirmPwd" Operator="Equal" ErrorMessage="Password Should Be same" ForeColor="#CC0000"></asp:CompareValidator>
                    </div>
                </div>
            </div>
        </div>
        <div class="card card-border card-border-top bg-color-light">
            <div class="card-body">
                <h4 class="card-title mb-1 text-4 font-weight-bold"><strong>4.</strong> <b>Contact Details</b></h4>
                <div class="row">
                    <div class="col-md-4">Address Line 1:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtAddLine1" runat="server" class="form-control" placeholder="Input Address line 1" maxlength="200" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtAddLine1" Display="Dynamic"
                            ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Address Line 2:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtAddLine2" runat="server" class="form-control" placeholder="Input Address Line 2" maxlength="200" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtAddLine2"
                            ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">City:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtCity" runat="server" class="form-control" pattern="^[A-Za-zÀ-ÿ0-9\s.'-]{1,100}$" title="input valid city" placeholder="Input City" maxlength="100" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtCity" Display="Dynamic"
                            ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">State:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtState" runat="server" class="form-control" pattern="^[A-Za-z]+(?: +[A-Za-z]+)*$" title="input valid State" placeholder="Input State" maxlength="100" />


                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtState" Display="Dynamic"
                            ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Country:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="txtCountry" runat="server" OnSelectedIndexChanged="txtCountry_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control">
                        </asp:DropDownList>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" InitialValue="0" ControlToValidate="txtCountry" Display="Dynamic"
                            ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Currency:</div>
                    <div class="col-md-8">
                        <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" AutoPostBack="true">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">Pin:<span style="color: Red;">*</span></div>
                    <div class="col-md-8">
                        <input type="text" id="txtPin" runat="server" class="form-control" pattern="[1-9][0-9]{5}" title="input valid pincode" placeholder="Input Pin Code" maxlength="10" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" Display="Dynamic" ControlToValidate="txtPin" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <div class="row" >
                    <div class="col-md-4"></div>
                    <div class="col-md-8">
                        <asp:Image ID="imgCaptcha" ImageUrl="captcha.ashx" runat="server"  />
                    </div>
                </div>
                <div class="row" >
                    <div class="col-md-4">Enter Captcha Here:<span style="color: Red;">*</span></div>
                    <div class="col-md-6">
                        <input type="text" id="txtCaptcha" runat="server" class="form-control"  placeholder="Input Captcha" maxlength="20" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ControlToValidate="txtCaptcha" Display="Dynamic" ValidationGroup="submit" ForeColor="Red" ErrorMessage="Field Required"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-2">
                        <asp:LinkButton ID="btnrefresh" runat="server" Text="Refresh" Style="margin: 0px 5px; padding: 6px 9px; background: #1AA7D2; position: absolute; color: White; font-size: initial;" OnClick="btnrefresh_Click"></asp:LinkButton>
                        <asp:Label ID="Label1" runat="server" Style="margin-left: 50px;">&nbsp;</asp:Label>
                    </div>
                </div>
            </div>
        </div>
        <h5 style="padding: 10px 15px;" class="text-light bg-color-secondary">Agreed as below:</h5>
        <div class="row">
            <div class="col-md-12">
                <h6 style="padding: 10px 15px;" class="text-light bg-color-tertiary">Declaration:<span style="color: Red;">*</span></h6>
            </div>
            <style>
                #txtdeclaration h5 {
                    margin-bottom: 0px;
                    margin-top: 10px;
                }
            </style>
            <div class="col-md-12">
                <div class="textarea">
                    <div style="width: 100%; padding: 10px; height: 300px; border: 1px solid black; overflow: auto;" id="txtdeclaration">
                        &quot;Welcome to <a href="#">globaleauction.com</a> website. The auctions and related services in the website are provided by Global E-Auction. Global E-Auction is an e-Auctions service provider facilitating the conduct of online e-Auctions for the seller/buyer. The website is an online auction platform, a marketplace/venue on the online space for sellers/buyers to conduct sale/purchase of Industrial Goods &amp; services and for bidders for buying and selling these goods &amp; services. Global E-Auction is considered as a third party not particularly interested in the item/s being sold / bought on behalf of the seller/buyer. Global e-Auction is the service providers for the Buyer/Seller and Bidders.&quot;
                        <br />
                        <br />
                        <h3>GENERAL TERMS AND CONDITIONS</h3>
                        <h4>TERMINOLOGIES USED IN e-AUCTIONS</h4>
                        <h5>FORWARD AUCTION (FA)</h5>
                        Bidders bid the highest bid for purchasing the items from seller.
                        <h5>REVERSE AUCTION (RA)</h5>
                        Bidders bid the lowest bid in order to supply the items to the Buyer. 
                        <h5>AWARD OF THE AUCTION</h5>
                        In a single winner format, only one bidder (normally the bidder who quotes the highest price for Forward Auction &amp; the lowest price for Reverse Auction) is awarded all the units of the item being auctioned. The bidder, who quotes the highest price, is normally allotted the item in case of Forward Auction and lowest price, in case of the Reverse Auction.
                        <h5>CLIENT</h5>
                        Client is the individual/business entity who has contracted "Service Provider" to conduct such auction. In case of auction, the purpose would be the genuine intent to sell the selected item/s (Lot) to the bidders who desire to buy these items from the Client.
                        <h5>BIDDER</h5>
                        Bidder is the individual/business entity participating in the auction, intending to buy the item/s from the Client. To become a Bidder in the auction, a business entity has to secure client approval for participation and also provide written assent to the General Rules and Regulations
                        <h5>AUCTION ENGINE</h5>
                        Auction engine refers to the software that encapsulates the entire auction environment, processing logic and information flows. "Service provider" is the sole owner of the auction engine and retains exclusive rights over the utilization of the same. 
                        <h5>TIMINGS OF THE ONLINE BID</h5>
                        All the timings of the online bid shall be based on the time indicated by the server hosting the auction engine. It shall be the Endeavour of "service provider" to ensure that the server time reflects as closely as possible to the Indian standard time (IST) i.e. GMT + 0530 hrs. However, in event of any deviations between the server time and the Indian standard time, the functioning of the auction engine (launch, operation, and closure) would be guided by the server time. Bidders are advised to refresh both the windows of the auction module, check the exact server time (displayed in both the windows).
                        <h5>PREVIEW TIME</h5>
                        Preview time refers to the period of time that is provided prior to the commencement of bidding. This is to facilitate approved participants to view the auction details such as item specifications, bidding details and bidding rules. The purpose is also to familiarize participants with the functionality and screens of the auction mechanism. It is not mandatory for "service provider" to provide preview time.
                        <h5>START TIME</h5>
                        Start time refers to the time of commencement of the conduct of the online auction. It signals the commencement of the price discovery process through competitive bidding.
                        <h5>DURATION OF THE AUCTION</h5>
                        It refers to the length of time the price discovery process is allowed to continue by accepting bids from competing bidders. The duration of the auction would normally be for a pre-specified period of time. However, the bidding rules may state the conditions when the pre-specified duration may be curtailed/ extended. The conditions include
                        <br />
                        •  Curtailment of auction duration in the event of no bids for a specified period of time (inactivity time)
                        <br />
                        •  Automatic extension in the event of bids being entered towards the end of the scheduled duration to facilitate the other bidders to view and react to the bid.
                        <h5>AUTO EXTENSION OF THE AUCTION TIMING</h5>
                        In the event of bids in the last few minutes of the scheduled bid time, the bid timings are automatically extended for a specified period from each such bid. Such auto extension shall continue until no bids are placed for the specified period (engine remains inactive for the specified period). The inactivity time for auto extension purpose is normally x minutes. "Service provider" however retains the right to change the same. The inactivity time applicable for the particular online bid shall be visible to the bidders under the bidding rules module on the engine.
                        <h5>END OF THE AUCTION</h5>
                        End of the auction refers to the termination of the auction proceedings signaling an end to the price discovery process.
                        <h5>AUCTION REPORT</h5>
                        "Service Provider" would provide an Auction Report to the Client containing a summary of the auction proceedings and outcome. The Auction Report would constitute the official communication from "Service Provider" to the client about the outcome of the Auction within 48 hour from the time of completion of the e-Auction. 
                        <h5>DESCRIPTION OF SERVICE</h5>
                        It is understood and agreed that the Service may include advertisements, which are necessary for Global e-Auction in order to provide the Service unless explicitly stated otherwise, any new features that augment or enhance the current service shall be subject to the General Terms and Conditions. You are responsible for obtaining access to the Service and that access may involve third party fees (such as Internet service provider or airtime charges). You are responsible for those fees. In addition, you must provide and are responsible for all equipment necessary to access the Service. You must be at least 18 years of age to access and view.
                        <ol start="1">
                            <li>
                                <h5>Registration Obligations</h5>
                                In consideration of your use of the Service, you agree to (a) provide true, accurate, current and complete information about yourself as prompted by the Service's registration form (such information being the "Registration Data") and (b) maintain and promptly update the Registration Data to keep it true, accurate, current and complete. If you provide any information that is, inaccurate, not updated or incomplete, Global e-Auction has the right to suspend or terminate your account and refuse any and all current or future use of the Service (or any portion thereof). Global e-Auction is concerned about the safety and privacy of all its users.
                            </li>
                            <li>
                                <h5>Password and Security</h5>
                                After you complete your registration with Global e-Auction on the website, you will be allotted unique user identification (User ID) by Global e-Auction and you will be prompted to select/enter a password. The User is solely responsible for all use and for maintaining and protecting the confidentiality of its User ID and password. 
                            </li>
                            <li>
                                <h5>Terms of Agreement</h5>
                                This Agreement shall continue to be in full force and effect for so long as you are using the website and its services. Global e-Auction provides the online auction platform wherein the users can sell, purchase, bid and buy, or bid and sell the assets listed on the website pursuant to the terms and conditions set forth below.
                            </li>
                            <li>
                                <h5>Terms and conditions for the Bidder</h5>
                                Participation and bidding in the auctions on the website shall be treated as conclusive evidence of the fact that the Bidder has inspected the assets and the related documents pertaining to the auction, and is satisfied in all respects regarding the quality, quantity, condition of the assets, taxes and duties, and other extraneous factors and the Principle of Caveat Emptor (let the Bidder beware) will apply. It shall also imply that the Bidder has carefully gone through the terms and conditions, including amendments, if any, prevailing at the time of the auction. No objections or complaints will be entertained once the bid is placed. All assets sold/bought on the website are on “AS IS - WHERE IS BASIS” and “NO COMPLAINT BASIS”. Global e-Auction does not give warranty or guarantee of the quality, quantity, measurement, condition, and chemical composition of the assets and about its “End Use” or fitness for a particular purpose. The highest/lowest Bidder does not get any right to demand acceptance of his bid/offer. Seller/Buyer reserves the right to accept/reject/cancel any bid/offer, withdraw any portion of the assets at any stage from auction, even after acceptance of bid/offer, issue of delivery order/purchase order without assigning any reason there of. In the event of such rejection, cancellation or withdrawal, the Seller/Buyer shall not be responsible for any damages/loss to the successful bidder on account of such rejection, cancellation or withdrawal. 
                            </li>
                            <li>
                                <h5>Terms and conditions for the Seller</h5>
                                The Client being the seller should send accurate information to the administrators about the product indented for auction and should give the reserve price as reasonable. Global E-Auction is not responsible for the participants of the auction; seller can scrutiny and select the bidders who have come for auctions and can expressly reject bidders as they wish. The Seller reserves the right to withdraw any goods from the Website at any time. The Seller shall not be liable to anyone for withdrawing any Goods from the Website or for refusing to process an order. 
                            </li>
                            <li>
                                <h5>Terms and conditions for the Buyer</h5>
                                Global E-Auction is not responsible for the material/item obtained through reverse auction and the quality and quantity of the item should be determined by the purchaser and will not be the responsibility of the service provider. Global E-Auction is not responsible for the transport / delivery of goods to the concerned party and this arrangement has to be made between the purchaser and the winning bidder.
                            </li>
                            <li>
                                <h5>Communication</h5>
                                User consents to receive communication from Global e-Auction by electronic mail, short messaging services on their mobile phones, by phone calls or through posting notices posted on the website.
                            </li>
                            <li>
                                <h5>Online Bidding</h5>
                                Time Extension – If any market-leading bid (bid higher/lower than the highest/lowest resp. at the point in time) is received in the last three minutes of closing time, the closing time will be extended automatically by three minutes. Please note, Time Extension as mentioned in the bidding room will apply and three minutes is only an example. Bids – All bids placed are legally valid bids and are to be considered as bids from the Bidder himself. Once the bid is placed, the Bidders cannot modify or withdraw the bid for any reason. The highest/lowest and the latest bid on the auction shall supersede all the previous bids of the Bidder. Bidders may please note that in event of a manual bid amount matching that of an auto bid, the manual bid will prevail and be considered. Auto Bid a. Auto Bid facility is provided for bidders intending to place a maximum/minimum value for lot/lots. b. Auto Bid is not a confirmed bid. It is only the maximum ceiling amount/minimum floor amount set by the bidder to enable the auction engine to place bids on his behalf, whenever he is outbid, up to the ceiling/floor amount set by him. c. Once an Auto Bid is set, the auction engine will consider the ceiling/floor amount for the next possible bid only, depending on the highest/lowest bid prevailing at that point of time and the increment/decrement amount prescribed for that particular lot. d. Bidders may please note that in the event of a manual bid amount matching that of an Auto Bid, the manual bid will prevail and be considered.
                            </li>
                            <li>
                                <h5>Member Conduct</h5>
                                You understand that all information including data, text, software, photographs, graphics, messages or other materials ("Content"), whether publicly posted or privately transmitted, are the sole responsibility of the person from which such content originated. You agree to not to use the Service to 
                                <ol start="i">
                                    <li>Upload, post, email, transmit or otherwise make available any content that is unlawful, harmful, threatening, abusive, harassing, tortuous, defamatory, vulgar, obscene, libelous, invasive of another's privacy, hateful, or racially, ethnically or otherwise objectionable;</li>
                                    <li>Harm minors in any way; </li>
                                    <li>Impersonate any person or entity, including, but not limited to, a Global e-Auction official, forum leader, guide or host, or falsely state or otherwise misrepresent your affiliation with a person or entity;</li>
                                    <li>Forge headers or otherwise manipulate identifiers in order to disguise the origin of any Content transmitted through the Service;</li>
                                    <li>Upload, post, email, transmit or otherwise make available any Content that you do not have a right to make available under any law or under contractual or fiduciary relationships (such as inside information, proprietary and confidential information learned or disclosed as part of employment relationships or under nondisclosure agreements);</li>
                                    <li>Upload, post, email, transmit or otherwise make available any Content that infringes any patent, trademark, trade secret, copyright or other proprietary rights ("Rights") of any party;</li>
                                    <li>Upload, post, email, transmit or otherwise make available any unsolicited or unauthorized advertising, promotional materials, "junk mail," "spam," "chain letters," "pyramid schemes," or any other form of solicitation, except in auction related areas that are designated for such purpose;</li>
                                    <li>Upload, post, email, transmit or otherwise make available any material that contains software viruses or any other computer code, files or programs designed to interrupt, destroy or limit the functionality of any computer software or hardware or telecommunications equipment;</li>
                                    <li>Disrupt the normal flow of dialogue, or otherwise act in a manner that negatively affects other users' ability to engage in real time exchanges;</li>
                                    <li>Interfere with or disrupt the Service or servers or networks connected to the Service, or disobey any requirements, procedures, policies or regulations of networks connected to the Service;</li>
                                    <li>Intentionally or unintentionally violate any applicable local, state, national or international law,</li>
                                    <li>"Stalk" or otherwise harass another;</li>
                                    <li>Collect or store personal data about other users.</li>
                                </ol>
                            </li>
                            <li>
                                <h5>Accessing our website</h5>
                                Access to this website is permitted on a temporary basis, and Global e-Auction reserves the right to withdraw or amend the service it provides on this website without notice.  Global e-Auction will not be liable if  for any reason this website is unavailable at any time or for any period.
                                <br />
                                From time to time, Global e-Auction may restrict access to some parts of this website, to users who have registered.
                                <br />
                                If you choose, or you are provided with, a user ID, password or any other information as part of Global e-Auction’s security procedures, you must treat such information as confidential, and you must not disclose it to any third party.  Global e-Auction has the right to disable any user ID or password, whether chosen by you or allocated by it, at any time, if in its opinion you have failed to comply with any of the provision of these Terms of Use.
                                <br />
                                You are responsible for making all arrangements necessary for you to have access to this website. You are also responsible for ensuring that all persons who access this website through your internet connection are aware of these terms, and that they comply with them.
                            </li>
                            <li>
                                <h5>Purpose and status of information</h5>
                                The information contained in this website has been prepared solely for the purposes of providing general information about Global e-Auction.
                                <br />
                                Whilst Global e-Auction has taken all reasonable care to ensure that the information, services and materials contained in its website are accurate, no representation, warranty or condition, express or implied, is made as to their accuracy or completeness. Global e-Auction accepts no liability for any inaccuracies in or omissions from this website or liability for any loss or damage howsoever caused arising directly or indirectly from the use of this information, services and materials. All such information, services and materials are provided “as is” and “as available” without warranty of any kind. It is your responsibility to verify the accuracy completeness and fitness for purpose of all details, services and other information provided on the website to your satisfaction before acting upon them.
                            </li>
                            <li>
                                <h5>Links to other websites</h5>
                                This website may include links to other websites solely as a convenience to users. Neither the Global e-Auction nor its clients are responsible for the content of, or have any control over the content or availability of, any other website from which you have accessed this website or to which you may hyperlink from this website and cannot be held liable for any loss or damage you incur as a result of your use of any other website from which you hyperlink to or from this website.
                            </li>
                            <li>
                                <h5>Termination</h5>
                                Global e-Auction expressly reserves the right to terminate the use of, or to refuse to permit the use of, the Services and the Website by any person or entity, at the sole discretion of Global e-Auction, for any reason and without notice.
                            </li>
                            <li>
                                <h5>Force Majeure</h5>
                                Global e-Auction shall not be liable for any failure or delay in performance due to any cause beyond its control including fire, strike, go-slow, lock-out, closure, theft, dislocation of normal working conditions, internet or network non-availability, accident, war, riots, civil commotion, political upheaval, epidemics, break-down of machinery, any terrorist activity, any natural calamity, adverse weather or climatic conditions, or any other causes or conditions beyond the control of Global e-Auction, whether directly due to or in consequence of the aforesaid causes and the existence of such causes or consequences shall operate to extend the time of performance till the cause of delay shall have ceased to exist.
                            </li>
                            <li>
                                <h5>Disclaimer</h5>
                                Global e-Auction runs its business on the basis of a robust website. Global e-Auction is outsourcing server space from a third party hosting company and hence shall ensure the smooth running in all good faith and intention. However, Global e-Auction will not be held responsible for any failure of power, network, server, hosting server, Internet connectivity, ISP or otherwise at Bidder's end or at Global e-Auction directly or indirectly affecting online method of bidding. Global e-Auction takes no responsibility of the quality, quantity, documentation details of Buyers/Sellers. Both the Buyers &amp; Sellers agree to defend indemnity and hold harmless Global e-Auction from any loss, damage, cost and expenses caused by any reason during the transactions on the website. In no event shall Global e-Auction be liable for any loss for the transactors by business, revenues, profit, costs direct and incidental, consequential or punitive damages of any claim. Both the parties agree to have discussed all the related matter regarding the transactions and have understood in full that Global e-Auction has provided a source of supply and has nothing to do any further especially with regards to quality, warranty, guarantees, delivery schedules, payments, rejections, transportation, legal laws and regulations to be followed from time to time etc. Since Global e-Auction does not possess knowledge base of the assets under transaction both the parties agree that the matter contained in the assets as a part or as a whole does not violate any applicable law. Global e-Auction is only an e-commerce service provider, and is not and cannot be a party to or control in any manner in any transactions between the Seller/Buyer and the Bidder. The Seller/Bidder agrees to limit the liability of Global e-Auction
                                to them for any and all claims, losses, costs, damages of any nature whatsoever or claims expenses from any cause or causes, including attorneys' fees and costs, so that the total aggregate liability of Global e-Auction to the Seller/Bidder shall not exceed it's total fee receivable from the Seller/Bidder. It is intended that this limitation apply to any and all liability or cause of action however alleged or arising, unless otherwise prohibited by law.
                            </li>
                            <li>
                                <h5>Governing Law and Jurisdiction</h5>
                                Any disputes with Global e-Auction are resolved in the manner as prescribed herein below Arbitration, Governing Law &amp; Jurisdiction.
                                <ul style="list-style: none;">
                                    <li>
                                        <h5>(a) Arbitration</h5>
                                        Dispute or differences arising out or relating to this undertaking/Agreement shall be resolved amicably by the parties. Failing such amicable resolution of dispute / differences either party may refer the matter to arbitration of a Sole Arbitrator to be appointed by the Managing Director of Global e-Auction services limited. The Arbitration proceedings shall be governed and regulated by the provisions of Indian Arbitration and conciliation Act, 1996 and the rules framed there under along with amendment made thereto up-to-date. The award of the Arbitrator shall be final, binding and conclusive on the parties. The venue for arbitration shall be at Delhi.
                                    </li>
                                    <li>
                                        <h5>(b) Governing Law</h5>
                                        This Agreement is construed and shall be governed in accordance with the laws of India without giving effect to any principle of conflict of law.
                                    </li>
                                    <li>
                                        <h5>(c) Jurisdiction</h5>
                                        The Courts at Delhi shall have exclusive jurisdiction.
                                    </li>
                                </ul>
                            </li>
                        </ol>

                    </div>
                </div>
            </div>
            <style>
                .bold-check label {
                    font-weight: bold;
                }
            </style>
            <div class="col-md-12" style="font-weight: bold;">
                <asp:CheckBox ID="chkresponsible" runat="server" CssClass="bold-check" Font-Bold="True" Text="I accept all terms and conditions for each & every auction." />
            </div>
        </div>
        <div class="buttons">
           <asp:Button ID="btnsubmit" OnClientClick="return Encrypt();" OnClick="btnsubmit_Click" class="btn btn-success" UseSubmitBehavior="true" runat="server" Text="Save" ValidationGroup="submit" />
            <asp:Button ID="btnReset" class="btn btn-primary" runat="server" Text="Reset" OnClientClick="reset();" />
            <asp:Label ID="lblid" runat="server" Text="0" Visible="False"></asp:Label>
        </div>
    </div>
    <div id="showusers" class="modal" data-backdrop="static" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #00ffff;">
                    <h5 class="modal-title" style="font-size: 15px; line-height: 1.5; text-transform: capitalize">For DSC Verification please install software <a href="https://www.pki.network/india/download/" target="_blank"  rel="noopener noreferrer">Browser Signing solution</a> and open it for now.</h5>

                </div>
                <div class="modal-body">
                    <div class="col-md-12 text-center">
                        <a class="btn sunny btn-primary" onclick="getData();">Get DSC</a>
                        <div id="showdc" style="display: none; font-size: 15px; line-height: 1.5; text-transform: capitalize">
                            <h5>Name:- <span id="Aname"></span></h5>
                            <h5>Expire Date:- <span id="expdt"></span></h5>
                        </div>
                    </div>
                    <div class="col-md-12 text-center">
                        <asp:Button ID="Button1" CssClass="btn btn-success" runat="server" Text="Register" Style="display: none" OnClick="btnsubmit_Click" />

                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        async function getdscdata(token) {

            var settings = {
                "url": "http://127.0.0.1:1620",
                "method": "POST",
                "timeout": 0,
                "headers": {
                    "Content-Type": "application/json"
                },
                "data": JSON.stringify({
                    "request": {
                        "command": "pkiNetworkCertAuth",
                        "ts": "",
                        "txn": "",
                        "token": token,
                        "certificate": {
                            "attribute": [
                                "AP=1",
                                "CN=",
                                "SN=",
                                "TC=SG"
                            ]
                        }
                    }
                }),
            };

            try {
                let response = await $.ajax(settings);
                console.log("AJAX Response:", response);
                document.getElementById("<%=HiddenField2.ClientID%>").value = response.response.data;
                readDSC1(response.response.data);
                $('.sunny').hide();// Returning the response to be used later
            } catch (error) {
                console.error("AJAX Error:", error);
                $('.sunny').text('Get DSC');
                $('.sunny').removeClass('disabled');
                $("#showdc").hide();

                alert("DSC Not Found. please make sure that Browser Signing Solution is running in background.");

            }
        }
        function getData() {


            $('.sunny').text('Please wait........');
            $('.sunny').addClass('disabled');
            $.ajax({
                url: "/index.aspx/GetdscToken",
                type: "Post",
                contentType: "application/json; charset=utf-8",
                beforeSend: function (xhr) {
                    xhr.setRequestHeader("X-CSRF-Token", '<%=Session["CSRFToken"]%>');
                },
                success: function (data) {
                    if (data.d == "Invalid Request") {
                        alert(data.d);
                    }
                    else {
                        getdscdata(data.d);
                    }
                },
                error: function (xhr, status, error) {
                    alert('Token Expired. Please try Again');

                }
            });
        }
        async function readDSC1(data) {
            $.ajax({
                url: "/index.aspx/ReadDSC",
                type: "Post",
                "data": '{base64String: "' + data + '" }',
                contentType: "application/json; charset=utf-8",
                beforeSend: function (xhr) {
                    xhr.setRequestHeader("X-CSRF-Token", '<%=Session["CSRFToken"]%>');
                },
                success: function (data) {
                    $("#Aname").text(data.d.MyString);
                    $("#expdt").text(data.d.expiredate);

                    $("#showdc").show();
                    document.getElementById('<%= Button1.ClientID %>').style.display = 'block';
                    $('.sunny').text('Get DSC');
                    $('.sunny').removeClass('disabled');
                },
                error: function (xhr, status, error) {
                    $('.sunny').text('Get DSC');
                    $('.sunny').removeClass('disabled');
                    $("#showdc").hide();
                    alert("Not Found");
                    window.location.reload();

                }
            });
        }
    </script>
    <script type="text/javascript" lang="javascript">
        document.addEventListener("DOMContentLoaded", function () {
            const passwordField = document.getElementById("<%=txtPassword.ClientID %>");
            passwordField.setAttribute("autocomplete", "off");
        });
        async function Encrypt() {
            var regex = /^(?=.*[a-zA-Z])(?=.*\d)(?=.*[!@#$%^&*(),.?":{}|<>])[a-zA-Z\d!@#$%^&*(),.?":{}|<>]{8,}$/;
            var isValid = Page_ClientValidate('submit');
            if (!isValid) {

                return false;

            }

            if (!regex.test(document.getElementById("<%= txtPassword.ClientID%>").value) || !regex.test(document.getElementById("<%= txtconfirmPwd.ClientID%>").value)) {
    alert('Minimum eight characters, at least one letter, one number and one special character');
    return false;
}
document.getElementById("<%= txtPassword.ClientID%>").value = await computeSha256(document.getElementById("<%= txtPassword.ClientID%>").value);
            document.getElementById("<%= txtconfirmPwd.ClientID%>").value = await computeSha256(document.getElementById("<%= txtconfirmPwd.ClientID%>").value);
            //const modal = new bootstrap.Modal(document.getElementById('showusers'), {
            //    backdrop: 'static',
            //    keyboard: true
            //});
            //modal.show();

        }
        function reset() {

            $("#form1")[0].reset();
            return false;
        }
        async function computeSha256(input) {
            const encoder = new TextEncoder();
            const data = encoder.encode(input); // same as Encoding.UTF8.GetBytes(input)
            const hashBuffer = await crypto.subtle.digest("SHA-256", data); // same as sha256.ComputeHash
            const hashArray = Array.from(new Uint8Array(hashBuffer)); // convert buffer to byte array
            const hashHex = hashArray.map(b => b.toString(16).padStart(2, '0')).join(''); // to hex string
            return hashHex.toLowerCase(); // same as ToLower()
        }
       
    </script>
    <script>
        function resizeIframe(obj) {
            obj.style.height = obj.contentWindow.document.body.scrollHeight + 'px';
        }
    </script>
</asp:Content>







