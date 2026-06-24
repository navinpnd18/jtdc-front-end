function PrintConfmPage() {
    var windowNameconfm = "PrintPageconfm";
    var wOptionconfm = "width=1000,height=600,menubar=yes,scrollbars=yes,location=no,left=100,top=100";
    var cloneTableconfm = $("#print-confirmed").clone();
    cloneTableconfm.find('input[type=text],select,textarea').each(function () {
        var elementType = $(this).prop('tagName');
        if (elementType == 'SELECT')
            var textVal = $(this).find("option:selected").text();
        else
            var textVal = $(this).val();
        $(this).replaceWith('<label>' + textVal + '</label>');
    });
    cloneTableconfm.find('a').each(function () {
        var anchorVal = $(this).text();
        $(this).replaceWith('<label>' + anchorVal + '</label>');
    });
    var wWinPrint = window.open("", windowNameconfm, wOptionconfm);
    wWinPrint.document.open();
    wWinPrint.document.write("<html><head><link href='../../css/bootstrap.min.css' rel='stylesheet'><link href='../../css/font-awesome.min.css' rel='stylesheet'><link href='../../css/Print.css' rel='stylesheet'><title>"+ printHeader +"</title><style type='text/css'>.table>thead>tr>th, .table>tbody>tr>th, .table>tfoot>tr>th, .table>thead>tr>td, .table>tbody>tr>td, .table>tfoot>tr>td{padding:3px;} </style></head><body>");
    wWinPrint.document.write('<div style="padding:0px 5px 5px 5px; margin-bottom:10px; border-bottom:#aeaeae solid 3px;"><img src="../../img/jtdc-logo.png" height=55 style="float: left;margin-right: 10px;" /><div style="float: right;padding-top: 10px; width:100px;"><a href="javascript:void();" onClick="window.print()" id="print-linkf" title="Click aere to take Print" class="btn btn-lg btn-primary print-link"><i class="fa fa-print"></i></a> </div><div style="clear: both;"></div></div>');
    wWinPrint.document.write("<div id='printHeader' class='hd_title'>" + printHeader + "</div>");
    wWinPrint.document.write("<div id='printContent'>" + cloneTableconfm.html() + "</div>");
    wWinPrint.document.write("</body></html>");
    wWinPrint.document.close();
    wWinPrint.focus();
    return wWinPrint;
}
