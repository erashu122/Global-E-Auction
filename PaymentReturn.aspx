
<%@ Page Language="C#" AutoEventWireup="true"
    CodeFile="PaymentReturn.aspx.cs"
    Inherits="PaymentReturn" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport"
          content="width=device-width, initial-scale=1.0" />

    <title>Payment Status | GEA E-Auction</title>

    <style>
        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
        }

        body {
            font-family: "Segoe UI", Arial, sans-serif;
            background: linear-gradient(135deg, #eef4ff, #f7f9fc);
            min-height: 100vh;
            display: flex;
            flex-direction: column;
            color: #263449;
        }

        /* Header */
        .site-header {
            background: #ffffff;
            padding: 18px 7%;
            border-bottom: 1px solid #e6ebf2;
            box-shadow: 0 2px 12px rgba(20, 45, 80, 0.04);
        }

        .brand {
            font-size: 22px;
            font-weight: 750;
            color: #164b91;
            letter-spacing: -0.5px;
        }

        .brand span {
            color: #13a477;
        }

        .header-subtitle {
            color: #78869a;
            font-size: 12px;
            margin-top: 4px;
        }

        /* Main content */
        .main-content {
            flex: 1;
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 40px 16px;
        }

        .payment-box {
            background: #ffffff;
            width: 100%;
            max-width: 520px;
            padding: 38px 36px;
            border-radius: 18px;
            text-align: center;
            box-shadow: 0 15px 45px rgba(28, 55, 90, 0.09);
            border: 1px solid #edf1f7;
        }

        .status-icon {
            width: 76px;
            height: 76px;
            border-radius: 50%;
            background: #edf5ff;
            color: #2466bb;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 22px;
            font-size: 36px;
            font-weight: 600;
        }

        .payment-box h2 {
            font-size: 27px;
            color: #1e2d42;
            margin-bottom: 10px;
            font-weight: 700;
        }

        .subtitle {
            font-size: 14px;
            color: #7b8798;
            line-height: 1.7;
            margin-bottom: 26px;
        }

        .status {
            display: inline-block;
            padding: 10px 18px;
            border-radius: 30px;
            background: #edf5ff;
            color: #205eaa;
            font-size: 14px;
            font-weight: 650;
            margin-bottom: 26px;
            max-width: 100%;
            overflow-wrap: anywhere;
        }

        /* Transaction details */
        .details {
            background: #f8fafd;
            border: 1px solid #e9eef5;
            border-radius: 12px;
            padding: 6px 20px;
            text-align: left;
            margin-bottom: 26px;
        }

        .detail-row {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 14px;
            padding: 16px 0;
        }

        .detail-row + .detail-row {
            border-top: 1px dashed #dce4ef;
        }

        .detail-label {
            color: #78869a;
            font-size: 13px;
            flex-shrink: 0;
        }

        .detail-value {
            color: #263449;
            font-size: 14px;
            font-weight: 650;
            text-align: right;
            overflow-wrap: anywhere;
        }

        /* Button */
        .btn-home {
            display: inline-block;
            width: 100%;
            padding: 14px 20px;
            border: none;
            border-radius: 9px;
            background: #1759a6;
            color: #ffffff;
            font-size: 15px;
            font-weight: 650;
            cursor: pointer;
            transition: background 0.2s ease,
                        transform 0.2s ease;
        }

        .btn-home:hover {
            background: #104780;
            transform: translateY(-1px);
        }

        .secure-note {
            margin-top: 20px;
            color: #8995a5;
            font-size: 12px;
            line-height: 1.7;
        }

        .secure-note span {
            color: #15966d;
            font-weight: 600;
        }

        /* Footer */
        .site-footer {
            text-align: center;
            padding: 18px 15px;
            color: #8290a3;
            font-size: 12px;
            border-top: 1px solid #e6ebf2;
            background: #ffffff;
        }

        @media (max-width: 480px) {
            .site-header {
                padding: 16px 20px;
            }

            .brand {
                font-size: 20px;
            }

            .main-content {
                padding: 25px 14px;
            }

            .payment-box {
                padding: 30px 20px;
                border-radius: 14px;
            }

            .payment-box h2 {
                font-size: 23px;
            }

            .status-icon {
                width: 66px;
                height: 66px;
                font-size: 30px;
            }

            .details {
                padding: 4px 14px;
            }

            .detail-row {
                gap: 10px;
            }
        }
    </style>
    <link rel="stylesheet" href="resources/css/auction-portal.css?v=4" media="screen" />
</head>

<body class="auction-standalone">
    <form id="form1" runat="server">

        <header class="site-header">
            <div class="brand">
                GEA <span>E-Auction</span>
            </div>
            <div class="header-subtitle">
                Global e-Auction Platform
            </div>
        </header>

        <main class="main-content">
            <div class="payment-box">

                <div class="status-icon">
                    &#8377;
                </div>

                <h2>Payment Status</h2>

                <p class="subtitle">
                    Thank you for using GEA E-Auction.
                    Your transaction details are displayed below.
                </p>

                <asp:Label
                    ID="lblStatus"
                    runat="server"
                    CssClass="status"
                    Text="Checking payment..." />

                <div class="details">

                    <div class="detail-row">
                        <span class="detail-label">Order ID</span>

                        <asp:Label
                            ID="lblOrderId"
                            runat="server"
                            CssClass="detail-value" Text="" />
                    </div>

                    <div class="detail-row">
                        <span class="detail-label">Amount</span>

                        <asp:Label
                            ID="lblAmount"
                            runat="server"
                            CssClass="detail-value" Text="" />
                    </div>

                </div>

                <asp:Button
                    ID="btnHome"
                    runat="server"
                    Text="Go to Home &#8594;"
                    CssClass="btn-home"
                    PostBackUrl="~/index-cust.aspx" />

                <div class="secure-note">
                    <span>&#10003; GEA E-Auction</span>
                    <br />
                    Please retain your transaction details
                    for future reference.
                </div>

            </div>
        </main>

        <footer class="site-footer">
            &copy; <%= DateTime.Now.Year %> GEA E-Auction.
            All rights reserved.
        </footer>

    </form>
</body>
</html>
