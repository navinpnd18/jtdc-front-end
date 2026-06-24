
//Screen Reader
$(document).ready(function () {
    setInterval(function () {
        $('.screenReader').each(function (i) {
            $(this).attr('tabindex', i);
        });
    }, 3000);

    $(".slide-toggle-search").click(function () {
        $(".slide-box").animate({
            width: "toggle"
        });
    });

    $('.tourpkg-container').css('min-height', $(window).height() - 460 + 'px');
    $('.inner-content .bg-ltgary .container:first-child').css('min-height', $(window).height() - 460 + 'px');
});

var min = 11;
var max = 17;
var reset = 14;
function increaseFontSize() {
    var p = document.getElementsByTagName('body');
    for (i = 0; i < p.length; i++) {
        if (p[i].style.fontSize) {
            var s = parseInt(p[i].style.fontSize.replace("px", ""));
        } else {
            var s = 17;
        }
        if (s != max) {
            s += 1;
        }
        p[i].style.fontSize = s + "px"
    }
}
function decreaseFontSize() {
    var p = document.getElementsByTagName('body');
    for (i = 0; i < p.length; i++) {
        if (p[i].style.fontSize) {
            var s = parseInt(p[i].style.fontSize.replace("px", ""));
        } else {
            var s = 11;
        }
        if (s != min) {
            s -= 1;
        }
        p[i].style.fontSize = s + "px"
    }
}

function reSetFontSize() {
    var p = document.getElementsByTagName('body');
    for (i = 0; i < p.length; i++) {
        if (p[i].style.fontSize) {
            var s = parseInt(p[i].style.fontSize.replace("px", ""));
        } else {
            var s = 14;
        }
        if (s != reset) {
            s = 14;
        }
        p[i].style.fontSize = s + "px"
    }
}

// Function for Copy rihgt 
$.fillCopyright = function (selDiv, title) {
    var curDate = new Date();
    var curYear = curDate.getFullYear();
    var copyVal = "Copyright &copy; " + "<b>" + curYear + "</b>" + " " + title + ", All Rights Reserved";
    $('#' + selDiv).html(copyVal);
}

$(document).ready(function () {
    $.fillCopyright('copy', 'JTDC');
});

function getQueryStringValues() {
    let vars = [], hash;
    let hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    for (let i = 0; i < hashes.length; i++) {
        hash = hashes[i].split('=');
        vars.push(hash[0]);
        vars[hash[0]] = hash[1];
    }
    return vars;
}
function loadNavigation(pgName, glClass, fLink, sLink, lLink) {
    var totLink = '';
    var pathName = window.location.pathname;
    var ff = pathName.split('/').reverse();
    var fileName = pathName.split('/').reverse()[0].split('.').reverse()[1];

    if (pgName == fileName)
        $('.' + glClass).addClass('active');
    //alert(glClass);
    if (lLink != '')
        totLink = " &nbsp; / &nbsp; " + fLink + " &nbsp; / &nbsp; " + sLink + " &nbsp; / &nbsp; " + lLink;
    else if (sLink != '')
        totLink = " &nbsp; / &nbsp; " + fLink + " &nbsp; / &nbsp; " + sLink;
    else
        totLink = " &nbsp; / &nbsp; " + fLink;

    //$('#pageTitleid').html(fLink);

    //$('#navigation').html("<a href='../OnlineBooking/BookingCancel.aspx' class='screenReader' alt='Home' title='Home'><i class='fa fa-home'></i></a>" + totLink);
    //$('#navigation').html("<a href='http://203.129.207.117:81/JTDC/' class='screenReader' alt='Home' title='Home'><i class='fa fa-home'></i></a>" + totLink);
    $('#navigation').html("<a href='http://tourism.jharkhand.gov.in/' class='screenReader' alt='Home' title='Home'><i class='fa fa-home'></i></a>" + totLink);

}

$(function () {
    $("#skipbtn").bind("click", function () {
        $('html, body').animate({
            scrollTop: $("#scrollto-div, .inner-content").offset().top
        }, 2000);
    });
});


//Function to textcounter.
function TextCounter(ctlTxtName, lblCouter, numTextSize) {
    var txtName = $('#' + ctlTxtName).val();
    var txtNameLength = txtName.length;
    if (parseInt(txtNameLength) > parseInt(numTextSize)) {
        var txtMaxTextSize = txtName.substr(0, numTextSize);
        $("#" + ctlTxtName).val(txtMaxTextSize);
        alert("Entered Text Exceeds '" + numTextSize + "' Characters.");
        $("#" + lblCouter).text(0);
        return false;
    }
    else {
        $("#" + lblCouter).text(parseInt(numTextSize) - parseInt(txtNameLength));
        return true;

    }
}



/*BACK*/
function goBack() {
    window.history.back()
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
//    $('#pageModal .modal-body').load(page);
    $('#pageModal .modal-body').html("<iframe width='100%' height='" + frm_hit + "px' src='" + page + "' frameborder='0' scrolling='yes'></iframe>");
    $('#pageModal .modal-footer').html(footer);
    if (footer == "") { $('#pageModal .modal-footer').remove(); }
    $('#pageModal').modal();
}
function openPageModal_MD(header, page, footer, frm_hit) {
    $('#pageModal-md .modal-header #myModalLabel').html(header);
    $('#pageModal-md .modal-body').load(page);
    //$('#pageModal-md .modal-body').html("<iframe width='100%' height='" + frm_hit + "px' src='" + page + "' frameborder='0'></iframe>");
    $('#pageModal-md .modal-footer').html(footer);
    if (footer == "") { $('#pageModal-md .modal-footer').remove(); }
    $('#pageModal-md').modal();
}
function hidePageModal(opt) {
    $('#pageModal').modal('hide');
    $('#pageModal .modal-header #myModalLabel').html("");
    $('#pageModal .modal-body').html("");
    $('#pageModal .modal-footer').html("");
    if (opt.reload == true) {
        location.reload();
    }
}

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
        alert("Please Select " + strText);
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}
function ValidateDrpdownList(cntr, strText) {
    var strValue = $('#' + cntr).val();
    if (strValue == "0") {
        alert("Please Select " + strText);
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}
//Blankfield validation for textbox
function BlankTextBox(cntr, strText) {
    var strValue = $('#' + cntr).val();
    if (strValue == "") {
        alert(strText + " can not be left blank");
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}

//Email validation
function ValidateEmail(cntr) {
    var email = $('#' + cntr).val();
    //alert(email);
    if (email != "") {
        var reg = /^[A-Za-z0-9]([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/
        if (!reg.test(email)) {
            alert('Enter a valid email id');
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
    var Mobile = /^[7-9][0-9]{9}$/
    var entered_no = $('#' + cntr).val();
    if (!Mobile.test(entered_no)) {
        alert('Enter a valid Mobile Number');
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
        alert('Enter a valid ' + strText);
        $('#' + cntr).focus();
        return false;
    }
    else
        return true;
}

//First Special characters Or White space are not allowed
function IsSpecialCharacter1stPalce(cntr) {
    var strValue = $('#' + cntr).val();
    // alert(strValue);
    if (strValue != "") {
        var FistChar = strValue.charAt(0);
        if (/^[a-zA-Z0-9]*$/.test(FistChar) == false) {
            alert('Special characters Or White space are not allowed at first place !!!');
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
    // alert(strValue);
    if (strValue != "") {
        var FistChar = strValue.charAt(0);
        if (FistChar == " ") {
            alert('White space are not allowed at 1st place !!!');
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
    //alert(strValue); alert(strValue.length);
    if (strValue.length > maxLen) {
        // Alert message if maximum limit is reached.        
        var msg = "You have reached your maximum limit of characters allowed";
        alert(msg);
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
            alert("Please enter minimum " + length + " characters or numbers");
            textbox.focus();
            return false;
        }
        else if (textbox.val().length > length) {
            alert("Please enter maximum " + length + " characters or numbers");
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
    //alert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // alert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // alert(tdate);
        if (fdate > tdate) {
            alert("Invalid Date Range!\n" + Fieldname2 + " can not be before " + Fieldname1);
            $("input#" + Controlname2).focus();
            return false;
        }
        return true;
    }
}

function CompareTwoDate(Controlname1, Controlname2, Fieldname1, Fieldname2) {
    var fromDate = $("input#" + Controlname1).val();
    var toDate = $("input#" + Controlname2).val();
    //alert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // alert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // alert(tdate);
        if (fdate > tdate) {
            alert(Fieldname2 + " can not be before " + Fieldname1);
            $("input#" + Controlname2).focus();
            return false;
        }
        return true;
    }
}


function CheckZero(cntr, strText) {
    var strValue = $('#' + cntr).val();
    if (strValue == "0") {
        alert(strText + " can not be zero");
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
    // alert(myDate + '===' + curDate);
    if (curDate != "") {
        var dateParts = myDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var cDate = new Date(newDateStr);
        //alert(cDate);
        var dateParts1 = curDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        //alert(tdate);
        if (cDate > tdate) {
            alert(strText + " must be less than or equal to current date");
            $('#' + cntr).focus();
            return false;
        }
        return true;
    }
}

function CheckLessDate(cntr, strText) {
    var myDate = $("input#" + cntr).val();
    var now = new Date();
    //alert(myDate + '===' + curDate);
    if (curDate != "") {
        var dateParts = myDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var cDate = new Date(newDateStr);
        //alert(cDate);
        var dateParts1 = curDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        //alert(tdate);
        if (cDate < tdate) {
            alert(strText + " must be greater than or equal to current date");
            $('#' + cntr).focus();
            return false;
        }
        return true;
    }
}
function CompareTwoDateGreater(Controlname1, Controlname2, Fieldname1, Fieldname2) {
    var fromDate = $("input#" + Controlname1).val();
    var toDate = $("input#" + Controlname2).val();
    //alert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // alert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // alert(tdate);
        if (fdate >= tdate) {
            alert(Fieldname2 + " can not be before or equal to " + Fieldname1);
            $("input#" + Controlname2).focus();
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
    //alert(myDate + '===' + curDate);
    if (myDate != "") {
        var dateParts = myDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var StartTime = new Date(newDateStr + ' ' + myFromTime);
        // alert(StartTime);       
        //        var dateParts1 = curDate.split("-");
        //        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var EndTime = new Date(newDateStr + ' ' + myToTime);
        //alert(EndTime);
        var DiffTime = new Number(EndTime.getTime() - StartTime.getTime());
        if (DiffTime < 0) {
            alert('Out Time Can Not Be Earlier Than In Time');
            $('#txtOutTime').focus();
            return false;
        }
        return true;
    }
}

function DateDifference(Controlname1, Controlname2, DType) {
    var fromDate = $("input#" + Controlname1).val();
    var toDate = $("input#" + Controlname2).val();
    //alert(fromDate+'==='+toDate);
    if (toDate != "") {
        var dateParts = fromDate.split("-");
        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
        var fdate = new Date(newDateStr);
        // alert(fdate);
        var dateParts1 = toDate.split("-");
        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
        var tdate = new Date(newDateStr1);
        // alert(tdate);
        var diff_date = tdate - fdate; alert(diff_date);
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
function chkMaxLength(e, t, n) { try { if (document.getElementById(e) != null) { e = document.getElementById(e) } if (e != null) { if (e.value[0] == " ") { e.value = e.value.substr(1, e.value.length); e.value = e.value.trim() } if (e.value.length > t) { e.value = e.value.substring(0, t); alert("Maximum " + t + " characters are allowed."); e.focus() } } n = document.getElementById(n); if (n != null) { if (e.value.length == 0) { $(n).html("Maximum " + t + " characters are allowed.") } else { $(n).html(t - e.value.length + " characters are left.") } } } catch (r) { } }

// To check decimal (controlId, DecimalPlaces)
function CheckDecimal(e, t) { try { var n = ""; var r; if (parseInt(t)) { r = t } else { r = 2 } var i = document.getElementById(e); if (i == "undefined" || i == null) { i = e } if (typeof i.value === "undefined") { n = i.innerHTML.trim() } else { n = i.value.trim() } if (n.split(".").length - 1 > 1 || n.charAt(n.length - 1) == "." || n.charAt(0) == ".") { if (typeof i.value === "undefined") { setTimeout(function () { alert("Please enter valid decimal !"); $("#" + i.getAttribute("id")).effect("shake", { direction: "left", times: 2, distance: 5 }, 800) }, 1) } else { setTimeout(function () { alert("Please enter valid decimal !"); $(i).focus() }, 1) } return false } else { if (n.substr(n.lastIndexOf(".") + 1, n.length).length > r && n.lastIndexOf(".") > -1) { if (typeof i.value === "undefined") { setTimeout(function () { alert("Only " + r + " digits are allowed after decimal !"); $("#" + i.getAttribute("id")).effect("shake", { direction: "left", times: 2, distance: 5 }, 800) }, 1) } else { setTimeout(function () { alert("Only " + r + " digits are allowed after decimal !"); $(i).focus() }, 1) } return false } else { return true } } } catch (s) { } }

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
                alert("Please select a Record to Delete !");
                $("#" + e + " tr").each(function () {
                    //if (!$(this).find("td:eq(" + (parseInt(t) - 1) + ")").find("input:checkbox").prop("disabled")) {
                    if ($(this).find("td:eq(" + (parseInt(t) - 1) + ")").find('.RowCheck').length > 0) {
                        $(this).find("td:eq(" + (parseInt(t) - 1) + ")").effect("highlight", { color: "#d9534f" }, 1e3)
                    }
                })
            }, 1); return false
        }
    } catch (r) { alert(r) }
}




//--------------------------------------------------------------------------------------------------------------------------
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
