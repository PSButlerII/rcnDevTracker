
$(document).ready(function () {
    $("#serviceTypeDropdown").change(function () {
        var selectedType = $(this).val().replace(/\s/g, '').toLowerCase();
        console.log("Selected type: " + selectedType);
        $("table tbody tr").each(function () {
            var type = $(this).find("td:eq(1)").text().replace(/\s/g, '').toLowerCase();
            console.log("Type from table: " + type);
            if (type == selectedType || selectedType == "") {
                console.log("Showing row");
                $(this).show();
            } else {
                console.log("Hiding row");
                $(this).hide();
            }
        });
    });

    $(".read-more").click(function (e) {
        e.preventDefault();
        var fullText = $(this).prev(".long-desc").text();
        $("#readMoreModal .modal-body").text(fullText);
        $("#readMoreModal").modal('show');
    });

    $(".close").on('click', function () {
        $('#readMoreModal').modal('hide');
    });
});


            