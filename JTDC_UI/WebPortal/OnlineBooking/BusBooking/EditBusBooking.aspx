<%@ page language="C#" autoeventwireup="true" inherits="BookPayment_EditBusBooking" CodeFile="EditBusBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
<link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
<link href="../../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme" href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form2" runat="server">
  <ucheader:header ID="header1" runat="server" />
  <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <div class="loading" align="center">
        Loading. Please wait.<br />
        <br />
        <img src="../../Image/turningArrow.gif" alt="" />
    </div>
  <!--/header end-->
  <%--<div id="main-slider-in"> <img src="../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img"/> </div>--%>
  <%--<ucnavigation:navigation ID="navigation1" runat="server" />--%>
  <div class="clearfix"></div>
  <div class="inner-content pdnone">
    <div class="bg-ltgary pd-35">
      <div class="container tourpkg-container">
        <!--/Navigation end-->
        <div class="text-center hdr-bg">
          <h2><span id="pageTitleid"></span></h2>
        </div>
        <div class="marginb-15"></div>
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
                <li><a href="#" title="Preview Details"><span>Preview Details</span></a></li>
                <li><a href="#" title="Payment"><span>Payment</span></a></li>
                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
             </ul>
            </div>
          </div>
        </div>
        <div class="marginb-15"></div>

        <h3 class="heading-text">User Details</h3>
                    <div class="row">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                        <div class="bg-well">
                        
                            <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Name</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <%--<asp:Label ID="lblVisitorNm" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>--%>
                                            <asp:TextBox ID="txtVisitorNm" runat="server" MaxLength="50"></asp:TextBox>
                                             <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtVisitorNm"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True"
                                                FilterMode="ValidChars" ValidChars=" .">
                                            </cc1:FilteredTextBoxExtender>
                                        </div>
                                        
                                        <label class="col-sm-2 col-sm-offset-1" for="txtEmailId">
                                            Email-Id</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>

                                            <asp:TextBox ID="txtEmail" runat="server" MaxLength="50"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtEmail"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                                FilterMode="ValidChars" ValidChars=" ._@">
                                            </cc1:FilteredTextBoxExtender>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-2 " for="ddlAgentName">
                                            Address</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <%--<asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>--%>
                                            <asp:TextBox ID="txtAddress" runat="server" MaxLength="50"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtAddress"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                                FilterMode="ValidChars" ValidChars=" .-/">
                                            </cc1:FilteredTextBoxExtender>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                            Mobile</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                             <asp:TextBox ID="txtMobile" runat="server" MaxLength="12"></asp:TextBox>
                                             <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMobile"
                                                FilterType="Custom,Numbers" Enabled="True"
                                                FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                             <br />
                                             <span style="font-style:italic">(SMS & Mail will be send to this Mobile No and Mail Id.)</span>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                            
                            
                        </div>
                        </div>
                    </div>

                    <h3 class="heading-text">Booking Details</h3>
                     <div class="row">
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                        <div class="bg-well">
                            <div class="form-group">
                            <label class="col-sm-4" for="txtEmailId">
                                            Location From</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblFrom" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="ddlAgentName">
                                            Location To</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                             <asp:Label ID="lblTo" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                     <label class="col-sm-4" for="txtEmailId">
                                            Bus Name</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblBusNm" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label> 
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="txtEmailId">
                                            Date Of Journey</label>
                                        <div class="col-sm-4">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblDateJourny" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label> 
                                            <%--<div class="input-group">
                                                            <asp:TextBox ID="txtPickupDate" runat="server" CssClass="form-control date-picker"
                                                                data-date-format="dd-M-yyyy"></asp:TextBox>
                                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                                        </div>--%>
                                                        <%--<asp:Button ID="btnCheck" CssClass="btn btn-success" runat="server" 
                                    Text="Check Availabilities" onclick="btnCheck_Click"/>--%>
                                        </div>
                                        <%--<div id="divMsg" runat="server" class="col-sm-3" style="font-weight:bold">
                                                        <asp:Label ID="lblMsg" runat="server" Text=" "></asp:Label></div>--%>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="txtEmailId">
                                            Departure Time</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="txtDeparture" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label> 
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="ddlAgentName">
                                            Arrival Time</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="txtArrival" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>  
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4" for="ddlAgentName">
                                            Seat Nos</label>
                                        <div class="col-sm-8">
                                            <span class="colon">:</span>
                                            <asp:Label ID="lblNoOfPerson" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>   
                                        </div>
                                        <div class="clearfix"></div>
                                    </div>

                        </div>
                    </div>
                    <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                        <table class="table table-striped table-bordered table-hover full-table ">
                        <tr>
                                                    <th class="adjst-wdth"> Total Fare</th>
                                                    <th align="right" width="125px"><div align="right">(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</div></th>
                                                </tr>
                                               
                                                <tr>
                                                    <td>
                                                        Base Amount
                                                    </td>
                                                    <td align="right">
                                                    <asp:Label ID="lblFare" runat="server" Text=" " CssClass="control-control red"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        Discount (<asp:Label ID="lblDixPer" runat="server" Text=" "></asp:Label> <asp:Label ID="lblDiscountIn" runat="server" Text=" "></asp:Label>)
                                                        
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblDiscount" runat="server" Text=" "></asp:Label>
                                                        <asp:HiddenField ID="hdnDiscountPer" runat="server" Value="0"/>
                                                    </td>
                                                </tr>
                                                <tr>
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
                                                    <td>
                                                        Payable Amount 
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblPaybleAmt" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" height="80px"> </td>
                                                </tr>
                                                
                                            </table>
                    </div>
                    <div class="clearfix"></div>
                    </div>
                     <h3 class="heading-text">Passenger Details</h3>

        <div class="row">
                    <div class="col-sm-12 col-xs-12 no-padding">
                       
                <table class="table table-bordered table-responsive">
                    <thead>
                        <tr>
                            <th width="145px">
                                Title
                            </th>
                            <th>
                                Name
                            </th>
                            <th width="75px">
                                Age
                            </th>
                            <%--<th>
                               Seat No
                            </th>--%>
                            <th width="75px">
                            </th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>
                                <asp:DropDownList ID="ddlTitle" runat="server" CssClass="form-control">
                                <asp:ListItem Value="0">--Select Title--</asp:ListItem>
              <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
              <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
              <asp:ListItem Value="Miss">Miss</asp:ListItem>
            </asp:DropDownList>
                            </td>
                            <td>
                                <asp:TextBox ID="txtName" CssClass="form-control" runat="server" MaxLength="50"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtName"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True"
                                                FilterMode="ValidChars" ValidChars=" .">
                                            </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtAge" CssClass="form-control" Width="50px" runat="server" MaxLength="3"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtAge"
                                                FilterType="Custom,Numbers" Enabled="True"
                                                FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                            </td>
                           
                            <td align="right">
                                <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                                    onclick="document.getElementById('btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                    </i></a>
                                <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                    Style="display: none;" OnClick="btnAddmore_Click"/>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <div class="table-responsive"> 
                
                <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true"  DataKeyNames="BookingId" OnRowUpdating="grvTarif_RowUpdating">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="45px">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Title" DataField="Title"/>
                        <asp:BoundField HeaderText="Name" DataField="Name"/>
                        <asp:BoundField HeaderText="Age" HeaderStyle-Width="75px" DataField="Age"/>
                        <asp:TemplateField HeaderText="Edit" HeaderStyle-Width="65px">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                           <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("BookingId") %>' />
                           <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("Title") %>' />
                            
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                    </Columns>
                </asp:GridView>

                        </div>
                         <div>
<asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
       <asp:HiddenField ID="hdnBookingId" runat="server" />
       <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
        <asp:HiddenField ID="hdnType" runat="server" Value="0" />
        <asp:HiddenField ID="hdnCount" runat="server" Value="0" />
        <asp:HiddenField ID="hdnSS" runat="server" Value="0" />
                     <asp:HiddenField ID="hdnUserType" runat="server" Value="0" />
                     <asp:HiddenField ID="hdnSeatAvl" runat="server" Value="0"/>
                     <asp:HiddenField ID="hdnBusId" runat="server" Value="0" />
         <asp:Button ID="btnNext" runat="server" Text="Next &raquo;" OnClick="btnNext_Click"
                        CssClass="btn btn-success btn-sm" ></asp:Button>
          <%--<asp:Button ID="Button2" runat="server" Text="Next &raquo;" PostBackUrl="~/OnlineBooking/printreceipt.aspx" CssClass="btn btn-success btn-sm"></asp:Button>--%>
        </div>

                        </div> 
                    </div>
                    
                
  

  
  

</div>
</div>
</div>

  <ucfooter:footer ID="footer1" runat="server" />
</form>
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('BusBook', 'glOther', 'Bus Booking', '', '');
        // Right-click disable
        $(document).bind("contextmenu", function (e) {
            e.preventDefault();
        });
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
    function pageLoad() {
        $('.date-picker').datepicker({
            autoclose: true,
            todayHighlight: true
        });
    }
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
    $("#btnNext").click(function (e) {
        if (!BlankTextBox('txtVisitorNm', 'Name')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtVisitorNm')) {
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
        if (!BlankTextBox('txtAddress', 'Address')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtAddress')) {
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
    });
    $("#btnAddmore").click(function (e) {
        if (!ValidateDropdown('ddlTitle', 'Title')) {
            return false;
        };
        if (!BlankTextBox('txtName', 'Mobile')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtName')) {
            return false;
        };
        if (!BlankTextBox('txtAge', 'Age')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtAge')) {
            return false;
        };
    });
</script>
</body>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>

</html>