var printMe
var backMe
var indicate
//var printHeader
//window.history.forward();

  
function loadNavigation(pgName,gLink,pLink,fLink,lLink,title) {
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
        if(lLink != '') {
            totLink = "<li>" + fLink + " </li><li>" + lLink + "</li>";
        }
        else {
            totLink = " <li class='active'> " + fLink + "</li>";
        }
       
		$('#navigation').html('<li><a href="../dashboard/dashboard.aspx" alt="Home" title="" ><i class="ace-icon fa fa-home home-icon"></i></a></li>'+ totLink);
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


$(function () {
    if (indicate) {
        $('#loadComponents').append('<div align="right" id="indicate"><img src="../img/indicates.gif" /> * Marks Indicates Mandatory Fields.</div>');
    }
    if (printMe) {
        $('#loadComponents').append('<a href="javascript:PrintPage();void(0)" title="Print" id="printIcon" class="btn btn-inverse btn-xs" ><span class="glyphicon glyphicon-print"></span></a>');
    } 
    if (backMe) {
        $('#loadComponents').append('<a href="javascript: history.go(-1);" title="Back Me" id="backMe" class="btn btn-info btn-xs" ><span class="glyphicon glyphicon-arrow-left"></span></a>');
    }
})


function TextCounter(ctlTxtName,lblCouter,numTextSize)
    {
     var txtName = document.getElementById(ctlTxtName).value;
     var txtNameLength = txtName.length;
     if (parseInt(txtNameLength) > parseInt(numTextSize)) 
     {
     var txtMaxTextSize = txtName.substr(0,numTextSize)
     document.getElementById(ctlTxtName).innerHTML = txtMaxTextSize;
     alert("Entered Text Exceeds '"+ numTextSize +"' Characters.");
      document.getElementById(lblCouter).innerHTML = 0;
     return false;
     }
     else
     {
       document.getElementById(lblCouter).innerHTML = parseInt(numTextSize) -parseInt(txtNameLength);
       return true;
     }
    }
    
    function blockspecialchar_first(e) {
	                var str;
	                str = e.value;
	            }
				
//*************** Function for Copy rihgt 
$.fillCopyright = function(selDiv,title)
	{
		var curDate 	= new Date();
		var curYear 	= curDate.getFullYear();
		var copyVal		= "Copyright &copy; "+ "<b>" +curYear + "</b>" +" "+title+", All Rights Reserved";
		$('#'+selDiv).html(copyVal);
	}					
   