<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="contact" CodeFile="contact.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div role="main" class="main">

        <!-- <div id="googlemaps" class="google-map mt-0" style="height: 500px;"></div> -->
        <div class="container">
            <div class="row py-4">
                <div class="col-lg-8">
                    <div class="overflow-hidden mb-1">
                        <h2 class="font-weight-normal text-7 mt-2 mb-0 appear-animation" data-appear-animation="maskUp" data-appear-animation-delay="200"><strong class="font-weight-extra-bold">Contact</strong> Us</h2>
                    </div>
                    <div class="overflow-hidden mb-4 pb-3">
                        <p class="mb-0 appear-animation" data-appear-animation="maskUp" data-appear-animation-delay="400">Feel free to ask for details!</p>
                    </div>
                    <div class="contact-form">
                        <div class="row">
                            <div class="form-group col-sm-6">
                                <label class="required font-weight-bold text-dark text-2">Full Name</label>
                                <input type="text" value="" id="txtfullname" runat="server" data-msg-required="Please enter your name." maxlength="100" class="form-control" name="name" required />
                            </div>
                            <div class="form-group col-sm-6">
                                <label class="required font-weight-bold text-dark text-2">Email Address</label>
                                <asp:TextBox ID="txtEmailID" runat="server" data-msg-required="Please enter your email address." data-msg-email="Please enter a valid email address." maxlength="100" CssClass="form-control" name="email" required />
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col">
                                <label class="font-weight-bold text-dark text-2">Subject</label>
                                <input type="text" value="" id="txtSubject" runat="server" data-msg-required="Please enter the subject." maxlength="100" class="form-control" name="subject" required />
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col">
                                <label class="required font-weight-bold text-dark text-2">Message</label>
                                <textarea maxlength="1000" id="txtMessage" runat="server" data-msg-required="Please enter your message." rows="8" class="form-control" name="message" required></textarea>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col">
                                <asp:Button id="btnSubmit" runat="server" OnClick="btnSubmit_Click" OnClientClick="return emailvalid()"
                                     UseSubmitBehavior="true" Text="Send Message" CssClass="btn btn-primary btn-modern" style="margin:10px 0" data-loading-text="Loading..." />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="appear-animation" data-appear-animation="fadeIn" data-appear-animation-delay="800">
                        <h4 class="mt-2 mb-1">Corporate <strong>Office:</strong></h4>
                        <ul class="list list-icons list-icons-style-2 mt-2">
                            <li><i class="fas fa-map-marker-alt top-6"></i><strong class="text-dark">Address:</strong> S-10, IInd Floor, Star City Mall, District Center, Mayur Vihar, Phase-I (Extn), Delhi- 110091, India, </li>
                            <li><i class="fas fa-phone top-6"></i><strong class="text-dark">Phone:</strong>+91-11-47087983</li>
							<li><i class="fas fa-phone top-6"></i><strong class="text-dark">Mobile:</strong>+91-9667739997, +91-9717894635</li>
                            <li><i class="fas fa-envelope top-6"></i><strong class="text-dark">E-Mail:</strong> <a href="mailto:globaleauctionteam@gmail.com"><span class="__cf_email__" data-cfemail="620f030b0e22071a030f120e074c010d0f">globaleauctionteam@gmail.com</span></a></li>
                        </ul>
                    </div>
                    <div class="appear-animation" data-appear-animation="fadeIn" data-appear-animation-delay="950">
                        <h4 style="padding-left: 10px;" class="pt-5">Regional <strong>Offices:</strong></h4>
                        <div class="accordion-content">
                            <p>

<span>&#8226;&nbsp;Ahmedabad</span><br/><span>&#8226;	 Bengaluru </span><br/><span>&#8226;	Chennai </span><br/><span>&#8226;	Delhi </span><br/><span>&#8226;	Kolkata </span><br/><span>&#8226;	Mumbai</span><br/><span>&#8226;	 Pune </span><br/><span>&#8226;	Ranchi</span>
                            </p>
                        </div>
                    </div>
                    <div class="appear-animation" data-appear-animation="fadeIn" data-appear-animation-delay="950">
                        <h4 style="padding-left: 10px;" class="pt-5">Global <strong>Presence:</strong></h4>
                        <div class="accordion-content">
                            <p>
                                <span>&#8226;&nbsp;Qatar </span><br/><span>&#8226;&nbsp;Singapore</span></br><span>&#8226;&nbsp;The Netherlands </span>

                            </p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
		
		<div class="container">
            <div class="row py-4">
                <div class="col-lg-12">
               
                    
					<div style="width: 100%"><iframe width="100%" height="400" frameborder="0" scrolling="no" marginheight="0" marginwidth="0" src="https://maps.google.com/maps?width=100%25&amp;height=400&amp;hl=en&amp;q=S-10,%20IInd%20Floor,%20Star%20City%20Mall,%20District%20Center,%20Mayur%20Vihar,%20Phase-I%20(Extn),%20Delhi-%20110091,%20India,+(Gobal%20E-Auction)&amp;t=&amp;z=14&amp;ie=UTF8&amp;iwloc=B&amp;output=embed"></iframe></div>
					
                </div>
                
            </div>
        </div>
    </div>
	<script>
	function emailvalid() {
                    var ii = document.getElementById("txtEmailID");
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



