<%@ page title="" language="C#" masterpagefile="~/NewFrontPage.master" autoeventwireup="true" inherits="logout" CodeFile="logout.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   <section class="page-header page-header-modern page-header-background page-header-background-md overlay overlay-color-dark overlay-show overlay-op-7" style="background-image: url(style/img/page-header/page-header-about-us.jpg); padding: 80px 0">
        <div class="container">
            <div class="row mt-5">
                <div class="col-md-12 align-self-center p-static order-2 text-center">
                    <h1 class="text-9 font-weight-bold">LOGOUT</h1>
                    <!-- <span class="sub-title">The perfect choice for your next project</span> -->
                </div>
                <div class="col-md-12 align-self-center order-1">
                    <ul class="breadcrumb breadcrumb-light d-block text-center">
                        <li><a href="#">Home</a></li>
                        <li class="active">Logout</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    <div class="row">
        <div class="col-md-3"></div>
        <div class="col-md-6" style="border:2px solid #1AA7D2;"><br />
            <h3 style="width:100%;" class="badge badge-primary badge-md">Logout</h3>
            <div class="row">
                <div class="col-md-12">
                    <h1 style="padding: 20px; font-size: 24px;">
                        You have successfully log out from your account. 
                        <a href="login.aspx" style="color:#1AA7D2;">Login Now</a>
                    </h1>
                </div>
            </div>
        </div>
    </div>


        <!-- Social Profiles -->
        <!-- Footer -->
    <script>
	
					$(document).ready(function(){
					logout.style.display = "none"; login.style.display = "block"; })			
                                     
                                     
                                
    function resizeIframe(obj) {
            obj.style.height = obj.contentWindow.document.body.scrollHeight + 'px';
        }
</script>
</asp:Content>



