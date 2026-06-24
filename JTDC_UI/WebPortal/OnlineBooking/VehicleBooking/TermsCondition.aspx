
<%@ page language="C#" autoeventwireup="true" inherits="Booking_TermsCondition" CodeFile="TermsCondition.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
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
<link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
<link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
<link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
<link href="../../css/custom.css" rel="stylesheet" type="text/css" />
<link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
</head>
<body class="contentpage page-cont">
<form id="form2" runat="server">
  <asp:ScriptManager ID="ScriptManager1" runat="server"> </asp:ScriptManager>
  <ucheader:header ID="header1" runat="server" />
  <!--/header end-->
  <%--<div id="main-slider-in">
        <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img" />
    </div>--%>
  <div class="clearfix"> </div>
  <div class="inner-content pdnone" id="divFirst" runat="server">
    <ucnavigation:navigation ID="navigation1" runat="server" />
    <div class="bg-ltgary pd-35">
      <div class="container tourpkg-container"> 
        
        <!--/Navigation end-->
        <div class="text-center hdr-bg">
          <h2> <span id="pageTitleid"></span> </h2>
        </div>
        <div class="marginb-15"> </div>
        <div class="row">
          <div class="col-sm-12">
            <div id="crumbs">
              <ul style="margin-top:49px">
                <li><a href="#" class="active" title="Booking Details"><span> Booking Details</span></a></li>
                <li><a href="#" class="active" title="Preview"><span>Preview </span></a></li>
                <li><a href="#" class="active" title="Make Payment"><span> Make Payment</span></a></li>
                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
              </ul>
            </div>
          </div>
        </div>
        <div class="marginb-15"></div>
        <div>
          <div style="text-align:center; width: 100%; font-weight: bold">
            <h4><u>Terms & Conditions</u></h4>
          </div>
          
          <div class="bg-white">
            <table class="table table-striped table-bordered table-hover table-responsive">
              <tr>
                <td style="width: 80%"><h3> Cancellation Policy</h3>
                  <p> Cancellation charges will be applied as per below mention table.</p>
                    <div class="table-responsive">
            <asp:GridView ID="grdTransport" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="CancellID" HeaderStyle-CssClass="GVHeader">
              <Columns>
              <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
                <ItemTemplate> <%#Container.DataItemIndex+1 %> </ItemTemplate>
              </asp:TemplateField>
              <asp:BoundField HeaderText="Before Days" DataField="BeforeDays"></asp:BoundField>
              <asp:BoundField HeaderText="Deducted %" DataField="Deduction"></asp:BoundField>
              <asp:BoundField HeaderText="Description" DataField="Description"></asp:BoundField>
              </Columns>
              <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver"> No Records Found. </div>
              </EmptyDataTemplate>
              <HeaderStyle Font-Bold="True" />
              <PagerStyle CssClass="paging" />
            </asp:GridView>
          </div>
                  <h3> Children Policy</h3>
                  <p> Children above 9 years will be consider as adult.Children Policy will be applied as per below mention table.</p>
                    <div class="table-responsive">
           <asp:GridView ID="gvChildPol" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="ChildBookingPolId" HeaderStyle-CssClass="GVHeader">
            <Columns>
            <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
                <ItemTemplate> <%#Container.DataItemIndex+1 %> </ItemTemplate>
              </asp:TemplateField>
            <asp:BoundField DataField="AgeRange" HeaderText="Age" />
            <asp:BoundField DataField="DiscountPercnt" HeaderText="Discount In(%)" />
             <asp:BoundField DataField="Description" HeaderText="Description" />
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
                  <%--<h3> Please Note</h3>
                  <p> Effective 2nd October 2008, the Government has introduced “No-Smoking” legislation
                    for hotels, restaurants and all public places. As a consequence, smoking is prohibited
                    in all parts of the hotel except in designated bedrooms where smoking is permitted.</p>
                  <p> The hotel has dedicated smoking guest bedrooms. Should you desire a smoking bedroom,
                    please let us know. We shall endeavor to reserve a smoking bedroom for you, subject
                    to availability.</p>
                  <p> For more information on your booking, call us at 0955 5800 800 / 1860 5000 700.
                    Please mention the Yatra Reference Number provided above to retrieve your booking.</p>
                  <p> Courts at Gurgaon, Harayana shall have exclusive jurisdiction over any disputes.</p>
                  <p> For any query or clarification, please write to us at <a href="#">enquiry@jtdc.co.in</a></p>--%></td>
              </tr>
            </table>
          </div>
        </div>
        <div>

          <asp:CheckBox ID="chk" runat="server" />
           I have read and agree to the <a target="_blank" title="Terms & Conditions" id="aacTerms" runat="server">Terms & Conditions</a> with <a target="_blank" title="Privacy Policy" id="aacPrivecy" runat="server">Privacy Policy</a>.</div>
      
      <div class="text-right">
        <asp:Button ID="btnNext" OnClick="btnNext_Click" runat="server" Text="Make Payment &raquo;" CssClass="btn btn-success btn-sm"></asp:Button>
        <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
        <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
        <asp:HiddenField ID="hdnLocationFrom" runat="server" Value="0" />
        <asp:HiddenField ID="hdnLocationTo" runat="server" Value="0" />
        <asp:HiddenField ID="hdnDistance" runat="server" Value="0" />
        <asp:HiddenField ID="hdnEstimatedTime" runat="server" Value="0" />
        <asp:HiddenField ID="hdnPickUpDate" runat="server" Value="0" />
        <asp:HiddenField ID="hdnPickUpTime" runat="server" Value="0" />
        <asp:HiddenField ID="hdnVisitorMobile" runat="server" Value="0" />
        <asp:HiddenField ID="hdnVisitorEmail" runat="server" Value="0" />
        <asp:HiddenField ID="hdnTotAmount" runat="server" Value="0" />
        <asp:HiddenField ID="hdnDiscountIn" runat="server" Value="0" />
        <asp:HiddenField ID="hdnDiscountAmt" runat="server" Value="0" />
        <asp:HiddenField ID="hdnAfterDiscountAmt" runat="server" Value="0" />
        <asp:HiddenField ID="hdnServiceTax" runat="server" Value="0" />
        <asp:HiddenField ID="hdnAfterServiceTaxAmt" runat="server" Value="0" />
        <asp:HiddenField ID="hdnDiscountPer" runat="server" Value="0"/>
        <asp:HiddenField ID="hdnUserType" runat="server" Value="0" />
          <asp:HiddenField ID="hdnLink" runat="server"/>
          <asp:HiddenField ID="hdnVisitorNm" runat="server" Value="0" />
          <asp:HiddenField ID="hdnAddrs" runat="server" Value="0" />
          <asp:HiddenField ID="hdnTravelDurType" runat="server" Value="0" />
           <asp:HiddenField ID="hdnNewBookingId" runat="server" Value="0" />
            <asp:HiddenField ID="hdnBookingMode" runat="server" Value="0" />
      </div></div>
    </div>
  </div>
  <ucfooter:footer ID="footer1" runat="server" />
</form>
</body>
<script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
<link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
<script src="../../js/jquery.scrollbox.js"></script>
<script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
<link href="../../css/bootstrap-timepicker.min.css" type="text/css" rel="stylesheet" />
<link href="../../css/bootstrap-timepicker.css" type="text/css" rel="stylesheet" />
<link href="../../js/bootstrap-timepicker.js" type="text/javascript" />
<link href="../../js/bootstrap-timepicker.min.js" type="text/javascript" />
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('VehicleBooking', 'glOther', 'Vehicle Booking', '', '');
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
    });
    $("#btnNext").click(function (e) {
        if ((document.getElementById('chk').checked == false)) {
            alert('Please choose Terms and Condition Acceptance');
            $("#chk").focus();
            return false;
        }
    });
   
    
</script>
</html>


