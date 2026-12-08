var serverIds = [];
$(document).ready(function () {
    LoadData();

    // Refresh every 5 seconds
    setInterval(function () {
        LoadData();
    }, 5000);
});

function LoadData() {

    $.ajax({
        type: "POST",
        url: "Inspection.aspx/Filldata",
        data: "{}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (r) {

             serverIds = [];
            serverIds = $.map(r.d, function (item) {
                return item.ID;
            });
            var data = BidDetails();
            $.each(r.d, function (i, item) {                

                var Biddata = data.find(function (x) {
                    return x.ID == item.ID;
                });

                var rowId = "row_" + item.ID;

                var html = "<tr id='" + rowId + "'>" +
                    "<td>" + item.EventName + "<br/><span style='color:black;'>" + item.SubEventName + "</span></td>" +
                    "<td><img src='" + item.ImagePath + "' /></td>" +
                    "<td>" + item.Specifications + "</td>" +
                    "<td>" +
                    "<b>Start Value</b><br/><span style='color:blue;'>" + item.StartValue + "</span><br/>" +
                    "<b>Minimum Increment</b><br/><span style='color:blue;'>" + item.Increment + "</span>" +
                    "</td>" +
                    "<td>" +
                    "<input id='txtbox" + i + "' type='text' onkeypress='return numericValidation(this);'/>" +
                    "<br/>" +
                    "<button type='button' id='" + item.EventID + "#" + item.ID + "#bidbutton#" + i + "' class='me' onclick='MyBid(this.id);return false'>Update</button>" +
                    "</td>" +
                    "<td>" + Biddata.highestbid + "</td>" +
                    "<td>" + Biddata.enddate + "<br/>" + Biddata.endtime + "</td>" +
                    "</tr>";

                if ($("#" + rowId).length > 0) {
                    $("#" + rowId).replaceWith(html);
                }
                else {
                    $("#GridView1").append(html);
                }

            });

            // Remove rows not returned by server
            $("#GridView1 tr[id^='row_']").each(function () {

                var id = $(this).attr("id").replace("row_", "");

                if ($.inArray(parseInt(id), serverIds) == -1) {
                    $(this).remove();
                }

            });

        }
    });

}

function BidDetails() {

    var returndata = {};

    $.ajax({
        type: "POST",
        url: "Inspection.aspx/GetData",
        data: "{'SubeventID':" + JSON.stringify(serverIds) + "}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        async: false,   // Required because you are returning data immediately
        success: function (r) {
            returndata = r.d;
        }

    });

    return returndata;
}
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