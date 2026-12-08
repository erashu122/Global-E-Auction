$(document).ready(function () {
    DisplayDateTime();
    BindGrid();

});
setInterval(function () {
    DisplayDateTime();
},1000);

var listofsubid = [];
var listoautobiddetails = [];


function Rank1() {
    debugger
    //setTimeout(BidIntervals);
    var ID = arguments[0];
    var SplidtedData = ID.split('#');
    var Amount = arguments[1];
    var Amountinwords = "Rs. " + convert_number(Amount) + " only";
    var NumericAmount = Amount;
    var SpanName = "#spandata" + SplidtedData[2];
    var SubeventName = $(SpanName).val();
    var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
    jConfirm(dynamicdata, 'Your Rank 1 Details', function (r) {
        if (r == true) {
            $.ajax({
                type: "POST",
                url: "grid_details.aspx/MyBid",
                data: "{'SubEventId':'" + SplidtedData[0] + "','Amount':'" + Amount + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {
                    //$("#GridView1 tbody").empty();
                    //BindGrid();
                    BindGrid2();

                }
            });
            //BidIntervals = setInterval(function () {
            //    BindGrid2();
            //}, 2000);
        }
    });




}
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

    if ($(txtbox).val().length == 0) {
        alert("invalid input");
        $(txtbox).focus();
    }
    else if (parseFloat(txtboxdata)<parseFloat(highestbid)) {
        alert("Please Enter Amount Higher Than The Highest Bid.");
        $(txtbox).val("");
        $(txtbox).focus();
    }
    else {
        var Towords = toWords($(txtbox).val());
        //var Amountinwords = convert_number($(txtbox).val());
        var Amountinwords = "Rs." + convert_number($(txtbox).val()) + " only";
        var NumericAmount = $(txtbox).val();
        var limedtedAmount = txtboxdata / highestbid;
        if (limedtedAmount > 5) {
            var dynamicdata = "<div>Your amount is approx " + Math.round(limedtedAmount) + " times larger than highest bid</div><table class='tblpopup1'><td>Current Highest Bid</td><td>:</td><td>" + highestbid + "</td></tr><tr><td>Your Bid</td><td>:</td><td>" + txtboxdata + "</td></tr><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr></table><div>Are you agreed to proceed?<div>";
            jConfirm2(dynamicdata, 'Your Bid Details', function (r) {
                if (r == true) {
                    $.ajax({
                        type: "POST",
                        url: "grid_details.aspx/MyBid",
                        data: "{'SubEventId':'" + SubEventID + "','Amount':'" + txtboxdata + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (r) {
                            $(txtbox).val("");
                            $("#GridView1 tbody").empty();
                            $("#GridView2 tbody").empty();
                            BindGrid();
                            for (var i = 0; i < listoautobiddetails.length; i++) {
                                if (txtbox == listoautobiddetails[i][1])
                                    $(txtbox).val("");
                                else
                                    $(listoautobiddetails[i][1]).val(listoautobiddetails[i][0]);

                            }

                        }
                    });
                }

            });
        }
        else {
            var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
            jConfirm(dynamicdata, 'Your Bid Details', function (r) {
                if (r == true) {
                    $.ajax({
                        type: "POST",
                        url: "grid_details.aspx/MyBid",
                        data: "{'SubEventId':'" + SubEventID + "','Amount':'" + txtboxdata + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (r) {
                            $(txtbox).val("");
                            $("#GridView1 tbody").empty();
                            $("#GridView2 tbody").empty();
                            BindGrid();
                            for (var i = 0; i < listoautobiddetails.length; i++) {
                                if (txtbox == listoautobiddetails[i][1])
                                    $(txtbox).val("");
                                else
                                    $(listoautobiddetails[i][1]).val(listoautobiddetails[i][0]);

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
    for(var i=0; i<ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0)==' ') c = c.substring(1);
        if (c.indexOf(name) == 0) return c.substring(name.length, c.length);
    }
    return "";
}

function formatAMPM(date) {
    debugger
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
function DisplayDateTime() {
    if (getCookie("AA_User") == "")
    {
        alert("You seems Logged Out of System. Please Login First");
        location.href = "login.aspx";
    }
    var tagDiv = document.getElementById("divclock");
    var DataD = new Date();
    var Year = DataD.getFullYear();
    var month = DataD.getMonth();
    var day = DataD.getDate().toString();
    var hour = DataD.getHours().toString();
    var currentdate = padstringdata(day);
    var currenthours = padstringdata(hour);
    var sec = DataD.getSeconds().toString();
    var currentsecond = padstringdata(sec);
    var min = DataD.getMinutes().toString();
    var currentminutes = padstringdata(min);
    var arr = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

    tagDiv.innerHTML = currentdate + "-" + arr[month] + "-" + Year + " " + currenthours + ":" + currentminutes + ":" + currentsecond;
    return str = currentdate + "-" + arr[month] + "-" + Year + " " + currenthours + ":" + currentminutes + ":" + currentsecond;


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
    if ($(txtbox).val().length == 0) {
        alert("invalid input");
        $(txtbox).focus();
    }
    else if (parseFloat(txtboxdata) < parseFloat(highestbid)) {
        alert("Please Enter Amount Higher Than The Highest Bid.");
        $(txtbox).val("");
        $(txtbox).focus();
    }
    else {
        var Amountinwords = "Rs. " + convert_number($(txtbox).val()) + " only";
        var NumericAmount = $(txtbox).val();
        var dynamicdata = "<table class='tblpopup'><tr><td>Amount in words</td><td>:</td><td>" + Amountinwords + "</td></tr><tr><td>Amount</td><td>:</td><td>" + NumericAmount + "</td></tr><tr><td>Item Name</td><td>:</td><td>" + SubeventName + "</td></tr></table>";
        jConfirm(dynamicdata, 'Your Auto Bid Details', function (r) {
            if (r == true) {
                $.ajax({
                    type: "POST",
                    url: "grid_details.aspx/AutoBid",
                    data: "{'EventId':'" + EventID + "', 'SubEventId':'" + SubEventID + "','Amount':'" + txtboxdata + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        alert(r.d.toString());
                        listoautobiddetails.push([$(txtbox).val(), txtbox]);
                        $(txtbox).val("");
                        $("#GridView1 tbody").empty();
                        $("#GridView2 tbody").empty();
                        BindGrid();
                        for (var i = 0; i < listoautobiddetails.length; i++) {
                            $(listoautobiddetails[i][1]).val(listoautobiddetails[i][0]);
                        }



                    }
                });
            }
        });
    }
}
var BidIntervals = setInterval(function () {
    //$("#GridView2 tbody").empty();
    //for (var i = 0; i < listofsubid.length; i++) {
    //    BindGrid2(listofsubid[i]);
    //}
    if (getCookie("AA_User") != "") {
        BindGrid2();
    }
}, 1000);
setInterval(function () {
    var DataD = new Date();
    var sec=DataD.getSeconds();
    if (getCookie("AA_User") != "") {
        if (sec == 0) {
            //$("#GridView1 tbody").empty();
            //$("#GridView2 tbody").empty();
            BindGrid();
        }
    }
}, 1000);
function BindGrid() {
    $("#GridView1 tbody").empty();
    //$("#GridView2 tbody").empty();
    var arrayOfSubEventID = [];
    var EventID = $("#txtEvent").val();
    $.ajax({
        type: "POST",
        url: "grid_details.aspx/Filldata",
        data: "{'EventId':'" + EventID + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,
        success: function (r) {
            var rownum = 0;
            while (listofsubid.length > 0) {
                listofsubid.pop();
            }
            $("#sorrypan").hide();
            for (var i = 0; i < r.d.length; i++) {
                rownum = i + 1;
                
                //var drawdata = "<tr><td>" + r.d[i].EventName + "<br/><span style='color:black;'>" + r.d[i].SubEventName + "<span><input value=" + r.d[i].SubEventName + " type='text' id=" + 'spandata' + i + " style='display:none;'/></td><td><img src=" + r.d[i].ImagePath + "/></td><td>" + r.d[i].Specifications + "</td><td><b>Start Value</b><br/><span  style='color:blue;'>" + r.d[i].StartValue + "</span><br/><b>Minimum Increment</b><br/><span  style='color:blue;'>" + r.d[i].Increment + "</span></td><td><input id=" + 'txtbox' + i + " type='text' onkeypress='return numericValidation(this);'/></td><td><button  type='button' id=" + r.d[i].EventID + '#' + r.d[i].ID + '#bidbutton#' + i + " class='me' onclick='MyBid(this.id);return false'>BID</button></td><td><button  type='button' id=" + r.d[i].EventID + '#' + r.d[i].ID + '#Autobidbutton#' + i + " class='me' onclick='AutoBid(this.id);return false'>Auto Bid</button></td></tr>";
                $("#GridView1").append("<tr class='" + ((i % 2 == 0) ? "Odd" : "Even") + "'><td>" + rownum + "</td><td><b>" + r.d[i].EventName + "</b><br/> <hr /> <b><span style='color:blue;'>" + r.d[i].SubEventName + "<span></b><input value=" + r.d[i].SubEventName + " type='text' id=" + 'spandata' + i + " style='display:none;'/></td><td><img src='" + r.d[i].ImagePath + "' /></td><td><b>" + r.d[i].Specifications + "</b></td><td><b>Start Value</b><br/><b><span  style='color:blue;'><a href='#' class='tooltip'>" + r.d[i].StartValue + "<span>Rs. " + convert_number(r.d[i].StartValue) + " only</span></a></span></b><br/><hr /><b>Minimum Increment</b><br/><b><span  style='color:blue;'><a href='#' class='tooltip'>" + (r.d[i].SubEventType == "Reverse Auction" ? (r.d[i].Increment * -1) : r.d[i].Increment) + "<span>Rs. " + convert_number((r.d[i].suSubEventType == "Reverse Auction" ? (r.d[i].Increment * -1) : r.d[i].Increment)) + " only</span></a></span></b></td><td><input id=" + 'txtbox' + i + " type='text' onkeypress='return numericValidation(this);'/></td><td><button  type='button' id=" + r.d[i].EventID + '#' + r.d[i].ID + '#bidbutton#' + i + " class='me' onclick='MyBid(this.id);return false'>BID</button></td><td><button  type='button' id=" + r.d[i].EventID + '#' + r.d[i].ID + '#Autobidbutton#' + i + " class='me' onclick='AutoBid(this.id);return false'>Auto Bid</button></td></tr>");
                listofsubid.push(r.d[i].ID);
                //BindGrid2(r.d[i].ID);

            }
            if (r.d.length < 0)
            {
                $("#bidpan").hide();
                $("#sorrypan").show();

            }
        }

    });
}

function BindGrid2() {
    //alert(JSON.stringify(listofsubid));
    $("#GridView2 tbody").empty();
    var tblstruct;
    var current_page = 0;
    for (var i = 0; i < listofsubid.length; i++) {
        $.ajax({
            type: "POST",
            url: "grid_details.aspx/GetData",
            data: "{'SubeventID':'" + listofsubid[i] + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: false,
            success: function (r) {
                var lastbid = r.d.lastbid;
                var highestbid = r.d.highestbid;
                var SubevntId = r.d.SubevntId;
                var display;
                var css;
                var highestbidinwords = "";
                var lastbidsinwords = "";
                if (lastbid != "0.00")
                    lastbidsinwords = "Rs. " + convert_number(lastbid) + " only";
                if (highestbid != "0.00")
                    highestbidinwords = "Rs. " + convert_number(highestbid) + " only";
                if ((lastbid == highestbid) && (lastbid != "0.00")) {
                    css = 'eql';
                    display = 'none';
                }
                else if (lastbid != highestbid) {
                    css = 'uneql';
                    display = 'block';
                }
                else {
                    css = 'fresh';
                    display = 'block';
                }
                if (r.d.rank1 < 0)
                     display = 'none';

                $("#GridView2").append("<tr class='" + css + "'><td>" + lastbid + "<br/> <hr /><span>" + lastbidsinwords + "</span></td><td><span style='displa'><span>" + highestbid + "<br/><hr />" + highestbidinwords + "<input value=" + highestbid + " type='text' id=" + 'txthbidamount' + i + " style='display:none;'/></td><td>" + r.d.enddate + "<br/>" + r.d.endtime + "</td><td><input type='button'  id=" + SubevntId + '#rank1button#' + i + "  style='display:" + display + "' value=" + r.d.rank1 + " onclick='Rank1(this.id,this.value);return false'/></td></tr>");
                current_page++;

            }



        });
    }

}




///Function to accept only numeric values
function numericValidation(txtvalue) {
    var e = event || evt; // for trans-browser compatibility
    var charCode = e.which || e.keyCode;
    if (!(document.getElementById(txtvalue.id).value)) {
        if (charCode > 31 && (charCode < 48 || charCode > 57))
            return false;
        return true;
    }
    else {
        var val = document.getElementById(txtvalue.id).value;
        if (charCode == 46 || (charCode > 31 && (charCode > 47 && charCode < 58))) {
            var points = 0;
            points = val.indexOf(".", points);
            if (points >= 1 && charCode == 46) {
                return false;
            }
            if (points == 1) {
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
    if (s != parseFloat(s)) return 'not a number';
    var x = s.indexOf('.');
    if (x == -1) x = s.length;
    if (x > 15) return 'too big';
    var n = s.split('');
    var str = '';
    var sk = 0;
    for (var i = 0; i < x; i++) {
        if ((x - i) % 3 == 2) {
            if (n[i] == '1') {
                str += tn[Number(n[i + 1])] + ' ';
                i++;
                sk = 1;
            } else if (n[i] != 0) {
                str += tw[n[i] - 2] + ' ';
                sk = 1;
            }
        } else if (n[i] != 0) {
            str += dg[n[i]] + ' ';
            if ((x - i) % 3 == 0) str += 'hundred ';
            sk = 1;
        }
        if ((x - i) % 3 == 1) {
            if (sk) str += th[(x - i - 1) / 3] + ' ';
            sk = 0;
        }
    }
    if (x != s.length) {
        var y = s.length;
        str += 'point ';
        for (var i = x + 1; i < y; i++) str += dg[n[i]] + ' ';
    }
    return str.replace(/\s+/g, ' ');

}



///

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
    if (Number(junkVal) == 0) {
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
                if (actnumber[i] == 0 || actnumber[i + 1] == 1) {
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
                if (actnumber[i] == 0) {
                    inWords[j] = '';
                }
                else if (actnumber[i - 1] != 0 && actnumber[i - 2] != 0) {
                    inWords[j] = iWords[actnumber[i]] + ' Hundred and';
                }
                else {
                    inWords[j] = iWords[actnumber[i]] + ' Hundred';
                }
                break;
            case 3:
                if (actnumber[i] == 0 || actnumber[i + 1] == 1) {
                    inWords[j] = '';
                }
                else {
                    inWords[j] = iWords[actnumber[i]];
                }
                if (actnumber[i + 1] != 0 || actnumber[i] > 0) {
                    inWords[j] = inWords[j] + " Thousand";
                }
                break;
            case 4:
                tens_complication();
                break;
            case 5:
                if (actnumber[i] == 0 || actnumber[i + 1] == 1) {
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
                if (actnumber[i] == 0 || actnumber[i + 1] == 1) {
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
        if (actnumber[i] == 0) {
            inWords[j] = '';
        }
        else if (actnumber[i] == 1) {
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
    if (val.indexOf('.') != -1) {
        val = val.substring(val.indexOf('.') + 1, val.length);
        if (val.length == 0) {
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

//

function get_paisa(number) {

    var tn = Math.floor(number / 10);
    number -= tn * 10;
    var one = Math.floor(number % 10);
    number -= one;
    var res = "";
    var ones = Array("", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eightteen", "Nineteen");
    var tens = Array("", "", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eigthy", "Ninety");
    if (tn > 0 || one > 0) {
        if (!(res == "")) {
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

    if (res == "") {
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
        res += (((res == "") ? "" : " ") +
        convert_number(kn) + " Lakhs");
    }
    if (Hn > 0) {
        res += (((res == "") ? "" : " ") +
            convert_number(Hn) + " Thousand");
    }

    if (Dn) {
        res += (((res == "") ? "" : " ") +
            convert_number(Dn) + " hundred");
    }
    var ones = Array("", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eightteen", "Nineteen");
    var tens = Array("", "", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eigthy", "Ninety");
    if (tn > 0 || one > 0) {
        if (!(res == "")) {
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

    if (res == "") {
        res = "zero";
    }
    if (ActualNumber != 0)
        res = res + get_paisa(ActualNumber * 100);
    return res;
}
