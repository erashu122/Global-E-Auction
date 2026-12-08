<%@ Page Title="" Language="C#" MasterPageFile="~/NewFrontPage.master" AutoEventWireup="true" CodeFile="career.aspx.cs" Inherits="career" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div role="main" class="main">

        <!-- <div id="googlemaps" class="google-map mt-0" style="height: 500px;"></div> -->
        <div class="container">
            <div class="row py-4">
                <div class="col-lg-8 ">
                    <div class="overflow-hidden mb-1">
                        <h2 class="font-weight-normal text-7 mt-2 mb-0 appear-animation" data-appear-animation="maskUp" data-appear-animation-delay="200"><strong class="font-weight-extra-bold">APPLY NOW</strong></h2>
                    </div>
                    <div class="overflow-hidden mb-4 pb-3">
                        <p class="mb-0 appear-animation" data-appear-animation="maskUp" data-appear-animation-delay="400"></p>
                    </div>
                    <div class="contact-form">
                        <div class="row">
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Full Name</label>
                                <input type="text" value="" id="txtfullname" runat="server" data-msg-required="Please enter your name." maxlength="100" class="form-control" name="name" required />
                            </div>
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Email Address</label>
                                <asp:TextBox ID="txtEmailID" runat="server" data-msg-required="Please enter your email address." data-msg-email="Please enter a valid email address." maxlength="100" CssClass="form-control" name="email" required />
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Mobile No</label>
                                <input type="text" value="" id="txtmobile" runat="server" pattern="[1-9]{1}[0-9]{9}" title="Enter 10 digit mobile number" data-msg-required="Please enter your mobile no." maxlength="10" class="form-control" name="name" required />
                            </div>
                            <div class="form-group col-lg-6">
                                <label class="required font-weight-bold text-dark text-2">Resume</label>
                                <asp:FileUpload ID="FileUpload1" runat="server" accept=".docx,.doc,.jpg,.bmp,.jpeg" />
                            </div>
                        </div>

                        <div class="row">
                            <div class="form-group col">
                                <asp:Button id="btnSubmit" runat="server" OnClientClick="return emailvalid()" 
                                     UseSubmitBehavior="true" Text="Submit" CssClass="btn btn-primary btn-modern" style="margin:10px 0" data-loading-text="Loading..." OnClick="btnSubmit_Click" />
                            </div>
                        </div>
                    </div>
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



