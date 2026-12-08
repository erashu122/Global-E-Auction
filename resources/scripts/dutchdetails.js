var start = false;
$(document).ready(function () {
    BindGrid();
    getAuctionMessage();
    
});

function DisplayDateTime() {


    var SubEventID = $('#evtid').val();
    $.ajax({
        type: "POST",
        url: "dutchGrid_details.aspx/MyBid",
        data: "{'SubEventId':'" + SubEventID + "','Amount':'" + 0 + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            //$("#GridView1 tbody").empty();
            //BindGrid();
            BindGrid2();


        }
    });
}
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
        url: "dutchGrid_details.aspx/MyBid",
        data: "{'SubEventId':'" + SplidtedData[0] + "','Amount':'" + Amount + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            if (r.d==="Sucess") {
                $("#bidpan").hide();
                $("#sorrypan").show();
                var EventID = $("#txtEvent").val();
                $.ajax({
                    type: "POST",
                    url: "dutchGrid_details.aspx/getDateTime",
                    data: "{'EventId':'" + EventID + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    async: true,
                    success: function (s) {
                        window.location.reload();
                    }
                });
            }
            else {
                BindGrid();

                if (r.d === "invalidlogin") {
                    alert("You seems Logged Out of System. Please Login First");
                    location.href = "login.aspx";
                }
                else if (r.d === "bidequal") {
                    alert("Your Current Bid is Equal to current auto bid Given By Someone. Please Quote " + (eventType !== "Dutch Auction" ? "Higher" : "Lower") + " bid to get this lot.");

                }
            }
        }
    });
    
};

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




function getAuctionMessage() {

    var EventID = $("#txtEvent").val();

    $.ajax({
        type: "POST",
        url: "dutchGrid_details.aspx/getAuctionMessage",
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
    const EventID = $("#txtEvent").val();
    const EventType = $("#txtType").val();
    const EventSubType = $("#txtSubType").val();

    // Remove old tbody to prevent duplicate rows
    

    // Clear the listofsubid array (make sure it's declared globally once)
    listofsubid.length = 0;

   $.ajax({
        type: "POST",
        url: "dutchGrid_details.aspx/Filldata",
        data: "{'EventId':'" + EventID + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            const data = r.d;
            if (data == null) return;
            if (data.length === 0) {
               handleAuctionNotStartedOrEnded(EventID);
                return;
            }
            $("#startpan").hide();
            $("#sorrypan").hide();
            $("#bidpan").show();
            ItemType.innerText = (EventType === "Transportation Auction" ? "Destinations" : "Items");
            qtytruck.innerText = (EventType === "Transportation Auction" ? "Type of truck" : "Quantity");
            let html = "";
            for (var i = 0; i < data.length; i++) {const item = data[i];
                listofsubid.push(item.ID);
                eventType = item.SubEventType;
                const incrementVal = item.SubEventType === "Dutch Auction"
                    ? (item.Increment * -1)
                    : item.Incrementstr;
                const incrementWords = convert_number(item.Increment);
                html += `
<tr class="${i % 2 === 0 ? "Odd" : "Even"}">
    <td>${item.SerialNo}</td>
    <td>
        <p style="color:blue; height:28px; font-weight:bold; overflow:auto; line-height:100%; font-size:15px; margin:0;">
            #${item.SubEventNo}
        </p><input id='evtid' value= "${item.ID}" type='hidden' style='visibility:hidden;' />
    </td>
    <td>
        <p style="color:blue; height:28px; font-weight:bold; overflow:auto; line-height:100%; font-size:15px; margin:0;">
            ${item.SubLotName}
        </p>
        <input value="${item.SubEventName}" type="hidden" id="spandata${i}" />
    </td>
    <td>${item.Quantity}</td>
    <td>${item.Unit}</td>
    <td>
        <b>Start Value</b><br/>
        <span style="color:blue; font-weight:bold;">
            <a href="#" class="tooltip">${item.StartValuestr}</a>
        </span>
        <hr />
        <b>Min ${item.SubEventType === "Dutch Auction" ? "Decrement" : "Increment"}</b><br/>
        <span style="color:blue; font-weight:bold;">
            <a href="#" class="tooltip">${incrementVal}</a>
        </span>
    </td>
    <td hidden>
        <input id="txtbox${i}" class="ingrid" type="text" onkeypress="return numericValidation(this);" />
    </td>
    <td>
        <div style="height:128px; overflow-y:auto;">
            <b>Start&nbsp;Time</b><br/>${r.d[i].StartStr}
            <input id="evstart${i}" value="${r.d[i].StartStr}" type="hidden" />
            <hr />
            <b>End Time</b><br/>${r.d[i].EndStr}
            <input value="${r.d[i].StartValue}" type="text" id="txtstbid${i}" style="display:none;" />
            <input value="${r.d[i].Increment}" type="text" id="txtminIncrement${i}" style="display:none;" />
        </div>
    </td>
</tr>
`;

listofsubid.push(r.d[i].ID);

                //BindGrid2(r.d[i].ID);

            }
            $grid.find("tbody").remove();
            // Append new tbody with updated rows
            $grid.append(`<tbody>${html}</tbody>`);
            
        }
    });
}
function handleAuctionNotStartedOrEnded(EventID) {
    $.ajax({
        type: "POST",
        url: "DutchGrid_details.aspx/getDateTime",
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
					$("#strtAuct").text( "Auction has modified. it will start after approval");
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
                    $("#bidpan").hide();
                    $("#startpan").show();
                $("#strtAuct").text( "Event has started but SubEvent will start shortly. ");
                    
            }
        }
    });
}


function BindGrid2() {
    window.isGrid2Running = true;
    const EventSubType = $("#txtSubType").val();

    $.ajax({
        type: "POST",
        url: "dutchGrid_details.aspx/GetData",
        data: JSON.stringify({ SubeventID: listofsubid }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: true,
        success: function (r) {
            const data = r.d;
            eventCount.value = data.length;

            data.forEach((item, i) => {
                const {
                    lastbid,
                    highestbid,
                    SubevntId,
                    Extends: extend,
                    End: enddatetime,
                    Details: Remarks,
                    enddate,
                    endtime,
                    rank1,
                    CurrentRank
                } = item;

                const rowId = `row_${SubevntId}`;
                const rankBtnCellId = `rankbtn_${SubevntId}`;

                
                const highestbidinwords = highestbid !== "0.00" ? `Rs. ${convert_number(highestbid)} only` : "";
                const lastbidsinwords = lastbid !== "0.00" ? `Rs. ${convert_number(lastbid)} only` : "";

                
                    let css = 'uneql';
                    let display = 'block';
               

                
                const dtSt = new Date(`${enddate} ${endtime}`);
                const dtCur = new Date();
                const diff = dtSt - dtCur;

                const str = `${dateDiff('h', diff)}:${dateDiff('n', diff - (dateDiff('h', diff) * 3600000))}:${dateDiff('s', diff - (dateDiff('n', diff - (dateDiff('h', diff) * 3600000)) * 60000))}`;

                const buttonValue = EventSubType === "Rank Auction" ? "Go For Rank 1" : rank1;

                const $row = $(`#${rowId}`);

                if ($row.length === 0) {
                    const rowHTML = `
                        <tr id="${rowId}" class="${css}">
                            <td hidden>
                                <a href="#" style="color:black; font-weight:bold;" class="tooltip">
                                    ${lastbid}<br/><hr/>
                                    <span>
                                        ${lastbidsinwords}
                                        <input value="${lastbid}" type="text" id="txtlbidamount${i}" style="display:none;" />
                                    </span>
                                </a>
                            </td>
                            <td hidden>
                                <b>
                                    ${EventSubType === "Rank Auction" ? CurrentRank : highestbid}<br/><hr/>
                                    <p style="height: 40px; overflow: auto; line-height: 100%; margin: 0;">
                                        ${EventSubType === "Rank Auction" ? `Your Current Rank Is: ${CurrentRank}` : highestbidinwords}
                                        <input value="${highestbid}" type="text" id="txthbidamount${i}" style="display:none;" />
                                    </p>
                                </b>
                            </td>
                            <td>
                                <input id="evEnd${i}" value="${enddate} ${endtime}" type="hidden" style="visibility:hidden;" />
                                <span id="leftTime${i}">Left Time:<br/>${str}</span><hr>Decrement Time:${dectime} Min
                            </td>
                            <td id="${rankBtnCellId}">
                                <input 
                                    type="button"  
                                    id="${SubevntId}#rank1button#${i}"  
                                    style="display:${display}" 
                                    value="${buttonValue}" 
                                    onclick="Rank1(this.id, ${rank1}); return false;"
                                />
                            </td>
                        </tr>
                    `;

                    $("#GridView2").append(rowHTML);
                } else {
                    // Update class if changed
                    $row.attr("class", css);

                    // Update button if changed
                    const btnId = `${SubevntId}#rank1button#${i}`;
                    const btnHtml = `
                        <input type="button" id="${btnId}" style="display:${display}" 
                               value="${buttonValue}" 
                               onclick="Rank1(this.id, ${rank1}); return false;" />
                    `;

                    const $rankBtnCell = $(`#${rankBtnCellId}`);
                    if ($rankBtnCell.length && $rankBtnCell.html().trim() !== btnHtml.trim()) {
                        $rankBtnCell.html(btnHtml);
                    }
                }
            });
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

var numDutchd, inWords, actnumber, i, j;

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
    numDutchd = obStr.split("");
    actnumber = numDutchd.Dutch();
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

    var iWordsLength = numDutchd.length;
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
    inWords.Dutch();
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