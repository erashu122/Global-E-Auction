<%@ Page Title="Customer Dashboard" Language="C#" MasterPageFile="~/CustomerPage.master" AutoEventWireup="true" CodeFile="index-Cust.aspx.cs" ClientIDMode="Static" Inherits="index_Cust" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="resources/css/customer-dashboard.css?v=2" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <main class="customer-dashboard" aria-labelledby="dashboard-title">
        <section class="dashboard-hero">
            <div class="dashboard-hero-content">
                <h1 id="dashboard-title">Customer Dashboard</h1>
                <p>Find auctions and get your account ready to bid.</p>
                <div class="dashboard-hero-links">
                    <a href="Auctions.aspx"><i class="fa fa-gavel" aria-hidden="true"></i> Browse Auctions</a>
                    <a href="sealedbids.aspx"><i class="fa fa-envelope-o" aria-hidden="true"></i> One Bid Auctions</a>
                </div>
            </div>
        </section>

        <div class="dashboard-tools">
            <section class="dashboard-panel" aria-labelledby="participation-title">
                <h2 id="participation-title">Auction Participation</h2>
                <ul id="dashboard" class="dashboard-actions">
                    <li><a href="AcceptTNC.aspx"><i class="fa fa-file-text-o" aria-hidden="true"></i><span>Accept T&amp;C</span></a></li>
                    <li><a href="UploadDocs.aspx"><i class="fa fa-cloud-upload" aria-hidden="true"></i><span>Upload Documents</span></a></li>
                    <li><a href="AcceptEMDDetails.aspx"><i class="fa fa-credit-card" aria-hidden="true"></i><span>Submit EMD</span></a></li>
                </ul>
            </section>

            <section class="dashboard-panel" aria-labelledby="account-title">
                <h2 id="account-title">Account &amp; Verification</h2>
                <ul class="dashboard-actions">
                    <li><a href="editform.aspx"><i class="fa fa-user" aria-hidden="true"></i><span>Edit Profile</span></a></li>
                    <li><a href="Changepwd.aspx"><i class="fa fa-lock" aria-hidden="true"></i><span>Change Password</span></a></li>
                    <li><a href="addBankDetails.aspx"><i class="fa fa-university" aria-hidden="true"></i><span>Add Bank Details</span></a></li>
                    <li><a href="UserKYC.aspx" target="_blank" rel="noopener noreferrer"><i class="fa fa-print" aria-hidden="true"></i><span>Print KYC Form</span><i class="fa fa-external-link dashboard-external" aria-hidden="true"></i><span class="sr-only"> (opens in a new tab)</span></a></li>
                </ul>
            </section>
        </div>

        <section class="dashboard-panel dashboard-demo" aria-labelledby="demo-title">
            <div>
                <span class="dashboard-demo-icon" aria-hidden="true"><i class="fa fa-play-circle-o"></i></span>
                <h2 id="demo-title">Global e-Auction demo</h2>
                <p>Watch the walkthrough to see how to use the auction portal.</p>
            </div>
            <video controls preload="metadata" aria-labelledby="demo-title">
                <source src="globaldemo.mp4" type="video/mp4" />
                Your browser does not support the video tag.
            </video>
        </section>
    </main>
</asp:Content>
