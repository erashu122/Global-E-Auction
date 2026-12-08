<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="e_marketplace" CodeFile="e-marketplace.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 
<section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">E-Market Place</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
            </div>
        </div>
    </section>
    <div class="container-fluid">
        <div class="row align-items-center bg-color-grey">
        </div>
        <div class="row align-items-center bg-color-grey">
            <div class="col-lg-12 order-2 order-lg-1 p-0">
                <section class="section section-no-border h-100 m-0">
                    <div class="row justify-content-end m-0">
                        <div class="col-half-section col-half-section-right custom-text-align-right" style="max-width:88%">
                            <div class="overflow-hidden">
                                <h4 class="mb-0appear-animation" data-appear-animation="maskUp" ><a href="#" style="margin-left:450px" class="text-4 font-weight-bold pt-2 d-block text-dark text-decoration-none pb-1">E-Market Place</a></h4>
                            </div>

                            <p class="pr-5 mr-5" style="text-align:justify; font-size:20px;">
                               E-Market Place is a forum where the sale and purchase will be carried out as a market
exchange. The sellers will present their items with all relevant details for clear visibility and
understanding of purchasers. The purchaser will contact through GeAP to arrange
communication between buyer and seller. Likewise, purchaser will indicate the requirement
in E-Market Place and seller will contact the purchaser through GeAP for finalizing the deals</b></br></br>


                            </p>

                        </div>
                    </div>
                </section>
            </div>
            
        </div>
		
		

    </div>
	
	
	
	<div class="container">
            <div class="row py-4">
                <div class="col-lg-8">
                    <div class="overflow-hidden mb-1">
                        <h4 class="mb-0appear-animation" data-appear-animation="maskUp"><a href="#" class="text-4 font-weight-bold pt-2 d-block text-dark text-decoration-none pb-1">Requirements of Sale / Purchase for Listing</a></h4>
                    </div>
                    <!--<div class="overflow-hidden mb-4 pb-3">
                        <p class="mb-0 appear-animation" data-appear-animation="maskUp" data-appear-animation-delay="400">Feel free to ask for details, don't save any questions!</p>
                    </div>-->
                    <div class="contact-form">
                        <div class="contact-form-success alert alert-success d-none mt-4">
                            <strong>Success!</strong> Your message has been sent to us.
                        </div>
                        <div class="contact-form-error alert alert-danger d-none mt-4">
                            <strong>Error!</strong> There was an error sending your message.
                            <span class="mail-error-message text-1 d-block"></span>
                        </div>
                        <div class="form-row">
                            <div class="form-group col">
                                <label class="font-weight-bold text-dark text-2">Name of the Contact Person:</label>
                                <input type="text" value="" id="txtfullname" runat="server" data-msg-required="Name of the Contact Person." maxlength="100" class="form-control" name="name" required style="border-color:rgb(0 0 0 / 42%)">
                            </div>
                        </div>
						<div class="form-row">
                            <div class="form-group col">
                                <label class="font-weight-bold text-dark text-2">Company Name:</label>
                                <input type="text" value="" id="txtcompany" runat="server" data-msg-required="Please enter Company Name:" maxlength="100" class="form-control" name="company" required style="border-color:rgb(0 0 0 / 42%)">
                            </div>
                        </div>
                        <div class="form-row">
                            <div class="form-group col">
                                <label class="font-weight-bold text-dark text-2">E-mail:</label>
                                <input type="text" value="" id="txtEMail" runat="server" data-msg-required="Please enter email id." maxlength="100" class="form-control" name="email" required style="border-color:rgb(0 0 0 / 42%)">
                            </div>
                        </div>
                        <div class="form-row">
                            <div class="form-group col">
                                <label class="font-weight-bold text-dark text-2">Phone no.:</label>
                                <input type="text" value="" id="txtMob" runat="server" pattern="[1-9]{1}[0-9]{9}" data-msg-required="Please enter Phone no." maxlength="100" class="form-control" name="phone" required style="border-color:rgb(0 0 0 / 42%)">
                            </div>
                        </div>
						<div class="form-row">
                            <div class="form-group col">
                                <label class="font-weight-bold text-dark text-2">Country:</label>
                                <input type="text" value="" id="country" runat="server" data-msg-required="Please enter Country." maxlength="50" class="form-control" name="country" required style="border-color:rgb(0 0 0 / 42%)">
                            </div>
                        </div>
						<div class="form-row">
                            <div class="form-group col">
                                <label class="font-weight-bold text-dark text-2">Requirements:</label>
								  <input type="text" value="" id="txtrequir" runat="server" data-msg-required="Please input Requirment." maxlength="100" class="form-control"  required style="border-color:rgb(0 0 0 / 42%)">
                            </div>
                        </div>
						<div class="form-row">
                            <div class="form-group col">
                                <label class="font-weight-bold text-dark text-2">Details and Specifications of Listings:</label>
								  <textarea maxlength="5000" id="txtdetail" runat="server" data-msg-required="Please enter your message." rows="8" class="form-control" name="message" required style="border-color:rgb(0 0 0 / 42%)"></textarea>
                            </div>
                        </div>
                        <div class="form-row">
                            <div class="form-group col">
                               <asp:Button id="btnSubmit" runat="server" OnClick="btnSubmit_Click" OnClientClick="return emailvalid()"
                                     UseSubmitBehavior="true" Text="Send Message" CssClass="btn btn-primary btn-modern" data-loading-text="Loading..." />
                            </div>
                        </div>
                    </div>
                </div>
                
            </div>
        </div>
    <script>
       
	function emailvalid() {
                    var ii = document.getElementById("txtEMail");
                    if (ii.value != '') {
					filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
						if (!filter.test(ii.value)) {
                        alert( "valid Email Required");
                        return false;
						}
					}
                }
    </script>
</asp:Content>

