$(document).ready(function () {
    BindGrid();
    //DisplayDateTime();

});
function DisplayDateTime(SubEventID, bidprice) {



    $.ajax({
        type: "POST",
        url: "JapaneseGrid_details.aspx/MyBid",
        data: "{'SubEventId':'" + SubEventID + "','Amount':'" + bidprice + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            if (r.d == "Sucess") {
                var dynamicdata = "<h2>Would you want to accept next Bid ?<h2>";
                jConfirm(dynamicdata, 'Your Bid Details', function (r) {
                    if (r == true)
                    {
                        $.ajax({
                            type: "POST",
                            url: "JapaneseGrid_details.aspx/permissionaccess",
                            data: "{'SubEventId':'" + SubEventID + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            async: true,
                            success: function (r) {
                                BindGrid2();
                            }
                        });
                        
                    }
                    else
                    {
                        $.ajax({
                            type: "POST",
                            url: "JapaneseGrid_details.aspx/permissiondeclined",
                            data: "{'SubEventId':'" + SubEventID + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            async: true,
                            success: function (r) {
                                window.close();
                            }
                        });
                    }
                   
                });
            }


        }
    });
}

var listofsubid = [];
var listoautobiddetails = [];
function intowhole(a) {
    var num = a - Math.trunc(a);
    var i = 0;
    while (num !== 0) {
        a *= 10;
        i++;
        num = a - Math.trunc(a);
    }
    return i;
}
function Rank1() {
    if (confirm("Are Your Sure for bidding to reach at Rank 1?") !== true)
        return;
    //setTimeout(BidIntervals);
    var ID = arguments[0];
    var SplidtedData = ID.split('#');
    var Amount = arguments[1];
    var Amountinwords = "Rs. " + convert_number(Amount) + " only";
    var NumericAmount = Amount;
    var SpanName = "#spandata" + SplidtedData[2];
    var SubeventName = $(SpanName).val();
    var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
    //jConfirm(dynamicdata, 'Your Rank 1 Details', function (r) {
    //  if (r ===true) {
    $.ajax({
        type: "POST",
        url: "JapaneseGrid_details.aspx/MyBid",
        data: "{'SubEventId':'" + SplidtedData[0] + "','Amount':'" + Amount + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            //$("#GridView1 tbody").empty();
            //BindGrid();
            BindGrid2();
            if (r.d === "invalidlogin") {
                alert("You seems Logged Out of System. Please Login First");
                location.href = "login.aspx";
            }
            else if (r.d === "bidequal") {
                alert("Your Current Bid is Equal to current auto bid Given By Someone. Please Quote " + (eventType !== "Reverse Auction" ? "Higher" : "Lower") + " bid to get this lot.");

            }
        }
    });
    //BidIntervals = setInterval(function () {
    //    BindGrid2();
    //}, 2000);
    // }
    //});
};
function MyBid() {
    var Biddata = arguments[0];
    var SplitedData = Biddata.split('#');
    var EventID = SplitedData[0];
    var SubEventID = SplitedData[1];
    var Rowindex = SplitedData[3];
    var txtbox = "#txtbox" + Rowindex;
    var txtboxdata = $(txtbox).val();
    var SpanName = "#spandata" + Rowindex;
    var SubeventName = $(SpanName).val();
    var _UserId = $("#txtuserid").val();
    var txthighestbid = "#txthbidamount" + Rowindex;
    var highestbid = $(txthighestbid).val();
    var txtlastbid = "#txtlbidamount" + Rowindex;
    var lastbid = $(txtlastbid).val();
    var EventSubType = $("#txtSubType").val();
    var txtstvalue = "#txtstbid" + Rowindex;
    var StartValue = $(txtstvalue).val();
    var txtminIncre = "#txtminIncrement" + Rowindex;
    var MinIncrement = $(txtminIncre).val();
    if (highestbid < 1) {
        highestbid = StartValue;
    }
    if ($(txtbox).val().length === 0) {
        alert("invalid input");
        $(txtbox).focus();
    }
    else if ((parseFloat(txtboxdata) <= parseFloat(highestbid)) && (eventType !== "Reverse Auction") && (EventSubType !== "Rank Auction")) {
        alert("Please Enter Amount Higher Than The Highest Bid.");
        $(txtbox).val("");
        $(txtbox).focus();
    }
    else if ((parseFloat(txtboxdata) >= parseFloat(highestbid)) && (parseFloat(highestbid) !== 0) && (eventType === "Reverse Auction") && (EventSubType !== "Rank Auction")) {
        alert("Please Enter Amount Lower Than The Lowest Bid.");
        $(txtbox).val("");
        $(txtbox).focus();
    }
    else {
        var Towords = toWords($(txtbox).val());

        var remd = Math.trunc(((txtboxdata - StartValue).toFixed(2) * 100) % (MinIncrement * 100));
        // alert(remd);
        if (remd !== 0) {
            alert("Please enter Amount in Multiple of Min " + (eventType !== "Reverse Auction" ? "Increment" : "Decrement"));
            $(txtbox).val("");
            $(txtbox).focus();
            return;
        }


        //var Amountinwords = convert_number($(txtbox).val());
        var Amountinwords = "Rs." + convert_number($(txtbox).val()) + " only";
        var NumericAmount = $(txtbox).val();
        var diiv = 0;
        //alert(highestbid !==0 + ":" + StartValue + ":" + MinIncrement);
        diiv = (highestbid !== 0 ? highestbid : (StartValue === 0 ? MinIncrement : StartValue));
        diiv = (diiv === 0) ? 1 : diiv;
        var limedtedAmount = ((eventType === "Reverse Auction") ? diiv / txtboxdata : txtboxdata / diiv);
        if (limedtedAmount > 3 && EventSubType !== "Rank Auction") {
            alert("Your amount is " + ((eventType === "Reverse Auction") ? "lower" : "higher") + " than three times of " + ((eventType === "Reverse Auction") ? "lowest" : "highest") + " Bid. Please check once again the value.");

        }
        else {
            var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
            jConfirm(dynamicdata, 'Your Bid Details', function (r) {
                if (r === true) {
                    $.ajax({
                        type: "POST",
                        url: "JapaneseGrid_details.aspx/MyBid",
                        data: "{'SubEventId':'" + SubEventID + "','Amount':'" + txtboxdata + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        async: true,
                        success: function (r) {
                            $(txtbox).val("");
                            $("#GridView1 tbody").empty();
                            $("#GridView2 tbody").empty();
                            BindGrid();
                            for (var i = 0; i < listoautobiddetails.length; i++) {
                                if (txtbox === listoautobiddetails[i][1])
                                    $(txtbox).val("");
                                else
                                    $(listoautobiddetails[i][1]).val(listoautobiddetails[i][0]);
                            }
                            if (r.d === "invalidlogin") {
                                alert("You seems Logged Out of System. Please Login First");
                                location.href = "login.aspx";
                            }
                            else if (r.d === "bidequal")
                                alert("Your Current Bid is Equal to current auto bid Given By Someone. Please Quote " + (eventType !== "Reverse Auction" ? "Higher" : "Lower") + " bid to get this lot.");
                            else if (EventSubType !== "Rank Auction") {
                                if (r.d === "Invalid Higher")
                                    alert("Sorry your bid is higher than current bid");
                                else if (r.d === "Invalid Lower")
                                    alert("Sorry your bid is lower than current bid");
                            }
                            else if (r.d === "Already Processing") { alert("A bid is already in process. Please try again to enter your bid."); }
                            else {
                                if (r.d === "Invalid Higher")
                                    alert("You can not bid more than your last bid.");
                                else if (r.d === "Invalid Lower")
                                    alert("You can not bid less than your last bid.");
                            }
                        }
                    });
                }

            });
        }
    }

}
function getCookie(cname) {
    var name = cname + "=";
    var ca = document.cookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) === ' ') c = c.substring(1);
        if (c.indexOf(name) === 0) return c.substring(name.length, c.length);
    }
    return "";
}
function formatAMPM(date) {

    var elem = document.getElementById("para1");
    var hours = date.getHours();
    var minutes = date.getMinutes();
    var ampm = hours >= 12 ? 'pm' : 'am';
    hours = hours % 12;
    hours = hours ? hours : 12; // the hour '0' should be '12'
    minutes = minutes < 10 ? '0' + minutes : minutes;
    var strTime = hours + ':' + minutes + ' ' + ampm;
    return strTime;
}

function padstringdata(A) {
    if (A.length < 2)
        return "0" + A;
    else
        return A;
}
function AutoBid() {
    var Biddata = arguments[0];
    var SplitedData = Biddata.split('#');
    var EventID = SplitedData[0];
    var SubEventID = SplitedData[1];
    var Rowindex = SplitedData[3];
    var SpanName = "#spandata" + Rowindex;
    var SubeventName = $(SpanName).val();
    var txthighestbid = "#txthbidamount" + Rowindex;
    var highestbid = $(txthighestbid).val();
    var txtbox = "#txtbox" + Rowindex;
    var txtboxdata = $(txtbox).val();
    var _UserId = $("#txtuserid").val();
    var EventSubType = $("#txtSubType").val();
    var txtstvalue = "#txtstbid" + Rowindex;
    var StartValue = $(txtstvalue).val();
    var txtminIncre = "#txtminIncrement" + Rowindex;
    var MinIncrement = $(txtminIncre).val();
    if (highestbid < 1) {
        highestbid = StartValue;
    }

    if ($(txtbox).val().length === 0) {
        alert("invalid input");
        $(txtbox).focus();
    }
    var remd = (((txtboxdata - StartValue).toFixed(2) * 100) % (MinIncrement * 100));
    //alert(remd);
    if (remd !== 0) {
        if (EventSubType !== "Rank Auction") {
            alert("Please enter Amount in Multiple of Min " + (eventType !== "Reverse Auction" ? "Increment" : "Decrement"));
            $(txtbox).val("");
            $(txtbox).focus();
            return;
        }
    }
    else if ((parseFloat(txtboxdata) <= parseFloat(highestbid)) && (eventType !== "Reverse Auction")) {
        alert("Please Enter Amount Higher Than The Highest Bid.");
        $(txtbox).val("");
        $(txtbox).focus();
    }
    else if ((parseFloat(txtboxdata) >= parseFloat(highestbid)) && (eventType === "Reverse Auction")) {
        alert("Please Enter Amount Lower Than The Lowest Bid.");
        $(txtbox).val("");
        $(txtbox).focus();
    }
    else {
        var Amountinwords = "Rs. " + convert_number($(txtbox).val()) + " only";
        var NumericAmount = $(txtbox).val();
        var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
        jConfirm(dynamicdata, 'Your Auto Bid Details', function (r) {
            if (r === true) {
                $.ajax({
                    type: "POST",
                    url: "JapaneseGrid_details.aspx/AutoBid",
                    data: "{'EventId':'" + EventID + "', 'SubEventId':'" + SubEventID + "','Amount':'" + txtboxdata + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: false,
                    success: function (r) {
                        if (r.d === "invalidlogin") {
                            alert("You seems Logged Out of System. Please Login First");
                            location.href = "login.aspx";
                        }
                        else if (r.d === "Invalid" || r.d === "Lesser") {
                            alert("Your value is " + (eventType !== "Reverse Auction" ? "Lower" : "Higher") + " than auto bid given by other user for this Lot");
                            return;
                        }
                        else if (r.d === "Equal") {
                            alert("Your value is equal to auto bid given by other user for this Lot");
                            return;
                        }
                        else {
                            listoautobiddetails.push([$(txtbox).val(), txtbox]);
                            $(txtbox).val("");
                            $("#GridView1 tbody").empty();
                            $("#GridView2 tbody").empty();
                            BindGrid();
                            for (var i = 0; i < listoautobiddetails.length; i++) {
                                $(listoautobiddetails[i][1]).val(listoautobiddetails[i][0]);
                            }
                        }
                    }
                });
            }
        });
    }
}



function getAuctionMessage() {

    var EventID = $("#txtEvent").val();

    $.ajax({
        type: "POST",
        url: "JapaneseGrid_details.aspx/getAuctionMessage",
        data: "{'EventID':'" + EventID + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            //alert(JSON.stringify(r));
            auctionmessage.innerHTML = "<marquee>" + r.d + "</marquee>";
        }
    });

}
var eventType = "";
function BindGrid() {
    $("#GridView1 tbody").empty();
    //$("#GridView2 tbody").empty();
    var arrayOfSubEventID = [];
    var EventID = $("#txtEvent").val();
    var EventType = $("#txtType").val();
    var EventSubType = $("#txtSubType").val();
    //alert(EventType);
    $.ajax({
        type: "POST",
        url: "JapaneseGrid_details.aspx/Filldata",
        data: "{'EventId':'" + EventID + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {

            var rownum = 0;
            while (listofsubid.length > 0) {
                listofsubid.pop();
            }

            $("#sorrypan").hide();
            $("#bidpan").show();
            ItemType.innerText = (EventType === "Transportation Auction" ? "Destinations" : "Items");
            qtytruck.innerText = (EventType === "Transportation Auction" ? "Type of truck" : "Quantity");
            $("#GridView1").append("<tbody>");
            for (var i = 0; i < r.d.length; i++) {
                rownum = i + 1;
                eventType = r.d[i].SubEventType;
                //var drawdata = "<tr><td>" + r.d[i].EventName + "<br/><span style='color:black;'>" + r.d[i].SubEventName + "<span><input value=" + r.d[i].SubEventName + " type='text' id=" + 'spandata' + i + " style='display:none;'/></td><td><img src=" + r.d[i].ImagePath + "/></td><td><pre>" + r.d[i].Specifications + "</pre></td><td><b>Start&nbsp;Value</b><br/><span  style='color:blue;'>" + r.d[i].StartValue + "</span><br/><b>Min.&nbsp;Increment</b><br/><span  style='color:blue;'>" + r.d[i].Increment + "</span></td><td><input id=" + 'txtbox' + i + " type='text' onkeypress='return numericValidation(this);'/></td><td><button  type='button' id=" + r.d[i].EventID + '#' + r.d[i].ID + '#bidbutton#' + i + " class='me' onclick='MyBid(this.id);return false'>BID</button></td><td><button  type='button' id=" + r.d[i].EventID + '#' + r.d[i].ID + '#Autobidbutton#' + i + " class='me' onclick='AutoBid(this.id);return false'>Auto Bid</button></td></tr>";

                //#" + r.d[i].EventNo + "</p><hr />    //" + r.d[i].EventName + "</p><hr />
                $("#GridView1").append("<tr class='" + ((i % 2 === 0) ? "Odd" : "Even") + "'><td>" + r.d[i].SerialNo + "</td><td><p style='font-weight: bold; font-size: 15px; height: 28px !important; overflow: auto;line-height: 100%; margin: 0px !important;'> <b><p style='color:blue; height: 28px !important; font-weight: bold; overflow: auto;line-height: 100%; font-size: 15px; margin: 0px !important;'>#" + r.d[i].SubEventNo + "</p></b></td><td><p style='font-weight: bold; height: 28px !important; overflow: auto;line-height: 100%; margin: 0px !important;'> <b><p style='color:blue; height: 28px !important; font-weight: bold; overflow: auto;line-height: 100%; margin: 0px !important; font-size: 15px;'>" + r.d[i].SubLotName + "</p></b><input value=" + r.d[i].SubEventName + " type='text' id=" + 'spandata' + i + " style='display:none;'/></td><td>" + r.d[i].Quantity + "</td><td>" + r.d[i].Unit + "</td><td><b>Start&nbsp;Value</b><br/><b><span  style='color:blue;'><a href='#' class='tooltip'>" + r.d[i].StartValuestr + "<span>Rs. " + convert_number(r.d[i].StartValue) + " only</span></a></span></b><br/><hr /><b>Min&nbsp;" + (r.d[i].SubEventType === "Reverse Auction" ? "Decrement" : "Increment") + "</b><br/><b><span  style='color:blue;'><a href='#' class='tooltip'>" + (r.d[i].SubEventType === "Reverse Auction" ? (r.d[i].Increment * -1) : r.d[i].Incrementstr) + "<span>Rs. " + convert_number((r.d[i].suSubEventType === "Reverse Auction" ? (r.d[i].Increment * -1) : r.d[i].Incrementstr)) + " only</span></a></span></b></td><td><input type='hidden' value='" + r.d[i].decrement_time + "' id='inctime" + i + "' /><input type='hidden' value='" + r.d[i].StartStr + "' id='starttime" + i + "' /><input type='hidden' value='" + r.d[i].ID + "' id='txtsubevent" + i + "' /><div style='height:128px; overflow-y:auto;'><b>Start&nbsp;Time</b><br/>" + r.d[i].StartStr + "<br/><hr /><b>End Time</b><br/>" + r.d[i].EndStr + "</b><input value=" + r.d[i].StartValue + " type='text' id=" + 'txtstbid' + i + " style='display:none;' /><input value=" + r.d[i].Increment + " type='text' id=" + 'txtminIncrement' + i + " style='display:none;' /></div></td></tr>");
                listofsubid.push(r.d[i].ID);
                //BindGrid2(r.d[i].ID);

            }
            $("#GridView1").append("<tbody>");
            //alert(JSON.stringify(r.d));
            //bidtype.innerText = ((eventType ==="Reverse Auction") ? "Lowest" : "Highest") + " Price";
            bidtype.innerText = (EventSubType === "Rank Auction") ? "Current Rank" : ((eventType === "Reverse Auction") ? "Lowest" : "Highest") + " Price";
            if (r.d.length <= 0) {
                $("#bidpan").hide();
                $("#sorrypan").show();
                $.ajax({
                    type: "POST",
                    url: "JapaneseGrid_details.aspx/getDateTime",
                    data: "{'EventId':'" + EventID + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: true,
                    success: function (s) {
                        var dtSt = new Date(s.d[0]);
                        var dtEn = new Date(s.d[1]);
                        var active = new Date(s.d[2]);
                        var dtCur = new Date();
                        if (active == "0") {
                            strtAuct.innerHTML = "Auction has modified. it will start after approval";
                            $("#sorrypan").hide();
                            $("#startpan").show();
                        }
                        else if (dtCur < dtSt) {
                            var str = "";
                            var diff = dtSt - dtCur;
                            var totalseconds = dateDiff('s', diff);
                            str += dateDiff('h', diff) + " Hours ";
                            diff = diff - (dateDiff('h', diff) * 3600000);
                            str += dateDiff('n', diff) + " Minutes";
                            diff = diff - (dateDiff('n', diff) * 60000);
                            // var totalseconds = dateDiff('s', diff);
                            //str += dateDiff('s', diff) + "";
                            strtAuct.innerHTML = "Auction will be start after " + str + ". Please Stay Online.";
                            $("#sorrypan").hide();
                            $("#startpan").show();
                        }
                        else if (dtCur > dtEn) {
                            str = "";
                            diff = dtCur - dtEn;
                            totalseconds = dateDiff('s', diff);
                            str += dateDiff('h', diff) + " Hours ";
                            diff = diff - (dateDiff('h', diff) * 3600000);
                            str += dateDiff('n', diff) + " Minutes";
                            diff = diff - (dateDiff('n', diff) * 60000);
                            // var totalseconds = dateDiff('s', diff);
                            //str += dateDiff('s', diff) + "";
                            strtAuct.innerHTML = "Auction was closed " + str + " before";
                            $("#sorrypan").hide();
                            $("#startpan").show();
                        }

                    }
                });
            }
        }
    });
}
function BindGrid2() {
    $("#GridView2 tbody").empty();
    var tblstruct;

    var EventSubType = $("#txtSubType").val();
    $.ajax({
        type: "POST",
        url: "JapaneseGrid_details.aspx/GetData",
        data: "{'SubeventID':" + JSON.stringify(listofsubid) + "}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (r) {
            eventCount.value = r.d.length;
            for (var i = 0; i < r.d.length; i++) {
                var lastbid = r.d[i].lastbid;
                var highestbid = r.d[i].highestbid;
                var SubevntId = r.d[i].SubevntId;
                var extend = r.d[i].Extends;
                var display;
                var css;
                var highestbidinwords = "";
                var lastbidsinwords = "";
                if (lastbid !== "0.00")
                    lastbidsinwords = "Rs. " + convert_number(lastbid) + " only";
                if (highestbid !== "0.00")
                    highestbidinwords = "Rs. " + convert_number(highestbid) + " only";
                if ((lastbid === highestbid) && (lastbid !== "0.00")) {
                    css = 'eql';
                    display = 'none';
                }
                else if (lastbid !== highestbid) {
                    css = 'uneql';
                    display = 'block';
                }

                else {
                    css = 'fresh';
                    display = 'block';
                }

                if (r.d[i].rank1 < 0) display = 'none';
                var enddatetime = r.d[i].End;
                var resultseconds = Settime(new Date(enddatetime));
                var Remarks = r.d[i].Details;
                var dtSt = new Date(r.d[i].enddate + " " + r.d[i].endtime);
                var dtCur = new Date();
                var str = "";
                var diff = dtSt - dtCur;
                var totalseconds = dateDiff('s', diff);
                str += dateDiff('h', diff) + ":";
                diff = diff - (dateDiff('h', diff) * 3600000);
                str += dateDiff('n', diff) + ":";
                diff = diff - (dateDiff('n', diff) * 60000);
                totalseconds = dateDiff('s', diff);
                str += dateDiff('s', diff) + "";
                //alert(JSON.stringify(r.d[i]) + "Type: " + EventSubType);
                //$("#GridView2").append("<tr class='" + css + "'><td><a href='#' style='color:black; font-weight:bold;' class='tooltip'>" + lastbid + "<br/> <hr /><span>" + lastbidsinwords + "</span></a></td><td><a href='#' style='color:black; font-weight:bold;' class='tooltip'>" + highestbid + "<br/><hr /><span>" + highestbidinwords + "<input value=" + highestbid + " type='text' id=" + 'txthbidamount' + i + " style='display:none;'/></a></td><td>" + r.d[i].enddate + "<br/>" + r.d[i].endtime + "</td><td><input type='button'  id=" + SubevntId + '#rank1button#' + i + "  style='display:" + display + "' value=" + r.d[i].rank1 + " onclick='Rank1(this.id,this.value);return false'/></td><td>" + Remarks + "</td></tr>");
                var data = "<tr class='" + css + "'>" +
                            "<td>" +
                                "<a href='#' style='color:black; font-weight:bold;' class='tooltip'>" + lastbid + "<br/> <hr /><span>" + lastbidsinwords + "<input value=" + lastbid + " type='text' id=" + 'txtlbidamount' + i + " style='display:none;' /></span></a>" +
                            "</td>" +
                            "<td>" +
                                "<b>" + (EventSubType === "Rank Auction" ? r.d[i].CurrentRank : highestbid) + "<br/><hr />" +
                                    "<p style='height: 40px !important; overflow: auto;line-height: 100%; margin: 0px !important;'>" +
                                        +(EventSubType === "Rank Auction" ? ("Your Current Rank Is: " + r.d[i].CurrentRank) : highestbidinwords) +
                                        "<input value=" + highestbid + " type='text' id=" + 'txthbidamount' + i + " style='display:none;' />" +
                                    "</p>" +
                                "</b>" +
                            "</td>" +
                            "<td>" +
                                "<input id='evEnd" + i + "' value='" + r.d[i].enddate + " " + r.d[i].endtime + "' type='hidden' style='visibility:hidden;' />" + r.d[i].enddate + "<br/>" + r.d[i].endtime + "<br/>"
                "<span id='leftTime" + i + "'>Left Time:<br/></span>" +
            "</td>" +
            "<td>" +
                "<input type='button'  id=" + SubevntId + '#rank1button#' + i + "  style='display:" + display + "' value=" + (EventSubType === "Rank Auction") ? "Go For Rank 1" : r.d[i].rank1 + " onclick='Rank1(this.id," + r.d[i].rank1 + ");return false'/>" +
            "</td>" +
            "<td>" + Remarks + "</td></tr>";
                //console.log(data);
                var tt = $('#inctime' + i).val();
                $("#GridView2").append("<tr class='" + css + "'><td><a href='#' style='color:black; font-weight:bold;' class='tooltip'>" + lastbid + "<br/> <hr /><span>" + lastbidsinwords + "</span></a></td><td><a href='#' style='color:black; font-weight:bold;' class='tooltip'><b>" + (EventSubType === "Rank Auction" ? r.d[i].CurrentRank : highestbid) + "<br/><hr /><span>" + (EventSubType === "Rank Auction" ? ("Your Current Rank Is: " + r.d[i].CurrentRank) : highestbidinwords) + "</span></a><input value=" + highestbid + " type='text' id=" + 'txthbidamount' + i + " style='display:none;' /></b></td><td><input id='evEnd" + i + "' value='" + r.d[i].enddate + " " + r.d[i].endtime + "' type='hidden' /><!--" + r.d[i].enddate + "<br/>" + r.d[i].endtime + "<br/>--><span id='leftTime" + i + "'>Left Time:<br/></span><hr><span>Increment time:" + tt + " Min</span></td><td><input type='button'  id=" + SubevntId + '#rank1button#' + i + "  style='display:" + (EventSubType === "Rank Auction" ? "none" : display) + "' value=" + (EventSubType === "Rank Auction" ? "Go For Rank 1" : r.d[i].rank1) + " onclick='Rank1(this.id," + r.d[i].rank1 + ");return false'/><br/>Current Rank:" + r.d[i].CurrentRank + "</td><td style='display:none;'>" + Remarks + "</td></tr>");
            }

            //current_page++;
        }
    });

}
function Settime(dt) {
    var dat = new Date($("#divclock").html());
    //alert(dat);
    var str = "";
    var diff = dt - dat;
    var totalseconds = dateDiff('s', diff);
    str += dateDiff('h', diff) + ":";
    diff = diff - (dateDiff('h', diff) * 3600000);
    str += dateDiff('n', diff) + ":";
    diff = diff - (dateDiff('n', diff) * 60000);
    // var totalseconds = dateDiff('s', diff);
    str += dateDiff('s', diff) + "";
    //tim.innerText = str;
    //tim1.innerText = dt;
    return totalseconds;
}
function dateDiff(datepart, diff) {
    datepart = datepart.toLowerCase();
    var divideBy = {
        w: 604800000,
        d: 86400000,
        h: 3600000,
        n: 60000,
        s: 1000
    };

    return (Math.floor(diff / divideBy[datepart]) < 10 ? "0" + Math.floor(diff / divideBy[datepart]) : Math.floor(diff / divideBy[datepart]));
}
function RenderDate() {
    var Cdate = new Date();
    var day = Cdate.getDate();
    var month = Cdate.getMonth();
    var year = Cdate.getYear();
    var arr = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    return day + "-" + arr[month] + "-" + year;
}
function numericValidation(txtvalue) {
    var e = event || evt; // for trans-browser compatibility
    var charCode = e.which || e.keyCode;

    if (!(document.getElementById(txtvalue.id).value)) {
        if (charCode > 31 && (charCode < 48 || charCode > 57) && (charCode !== 190 || charCode !== 110))
            return false;
        return true;
    }
    else {
        var val = document.getElementById(txtvalue.id).value;
        if (charCode === 46 || (charCode > 31 && (charCode > 47 && charCode < 58) || (charCode === 190) || (charCode === 110))) {
            var points = 0;
            points = val.indexOf(".", points);
            if (points >= 1 && charCode === 46) {
                return false;
            }
            if (points === 1) {
                var lastdigits = val.substring(val.indexOf(".") + 1, val.length);
                if (lastdigits.length >= 2) {
                    return false;
                }
            }
            return true;
        }
        else {
            return false;
        }
    }
}

var th = ['', 'thousand', '', 'billion', 'trillion'];
var dg = ['zero', 'one', 'two', 'three', 'four', 'five', 'six', 'seven', 'eight', 'nine'];
var tn = ['ten', 'eleven', 'twelve', 'thirteen', 'fourteen', 'fifteen', 'sixteen', 'seventeen', 'eighteen', 'nineteen'];
var tw = ['twenty', 'thirty', 'forty', 'fifty', 'sixty', 'seventy', 'eighty', 'ninety'];

function toWords(s) {

    s = s.toString();
    s = s.replace(/[\, ]/g, '');
    if (s !== parseFloat(s)) return 'not a number';
    var x = s.indexOf('.');
    if (x === -1) x = s.length;
    if (x > 15) return 'too big';
    var n = s.split('');
    var str = '';
    var sk = 0;
    for (var i = 0; i < x; i++) {
        if ((x - i) % 3 === 2) {
            if (n[i] === '1') {
                str += tn[Number(n[i + 1])] + ' ';
                i++;
                sk = 1;
            } else if (n[i] !== 0) {
                str += tw[n[i] - 2] + ' ';
                sk = 1;
            }
        } else if (n[i] !== 0) {
            str += dg[n[i]] + ' ';
            if ((x - i) % 3 === 0) str += 'hundred ';
            sk = 1;
        }
        if ((x - i) % 3 === 1) {
            if (sk) str += th[(x - i - 1) / 3] + ' ';
            sk = 0;
        }
    }
    if (x !== s.length) {
        var y = s.length;
        str += 'point ';
        for (i = x + 1; i < y; i++) str += dg[n[i]] + ' ';
    }
    return str.replace(/\s+/g, ' ');

}

var iWords = ['Zero', ' One', ' Two', ' Three', ' Four', ' Five', ' Six', ' Seven', ' Eight', ' Nine'];
var ePlace = ['Ten', ' Eleven', ' Twelve', ' Thirteen', ' Fourteen', ' Fifteen', ' Sixteen', ' Seventeen', ' Eighteen', ' Nineteen'];
var tensPlace = ['', ' Ten', ' Twenty', ' Thirty', ' Forty', ' Fifty', ' Sixty', ' Seventy', ' Eighty', ' Ninety'];
var inWords = [];

var numReversed, inWords, actnumber, i, j;

function tensComplication() {
    'use strict';
    if (actnumber[i] === 0) {
        inWords[j] = '';
    } else if (actnumber[i] === 1) {
        inWords[j] = ePlace[actnumber[i - 1]];
    } else {
        inWords[j] = tensPlace[actnumber[i]];
    }
}
function test_skill(s) {
    debugger
    var junkVal = s;
    var Paise = junkVal.split('.');
    junkVal = Math.floor(junkVal);
    var obStr = new String(junkVal);
    numReversed = obStr.split("");
    actnumber = numReversed.reverse();
    //var Paise = junkVal.split('.');

    if (Number(junkVal) >= 0) {
        //do nothing
    }
    else {
        alert('wrong Number cannot be converted');
        return false;
    }
    if (Number(junkVal) === 0) {
        document.getElementById('container').innerHTML = obStr + '' + 'Rupees Zero Only';
        return false;
    }
    if (actnumber.length > 9) {
        alert('Oops!!!! the Number is too big to covertes');
        return false;
    }

    var iWords = ["Zero", " One", " Two", " Three", " Four", " Five", " Six", " Seven", " Eight", " Nine"];
    var ePlace = ['Ten', ' Eleven', ' Twelve', ' Thirteen', ' Fourteen', ' Fifteen', ' Sixteen', ' Seventeen', ' Eighteen', ' Nineteen'];
    var tensPlace = ['dummy', ' Ten', ' Twenty', ' Thirty', ' Forty', ' Fifty', ' Sixty', ' Seventy', ' Eighty', ' Ninety'];

    var iWordsLength = numReversed.length;
    var totalWords = "";
    var inWords = new Array();
    var finalWord = "";
    j = 0;
    for (i = 0; i < iWordsLength; i++) {
        switch (i) {
            case 0:
                if (actnumber[i] === 0 || actnumber[i + 1] === 1) {
                    inWords[j] = '';
                }
                else {
                    inWords[j] = iWords[actnumber[i]];
                }
                inWords[j] = inWords[j];
                break;
            case 1:
                tens_complication();
                break;
            case 2:
                if (actnumber[i] === 0) {
                    inWords[j] = '';
                }
                else if (actnumber[i - 1] !== 0 && actnumber[i - 2] !== 0) {
                    inWords[j] = iWords[actnumber[i]] + ' Hundred and';
                }
                else {
                    inWords[j] = iWords[actnumber[i]] + ' Hundred';
                }
                break;
            case 3:
                if (actnumber[i] === 0 || actnumber[i + 1] === 1) {
                    inWords[j] = '';
                }
                else {
                    inWords[j] = iWords[actnumber[i]];
                }
                if (actnumber[i + 1] !== 0 || actnumber[i] > 0) {
                    inWords[j] = inWords[j] + " Thousand";
                }
                break;
            case 4:
                tens_complication();
                break;
            case 5:
                if (actnumber[i] === 0 || actnumber[i + 1] === 1) {
                    inWords[j] = '';
                }
                else {
                    inWords[j] = iWords[actnumber[i]];
                }
                inWords[j] = inWords[j] + " Lakh";
                break;
            case 6:
                tens_complication();
                break;
            case 7:
                if (actnumber[i] === 0 || actnumber[i + 1] === 1) {
                    inWords[j] = '';
                }
                else {
                    inWords[j] = iWords[actnumber[i]];
                }
                inWords[j] = inWords[j] + " Crore";
                break;
            case 8:
                tens_complication();
                break;
            default:
                break;
        }
        j++;
    }

    function tens_complication() {
        if (actnumber[i] === 0) {
            inWords[j] = '';
        }
        else if (actnumber[i] === 1) {
            inWords[j] = ePlace[actnumber[i - 1]];
        }
        else {
            inWords[j] = tensPlace[actnumber[i]];
        }
    }
    inWords.reverse();
    for (i = 0; i < inWords.length; i++) {
        finalWord += inWords[i];
    }
    debugger
    if (Paise.length > 1) {
        finalWord += finalWord + " " + "Paise";
    }
    return finalWord;
    //document.getElementById('container').innerHTML=obStr+'  '+;

}
function paisa_conver() {
    var finalWord1 = test_skill();
    var finalWord2;
    var val = document.getElementById('rupees').value;

    if (val.indexOf('.') !== -1) {
        val = val.substring(val.indexOf('.') + 1, val.length);
        if (val.length === 0) {
            finalWord2 = "zero paisa only";
        }
        else {
            document.getElementById('rupees').value = val;
            finalWord2 = test_skill() + " paisa only";
        }
    }
    else {
        finalWord2 = "zero paisa only";
    }
    document.getElementById('container').innerHTML = finalWord1 + " and " + finalWord2;

}
function get_paisa(number) {
    var tn = parseInt(number / 10);
    number -= tn * 10;
    var one = Math.round(number % 10);
    number -= one;
    var res = "";
    var ones = Array("", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eightteen", "Nineteen");
    var tens = Array("", "", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eigthy", "Ninety");
    if (tn > 0 || one > 0) {
        if (!(res === "")) {
            res += " and ";
        }
        if (tn < 2) {
            res += ones[tn * 10 + one];
        }
        else {

            res += tens[tn];
            if (one > 0) {
                res += ("-" + ones[one]);
            }
        }
    }

    if (res === "") {
        res = "zero";
    }
    return " And " + res + " Paise ";
}
function convert_number(number) {
    var ActualNumber = number;

    if ((number < 0) || (number > 999999999)) {
        return "Number is out of range";
    }
    var Gn = Math.floor(number / 10000000);  /* Crore */
    number -= Gn * 10000000;
    ActualNumber -= Gn * 10000000;
    var kn = Math.floor(number / 100000);     /* lakhs */
    number -= kn * 100000;
    ActualNumber -= kn * 100000;
    var Hn = Math.floor(number / 1000);      /* thousand */
    number -= Hn * 1000;
    ActualNumber -= Hn * 1000;
    var Dn = Math.floor(number / 100);       /* Tens (deca) */
    number -= Dn * 100;
    ActualNumber -= Dn * 100;
    /* Ones */
    var tn = Math.floor(number / 10);
    number -= tn * 10;
    ActualNumber -= tn * 10;

    var one = Math.floor(number % 10);
    number -= one;
    ActualNumber -= one;

    var res = "";

    if (Gn > 0) {
        res += (convert_number(Gn) + " Crore");
    }
    if (kn > 0) {
        res += (((res === "") ? "" : " ") +
        convert_number(kn) + " Lakhs");
    }
    if (Hn > 0) {
        res += (((res === "") ? "" : " ") +
            convert_number(Hn) + " Thousand");
    }

    if (Dn) {
        res += (((res === "") ? "" : " ") +
            convert_number(Dn) + " hundred");
    }
    var ones = Array("", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eightteen", "Nineteen");
    var tens = Array("", "", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eigthy", "Ninety");
    if (tn > 0 || one > 0) {
        if (!(res === "")) {
            res += " and ";
        }
        if (tn < 2) {
            res += ones[tn * 10 + one];
        }
        else {

            res += tens[tn];
            if (one > 0) {
                res += ("-" + ones[one]);
            }
        }
    }

    if (res === "") {
        res = "zero";
    }
    if (ActualNumber !== 0)
        res = res + get_paisa(ActualNumber * 100);
    return res;
}