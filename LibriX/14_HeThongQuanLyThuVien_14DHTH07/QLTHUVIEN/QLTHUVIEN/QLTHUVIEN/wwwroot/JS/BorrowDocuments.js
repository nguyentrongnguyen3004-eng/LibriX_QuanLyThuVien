$(document).ready(function () {
    $(".TableInfo tbody tr").click(function () {
        var MaTL = $(this).find("td:eq(1)").text().trim();
        $("#MaTL").val(MaTL);
        $("#SL").val(1);
    });
});
