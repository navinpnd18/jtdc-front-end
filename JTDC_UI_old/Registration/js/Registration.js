$(document).on("change", "input[type='file']", function (e) {
    //$('input[type="file"]').on('change', function (e) {
    CheckFile(this, 1024, 0, 'pdf,doc,docx', $(this).attr("value"));
});
$(window).load(function () {
    // Animate loader off screen
    setLoading(false);
    $('#status').fadeOut();
    $('#preloader').delay(50).fadeOut(100); // will fade out the white DIV that covers the website.
    $('body').delay(50).css({ 'overflow': 'visible' });
    //$('.modal').css('z-index', '-1');
});

$(document).on("click", '#chkCurrentAdd', function () {
    if ($(this).is(':checked')) {
        $('#txtPerAddress').val($('#txtCurrentAddress').val());
    } else {
        $('#txtPerAddress').val('');
    }
});
$("button.multiselect").on("click",function(){
    $(this).parent().addClass("open");
})
//$('.select modal in fade').removeAttr("z-index");

var Documents = [];
$(document).on("click", "#btnSubmit", function () {

    if (validateForm()) {
        //$(this).html("Please Wait...").attr('disabled', 'disabled');
        Documents = [];
        let lsUploadFolderName = $('#btnSubmit').attr('FolderName');
        $("input[type='file']").each(function () {
            if ($(this).val() != '') {
                upload($(this), $(this).attr('value'), lsUploadFolderName)
            }
        });
        $(this).off('click');
        SaveProperty(Documents);
    }
});
function upload(ctrl1, filename, fsUploadFolderName) {
    var fileUpload = $(ctrl1).get(0);
    var files = fileUpload.files;
    var formData = new FormData();
    if (files.length > 0) {
        formData.append("doc", files[0]);//files[0].name contains the file name
    }
    $.ajax({
        type: "POST",
        url: "../Registration/FileUploader.ashx?UploadFolder="+fsUploadFolderName+"&fileName=" + filename,
        dataType: "json",
        contentType: false, // Not to set any content header
        processData: false, // Not to process data
        data: formData,
        async: false,
        cache:false,
        success: function (result, status, xhr) {
            //let loResult = result.replace(/^\s+|\s+$/g, "");
            Documents.push(result);
        },
        beforeSend: function (response) {
            setLoading(true);
        },
        complete: function (response) {
            setLoading(false);
        },
        error: function (xhr, status, error) {
            alert(status);
        }
    });
}
function CheckFile(what, kb, iLen, types, fileName) {

    // what  : always =this in calling function
    // mb    : max file size allowed in MB
    // iLen  : max length of filename allowed (excluding the extension); 0 means don't test for length
    // types : comma-delimited string of allowed file extensions
    // eg, call with onchange="checkFile(this,4,50,'doc,docx,pdf')"
    var msg = '';
    var source = what.value;
    var i = source.lastIndexOf('\\');
    var j = source.lastIndexOf('.');
    var fName = source.substring(i + 1, j);

    var ext = source.substring(source.lastIndexOf(".") + 1, source.length).toLowerCase();
    var exts = types.split(',');
    var fileTypeAllowed = false;
    for (var k = 0; k < exts.length; k++) {
        if (ext == exts[k]) {
            fileTypeAllowed = true;
            break;
        }
    }
    if (fileTypeAllowed == true) {
        var regex = /^[A-Za-z0-9_ -]{1,1024}$/;
        if (!regex.test(fName)) {
            msg = 'The file name contains illegal characters\n Please re-name the file using only alphanumeric characters, hyphens, spaces and underscores\n';
        }
    } else {
        msg = 'Please upload files of the following types only:\n  ' + types + '\n';
    }
    if ((iLen > 0) && (fName.length > iLen)) {
        msg += 'The file name is too long\n  Please restrict it to ' + iLen.toString() + ' characters.\n';
    }
    var fileSize = what.files[0].size;
    var iMax = kb * 1024;
    if (!((fileSize > 0) && (fileSize <= iMax))) {
        msg += "The file size should be greater than 0 and less than " + kb.toString() + "KB\n";
    }
    //if (fName.toLocaleLowerCase() != fileName.toLocaleLowerCase()) {
    //    msg += 'FileName should be ' + fileName;
    //    what.value = null;
    //    sweetWarningAlert(msg);
    //    return;
    //}
    if (!(msg == '')) {
        what.value = null;
        sweetWarningAlert(msg + '\n' + fName + '.' + ext);
        return;
    }
    if (what.files && what.files[0]) {
        if (what.id != 'mainContent_fuDoc') {
            var filerdr = new FileReader();
            filerdr.onload = function (e) {
                //$('#imgprvw').attr('src', e.target.result);
                //$('#imgprvw').show();
            }
            filerdr.readAsDataURL(what.files[0]);
        }
    }
    var fileUpload = $(this).get(0);
    var files = fileUpload.files;

    // Create FormData object  
    //var fileData = new FormData();

    // Looping over all files and add it to FormData object  
    //for (var i = 0; i < files.length; i++) {
    //    fileData.append(files[i].name, files[i]);
    //}
    //name,$(this).attr("value")
    //for (var i = 0; i < files.length; i++) {
    //    fileData.append($(this).attr("value"), files[i]);
    //}
}
window.onerror = function (errorMsg, url, lineNumber) {
    setLoading(false);
    alert('Error: ' + errorMsg + ' Script: ' + url + ' Line: ' + lineNumber);
}
$(document).ready(function () {
    $(".date-picker3").prop("readonly", true);

    $('.date-picker3').css('cursor', 'pointer');

    //$("input:file").css('background', 'lightgreen');
    if ($('input').hasClass('date-picker')) {
        var date = new Date();
        var todate = new Date();
        var todate1 = new Date();
        var date2 = new Date();
        todate.setDate(date.getDate() + 90);
        todate1.setDate(date.getDate() + 91);
        date2.setDate(date.getDate() + 1);

        $('.date-picker').datepicker({
            startDate: date,
            endDate: todate,
            changeMonth: true,
            changeYear: true,
            showButtonPanel: true,
            autoclose: true,
            todayHighlight: true
        });
        $('.date-pickerYr').datepicker(
            {
                changeYear: true,
                dateFormat: 'yy',

                showButtonPanel: true,
                yearRange: '1990:2030'
            });
        $('.date-picker-1').datepicker({
            startDate: date2,
            endDate: todate1,
            autoclose: true
        });
    }
    //});
    //$(document).ready(function () {
    $(document).on("click", '#accept', function () {
        if ($(this).is(':checked')) {
            if (!$('#btnSubmit').is(':visible')) {
                $('#btnSubmit').css('display', 'inline-block');
            } else {
                $('#btnSubmit').css('display', 'none');
            }
        }
        else {
            $('#btnSubmit').css('display', 'none');
        }
    });
    if ($('select').hasClass('ddlFacilities')) {
        $(".ddlFacilities").multiselect({
            title: "Select Facility"
            //maxSelectionAllowed: 500,
            //includeSelectAllOption: true,
            //buttonWidth: '700px'
        });
        // $("input[type='file']").ratifyUpload();
        //$('.modal, .navbar-brand, .navbar-fixed-top').css("z-index", '');
    }
});
