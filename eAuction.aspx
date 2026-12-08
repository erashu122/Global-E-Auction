<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="eAuction" CodeFile="eauction.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Heading Box ==== -->
   
	<section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">Auctions</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
            </div>
        </div>
    </section>
    <div class="container py-4">
        <div class="row">
            <div class="col">
               

                <hr class="solid my-5">
                <div class="toggle toggle-primary" data-plugin-toggle>
                    <section id="forward" class="toggle active">
                        <a class="toggle-title">Forward Auctions </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">In Forward Auction, bidders make the <b>highest bid</b> to get the sale of goods and services from the seller. FA is used for sale of goods and services</li></ul></p>
                        </div>
                    </section>
                    <section id="reverse" class="toggle active">
                        <a class="toggle-title">Reverse Auctions </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">In Reverse Auction, bidders bid the <b>lowest bid</b> to supply the goods and services to the buyers. RA is used for purchase of goods and services and finalization of contracts</li></ul></p>
                        </div>
                    </section>
                    <section id="rank" class="toggle active">
                        <a class="toggle-title">E-Rank Auctions </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">In E-Rank Auctions, bidders are not able to see the bids of other bidders. They can see only their rank and last bid. Bidders bid on the philosophy of <b>“bid to win”</b> to get the highest/lowest rank as the case may be.  Rank E-Auction also helps in controlling the <b>cartel formation</b>. In this type of E-Auction, the client is able to keep his prices confidential except for the H1/ L1 bidders</li></ul></p>
                        </div>
                    </section>
                    <section id="transport" class="toggle active">
                        <a class="toggle-title">E-Transport Auctions</a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">E-Transport Auctions are used for finalization of <b>transportation contracts</b> for various destinations and types of Vehicles. These E-Auctions work on RA platform</li></ul></p>
                        </div>
                    </section>
                     <section id="multi" class="toggle active">
                        <a class="toggle-title">Multi Currency Auctions </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">A multicurrency e-auction is an electronic auction where participants can bid in multiple currencies. This setup allows sellers to reach a broader audience by accommodating bids in various currencies, enhancing competition and potentially leading to better pricing outcomes.</li></ul></p>
                        </div>
                    </section>
                    <section id="dutch" class="toggle active">
                        <a class="toggle-title">Dutch Auctions </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">A Dutch auction is one of several similar types of auctions for buying or selling goods. Most commonly, it means an auction in which the auctioneer begins with a high asking price in the case of selling, and lowers it until some participant accepts the price, or it reaches a predetermined reserve price.</li></ul></p>
                        </div>
                    </section>
                    <section id="japanese" class="toggle active">
                        <a class="toggle-title">Japanese Auctions</a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">A Japanese e-auction is an online auction format that is an ascending auction, where the price of an item gradually increases until only one bidder remains willing to pay the current price. This type of auction is similar to an English auction, but with a structured and incremental price increase, and it ensures that the final price reflects the maximum amount the highest bidder is willing to pay.</li></ul></p>
                        </div>
                    </section>
                     <section id="Yankee" class="toggle active">
                        <a class="toggle-title">Yankee Auctions </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">A Yankee e-auction is a type of online auction where multiple identical items are sold simultaneously, and bidders can place bids on varying quantities of the items at different prices. It's particularly useful when selling a batch of goods that are identical but can be distributed across multiple bidders.</li></ul></p>
                        </div>
                    </section>
                    <section id="Vickrey" class="toggle active">
                        <a class="toggle-title">Vickrey Auctions</a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">
A Vickrey e-auction is a type of sealed-bid auction in which bidders submit their bids without knowing the bids of others. The highest bidder wins the auction, but the price paid is equal to the second-highest bid. This auction format is designed to encourage truthful bidding, as bidders are incentivized to bid their true value for the item.</li></ul></p>
                        </div>
                    </section>
                    <section id="international" class="toggle active">
                        <a class="toggle-title">E-International Shipping Auctions</a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">E-International Shipping Auctions are used for finalization of <b>shipping and logistics rates for import and export</b> of materials. There is a provision to get rates for Door to Door delivery of goods from one country to other, including charges for custom clearance</li></ul></p>
                        </div>
                    </section>
                    <section id="bank" class="toggle active">
                        <a class="toggle-title">E-Bank Auctions</a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">We are regularly conducting E-Auctions for disposal of moving and non-moving <b>assets acquired from defaulters by the banks</b> to recover bank loans. We are able to get good prices by fixing accurate start bid prices and locating end users of the materials to be disposed. We are conducting E-Auctions for disposal of assets like old machinery, complete plants and vehicles etc. We conduct E-Auction <b>for purchasing and contracting</b> to meet the internal requirements of the bank</li></ul></p>
                        </div>
                    </section>
                    <section id="old" class="toggle active">
                        <a class="toggle-title">E-Auctions for Old Machinery and Equipments</a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">It is our specialty to sell <b>old machineries, equipment and non-performing assets of the industries</b> which is a challenging task as prices are not usually available for these items. We estimate the realistic prices for conducting the E-Auctions and we also try to locate the end users which results into better realization</li></ul></p>
                        </div>
                    </section>
					  <section id="surplus" class="toggle active">
                        <a class="toggle-title">E-Auctions for Surplus Inventory / Idle Assets / Non-Moving items </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">We conduct E-Auctions for disposal of surplus & non-moving inventory, stores & consumables and idle assets/ non-moving items. For this, we have a <b>number of bidders available PAN India</b></li></ul></p>
                        </div>
                    </section>
                    <section id="salvage" class="toggle active">
                        <a class="toggle-title">E-Salvage Auctions </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">These E-Auctions are conducted for disposal of <b>salvaged and reconditioned</b> items. Such E-Auctions are very popular now a days</li></ul></p>
                        </div>
                    </section>
                    <section id="property" class="toggle active">
                        <a class="toggle-title">E-Property Auctions</a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">We conduct E-Auctions for sale of properties of banks and new project developers. E-Property Auctions facilitate both the buyer and seller as they have not to spend much money and efforts. We have got <b>good number of bidders</b> for purchase of properties in our database</li></ul></p>
                        </div>
                    </section>
                    <section id="future" class="toggle active">
                        <a class="toggle-title">E-Future Advance Auctions</a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">E-Future Advance Auctions are conducted for <b>materials which are not actually available</b> but are likely to be generated in future. Such E-Auctions are done in advance to fix the prices for the materials to be lifted depending upon the storage capacity at the generation plant</li></ul></p>
                        </div>
                    </section>
                  
                    <section id="waste" class="toggle active">
                        <a class="toggle-title">E-Auctions for E-Waste & Hazardous materials </a>
                        <div class="toggle-content">
                            <p><ul><li style="font-size:20px;">We conduct E-Auctions for E-Waste and hazardous materials strictly as per the <b>guidelines and recommendations of Central/State Pollution Control Boards</b>. The bidders who are having proper certificate for handling of E-Waste and for processing of hazardous materials are allowed to participate in the E-Auctions. The bidders have to submit a copy of certificate which is checked and cleared by the client.</li></ul></p>
                        </div>
                    </section>
					<p style="text-align:center; font-size:20px;color:#08c"><b>We have a robust database of bidders in this category and as such are able to get good prices for our clients</b></p>
                </div>
            </div>
        </div>
    </div>
    <!-- contact area END -->
</asp:Content>

