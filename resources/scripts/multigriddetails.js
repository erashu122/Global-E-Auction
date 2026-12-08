
$(document).ready(function () {

    BindGrid();
    getAuctionMessage();


});


var listofsubid = [];
var listoautobiddetails = [];
window.grid2Paused = false;
window.rank1InProgress = false;
window.isGrid2Running = false;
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
    if (!confirm("Are Your Sure for bidding to reach at Rank 1?"))
        return;
    //setTimeout(BidIntervals);
    window.grid2Paused = true;
    window.rank1InProgress = true;
    var ID = arguments[0];
    var SplidtedData = ID.split('#');
    var Amount = arguments[1];
    var Amountinwords = "Rs. " + convert_number(Amount) + " only";
    var NumericAmount = Amount;
    var SpanName = "#spandata" + SplidtedData[2];
    var SubeventName = $(SpanName).val();
    var dynamicdata = `<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>${Amountinwords}</td></tr><tr><td>Amount</td><td>:</td><td>${NumericAmount}</td></tr><tr><td>Item Name</td><td>:</td><td>${SubeventName}</td></tr></table>`;

    $.ajax({
        type: "POST",
        url: "multicurrency_details.aspx/MyBid",
        data: "{'SubEventId':'" + SplidtedData[0] + "','Amount':'" + (Amount / curramt).toFixed(4) + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {

            if (r.d === "invalidlogin") {
                alert("You seems Logged Out of System. Please Login First");
                location.href = "login.aspx";
            }
            else if (r.d === "bidequal") {
                alert("Your Current Bid is Equal to current auto bid Given By Someone. Please Quote " + (eventType !== "Reverse Auction" ? "Higher" : "Lower") + " bid to get this lot.");

            }
            window.grid2Paused = false;
            window.rank1InProgress = false;

            setTimeout(() => BindGrid(), 200);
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
    MinIncrement = (MinIncrement * curramt).toFixed(4);
    highestbid = (highestbid * curramt).toFixed(4);
    StartValue = (StartValue * curramt).toFixed(4);
    highestbid = (highestbid > 0) ? highestbid : StartValue;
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

        var remd = Math.trunc(((txtboxdata - StartValue).toFixed(4) * 100) % (MinIncrement * 100));

        if (remd !== 0) {
            alert("Please enter Amount in Multiple of Min " + (eventType !== "Reverse Auction" ? "Increment" : "Decrement"));
            $(txtbox).val("");
            $(txtbox).focus();
            return;
        }

        window.grid2Paused = true;
        var Amountinwords = "Rs." + convert_number(txtboxdata * curramt) + " only";
        var NumericAmount = $(txtbox).val();
        var diiv = 0;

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
                        url: "multicurrency_details.aspx/MyBid",
                        data: "{'SubEventId':'" + SubEventID + "','Amount':'" + (txtboxdata / curramt).toFixed(4) + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        async: true,
                        success: function (r) {
                            $(txtbox).val("");
                            window.grid2Paused = false;
                            setTimeout(() => {
                                BindGrid();
                            });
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
    StartValue = (StartValue * curramt).toFixed(4);
    highestbid = (highestbid * curramt).toFixed(4);
    MinIncrement = (MinIncrement * curramt).toFixed(4);
    if ($(txtbox).val().length === 0) {
        alert("invalid input");
        $(txtbox).focus();
    }
    window.grid2Paused = true;
    var remd = (((txtboxdata - StartValue).toFixed(4) * 100) % (MinIncrement * 100));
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
        var Amountinwords = "Rs. " + convert_number(txtboxdata * curramt) + " only";
        var NumericAmount = $(txtbox).val();
        var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
        jConfirm(dynamicdata, 'Your Auto Bid Details', function (r) {
            if (r === true) {
                $.ajax({
                    type: "POST",
                    url: "multicurrency_details.aspx/AutoBid",
                    data: "{'EventId':'" + EventID + "', 'SubEventId':'" + SubEventID + "','Amount':'" + (txtboxdata / curramt).toFixed(4) + "'}",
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
                            window.grid2Paused = false;
                            setTimeout(() => {
                                BindGrid();
                            });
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
        url: "multicurrency_details.aspx/getAuctionMessage",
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
    const $grid = $("#GridView1");
    //$("#GridView2 tbody").empty();
    var arrayOfSubEventID = [];
    var EventID = $("#txtEvent").val();
    var EventType = $("#txtType").val();
    var EventSubType = $("#txtSubType").val();
    //alert(EventType);
    $.ajax({
        type: "POST",
        url: "multicurrency_details.aspx/Filldata",
        data: "{'EventId':'" + EventID + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            const data = r.d;

            if (data == null || data.length === 0) {
                handleAuctionNotStartedOrEnded(EventID);
                return;
            }
            var rownum = 0;
            while (listofsubid.length > 0) {
                listofsubid.pop();
            }
            $("#startpan").hide();
            $("#sorrypan").hide();
            $("#bidpan").show();
            ItemType.innerText = (EventType === "Transportation Auction" ? "Destinations" : "Items");
            qtytruck.innerText = (EventType === "Transportation Auction" ? "Type of truck" : "Quantity");
            let html = "";

            for (var i = 0; i < r.d.length; i++) {
                rownum = i + 1;
                eventType = r.d[i].SubEventType;

                //#" + r.d[i].EventNo + "</p><hr />    //" + r.d[i].EventName + "</p><hr />
                html += `
<tr data-subeventid="${r.d[i].ID}" class="${i % 2 === 0 ? "Odd" : "Even"}">
  <td>${r.d[i].SerialNo}</td>
  <td>
    <p style="color:blue;font-weight: bold; font-size: 15px; height: 16px !important; overflow: auto; line-height: 100%; margin: 0px !important;">
      ${r.d[i].SubEventNo}
    </p>
  </td>
  <td style="vertical-align: bottom; height: 16px;">
    <p style="color:blue;font-weight: bold;  overflow-wrap: break-word; line-height: 1.2; margin: 0;">
      ${r.d[i].SubLotName}
    </p>
    <input value="${r.d[i].SubEventName}" type="text" id="spandata${i}" style="display:none;" />
  </td>
  <td>${r.d[i].Quantity}</td>
  <td>${r.d[i].Unit}</td>
  <td>
    <b>Start Value (${eventcurrency})</b><br/>
    <b>
      <span style="color:blue;">
        <a href="#" class="tooltip">
          ${r.d[i].StartValuestr}
          <span>Rs. ${convert_number(r.d[i].StartValue)} only</span>
        </a>
      </span>
    </b>
    <br/><hr/>
    <b>Min ${r.d[i].SubEventType === "Reverse Auction" ? `Decrement(${eventcurrency})` : `Increment(${eventcurrency})`}</b>
    <br/>
    <b>
      <span style="color:blue;">
        <a href="#" class="tooltip">
          ${r.d[i].SubEventType === "Reverse Auction" ? (r.d[i].Increment * -1) : r.d[i].Incrementstr}
          <span>Rs. ${convert_number(r.d[i].suSubEventType === "Reverse Auction" ? (r.d[i].Increment * -1) : r.d[i].Incrementstr)} only</span>
        </a>
      </span>
    </b>
  </td>
  <td>
    <b>Start Value (${currency})</b><br/>
    <b>
      <span style="color:blue;">
        <a href="#" class="tooltip">
          ${(r.d[i].StartValuestr * curramt).toFixed(4)}
          <span>Rs. ${convert_number(r.d[i].StartValue * curramt)} only</span>
        </a>
      </span>
    </b>
    <br/><hr/>
    <b>Min ${r.d[i].SubEventType === "Reverse Auction" ? `Decrement(${currency})` : `Increment(${currency})`}</b>
    <br/>
    <b>
      <span style="color:blue;">
        <a href="#" class="tooltip">
          ${r.d[i].SubEventType === "Reverse Auction"
                        ? (r.d[i].Increment * curramt * -1).toFixed(4)
                        : (parseFloat(r.d[i].Incrementstr) * curramt).toFixed(4)
                    }
          <span>
            Rs. ${convert_number(
                        r.d[i].suSubEventType === "Reverse Auction"
                            ? (r.d[i].Increment * curramt * -1).toFixed(4)
                            : (parseFloat(r.d[i].Incrementstr) * curramt).toFixed(4)
                    )
                    } only
          </span>
        </a>
      </span>
    </b>
  </td>
  <td>
    <input id="txtbox${i}" type="text" class="ingrid" onkeypress="return numericValidation(this);" />
  </td>
  <td>
    <button type="button" id="${r.d[i].EventID}#${r.d[i].ID}#bidbutton#${i}" class="me" onclick="MyBid(this.id); return false;">BID</button>
    <br/><hr/>
    <button type="button" id="${r.d[i].EventID}#${r.d[i].ID}#Autobidbutton#${i}" class="me" onclick="AutoBid(this.id); return false;">Auto Bid</button>
  </td>
  <td>
    <div style="height:px; overflow-y:auto; font-size:13px">
      <b>Start&nbsp;Time</b><br/>
      ${r.d[i].StartStr}<br/><hr/>
      <b>End Time</b><br/>
      ${r.d[i].EndStr}
      <input value="${r.d[i].StartValue}" type="text" id="txtstbid${i}" style="display:none;" />
      <input value="${r.d[i].Increment}" type="text" id="txtminIncrement${i}" style="display:none;" />
    </div>
  </td>
</tr>
`;

                listofsubid.push(r.d[i].ID);

            }

            //bidtype.innerText = (EventSubType === "Rank Auction") ? "Current Rank" : ((eventType === "Reverse Auction") ? "H1" : "H1") + " Price";
            $grid.find("tbody").remove();
            // Append new tbody with updated rows
            $grid.append(`<tbody>${html}</tbody>`);
        }
    });
}
function handleAuctionNotStartedOrEnded(EventID) {
    $.ajax({
        type: "POST",
        url: "grid_details.aspx/getDateTime",
        data: JSON.stringify({ EventId: EventID }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (s) {
            const dtSt = new Date(s.d[0]);
            const dtEn = new Date(s.d[1]);
            const dtCur = new Date();
            const active = s.d[2];
            let str = "", diff;
            if (dtCur < dtSt) {
                if (active == "0") {

                    $("#sorrypan").hide();
                    $("#bidpan").hide();
                    $("#startpan").show();
                    $("#strtAuct").text("Auction has modified. it will start after approval");
                }
                else {
                    diff = dtSt - dtCur;
                    str = dateDiff('h', diff) + " Hours " + dateDiff('n', diff - dateDiff('h', diff) * 3600000) + " Minutes";
                    $("#sorrypan").hide();
                    $("#bidpan").hide();
                    $("#startpan").show();
                    $("#strtAuct").text("Auction will start after " + str + ". Please Stay Online.");

                }
            } else if (dtEn == "Invalid Date" || dtCur > dtEn) {

                $("#bidpan").hide();
                $("#startpan").hide();
                $("#sorrypan").show();
            } else {
                $("#sorrypan").hide();
                $("#bidpan").show();
                $("#startpan").hide();
                //$("#strtAuct").text("Event has started but SubEvent will start shortly. ");

            }
        }
    });
}
function BindGrid2() {
    if (window.grid2Paused || window.rank1InProgress || window.isGrid2Running) {
        console.log("⏸️ BindGrid2 skipped");
        return;
    }

    window.isGrid2Running = true;
    const EventSubType = $("#txtSubType").val();

    $.ajax({
        type: "POST",
        url: "Grid_details.aspx/GetData",
        data: JSON.stringify({ SubeventID: listofsubid }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            eventCount.value = r.d.length;

            r.d.forEach((item, i) => {
                const {
                    lastbid,
                    highestbid,
                    SubevntId,
                    Extends: extend,
                    Details: Remarks,
                    enddate,
                    endtime,
                    rank1,
                    CurrentRank
                } = item;

                const rowId = `row_${SubevntId}`;
                const $row = $(`#${rowId}`);

                let css = 'fresh';
                let display = 'block';

                const lastBidNum = parseFloat(lastbid);
                const highestBidNum = parseFloat(highestbid);

                let highestbidinwords = highestBidNum !== 0 ? `Rs. ${convert_number(highestBidNum * curramt)} only` : "";
                let lastbidsinwords = lastBidNum !== 0 ? `Rs. ${convert_number(lastBidNum * curramt)} only` : "";

                if (lastbid === highestbid && lastBidNum !== 0) {
                    css = 'eql';
                    display = 'none';
                } else if (lastbid !== highestbid) {
                    css = 'uneql';
                    display = 'block';
                }

                if (rank1 < 0) display = 'none';

                const dtSt = new Date(`${enddate} ${endtime}`);
                const dtCur = new Date();
                const diff = dtSt - dtCur;

                const timeRemaining = `${dateDiff('h', diff)}:${dateDiff('n', diff % 3600000)}:${dateDiff('s', diff % 60000)}`;

                const rankValue = (rank1 * curramt).toFixed(4);
                const lastBidDisplay = (lastBidNum * curramt).toFixed(4);
                const highestBidDisplay = (highestBidNum * curramt).toFixed(4);

                const rankButtonDisplay = EventSubType === "Rank Auction" ? "none" : display;
                const rankButtonValue = EventSubType === "Rank Auction" ? "Go For Rank 1" : rankValue;
				if (diff<1) {
                     if ($row.length) {
                        $row.remove(); // immediate removal
                        $(`#GridView1 tbody tr[data-subeventid="${SubevntId}"]`).remove();
                        setTimeout(() => BindGrid(), 200); // delayed refresh for Grid1
                    }
                    return;
                }
                if ($row.length) {
                    // Update Last Bid
                    $row.attr("class", css);
                    const $lastBid = $row.find("td:eq(0) a");
                    const newLastBidHtml = `
        ${lastBidDisplay}<br/><hr/>
        <span>${lastbidsinwords}</span>
    `;
                    if ($lastBid.html().trim() !== newLastBidHtml.trim()) {
                        $lastBid.html(newLastBidHtml);
                    }

                    // Update Highest Bid / Rank
                    const $highBid = $row.find("td:eq(1) a");
                    const newHighBidHtml = `
        <b>${EventSubType === "Rank Auction" ? CurrentRank : highestBidDisplay}</b>
        <br/><hr/>
        <span>${EventSubType === "Rank Auction" ? `Your Current Rank Is: ${CurrentRank}` : highestbidinwords}</span>
    `;
                    if ($highBid.html().trim() !== newHighBidHtml.trim()) {
                        $highBid.html(newHighBidHtml);
                    }

                    // Update Raw Bid Number Cell (3rd td)
                    const $rawBid = $row.find("td:eq(2) b");
                    if ($rawBid.text().trim() !== highestbid) {
                        $rawBid.text(highestbid);
                    }

                    // Update Time Left
                    const $leftTime = $row.find(`#leftTime${i}`);
                    const newTimeLeft = `Left Time:<br> ${timeRemaining}`;
                    if ($leftTime.html().trim() !== newTimeLeft.trim()) {
                        $leftTime.html(newTimeLeft);
                    }

                    // Update Rank1 Button
                    const $rankBtn = $row.find("td:eq(4) input[type='button']");
                    $rankBtn.val(rankButtonValue);
                    $rankBtn.css("display", rankButtonDisplay);
                    $rankBtn.attr("onclick", `Rank1(this.id, ${rankValue}); return false;`);

                    // Update Current Rank below button
                    $row.find("td:eq(4)").contents().filter(function () {
                        return this.nodeType === 3; // text node
                    }).last()[0].nodeValue = `Current Rank: ${CurrentRank}`;
                }
                else {
                    const htmlRow = `
                    <tr id="${rowId}" class="${css}">
                        <td>
                            <a href="#" style="color:black; font-weight:bold;" class="tooltip">
                                ${lastBidDisplay}<br/><hr/>
                                <span>${lastbidsinwords}</span>
                            </a>
                            <input value="${lastbid}" type="text" id="txtlbidamount${i}" style="display:none;" />
                        </td>
                        <td>
                            <a href="#" style="color:black; font-weight:bold;" class="tooltip">
                                <b>${EventSubType === "Rank Auction" ? CurrentRank : highestBidDisplay}</b>
                                <br/><hr/>
                                <span>${EventSubType === "Rank Auction" ? `Your Current Rank Is: ${CurrentRank}` : highestbidinwords}</span>
                            </a>
                            <input value="${highestbid}" type="text" id="txthbidamount${i}" style="display:none;" />
                        </td>
                        <td><b>${highestbid}</b></td>
                        <td>
                            <input id="evEnd${i}" value="${enddate} ${endtime}" type="hidden" style="visibility:hidden;" />
                            <span id="leftTime${i}">Left Time:<br> ${timeRemaining}</span>
                        </td>
                        <td>
                            <input 
                                type="button"
                                id="${SubevntId}#rank1button#${i}"
                                style="display:${rankButtonDisplay}"
                                value="${rankButtonValue}"
                                onclick="Rank1(this.id, ${rankValue}); return false;" 
                            /><br/>Current Rank: ${CurrentRank}
                        </td>
                    </tr>
                `;


                    // Row doesn't exist – append
                    $("#GridView2 tbody").append(htmlRow);
                }
            });
        },
        complete: function () {
            window.isGrid2Running = false;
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