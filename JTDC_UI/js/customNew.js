$(function () {
    $('#indentGenerate, #supplyOrderGenerate, #supplyOrderGenerateMd, #supplyCementOrderGenerate').click(function () {
        var btnID = $(this).attr('id');
        var windowName = "GeneratePage";
        var wOption = "width=1280,height=600,menubar=yes,scrollbars=yes,location=no,left=100,top=100";
        var cloneTable = $("#viewTable").clone();
        cloneTable.find('input[type=text],select,textarea').each(function () {
            var elementType = $(this).prop('tagName');
            if (elementType == 'SELECT')
                var textVal = $(this).find("option:selected").text();
            else
                var textVal = $(this).val();
            $(this).replaceWith('<label>' + textVal + '</label>');
        });
        cloneTable.find('a').each(function () {
            var anchorVal = $(this).text();
            $(this).replaceWith('<label>' + anchorVal + '</label>');
        });
        var wWinPrint = window.open("", windowName, wOption);
        wWinPrint.document.open();
        wWinPrint.document.write("<html><head><link href='../css/Print.css' rel='stylesheet' /><link href='../css/font-awesome.min.css' rel='stylesheet' /><title></title></head><body>");
        wWinPrint.document.write('<div style="padding:5px; margin-bottom:10px; border-bottom:#aeaeae solid 3px;"><img src=../img/HP_Govt.png height=55 style="float: left;margin-right: 10px;" /><div style="float: left;padding-top: 10px;"><h1>Himachal Pradesh State Civil Supplies Corporation Ltd</h1></div><div style="clear: both;"></div></div>');
        if (btnID == "indentGenerate") {
            wWinPrint.document.write("<br /><br /><div class='header'>M/s BHUBAN POWER & STEEL LTD.,<br />Factory Address : CHANDIGARH AMBALA ROAD, DERABASSI, DISTT. MOHALI-140507<br />Regd. Office: 3 INDUSTRIAL AREA, PHASE-1, CHANDIGARH-160002</div>")
            wWinPrint.document.write("<hr /><div class='hd_title text-center'>DETAIL SHOWING RATES, DIVISION-WISE/DIA-WISE QUANTITIES & AMOUNTS F.O.R. DESTINATION FOR EXCISE DUTY NON-EXEMPT GI PIPES (September, 2014)</div><br />");
        } else if (btnID == "supplyOrderGenerate") {
            wWinPrint.document.write("<br /><br /><div class='header'>M/s APL APOLLO TUBES LTD,<br />REGD. OFFICE 37 HARGOVIND ENCLAVE, VIKAS MARG, DELHI-110092</div>")
            wWinPrint.document.write("<hr /><div class='hd_title text-center'>DETAIL SHOWING THE DIVISION-WISE/DIA-WISE QUANTITY, RATES & AMOUNTS AT NEAREST RAIL HEAD FOR EXCISE DUTY EXEMPTED GI PIPES (September, 2014)</div><br />");
        } else if (btnID == "supplyOrderGenerateMd") {
            wWinPrint.document.write("<br /><br /><div class='header'>M/s APL APOLLO TUBES LTD,<br />REGD. OFFICE 37 HARGOVIND ENCLAVE, VIKAS MARG, DELHI-110092</div>")
            wWinPrint.document.write("<hr /><div class='hd_title text-center'>DETAIL SHOWING THE  QUANTITY, RATES & AMOUNTS AT NEAREST RAIL HEAD FOR EXCISE DUTY EXEMPTED MEDICINE (September, 2014)</div><br />");
        } else if (btnID == "supplyCementOrderGenerate") {
            wWinPrint.document.write("<br /><br /><div class='header'>Ambuja Cement LTD,Khalini, Shimla-3</div>")
        }

        wWinPrint.document.write("<div id='printContent'>" + cloneTable.html() + "</div>");
        //wWinPrint.document.write("<div id='printFooter'>"+printFooter+"</div>");
        wWinPrint.document.write("</body></html>");
        wWinPrint.document.close();
        wWinPrint.focus();
        return wWinPrint;
    });

    activeRadio();
    $(document).on('click', 'input[type="radio"]', function () {
        activeRadio();
    });

    //$('[data-toggle="tooltip"]').tooltip();

    $('input[type="radio"]').each(function () {
        $(this).parent().parent().find('.requireed').addClass('mandatory-new');
    });
    $('input[type="checkbox"]').each(function () {
        $(this).parent().parent().find('.requireed').addClass('mandatory-new');
    });
    /*$('#viewTable .table td').each(function () {
    var htydiv = $('#viewTable .table td').html();
    //sweetWarningAlert(htydiv);
    if (htydiv == ('<div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver"> No Records Found.</div>')) {
    sweetWarningAlert('yes');
    }
    });*/
    $(document).on("click", ".input-group-addon", function () {
        $(this).prev('.date-picker').focus();
    });
    if ($('#viewTable .table td div').attr('style') == ('height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver')) {

        //        sweetWarningAlert('yes');
    }
    $('#viewTable .table td').find('div').addClass('nored');

    if ($('.table').hasClass('table-striped')) { }

    else {
        // sweetWarningAlert('no');
        $('.table').addClass('table-striped');
    }
    $(".txtOnly").keypress(function (e) {
        var key = e.keyCode;
        if (key >= 48 && key <= 57) {
            e.preventDefault();
        }
    });


});
function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, '\\$&');
    var regex = new RegExp('[?&]' + name + '(=([^&#]*)|&|#|$)'),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, ' '));
}
$(document).on("keypress", ".txtOnly", function (e) {
    var key = e.keyCode;
    if (key >= 48 && key <= 57) {
        e.preventDefault();
    }
});

function activeRadio() {
    $('input[type="radio"]').each(function () {
        if ($(this).is(':checked')) {
            $(this).closest('label').addClass('actvRadio');
        } else {
            $(this).closest('label').removeClass('actvRadio');
        }
    });
}
function openHTMLStrModal(header, body, footer) {
    $('#pageModal .modal-header #myModalLabel').html(header);
    $('#pageModal .modal-body').html(body);
    $('#pageModal .modal-footer').html(footer);
    if (footer == "") { $('#pageModal .modal-footer').remove(); }
    $('#pageModal').modal();
}
function openPageModal(header, page, footer, frm_hit) {
    $('#pageModal .modal-header #myModalLabel').html(header);
    //$('#pageModal .modal-body').load(page);
    $('#pageModal .modal-body').html("<iframe width='100%' height='" + frm_hit + "px' src='" + page + "' frameborder='0' scrolling='yes'></iframe>");
    $('#pageModal .modal-footer').html(footer);
    if (footer == "") { $('#pageModal .modal-footer').remove(); }
    $('#pageModal').modal();
}
function validateVoterID(cntr) {
    let inputvalues = $('#' + cntr).val();
    inputvalues = inputvalues.toLowerCase();
    let f1 = inputvalues.charCodeAt(0); let f2 = inputvalues.charCodeAt(1);
    if ((f1 >= 65 && f1 < 91) || (f1 >= 97 && f1 < 123) && (f2 >= 65 && f2 < 91) || (f2 >= 97 && f2 < 123)) {
        return true;
    }
    else {
        let regex = /^([a-zA-Z]){3}([0-9]){7}?$/g;
        if (!regex.test(inputvalues)) {
            if (hasHindiCharacters(inputvalues)) {
                sweetReqAlert('कृपया एक मान्य मतदाता आईडी नंबर दर्ज करें');
            }
            else {
                sweetReqAlert('Please enter a valid voter id number');
            }
            return false;
        }
    }
}
function Promises(fsMsg,fsRteurnURL) {
    swal(fsMsg)
.then((value) => {
    window.location = fsRteurnURL;
});
}
function openPageModal_MD(header, page, footer, frm_hit) {
    $('#pageModal-md .modal-header #myModalLabel').html(header);
    $('#pageModal .modal-body').load(page);
    //$('#pageModal-md .modal-body').html("<iframe width='100%' height='" + frm_hit + "px' src='" + page + "' frameborder='0'></iframe>");
    $('#pageModal-md .modal-footer').html(footer);
    if (footer == "") { $('#pageModal-md .modal-footer').remove(); }
    $('#pageModal-md').modal();
}
//Added by Kunja Bihari Sahoo For Refresh parent page after close modal page
function hidePageModal(opt) {
    $('#pageModal').modal('hide');
    $('#pageModal .modal-header #myModalLabel').html("");
    $('#pageModal .modal-body').html("");
    $('#pageModal .modal-footer').html("");
    if (opt.reload == true) {
        location.reload();
    }
}


//------------------------------------Created By satyajeet mukherjee on 10/08/2014------------------------------------------

function setCookie(cname, cvalue, exdays) {

    var d = new Date();
    d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
    var expires = "expires=" + d.toUTCString();
    document.cookie = cname + "=" + cvalue + "; " + expires;
}

function getCookie(cname) {

    var name = cname + "=";
    var ca = document.cookie.split(';');

    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];

        while (c.charAt(0) == ' ') c = c.substring(1);
        if (c.indexOf(name) != -1) return c.substring(name.length, c.length);
    }
    return "0";
}
var ii = 0;
function MaintainScroll() {
    // sweetWarningAlert('0')
    //  sweetWarningAlert(this.getCookie("CurrentScrollPos"));
    $(window).scrollTop(this.getCookie("CurrentScrollPos"));
    ii = 1;
}

$(window).scroll(function () {
    if (ii == 0) {
        // sweetWarningAlert('1')
        document.cookie = "CurrentScrollPos=; expires=Thu, 01 Jan 1970 00:00:00 UTC";
        var height = $(window).scrollTop();
        //sweetWarningAlert(height);
        this.setCookie("CurrentScrollPos", height, 1);
    }
    else {
        //    sweetWarningAlert('2')
        $(window).scrollTop(this.getCookie("CurrentScrollPos"));
        var height1 = $(window).scrollTop();
        //    sweetWarningAlert(height1);
        this.setCookie("CurrentScrollPos", height1, 1);
        ii = 0;
    }

});
//------------------------------------Created By satyajeet mukherjee on 10/08/2014------------------------------------------

//-----------------------------------Created by Swasti on 07/01/2016---------------------------------------------------------

var month = new Array();
month[0] = "Jan";
month[1] = "Feb";
month[2] = "Mar";
month[3] = "Apr";
month[4] = "May";
month[5] = "Jun";
month[6] = "Jul";
month[7] = "Aug";
month[8] = "Sep";
month[9] = "Oct";
month[10] = "Nov";
month[11] = "Dec";

//Blank Dropdownlist validation
function ValidateDropdown(cntr, strText) {
    var strValue = $('#' + cntr).val();
    if (strValue.length == 0 || strValue == "0") {
        if (hasHindiCharacters(strText)) {
            sweetReqAlert("चयन करे " + strText);
        }
        else {
            sweetReqAlert("Please select " + strText);
        }
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}

//Blankfield validation for textbox
function BlankTextBox(cntr, strText) {
    try{
        var strValue = $('#' + cntr).val();
        if (strValue.trim() == "") {
            if (hasHindiCharacters(strText)) {
                sweetReqAlert(strText + " खाली नहीं छोड़ा जा सकता");
            }
            else {
                sweetReqAlert(strText + " cannot be left blank", $('#' + cntr));
                //$('#' + cntr).addClass('empty');
            }

            $('#' + cntr).focus();
            return false;
        }
        else {
            //$('#' + cntr).removeClass('empty');
            return true;
        }
    }
    catch(ex )
    {
        debugger
    }
}
//icon: "success", button: "Coolio",buttons: {
//cancel: true,
//    confirm: true,
//    },
//closeOnClickOutside: false,
//closeOnEsc: false,
//swal("Are you sure?", {
//    dangerMode: true,
//    buttons: true,
//});
//.swal-overlay {
//    background-color: rgba(43, 165, 137, 0.45);
//}
//icon: "warning",success,info,error
function sweetReqAlert(fsText,ctr) {
    swal({
        title: 'Required!',
        text: fsText,
        icon: "warning"
        //timer: 36000
    }).then(function () {
        $(ctr).focus();
    });
}
var obj = { status: false, ele: null };
function sweetConfirm(e, fsMsg) {
    if (obj.status) return true;
    if (e.dataset.confirmed) {
        // The action was already confirmed by the user, proceed with server event
        e.dataset.confirmed = false;
        return true;
    } else {
        // Ask the user to confirm/cancel the action
        event.preventDefault();
        swal({
            title: 'Confirmation?',
            text: fsMsg,
            icon: 'warning',
            buttons: [
            'No',
            'Yes'
            ],
            dangerMode: true,
        }).then(function (isConfirm) {
            if (isConfirm) {
                e.dataset.confirmed = true;
                e.click();
                return true;
            }
            else {
                e.prevenktDefault();
                return false;
            }
        }).catch(function (reason) {
            // The action was canceled by the user
        });
    }
    //obj.status = true;
    //obj.ele = e;
    //return false;
}

//function sweetInfoAlert(fsText) {
//    swal({
//        title: 'Required!',
//        text: fsText,
//        icon: "info"
//    });
//}
function sweetErrorAlert(fsText) {
    swal({
        title: 'Error!',
        text: fsText,
        icon: "error"
    });
}
function message(fsMsg)
{
    let lsTitle, lsIcon;
    switch (fsMsg)
    {
        case 'Data Saved successfully!':
            lsTitle = 'Record Added';
            lsIcon = "info";
            break;
        case 'Data Updated successfully!':
            lsTitle = 'Record Updated';
            lsIcon = "info";
            break;
        case 'Data Deleted successfully!':
            lsTitle = 'Record Deleted';
            lsIcon = "info";
            break;

        case 'Duplicate Record!':
            lsTitle = 'Duplicate Record!';
            lsIcon = "warning";
            break;
        case 'User Name is already exists':
            lsTitle = 'User Name exists';
            lsIcon = "warning";
            break;
        default:
            lsTitle = 'Info';
            lsIcon = "warning";
            break;
    }
    swal({
        title: lsTitle,
        text: fsMsg,
        icon: lsIcon
    });
}


function sweetInfoAlert(fsText) {
    swal({
        title: "Info",
        text: fsText,
        icon: "info"
    });
}
function sweetSuccessAlert(fsText) {
    if (fsText == 'Something went wrong') {
        sweetErrorAlert(fsText);
    }
   else if (fsText == 'Duplicate Record!') {
       sweetInfoAlert(fsText);
    }
    else {
        swal({
            title: 'Successfully',
            text: fsText,
            icon: "success"
        });
    }
}
function sweetWarningAlert(fsText) {
    swal({
        text: fsText,
        icon: "warning"
    });
}
function preventMultilpleSubmission() {
    $('[id*=btnSubmit]').prop('disabled', true);
}
window.onbeforeunload = preventMultilpleSubmission;
function hasHindiCharacters(str) {
    return str.split("").filter(function (char) {
        var charCode = char.charCodeAt(); return charCode >= 2309 && charCode <= 2361;
    }).length > 0;
}

//Email validation
function ValidateEmail(cntr) {
    var email = $('#' + cntr).val();
    //sweetWarningAlert(email);
    if (email != "") {
        var reg = /^[A-Za-z0-9]([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/
        if (!reg.test(email)) {
            sweetWarningAlert('Enter a valid email id');
            $('#' + cntr).focus();
            return false;
        }
        else
            return true;
    }
    else
        return true;
};

//Mobile No. validation
function MobileNumber(cntr) {
    var Mobile = /^[6-9][0-9]{9}$/
    var entered_no = $('#' + cntr).val();
    if (!Mobile.test(entered_no)) {
        sweetWarningAlert('Enter a valid Mobile Number');
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}

//Decimal validation
function DecimalNumber(cntr, strText) {
    var regexPattern = /^\d{0,18}(\.\d{1,3})?$/;
    var entered_value = $('#' + cntr).val();
    if (!regexPattern.test(entered_value)) {
        sweetWarningAlert('Enter a valid ' + strText);
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}

//First Special characters Or White space are not allowed
function IsSpecialCharacter1stPalce(cntr) {
    var strValue = $('#' + cntr).val();
    // sweetWarningAlert(strValue);
    if (strValue != "") {
        var FistChar = strValue.charAt(0);
        if (/^[a-zA-Z0-9]*$/.test(FistChar) == false) {
            if (hasHindiCharacters(strText)) {

                sweetReqAlert(strText + " खाली नहीं छोड़ा जा सकता", $('#' + cntr));
            }
            else {
                sweetWarningAlert('Special characters Or Whitespace are not allowed in the first place!');
            }
            $('#' + cntr).focus();
            return false;
        } else { return true; }
        return true;
    }
    else
        return true;
}

//First  White space are not allowed
function IsWhiteSpace1stPalce(cntr) {
    var strValue = $('#' + cntr).val();
    // sweetWarningAlert(strValue);
    if (strValue != "") {
        var FistChar = strValue.charAt(0);
        if (FistChar == " ") {
            sweetWarningAlert('White space are not allowed at 1st place !!!');
            $('#' + cntr).focus();
            return false;
        } else { return true; }
        return true;
    }
    else
        return true;
}

//To Check Length of a string
function checkLength(cntr, chr) {
    maxLen = chr; // max number of characters allowed            
    var strValue = $('#' + cntr).val();
    //sweetWarningAlert(strValue); sweetWarningAlert(strValue.length);
    if (strValue.length > maxLen) {
        // Alert message if maximum limit is reached.        
        var msg = "You have reached your maximum limit of characters allowed";
        sweetWarningAlert(msg);
        // Reached the Maximum length so trim the textarea
        $('#' + cntr).val(strValue.substring(0, maxLen));
        $(".remaining").val(0);
    }
    else {
        // Maximum length not reached so update the value of my_text counter
        $(".remaining").val(maxLen - strValue.length);
    }
}

//Minimum Length validation
function MinimumLengthValidation(textbox, length) {
    try {
        var textbox = $('#' + textbox);
        if (textbox.val().length < length) {
            sweetWarningAlert("Please enter minimum " + length + " characters or numbers");
            textbox.focus();
            return false;
        }
        else {
            return true;
        }

    } catch (e) {

    }
}
function MinimumLengthValidationForNumeric(textbox, length) {
    try {
        var textbox = $('#' + textbox);
        if (textbox.val().length < length) {
            sweetWarningAlert("Please enter minimum " + length + " numbers");
            textbox.focus();
            return false;
        }
        else {
            return true;
        }

    } catch (e) {

    }
}

function CompareDateRange(Controlname1, Controlname2, Fieldname1, Fieldname2) {
    var fromDate = $("input#" + Controlname1).val();
    var toDate = $("input#" + Controlname2).val();
    //sweetWarningAlert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // sweetWarningAlert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // sweetWarningAlert(tdate);
        if (fdate > tdate) {
            sweetWarningAlert("Invalid Date Range!\n" + Fieldname2 + " can not be before " + Fieldname1);
            $("input#" + Controlname2).focus();
            return false;
        }
        return true;
    }
}

function CompareTwoDate(Controlname1, Controlname2, Fieldname1, Fieldname2) {
    var fromDate = $("input#" + Controlname1).val();
    var toDate = $("input#" + Controlname2).val();
    //sweetWarningAlert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // sweetWarningAlert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // sweetWarningAlert(tdate);
        if (fdate > tdate) {
            sweetWarningAlert(Fieldname2 + " can not be before " + Fieldname1);
            $("input#" + Controlname2).focus();
            return false;
        }
        return true;
    }
}
function CompareTwoDateGreater(Controlname1, Controlname2, Fieldname1, Fieldname2) {
    var fromDate = $("input#" + Controlname1).val();
    var toDate = $("input#" + Controlname2).val();
    //sweetWarningAlert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // sweetWarningAlert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // sweetWarningAlert(tdate);
        if (fdate >= tdate) {
            sweetWarningAlert(Fieldname2 + " can not be before or equal to " + Fieldname1);
            $("input#" + Controlname2).focus();
            return false;
        }
        return true;
    }
}

function CheckZero(cntr, strText) {
    var strValue = $('#' + cntr).val();
    if (strValue == "0") {
        sweetWarningAlert(strText + " can not be zero");
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}

var tdate = new Date();
var dd = tdate.getDate(); //yields day
var MMM = month[tdate.getMonth()]; //yields month
var yyyy = tdate.getFullYear(); //yields year
var curDate = dd + "-" + MMM + "-" + yyyy;

function CheckGreaterDate(cntr, strText) {
    var myDate = $("input#" + cntr).val();
    // sweetWarningAlert(myDate + '===' + curDate);
    if (curDate != "") {
        var dateParts = myDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var cDate = new Date(newDateStr);
        //sweetWarningAlert(cDate);
        var dateParts1 = curDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        //sweetWarningAlert(tdate);
        if (cDate > tdate) {
            sweetWarningAlert(strText + " must be less than or equal to current date");
            $('#' + cntr).focus();
            return false;
        }
        return true;
    }
}
function CompareGreaterDate(Controlname1, Controlname2, Fieldname1, Fieldname2) {
    var fromDate = $("input#" + Controlname1).val();
    var toDate = $("input#" + Controlname2).val();
    // sweetWarningAlert(myDate + '===' + curDate);
    //sweetWarningAlert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // sweetWarningAlert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // sweetWarningAlert(tdate);
        if (tdate > fdate) {
            sweetWarningAlert(Fieldname2 + " can not be greater than " + Fieldname1);
            $("input#" + Controlname2).focus();
            return false;
        }
        return true;
    }
}
function CheckLessDate(cntr, strText) {
    var myDate = $("input#" + cntr).val();
    var now = new Date();
    //sweetWarningAlert(myDate + '===' + curDate);
    if (curDate != "") {
        var dateParts = myDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var cDate = new Date(newDateStr);
        //sweetWarningAlert(cDate);
        var dateParts1 = curDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        //sweetWarningAlert(tdate);
        if (cDate < tdate) {
            sweetWarningAlert(strText + " must be greater than or equal to current date");
            $('#' + cntr).focus();
            return false;
        }
        return true;
    }
}

//Checkbox validation
function CheckUncheckGrid() {
    var totChk = $('.RowCheck input[type="checkbox"]').length;
    var totChecked;
    $('[id$=chkSelectAll]').change(function () {
        if ($(this).is(':checked')) {
            $('.RowCheck input[type="checkbox"]').prop('checked', true);
        } else {
            $('.RowCheck input[type="checkbox"]').prop('checked', false);
        }
    });
    $('.RowCheck input[type="checkbox"]').change(function () {
        totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
        if (totChecked == totChk) {
            $('[id$=chkSelectAll]').prop('checked', true);
        } else {
            $('[id$=chkSelectAll]').prop('checked', false);
        }
    });
}

function CheckTime(ctrlDate, cntrFromTime, cntrToTime) {
    var myDate = $("input#" + ctrlDate).val();
    var myFromTime = $("input#" + cntrFromTime).val();
    var myToTime = $("input#" + cntrToTime).val();
    //sweetWarningAlert(myDate + '===' + curDate);
    if (myDate != "") {
        var dateParts = myDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var StartTime = new Date(newDateStr + ' ' + myFromTime);
        // sweetWarningAlert(StartTime);       
        //        var dateParts1 = curDate.split("-");
        //        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var EndTime = new Date(newDateStr + ' ' + myToTime);
        //sweetWarningAlert(EndTime);
        var DiffTime = new Number(EndTime.getTime() - StartTime.getTime());
        if (DiffTime < 0) {
            sweetWarningAlert('Out Time Can Not Be Earlier Than In Time');
            $('#txtOutTime').focus();
            return false;
        }
        return true;
    }
}

function DateDifference(Controlname1, Controlname2, DType) {
    var fromDate = $("input#" + Controlname1).val();
    var toDate = $("input#" + Controlname2).val();
    //sweetWarningAlert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // sweetWarningAlert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // sweetWarningAlert(tdate);
        var diff_date = tdate - fdate; sweetWarningAlert(diff_date);
        var num_years = diff_date / 31536000000;
        var num_months = (diff_date % 31536000000) / 2628000000;
        var num_days = ((diff_date % 31536000000) % 2628000000) / 86400000;

        if (DType == "D") {
            return Math.floor(num_days);
        }
        if (DType == "M") {
            return Math.floor(num_months);
        }
        if (DType == "Y") {
            return Math.floor(num_years);
        }
    }
}

function groupTable($rows, startIndex, total) {
    if (total === 0) {
        return;
    }
    var i, currentIndex = startIndex, count = 1, lst = [];
    var tds = $rows.find('td:eq(' + currentIndex + ')');
    var ctrl = $(tds[0]);
    lst.push($rows[0]);
    for (i = 1; i <= tds.length; i++) {
        if (ctrl.text() == $(tds[i]).text()) {
            count++;
            $(tds[i]).addClass('deleted');
            lst.push($rows[i]);
        }
        else {
            if (count > 1) {
                ctrl.attr('rowspan', count);
                groupTable($(lst), startIndex + 1, total - 1)
            }
            count = 1;
            lst = [];
            ctrl = $(tds[i]);
            lst.push($rows[i]);
        }
    }
}



// For checking max length (controlId, CharacterLimit, SpanId)
function chkMaxLength(e, t, n) { try { if (document.getElementById(e) != null) { e = document.getElementById(e) } if (e != null) { if (e.value[0] == " ") { e.value = e.value.substr(1, e.value.length); e.value = e.value.trim() } if (e.value.length > t) { e.value = e.value.substring(0, t); sweetWarningAlert("Maximum " + t + " characters are allowed."); e.focus() } } n = document.getElementById(n); if (n != null) { if (e.value.length == 0) { $(n).html("Maximum " + t + " characters are allowed.") } else { $(n).html(t - e.value.length + " characters are left.") } } } catch (r) { } }

// To check decimal (controlId, DecimalPlaces)
function CheckDecimal(e, t) { try { var n = ""; var r; if (parseInt(t)) { r = t } else { r = 2 } var i = document.getElementById(e); if (i == "undefined" || i == null) { i = e } if (typeof i.value === "undefined") { n = i.innerHTML.trim() } else { n = i.value.trim() } if (n.split(".").length - 1 > 1 || n.charAt(n.length - 1) == "." || n.charAt(0) == ".") { if (typeof i.value === "undefined") { setTimeout(function () { sweetWarningAlert("Please enter valid decimal !"); $("#" + i.getAttribute("id")).effect("shake", { direction: "left", times: 2, distance: 5 }, 800) }, 1) } else { setTimeout(function () { sweetWarningAlert("Please enter valid decimal !"); $(i).focus() }, 1) } return false } else { if (n.substr(n.lastIndexOf(".") + 1, n.length).length > r && n.lastIndexOf(".") > -1) { if (typeof i.value === "undefined") { setTimeout(function () { sweetWarningAlert("Only " + r + " digits are allowed after decimal !"); $("#" + i.getAttribute("id")).effect("shake", { direction: "left", times: 2, distance: 5 }, 800) }, 1) } else { setTimeout(function () { sweetWarningAlert("Only " + r + " digits are allowed after decimal !"); $(i).focus() }, 1) } return false } else { return true } } } catch (s) { } }

// To make decimal (controlId, DecimalPlace)
function makeDecimal(e, t) { var n = document.getElementById(e); var r; if (parseInt(t)) { r = t } else { r = 2 } if (n == "undefined" || n == null) { n = e } if (typeof n.value === "undefined") { if (n.innerHTML.trim().length > 0) { n.innerHTML = parseFloat(n.innerHTML.trim()).toFixed(r) } } else { if (n.value.trim().length > 0) { n.value = parseFloat(n.value.trim()).toFixed(r) } } }

function CheckBeforeDelete(e, t) {
    try {
        var n = false; $("#" + e + " tr").find("td:nth-child(" + t + ")").each(function () {
            if ($(this).find("input:checkbox").prop("checked") === true) { n = true }
        });
        if (n) {
            if (confirm(" Are you sure you want to Delete the Record(s) !")) {
                return true
            } else {
                return false
            }
        } else {
            setTimeout(function () {
                sweetWarningAlert("Please select a Record to Delete !");
                $("#" + e + " tr").each(function () {
                    //if (!$(this).find("td:eq(" + (parseInt(t) - 1) + ")").find("input:checkbox").prop("disabled")) {
                    if ($(this).find("td:eq(" + (parseInt(t) - 1) + ")").find('.RowCheck').length > 0) {
                        $(this).find("td:eq(" + (parseInt(t) - 1) + ")").effect("highlight", { color: "#d9534f" }, 1e3)
                    }
                })
            }, 1); return false
        }
    } catch (r) { sweetWarningAlert(r) }
}




//--------------------------------------------------------------------------------------------------------------------------

//---------------------------------------- Included By Bindeswari on 07-Jan-2015 ----------------------------------------------------------------------------------

function ValidateEmail(cntr) {
    var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    var strValue = $('#' + cntr).val();
    if (!filter.test(strValue)) {
        sweetWarningAlert("Plese Enter a Valid Email!");
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}
function SelectToArchive(e, t) {
    try {
        var n = false; $("#" + e + " tr").find("td:nth-child(" + t + ")").each(function () {
            if ($(this).find("input:checkbox").prop("checked") === true) { n = true }
        });
        if (n) {
            if (confirm(" Are you sure you want to Archive the Record(s) !")) {
                return true
            } else {
                return false
            }
        } else {
            setTimeout(function () {
                sweetWarningAlert("Please select a Record to Archive !");
                $("#" + e + " tr").each(function () {
                    //if (!$(this).find("td:eq(" + (parseInt(t) - 1) + ")").find("input:checkbox").prop("disabled")) {
                    if ($(this).find("td:eq(" + (parseInt(t) - 1) + ")").find('.RowCheck').length > 0) {
                        $(this).find("td:eq(" + (parseInt(t) - 1) + ")").effect("highlight", { color: "#d9534f" }, 1e3)
                    }
                })
            }, 1); return false
        }
    } catch (r) { sweetWarningAlert(r) }
}
//---------------------------------------- Included By Bindeswari on 07-Jan-2015 ----------------------------------------------------------------------------------

//---------------------------------------Included By Rakesh Rana On 12-01-2016 -----------------------------------------------------------------------------


(function ($) {

    $.fn.extend({
        limiter: function (limit, elem1) {
            $(this).on("keyup focus", function () {
                setCount(this, elem1);
            });
            function setCount(src, elem1) {
                var chars = src.value.length;
                if (chars > limit) {
                    src.value = (src.value.substr(0, limit));
                    chars = limit;
                }
                elem1.text(limit - chars);
            }
            setCount($(this)[0], elem1);
        }
    });
})(jQuery);

function checkForFileType(ctrl, objArray) {
    var id = ctrl.id;
    var fileExtension = objArray;
    if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
        sweetWarningAlert("Invalid format. Please choose valid file format!!!");
        $("#" + id).val('');
        $("#" + id).focus();
        return false;
    }
}
function ConfirmAction(cntr) {
    var strValue = $('#' + cntr).val();
    if (!confirm('Are you sure you want to ' + strValue + ' ?')) {
        return false;
    }
    else {
        return true;
    }
}

function loadNavigation(pgName, gLink, pLink, fLink, lLink, title) {
    var totLink = '';
    var pathName = window.location.pathname;
    var fileName = pathName.split('/').reverse()[0].split('.').reverse()[1];
    if (pgName.toLowerCase() == fileName.toLowerCase())
        if (pLink != '') {
            $('#' + gLink).addClass('active open');
        } else {
            $('#' + gLink).addClass('active');
        }
    $('#' + pLink).addClass('active');
    if (lLink != '') {
        totLink = "<li>" + fLink + " </li><li>" + lLink + "</li>";
    }
    else {
        totLink = " <li class='active'> " + fLink + "</li>";
    }

    $('#navigation').html('<li><a href="../admin/dashboard.aspx" alt="Home" title="" ><i class="ace-icon fa fa-home home-icon"></i></a></li>' + totLink);
    $('#title').append(title);
    printHeader = title;
}

function PrintPage() {
    var windowName = "PrintPage";
    var wOption = "width=1000,height=600,menubar=yes,scrollbars=yes,location=no,left=100,top=100";
    var cloneTable = $("#viewTable").clone();
    cloneTable.find('input[type=text],select,textarea').each(function () {
        var elementType = $(this).prop('tagName');
        if (elementType == 'SELECT')
            var textVal = $(this).find("option:selected").text();
        else
            var textVal = $(this).val();
        $(this).replaceWith('<label>' + textVal + '</label>');
    });
    cloneTable.find('a').each(function () {
        var anchorVal = $(this).text();
        $(this).replaceWith('<label>' + anchorVal + '</label>');
    });
    var wWinPrint = window.open("", windowName, wOption);
    wWinPrint.document.open();
    wWinPrint.document.write("<html><head><link href='../css/Print.css' rel='stylesheet'><title></title></head><body>");
    wWinPrint.document.write('<div style="padding:0px 5px 5px 5px; margin-bottom:10px; border-bottom:#aeaeae solid 3px;"><img src=../img/print-jtdclogo.png height=55 style="float: left;margin-right: 10px;" /><div style="float: left;padding-top: 10px;"><h1>Jharkhand Tourism Development Corporation Ltd.</h1> <small>Govt. of Jharkhand</small> </div><div style="clear: both;"></div></div>');
    wWinPrint.document.write("<div id='printHeader' class='hd_title'>" + printHeader + "</div>");
    wWinPrint.document.write("<div id='printContent'>" + cloneTable.html() + "</div>");
    wWinPrint.document.write("</body></html>");
    wWinPrint.document.close();
    wWinPrint.focus();
    return wWinPrint;
}
function setLoading(Visible) {
    var displayValue = Visible ? "block" : "none";
    $("#Processing").css("display", displayValue);
}
var printMe
var backMe
var indicate
//var printHeader
//window.history.forward();

