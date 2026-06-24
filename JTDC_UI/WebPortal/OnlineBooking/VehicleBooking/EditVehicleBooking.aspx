<%@ page language="C#" autoeventwireup="true" inherits="Booking_VehicleBooking" CodeFile="EditVehicleBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Vehicle Booking</title>
    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script src="../../js/custom.js" type="text/javascript"></script>
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
    <link href="../../css/bootstrap-timepicker.min.css" type="text/css" rel="stylesheet" />
<link href="../../js/bootstrap-timepicker.min.js" type="text/javascript" />
<script src="../../js/bootstrap-datepicker.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $('document').ready(function () {
            //        window.history.forward();
            loadNavigation('VehicleBooking', 'glOther', 'Vehicle Booking', '', '');

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

          //  $('.timepicker1').timepicker();

            // Right-click disable
////            $(document).bind("contextmenu", function (e) {
////                e.preventDefault();
////            });
            //Disable key press F12
            $(document).keydown(function (e) {
                if (e.which === 123) {
                    return false;
                }
            });

            window.history.forward();
            $(document).on("keydown", keydown);
            $(document).on("keyup", keyup);
        });
        function keydown(e) {

            if ((e.which || e.keyCode) == 116 || ((e.which || e.keyCode) == 82 && ctrlKeyDown)) {
                // Pressing F5 or Ctrl+R
                e.preventDefault();
            } else if ((e.which || e.keyCode) == 17) {
                // Pressing  only Ctrl
                ctrlKeyDown = true;
            }
        };
        function keyup(e) {
            // Key up Ctrl
            if ((e.which || e.keyCode) == 17)
                ctrlKeyDown = false;
        };
        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }


    </script>
    
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <asp:ScriptManager runat="server">
    </asp:ScriptManager>
    <div class="loading" align="center" id="divLoading" runat="server">
        Loading. Please wait.<br />
        <br />
        <img src="../../Image/turningArrow.gif" alt="" />
    </div>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <%--<div id="main-slider-in">
        <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img" />
    </div>--%>
    <div class="clearfix" id="divClearFix" runat="server">
    </div>
   
    <div class="inner-content pdnone" id="divFirst" runat="server">
  
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35" >
            <div class="container tourpkg-container" >
                <div  id="divUserNm" style="font-weight:bold;font-size:15px;text-align:right"  runat="server">
                    Welcome
                    <asp:Label runat="server" ID="lbluserNm"  CssClass="lblUserNm"></asp:Label>
                </div>
                <div class="clearfix">
                </div>
                <br />

                <!--/Navigation end-->
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="marginb-15">
                </div>
                <%--<div class="row">
          <div class="col-sm-12">
            <div class="text-danger pd-10">
              <p class="text-center"><em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall be 100 % of the Amount of the period of Booking."</em></p>
            </div>
          </div>
        </div>--%>
                <div class="row">
                    <div class="col-sm-12">
                        <div id="crumbs">
                            <ul>
                                <li><a href="#" class="active" title="Booking Details"><span>Booking Details</span></a></li>
                                <li><a href="#" title="Preview"><span>Preview</span></a></li>
                                <li><a href="#" title="Make Payment"><span>Make Payment</span></a></li>
                                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="marginb-15">
                </div>
                <h3 class="heading-text">
                    Visitor Details</h3>
                <div class="row">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                        <div class="bg-well">
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Name</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <%--<asp:Label ID="lblVisitorNm" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>--%>
                                    <asp:TextBox ID="lblVisitorNm" CssClass="form-control" runat="server" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="lblVisitorNm"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                        ValidChars=" .">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="txtEmailId">
                                    Email-Id</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtEmail"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" ._@">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="ddlAgentName">
                                    Address</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <%-- <asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>--%>
                                    <asp:TextBox ID="lblAddress" CssClass="form-control" runat="server" MaxLength="50"
                                        TextMode="MultiLine" Rows="3"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="lblAddress"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" .-/,()">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                    Mobile</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtMobile" CssClass="form-control" runat="server" MaxLength="12"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMobile"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                    <span style="font-style: italic">(SMS & Mail will be send to this Mobile No and Mail
                                        Id.)</span>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <h3 class="heading-text">
                    Booking Details</h3>
                <div class="row">
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                        <div class="bg-well">
                            <div class="form-group">
                                <label class="col-sm-4" for="txtEmailId">
                                    Location From</label>
                                <div class="col-sm-8">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtFrom"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" .,-">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-4" for="ddlAgentName">
                                    Location To</label>
                                <div class="col-sm-8">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtTo" runat="server" CssClass="form-control"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtTo"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" .,-">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-4" for="ddlAgentName">
                                    Estimated Distance</label>
                                <div class="col-sm-8">
                                    <span class="colon">:</span>
                                    <asp:Label ID="txtDistance" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                    * 2 (in Kms)
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-4" for="txtEmailId">
                                    Estimated Duration</label>
                                <div class="col-sm-8">
                                    <span class="colon">:</span>
                                    <asp:Label ID="txtDuration" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                    * 2 (In Hours)
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-4" for="txtEmailId">
                                    Travel Duration Type</label>
                                <div class="col-sm-8">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblTravelDurType" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                    <asp:HiddenField ID="hdnTravelDurType" runat="server" Value="0" />
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-4" for="txtEmailId">
                                    Pickup Date/Time</label>
                                <div class="col-sm-5">
                                    <span class="colon">:</span>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtPickupDate" runat="server" Enabled="false" style="cursor:pointer;" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="input-group" >
                                        <asp:TextBox ID="txtEndTime" runat="server" style="cursor:pointer;" class="form-control input-small timepicker1"></asp:TextBox>
                                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                    </div>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                        <table class="table table-bordered full-table margnbot0">
                            <tr>
                                <th class="adjst-wdth">
                                    Payment Amount
                                </th>
                                <th align="right" width="100px">
                                    <div align="right">
                                        (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</div>
                                </th>
                            </tr>
                            <tr>
                                <td>
                                    Base Amount
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbltotBill" runat="server" CssClass="control-control red"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Discount (<asp:Label ID="lblDixPer" runat="server" Text=" "></asp:Label>
                                    <asp:Label ID="lblDiscountIn" runat="server" Text=" "></asp:Label>)
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblDiscount" runat="server"></asp:Label>
                                    <asp:HiddenField ID="hdnDiscountPer" runat="server" Value="0" />
                                </td>
                            </tr>
                            <%--      <tr>
                                                    <td>
                                                        Amount After Discount 
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblAftrDisAmt" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        Service Tax (<asp:Label ID="lblTaxPer" runat="server" Text=" "></asp:Label> % )
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblServiceTax" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="font-weight:bold">
                                                        Payable Amount 
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblPaybleAmt" runat="server" ></asp:Label>
                                                    </td>
                                                </tr>--%>
                        </table>
                        <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                            HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("DESC") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("ActualPrice") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle Width="100px" />
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                    No Records Found.
                                </div>
                            </EmptyDataTemplate>
                            <HeaderStyle Font-Bold="True" />
                            <PagerStyle CssClass="paging" />
                        </asp:GridView>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div>
                    <asp:Button ID="btnNext" OnClick="btnNext_Click" runat="server" Text="Next &raquo;"
                        CssClass="btn btn-success btn-sm"></asp:Button>
                    <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnType" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnUserType" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnPaid" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnAmt" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnBookingMode" runat="server" Value="0" />
                    
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>

<script type="text/javascript" language="javascript">
   
    function pageLoad() {
        $("#txtDuration").blur(function () {
            makeDecimal(this);
        });
        $("#txtDistance").blur(function () {
            makeDecimal(this);
        });
        
    }


    $("#btnNext").click(function (e) {
        if (!BlankTextBox('lblVisitorNm', 'Visitor Name')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('lblVisitorNm')) {
            return false;
        };

        if (!BlankTextBox('txtEmail', 'Email-Id')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtEmail')) {
            return false;
        };
        var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
        var res = $("#txtEmail").val();
        if ($.trim(res).length != 0) {
            if (!emailReg.test(res)) {
                alert('Enter a valid Email-Id');
                $('#txtEmail').focus();
                return false;
            }

        }
        if (!BlankTextBox('lblAddress', 'Visitor Address')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('lblAddress')) {
            return false;
        };
        if (!BlankTextBox('txtMobile', 'Mobile')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtMobile')) {
            return false;
        };
        if (!MinimumLengthValidation('txtMobile', 10)) {
            return false;
        }
        //        var chkMbl = /^[789]\d{9}$/;
        //        if ($('#txtMobile').val().trim() != '') {
        //            if (!chkMbl.test($('#txtMobile').val().trim())) {
        //                alert("Please enter valid Mobile Number !");
        //                $("#txtMobile").focus();
        //                return false;
        //            }
        //        }
        if (!BlankTextBox('txtFrom', 'Location From')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtFrom')) {
            return false;
        };
        if (!BlankTextBox('txtTo', 'Location To')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtTo')) {
            return false;
        };
        if (!BlankTextBox('txtTo', 'Location To')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtTo')) {
            return false;
        };
        if (!BlankTextBox('txtPickupDate', 'PickUp Date')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtPickupDate')) {
            return false;
        };
        if (!BlankTextBox('txtEndTime', 'PickUp Time')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtEndTime')) {
            return false;
        };

        //        if (!confirm('Are you sure you want to modify Booking Details?')) {
        //            return false;
        //        }
        //        else {
        //            return true;
        //        }
    });
</script>
</html>
