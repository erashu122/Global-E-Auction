<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="complaint" CodeFile="complaint.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">Feedback / Complaint</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
                <div class="col-md-12 align-self-center order-1">
                    <ul class="breadcrumb breadcrumb-light d-block text-center">
                        
                    </ul>
                </div>
            </div>
        </div>
    </section>
    <div role="main" class="main">

        <!-- <div id="googlemaps" class="google-map mt-0" style="height: 500px;"></div> -->
        <div class="container">
            <div class="row py-4">
                <div class="col-lg-10" style="padding-left: 200px;">
                    <div class="overflow-hidden mb-1">
                        <h2 class="font-weight-normal text-7 mt-2 mb-0 appear-animation" data-appear-animation="maskUp" data-appear-animation-delay="200"><strong class="font-weight-extra-bold">Feedback / </strong>Complaint</h2>
                    </div>
                    <div class="overflow-hidden mb-4 pb-3">
                        <p class="mb-0 appear-animation" data-appear-animation="maskUp" data-appear-animation-delay="400">Please provide your feedback regarding bussiness ...</p>
                    </div>
                    <div class="contact-form">
                        <div class="contact-form-success alert alert-success d-none mt-4">
                            <strong>Success!</strong> Your message has been sent to us.
                        </div>
                        <div class="contact-form-error alert alert-danger d-none mt-4">
                            <strong>Error!</strong> There was an error sending your message.
                            <span class="mail-error-message text-1 d-block"></span>
                        </div>
                        <div class="form-row">
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Full Name</label>
                                <input type="text" value="" id="txtfullname" runat="server" data-msg-required="Please enter your name." maxlength="100" class="form-control" name="name" required />
                            </div>
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Email Address</label>
                                <input type="text" value="" id="txtEMail" runat="server" data-msg-required="Please enter your email address."  maxlength="100" class="form-control" name="name" required />
                            </div>
                        </div>
                        <div class="form-row">
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Mob.No.</label>
                                <input type="text" value="" id="txtMob" runat="server" pattern="[1-9]{1}[0-9]{9}" title="Enter 10 digit mobile number" data-msg-required="Please enter your mobile no." maxlength="100" class="form-control" name="name" required />
                            </div>
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Company Name</label>
                                <input type="text" value="" id="txtCompany" runat="server" data-msg-required="Please enter your email address." maxlength="100" class="form-control" name="name" required />
                            </div>
                        </div>
                        <div class="form-row">
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Designation</label>
                                <input type="text" value="" id="txtDesig" runat="server" data-msg-required="Please enter your name." maxlength="100" class="form-control" name="name" required />
                            </div>
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">suggesion</label>
                                <input type="text" value="" id="txtsuggestion" runat="server" data-msg-required="Please enter your email address."  maxlength="100" class="form-control" name="name"  />
                            </div>
                        </div>
                        <div class="form-row">
                            <div class="form-group col">
                                <label class="required font-weight-bold text-dark text-2">Remark</label>
                                <input type="text" value="" id="txtRemark" runat="server" data-msg-required="Please enter your name." maxlength="100" class="form-control" name="name" required />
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



