<%@ page language="C#" autoeventwireup="true" inherits="Booking_BusTermsCondition" CodeFile="BusTermsCondition.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <asp:ScriptManager runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <%--<div id="main-slider-in">
        <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img" />
    </div>--%>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <%--<ucnavigation:navigation ID="navigation1" runat="server" />--%>
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container">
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
                            <p class="text-center">
                                <em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall
                                    be 100 % of the Amount of the period of Booking."</em></p>
                        </div>
                    </div>
                </div>--%>
                <div class="row">
                    <div class="col-sm-12">
                        <div id="crumbs">
                            <ul>
                                <li><a href="#" class="active" title="Booking Details"><span>Booking Details</span></a></li>
                                <li><a href="#" class="active" title="Preview"><span>Preview </span></a></li>
                                <li><a href="#" class="active" title="Make Payment"><span>Make Payment</span></a></li>
                                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="marginb-15">
                </div>
                <div>
                    <div style="text-align: center; width: 100%; font-weight: bold">
                        <h4>
                            <u>Terms & Conditions</u></h4>
                    </div>
                    <div class="bg-white">
                        <table class="table table-striped table-bordered table-hover table-responsive">
                            <tr>
                                <td style="width: 80%">
                                    <h3>
                                        Cancellation Policy</h3>
                                    <p>
                                        Cancellation charges will be applied as per below mention table.</p>
                                    <div class="table-responsive">
                                        <asp:GridView ID="grdTransport" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                            DataKeyNames="CancellID" HeaderStyle-CssClass="GVHeader">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex+1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Before Days" DataField="BeforeDays"></asp:BoundField>
                                                <asp:BoundField HeaderText="Deducted %" DataField="Deduction"></asp:BoundField>
                                                <asp:BoundField HeaderText="Description" DataField="Description"></asp:BoundField>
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
                                    <h3>
                                        Children Policy</h3>
                                    <p>
                                        Children above 9 years will be consider as adult.Children Policy will be applied
                                        as per below mention table.</p>
                                    <div class="table-responsive">
                                        <asp:GridView ID="gvChildPol" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                            DataKeyNames="ChildBookingPolId" HeaderStyle-CssClass="GVHeader">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex+1 %>
                                                    </ItemTemplate>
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
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div>
                    <asp:CheckBox ID="chk" runat="server" />
                    I have read and agree to the <a target="_blank" title="Terms & Conditions" id="aacTerms"
                        runat="server">Terms & Conditions</a> with <a target="_blank" title="Privacy Policy"
                            id="aacPrivecy" runat="server">Privacy Policy</a>.</div>
                <div class="text-right">
                    <asp:Button ID="btnNext" runat="server" Text="Make Payment &raquo;" CssClass="btn btn-success btn-sm"
                        OnClick="btnNext_Click"></asp:Button>
                    <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnMobile" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnEmail" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnDiscountIn" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnDiscountPer" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnFare" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnDiscount" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnAftrDisAmt" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnServiceTax" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnPaybleAmt" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnType" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnUserType" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnbookedSeat" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnNewBooking" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnTaxValue" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnNm" runat="server" Value=" " />
                    <asp:HiddenField ID="hdnAddress" runat="server" Value=" " />
                    <asp:HiddenField ID="hdnSS" runat="server" Value="0" />
                    <asp:HiddenField ID="hdndateJourney" runat="server" Value="0" />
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
<link href="../../css/bootstrap-timepicker.min.css" type="text/css" rel="stylesheet" />
<link href="../../css/bootstrap-timepicker.css" type="text/css" rel="stylesheet" />
<link href="../../js/bootstrap-timepicker.js" type="text/javascript" />
<link href="../../js/bootstrap-timepicker.min.js" type="text/javascript" />
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('BusBooking', 'glOther', 'Bus Booking', '', '');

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
