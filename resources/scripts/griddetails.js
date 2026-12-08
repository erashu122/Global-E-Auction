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
function getAuctionMessage() {
    var EventID = $("#txtEvent").val();

    $.ajax({
        type: "POST",
        url: "grid_details.aspx/getAuctionMessage",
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
setInterval(function () {
    getAuctionMessage();
}, 30000);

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

    $.ajax({
        type: "POST",
        url: "grid_details.aspx/MyBid",
        data: "{'SubEventId':'" + SplidtedData[0] + "','Amount':'" + Amount + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {

            // SignalR will update the row; no BindGrid2 polling.
            if (r.d === "invalidlogin") {
                alert("You seems Logged Out of System. Please Login First");
                location.href = "login.aspx";
            }
            else if (r.d === "bidequal") {
                alert("Your Current Bid is Equal to current auto bid Given By Someone. Please Quote " + (eventType !== "Reverse Auction" ? "Higher" : "Lower") + " bid to get this lot.");

            }
        }
    });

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
        if (limedtedAmount > 5 && EventSubType !== "Rank Auction") {
            alert("Your amount is " + ((eventType === "Reverse Auction") ? "lower" : "higher") + " than five times of " + ((eventType === "Reverse Auction") ? "decrement" : "increment") + " Amount. Please check once again the value.");

        }
        else {
            var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
            jConfirm(dynamicdata, 'Your Bid Details', function (r) {
                if (r === true) {
                    $.ajax({
                        type: "POST",
                        url: "grid_details.aspx/MyBid",
                        data: "{'SubEventId':'" + SubEventID + "','Amount':'" + txtboxdata + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        async: true,
                        success: function (r) {
                            $(txtbox).val("");

                            // SignalR broadcasts the update; no grid polling here.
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
                            else if (r.d === "InvalidBid")
                                alert("Your amount is " + ((eventType === "Reverse Auction") ? "lower" : "higher") + " than five times of " + ((eventType === "Reverse Auction") ? "decrement" : "increment") + " Amount. Please check once again the value.");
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
    var diiv = (highestbid !== 0 ? highestbid : (StartValue === 0 ? MinIncrement : StartValue));
    //diiv =  MinIncrement ;
    diiv = (diiv === 0) ? 1 : diiv;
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
    } else if ((eventType === "Reverse Auction" && Number(txtboxdata) < (Number(diiv) / 2)) || (eventType !== "Reverse Auction" && Number(txtboxdata) > (Number(diiv) * 2))) {

        alert(
            "Your auto bid amount is " +
            (eventType === "Reverse Auction" ? "less than one-half of the lowest bid." : "more than 2 times of  highest bid.") +
            " Please check the value and try again."
        );
    }
    else {
        var Amountinwords = "Rs. " + convert_number($(txtbox).val()) + " only";
        var NumericAmount = $(txtbox).val();
        var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
        jConfirm(dynamicdata, 'Your Auto Bid Details', function (r) {
            if (r === true) {
                var input = $(txtbox);
                if (input.data('autoBidPending')) return;
                input.data('autoBidPending', true);
                $.ajax({
                    type: "POST",
                    url: "grid_details.aspx/AutoBid",
                    data: "{'EventId':'" + EventID + "', 'SubEventId':'" + SubEventID + "','Amount':'" + txtboxdata + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        $(txtbox).val("");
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
                        else if (r.d === "notValid") {
                            alert(
                                "Your auto bid amount is " +
                                (eventType === "Reverse Auction" ? "less than one-half of the lowest bid." : "more than three times the highest bid.") +
                                " Please check the value and try again."
                            ); return;
                        }
                        else {
                            listoautobiddetails.push([$(txtbox).val(), txtbox]);
                            $(txtbox).val("");

                            // SignalR broadcasts the update; no grid polling here.
                            for (var i = 0; i < listoautobiddetails.length; i++) {
                                $(listoautobiddetails[i][1]).val(listoautobiddetails[i][0]);
                            }
                        }
                    },
                    complete: function () {
                        input.removeData('autoBidPending');
                    }
                });
            }
        });
    }
}


var eventType = "";
var auctionHub = null;
var auctionRows = {};
var auctionRowIndex = {};
var auctionSnapshotPending = false;
var auctionLastAttempt = 0;
var auctionLastRefresh = 0;
var auctionPushVersion = 0;
var auctionLive = false;

$(document).ready(function () {
    BindGrid();
});

function signalRDate(value) {
    if (!value) return null;
    if (value instanceof Date) return value;
    if (typeof value === "string") {
        var m = /\/Date\((\d+)(?:[+-]\d+)?\)\//.exec(value);
        if (m) return new Date(parseInt(m[1], 10));
    }
    return new Date(value);
}

function safeHtml(value) {
    return $('<div/>').text(value == null ? '' : value).html();
}

function getSubEventStart(item) {
    return signalRDate(item.Start) || signalRDate(item.StartStr);
}

function getSubEventEnd(item) {
    return signalRDate(item.End) || signalRDate(item.EndStr);
}

function auctionStatus(item) {
    var now = new Date();
    var start = getSubEventStart(item);
    var end = getSubEventEnd(item);
    if (end && now >= end) return 'closed';
    if (start && now < start) return 'pending';
    return 'live';
}

function formatLeftTime(end) {
    if (!end) return '--:--:--';

    var clockTime = $("#divclockTime").text().trim();
    var now;

    if (clockTime !== "") {
        var parts = clockTime.match(/^(\d{1,2}):(\d{2}):(\d{2})\s*(AM|PM)$/i);

        if (parts) {
            var h = parseInt(parts[1], 10);
            var m = parseInt(parts[2], 10);
            var s = parseInt(parts[3], 10);
            var ampm = parts[4].toUpperCase();

            if (ampm === "PM" && h !== 12) h += 12;
            if (ampm === "AM" && h === 12) h = 0;

            var clockDate = new Date();
            clockDate.setHours(h, m, s, 0);

            now = clockDate.getTime();
        } else {
            now = new Date().getTime();
        }
    } else {
        now = new Date().getTime();
    }

    var seconds = Math.floor((end.getTime() - now) / 1000);

    if (seconds <= 0) return 'CLOSED';

    var hours = Math.floor(seconds / 3600);
    var minutes = Math.floor((seconds % 3600) / 60);
    var secs = seconds % 60;

    return padstringdata(String(hours)) + ':' +
        padstringdata(String(minutes)) + ':' +
        padstringdata(String(secs));
}
function setAuctionRowState(row, item) {
    var status = auctionStatus(item);
    row.removeClass('auction-live auction-pending auction-closed');
    row.addClass('auction-' + status);
    row.find('.auction-status').removeClass('status-live status-pending status-closed').addClass('status-' + status)
        .text(status === 'live' ? 'LIVE' : status === 'pending' ? 'WAITING' : 'CLOSED');

    var disabled = status !== 'live';
    var end = getSubEventEnd(item);
    var leftTime = row.find('.left-time');
    row.find('.bid-input, .bid-button, .autobid-button, .rank1-button').prop('disabled', disabled);
    leftTime.text(status === 'closed' ? 'CLOSED' : formatLeftTime(end));

    var seconds = end
        ? Math.floor((end.getTime() - new Date().getTime()) / 1000)
        : -1;

    leftTime.toggleClass(
        'auction-bling',
        status === 'live' && seconds > 0 && seconds < 120
    );
}

function renderAuctionRow(item, bid, index) {
    var id = String(item.ID);
    auctionRows[id] = { item: item, bid: bid || null, myRank: bid && bid.CurrentRank };
    auctionRowIndex[id] = index;

    var reverse = item.SubEventType === 'Reverse Auction' || item.SubEventType === 'Dutch Auction';
    var bidTypeText = $('#txtSubType').val() === 'Rank Auction' ? 'Current Rank' : (reverse ? 'Lowest' : 'Highest') + ' Price (Rs.)';
    $('#bidtype').text(bidTypeText);

    var lastbid = bid && bid.lastbid ? bid.lastbid : '0.00';
    var highestbid = bid && bid.highestbid ? bid.highestbid : '0.00';
    var currentRank = bid && bid.CurrentRank != null ? bid.CurrentRank : 0;

    var rowClass = index % 2 === 0 ? 'Odd' : 'Even';
    var rankHidden = $('#txtSubType').val() === 'Rank Auction' || currentRank == 1;
    var startValue = item.StartValue || 0;
    var increment = item.Increment || 0;
    var incText = reverse ? (increment * -1) : (item.Incrementstr || increment);
    var rank1 = bid && bid.rank1 != null && bid.rank1 !== ''
        ? bid.rank1
        : (parseFloat(startValue) + parseFloat(increment));

    var row = $('<tr/>', { id: 'auctionRow_' + id, 'class': rowClass });

    row.append($('<td/>').html(safeHtml(item.SerialNo)));
    row.append($('<td/>').html('<b style="color:blue">#' + safeHtml(item.SubEventNo) + '</b>'));
    row.append($('<td/>').html('<span class="itemname" style="color:blue">' + safeHtml(item.SubLotName) + '</span><input value="' + safeHtml(item.SubEventName) + '" type="hidden" id="spandata' + index + '" />'));
    row.append($('<td/>').text(item.Quantity == null ? '' : item.Quantity));
    row.append($('<td/>').text(item.Unit == null ? '' : item.Unit));
    row.append($('<td/>').html('<b>Start Value</b><br/><b style="color:blue">' + safeHtml(item.StartValuestr) + '</b><hr/><b>Min ' + (reverse ? 'Decrement' : 'Increment') + '</b><br/><b style="color:blue">' + safeHtml(incText) + '</b><input value="' + safeHtml(startValue) + '" type="hidden" id="txtstbid' + index + '"/><input value="' + safeHtml(increment) + '" type="hidden" id="txtminIncrement' + index + '"/>'));
    var input = $('<input id="txtbox' + index + '" class="ingrid bid-input" type="text" onkeypress="return numericValidation(this);"/>');
    var bidButton = $('<button/>', { type: 'button', 'class': 'me bid-button', text: 'BID' }).attr('id', item.EventID + '#' + item.ID + '#bidbutton#' + index).attr('onclick', 'MyBid(this.id);return false;');
    var autoButton = $('<button/>', { type: 'button', 'class': 'me autobid-button', text: 'Auto Bid' }).attr('id', item.EventID + '#' + item.ID + '#Autobidbutton#' + index).attr('onclick', 'AutoBid(this.id);return false;');
    row.append($('<td/>').append(input).append(bidButton).append('<br/><hr/>').append(autoButton));
    row.append($('<td/>', { 'class': 'my-last-bid' }).html(safeHtml(lastbid)));
    row.append($('<td/>', { 'class': 'current-bid' }).html(
        $('#txtSubType').val() === 'Rank Auction'
            ? '<span class="current-rank-value">' + safeHtml(currentRank) + '</span>'
            : '<span class="bid-tooltip" data-tooltip="' +
            safeHtml(
                highestbid === '0.00'
                    ? ''
                    : 'Rs. ' + convert_number(highestbid) + ' only'
            ) +
            '">' +
            safeHtml(highestbid) +
            '</span><input value="' + safeHtml(highestbid) + '" type="hidden" id="txthbidamount' + index + '"/><input value="' + safeHtml(lastbid) + '" type="hidden" id="txtlbidamount' + index + '"/>'
    ));
    row.append($('<td/>', { 'class': 'left-time-cell' }).html('<span class="left-time">--:--:--</span><br/><span class="auction-status auction-status-label"></span>'));



    var buttonText = $('#txtSubType').val() === 'Rank Auction'
        ? 'Go For Rank 1'
        : rank1;




    var rankButton = $(
        '<button type="button" ' +
        'class="me rank1-button" ' +
        'id="' + item.ID + '#rank1button#' + index + '" ' +
        'value="' + rank1 + '" ' +
        'onclick="Rank1(this.id,this.value);return false;">' +
        buttonText +
        '</button>'
    );


    if (rankHidden) rankButton.hide();
    row.append($('<td/>').append(rankButton).append('<br/>Current Rank: <span class="currentrank">' + safeHtml(currentRank) + '</span>'));

    row.append($('<td/>').html('<b>Start</b><br/>' + safeHtml(item.StartStr) + '<hr/><b>End</b><br/><span class="row-end-time">' + safeHtml(item.EndStr) + '</span>'));

    $('#AuctionGrid tbody').append(row);
    updateAuctionRankColor(row, auctionRows[id]);
    setAuctionRowState(row, item);
    return row;
}

function updateAuctionRankColor(row, state) {
    var rank = Number(state.myRank);
    var hasBids = state.bid && Number(state.bid.BidsCount) > 0;
    row.toggleClass('rankone', rank === 1);
    row.toggleClass('ranknone', rank !== 1 && (rank > 1 || !!hasBids));
}

function updateBidCell(subEventId, bid) {
    var id = String(subEventId);
    var state = auctionRows[id];
    var row = $('#auctionRow_' + id);
    if (!state || !row.length) return;

    state.bid = bid || state.bid;
    var b = state.bid || {};
    var highestbid = b.highestbid || '0.00';
    var rank1 = b.rank1 == null ? '' : b.rank1;
    var isRankAuction = $('#txtSubType').val() === 'Rank Auction';

    // IMPORTANT: auctionUpdated is common data. Never put another bidder's
    // lastbid/current-rank into this browser. Those values come from
    // auctionMyBidUpdated (personal SignalR event).
    if (!isRankAuction) {
        row.find('.current-bid').html(
            '<span class="bid-tooltip" data-tooltip="' +
            safeHtml(
                highestbid === '0.00'
                    ? ''
                    : 'Rs. ' + convert_number(highestbid) + ' only'
            ) +
            '">' +
            safeHtml(highestbid) +
            '</span>' +
            '<input value="' + safeHtml(highestbid) + '" type="hidden" id="txthbidamount' + auctionRowIndex[id] + '"/>'
        );
    }

    var rb = row.find('.rank1-button');

    rb.val(rank1);
    var eventTypeValue = $('#txtType').val();
    eventTypeValue = (eventTypeValue == "Transportation Auction") ? "Reverse Auction" : eventTypeValue;

    if (!isRankAuction && rank1 !== '' && parseFloat(rank1) >= 0) {
        if (eventTypeValue === "Reverse Auction" && parseFloat(highestbid) === 0) {
            rb.text("Accept Price");
            rb.attr("onclick", "acceptbid(this.id); return false;");
        } else {
            rb.text(rank1);
            rb.attr("onclick", "Rank1(this.id, this.value); return false;");
        }
        if (state.myRank == null || parseInt(state.myRank, 10) !== 1) {
            rb.show();
        }
    } else {
        rb.hide();
    }


    // Keep the user's own LastBid/CurrentRank untouched here.
    updateAuctionRankColor(row, state);
    setAuctionRowState(row, state.item);
}

function updateAuctionPanels() {
    var ids = Object.keys(auctionRows);

    if (!ids.length) {
        $('#bidpan').hide();
        $('#startpan').hide();
        $('#sorrypan').show();
        return;
    }

    var hasLive = false;
    var hasPending = false;
    var hasOpen = false;
    var earliestStart = null;

    ids.forEach(function (id) {
        var item = auctionRows[id].item;
        var status = auctionStatus(item);
        if (status === 'live') {
            hasLive = true;
            hasOpen = true;
        } else if (status === 'pending') {
            hasPending = true;
            hasOpen = true;
            var st = getSubEventStart(item);
            if (st && (!earliestStart || st < earliestStart)) earliestStart = st;
        }
    });

    // ALL lots are closed -> Sorry panel.
    if (!hasOpen) {
        $('#bidpan').hide();
        $('#startpan').hide();
        $('#sorrypan').show();
        return;
    }

    // No lot has started yet -> Start panel.
    if (!hasLive && hasPending) {
        $('#bidpan').hide();
        $('#sorrypan').hide();
        $('#startpan').show();

        if (earliestStart) {
            $('#strtAuct').text(
                'Auction will start on ' +
                earliestStart.toLocaleDateString() + ' at ' +
                earliestStart.toLocaleTimeString()
            );
        } else {
            $('#strtAuct').text('Auction has not started yet.');
        }
        return;
    }

    // At least one lot is live -> show bidding window.
    $('#startpan').hide();
    $('#sorrypan').hide();
    $('#bidpan').show();
}

function applyPersonalBidData(update) {
    if (!update) return;

    var row = $('#auctionRow_' + update.SubEventId);
    if (!row.length) return;

    var state = auctionRows[String(update.SubEventId)];
    if (state) {
        state.myRank = update.CurrentRank || '0';
        state.myLastBid = update.LastBid || '0.00';
        updateAuctionRankColor(row, state);
    }
    row.find('.my-last-bid').text(update.LastBid || '0.00');
    row.find('.currentrank').text(update.CurrentRank || '0');
    row.find('.current-rank-value').text(update.CurrentRank || '0');

    var rankButton = row.find('.rank1-button');
    rankButton.val(update.Rank1 == null ? '' : update.Rank1);

    if ($('#txtSubType').val() === 'Rank Auction') {
        rankButton.hide();
    } else if (parseInt(update.CurrentRank || '0', 10) === 1) {
        rankButton.hide();
    } else {
        rankButton.show();
        var eventTypeValue = $('#txtType').val();
        eventTypeValue = (eventTypeValue == "Transportation Auction") ? "Reverse Auction" : eventTypeValue;


        if (eventTypeValue === "Reverse Auction" && parseFloat(row.find('.bid-tooltip').text()) === 0) {
            rankButton.text("Accept Price");
            rankButton.attr("onclick", "acceptbid(this.id); return false;");
        } else {
            rankButton.text(update.Rank1 == null ? '' : update.Rank1);
            rankButton.attr("onclick", "Rank1(this.id, this.value); return false;");
        }

    }
}


function updateAuctionCountdowns() {
    Object.keys(auctionRows).forEach(function (id) {
        var state = auctionRows[id];
        var row = $('#auctionRow_' + id);
        if (!row.length) return;
        setAuctionRowState(row, state.item);
    });
    if (Object.keys(auctionRows).length > 0) {
        updateAuctionPanels();
    }
    //updateAuctionPanels();
}

var signalRPopupShown = false;
var signalRHandlersRegistered = false;

function showSignalRDisconnectPopup() {
    if (signalRPopupShown) return;

    signalRPopupShown = true;

    var reloadPage = confirm(
        "Bidding updates are delayed. Please refresh your page.\n\n" +
        "Click OK to refresh."
    );

    if (reloadPage) {
        window.location.reload();
    }
}

function setAuctionConnectionStatus(text, status) {
    $('#auctionConnectionStatus').text(text).attr('data-status', status);
}

function noteAuctionPush() {
    auctionPushVersion++;
    auctionLastRefresh = Date.now();
    signalRPopupShown = false;
    setAuctionConnectionStatus('Live updates', 'live');
}

function refreshAuctionBids(force) {
    if (!listofsubid.length || auctionSnapshotPending || document.hidden)
        return;

    var now = Date.now();
    if (now - auctionLastRefresh >= 20000) {
        setAuctionConnectionStatus('Updates delayed', 'delayed');
        showSignalRDisconnectPopup();
    }
    if (!force && now - auctionLastAttempt < (auctionLive ? 12000 : 3000))
        return;

    auctionLastAttempt = now;
    auctionSnapshotPending = true;
    var pushVersion = auctionPushVersion;
    $.ajax({
        type: 'POST',
        url: 'grid_details.aspx/GetData',
        data: JSON.stringify({ EventId: $('#txtEvent').val(), SubeventID: listofsubid }),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        timeout: 7000,
        success: function (response) {
            var bids = response.d;
            if (!Array.isArray(bids) || !bids.length)
                return;

            auctionLastRefresh = Date.now();
            signalRPopupShown = false;
            setAuctionConnectionStatus(auctionLive ? 'Live updates' : 'Auto-refresh active', auctionLive ? 'live' : 'refresh');
            if (pushVersion !== auctionPushVersion)
                return;

            bids.forEach(function (bid) {
                var state = auctionRows[String(bid.SubevntId)];
                if (!state)
                    return;

                var endText = bid.enddate + ' ' + bid.endtime;
                var end = signalRDate(endText);
                if (end && !isNaN(end.getTime())) {
                    state.item.End = end;
                    $('#auctionRow_' + bid.SubevntId).find('.row-end-time').text(endText);
                }
                updateBidCell(bid.SubevntId, bid);
                applyPersonalBidData({
                    SubEventId: bid.SubevntId,
                    LastBid: bid.lastbid,
                    CurrentRank: bid.CurrentRank,
                    Rank1: bid.rank1
                });
            });
        },
        complete: function () {
            auctionSnapshotPending = false;
        }
    });
}

function connectAuctionSignalR(eventId) {
    if (!window.jQuery || !$.connection || !$.connection.auctionHub) {
        console.error('SignalR AuctionHub is not available. Check /signalr/hubs and OWIN Startup.');
        return;
    }
    auctionHub = $.connection.auctionHub;
    auctionHub.client.auctionUpdated = function (update) {
        if (!update) return;
        if (!auctionRows[String(update.SubEventId)]) return;
        noteAuctionPush();
        updateBidCell(update.SubEventId, update.Bid);
        if (update.EndDate && update.EndTime) {
            var state = auctionRows[String(update.SubEventId)];
            if (state) {
                state.item.EndDate = update.EndDate;
                state.item.EndTime = update.EndTime;
                state.item.End = update.End || update.EndText;
                var row = $('#auctionRow_' + update.SubEventId);
                row.find('.row-end-time').text(update.EndText || (update.EndDate + ' ' + update.EndTime));
            }
        }
        updateAuctionCountdowns();
    };
    auctionHub.client.auctionMyBidUpdated = function (update) {
        if (!update || !auctionRows[String(update.SubEventId)]) return;
        noteAuctionPush();
        applyPersonalBidData(update);
    };
    auctionHub.client.auctionClosed = function (subEventId) {
        var state = auctionRows[String(subEventId)];
        if (state) setAuctionRowState($('#auctionRow_' + subEventId), state.item);
    };

    auctionHub.client.subItemTimeChanged = function (data) {
        if (!data) return;

        var id = String(data.SubEventId);
        var row = $("#auctionRow_" + id);
        var state = auctionRows[id];

        if (!row.length || !state) return;
        noteAuctionPush();

        // Updated end time parse karo
        var endText = data.EndText || (data.EndDate + "T" + data.EndTime);
        var endTime = signalRDate(endText);

        if (!endTime || isNaN(endTime.getTime())) {
            console.error("Invalid end time:", endText);
            return;
        }

        // IMPORTANT: countdown jis object se time read karta hai,
        // usi object ko update karo.
        state.item.End = endTime;
        state.item.EndDate = data.EndDate;
        state.item.EndTime = data.EndTime;
        state.item.EndStr = data.endText;

        // Agar start time bhi change hua hai
        // if (data.StartText) {
        // var startTime = signalRDate(data.StartText);

        // if (startTime && !isNaN(startTime.getTime())) {
        // state.item.Start = startTime;
        // state.item.StartStr = data.StartText;
        // state.item.StartDate = data.StartText.substring(0, 10);
        // }
        // }

        row.find(".row-end-time").text((data.EndDate + " " + data.EndTime));

        // Status aur left-time turant recalculate karo
        updateAuctionCountdowns();
    };


    var hubConnection = $.connection.hub;
    var reconnectTimer = null;

    function retryLiveUpdates() {
        if (reconnectTimer !== null) return;
        reconnectTimer = window.setTimeout(function () {
            reconnectTimer = null;
            if (hubConnection.state === $.signalR.connectionState.connected) {
                joinAuction();
            } else if (hubConnection.state === $.signalR.connectionState.disconnected) {
                startConnection();
            }
        }, 15000);
    }

    // Register handlers only once
    if (!signalRHandlersRegistered) {

        signalRHandlersRegistered = true;

        // Connection lost: SignalR is attempting to reconnect
        hubConnection.reconnecting(function () {
            auctionLive = false;
            refreshAuctionBids(true);
        });

        // Connection restored successfully
        hubConnection.reconnected(function () {
            console.log("SignalR reconnected successfully.");

            joinAuction();
        });

        // Reconnection attempts have ended
        hubConnection.disconnected(function () {
            console.error("SignalR disconnected.");

            auctionLive = false;
            refreshAuctionBids(true);
            retryLiveUpdates();
        });
    }

    function joinAuction() {
        auctionHub.server.joinAuction(String(eventId)).done(function () {
            auctionLive = true;
            window.clearTimeout(reconnectTimer);
            reconnectTimer = null;
            refreshAuctionBids(true);
        }).fail(function () {
            auctionLive = false;
            refreshAuctionBids(true);
            retryLiveUpdates();
        });
    }

    function startConnection() {
        hubConnection.start().done(joinAuction).fail(function (error) {
            console.error("SignalR connection failed:", error);
            refreshAuctionBids(true);
            retryLiveUpdates();
        });
    }

    startConnection();
}
function BindGrid() {
    var eventId = $('#txtEvent').val();
    var eventTypeValue = $('#txtType').val();
    eventTypeValue = (eventTypeValue == "Transportation Auction") ? "Reverse Auction" : eventTypeValue;
    var eventSubTypeValue = $('#txtSubType').val();
    $('#AuctionGrid tbody').empty();
    auctionRows = {};
    auctionRowIndex = {};
    listofsubid = [];

    $.ajax({
        type: 'POST',
        url: 'grid_details.aspx/Filldata',
        data: JSON.stringify({ EventId: eventId }),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        timeout: 12000,
        beforeSend: function () {
            $('#loadingMessage').show();
        },
        success: function (r) {
            var items = r.d || [];
            $('#sorrypan').hide();
            $('#startpan').hide();
            $('#bidpan').hide();
            $('#ItemType').text(eventTypeValue === 'Transportation Auction' ? 'Destinations' : 'Items');
            $('#qtytruck').text(eventTypeValue === 'Transportation Auction' ? 'Type of truck' : 'Quantity');
            items.forEach(function (item, i) {
                eventType = item.SubEventType;
                listofsubid.push(String(item.ID));
                renderAuctionRow(item, null, i);
            });
            eventCount.value = items.length;
            updateAuctionPanels();

            if (!items.length) {
                setAuctionConnectionStatus('No lots available', 'delayed');
                $('#bidpan').hide();
                $('#sorrypan').show();
                return;
            }

            auctionLastRefresh = Date.now();
            refreshAuctionBids(true);
            connectAuctionSignalR(eventId);
            window.setInterval(function () { refreshAuctionBids(false); }, 3000);
            document.addEventListener('visibilitychange', function () {
                if (!document.hidden) {
                    auctionLastRefresh = Date.now();
                    refreshAuctionBids(true);
                }
            });
        },
        error: function () {
            setAuctionConnectionStatus('Updates delayed', 'delayed');
            showSignalRDisconnectPopup();
        },

        complete: function () {
            $("#loadingMessage").hide();
        }
    });
}


function BindGrid2() {
    updateAuctionCountdowns();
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

function acceptbid(btnId) {
    if (!confirm("Are you sure you want to accept item start price?")) return;

    const parts = btnId.split('#');
    const subEventId = parts[0];
    const index = parts[2];
    $.ajax({
        type: "POST",
        url: "grid_details.aspx/acceptbid",
        data: JSON.stringify({ SubEventId: subEventId }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (r) {
            if (r.d === "Invalid") {
                alert("Invalid Acceptance");

            }
        }
    });
}
