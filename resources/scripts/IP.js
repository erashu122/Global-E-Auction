
        $(document).ready(function () {
            $.ajax({
                type: "POST",
                url: "register.aspx/GetIP",
                data: "{'data':'123'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (value) {
                    result = value.d;
                    $("#panIP").html("Your IP : <b>" + result + "</b>");
                    
                },
                error: function (response) {
                    
                }

            });
        });
