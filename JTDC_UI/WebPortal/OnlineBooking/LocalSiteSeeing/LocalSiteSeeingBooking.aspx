<%--#region Page Info
//**********************************************************************************************
// File Name             :  LocalSiteSeeingBooking.aspx
// Description           :  Preview of local site seeing booking
// Created by            :  Subhashree Chinaray
// Created on            :  26/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion
--%>

<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_Local_Site_Seeing_LocalSiteSeeingBooking" CodeFile="LocalSiteSeeingBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head" runat="server">
    <title>Local Sight Seeing</title>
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
    <link href="../../css/jquery.fancybox.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
    <link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
    <script src="../../js/jquery.scrollbox.js"></script>
    <script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
    <link href="../../css/bootstrap-timepicker.css" rel="stylesheet" type="text/css" />
    <link href="../../css/bootstrap-timepicker.css" type="text/css" rel="stylesheet" />
    <link href="../../js/bootstrap-timepicker.js" type="text/javascript" />
    <link href="../../js/bootstrap-timepicker.min.js" type="text/javascript" />
    <style type="text/css">
        .modal
        {
            position: fixed;
            top: 0;
            left: 0;
            background-color: White;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }
        .loading
        {
            font-family: Arial;
            font-size: 10pt;
            border: 5px solid #67CFF5;
            width: 200px;
            height: 100px;
            display: none;
            position: fixed;
            background-color: White;
            z-index: 999;
        }
        .centered
        {
            position: fixed;
            top: 30%;
            left: 50%; /* bring your own prefixes */
            transform: translate(-50%, -50%);
        }
    </style>
    <script src="../../js/script.min.js" type="text/javascript"></script>
    <script type="text/javascript">

        $(document).ready(function () {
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
        //        $('form').live("submit", function () {
        //            ShowProgress();
        //        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <ucnavigation:navigation ID="navigation1" runat="server" />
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
                <div class="row">
                    <div class="col-sm-12">
                        <div class="text-danger pd-10">
                            <div class="marginb-15">
                            </div>
                            <p class="text-center">
                                <em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall
                                    be 100 % of the Amount of the period of Booking."</em></p>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12">
                        <div id="crumbs">
                            <div class="marginb-15">
                            </div>
                            <ul>
                                <li><a href="#" class="active" title="Booking Details"><span>Booking Details</span></a></li>
                                <li><a href="#" class="active" title="Preview"><span>Preview</span></a></li>
                                <li><a href="#" title="Make Payment"><span>Make Payment</span></a></li>
                                <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <asp:UpdatePanel ID="UpdatePanel1" EnablePartialRendering="true" runat="server">
                        <ContentTemplate>
                            <h3 class="heading-text">
                                Primary Guest Details</h3>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Guest Name</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblVisitorNm" runat="server" Text=""></asp:Label>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                    Mobile</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblMbl" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Email-Id</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblEmailid" runat="server" Text=""></asp:Label>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                    Address</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lbladdress" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Identity Type</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblIdentityNm" runat="server" Text=""></asp:Label>
                                    <asp:HiddenField ID="hdnIdentityId" runat="server" />
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                    Identity No</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblIdentityNo" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <h3 class="heading-text">
                                Booking Details
                            </h3>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Package Name</label>
                                <div class="col-sm-10">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblPkgNm" runat="server" Text=""></asp:Label>
                                    <%--<asp:DropDownList ID="ddlPackage" CssClass="form-control" runat="server" OnSelectedIndexChanged="ddlPackage_SelectedIndexChanged"
                                                AutoPostBack="True">
                                            </asp:DropDownList>--%>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Valid From</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblvalidFrm" runat="server" Text=""></asp:Label>
                                </div>
                                <label class="col-sm-3" for="txtEmailId">
                                    Valid To</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblvalidTo" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Departure Time</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lbldeptime" runat="server" Text=""></asp:Label>
                                </div>
                                <label class="col-sm-3" for="txtEmailId">
                                    Arrival Time</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblaritime" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Fooding Charge(per head)</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblFoodPrice" runat="server" Text=""></asp:Label>
                                </div>
                                <label class="col-sm-3" for="txtEmailId">
                                    Recreation Charge(per head)</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblRecreationPrice" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Package Iteration</label>
                                <div class="col-sm-10">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblpkgIter" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Snippet</label>
                                <div class="col-sm-10">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblsnpt" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2">
                                    Booking Date</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblbookingdt" runat="server" Text="Label"></asp:Label>
                                </div>
                                <label class="col-sm-3" for="ddlPickUp">
                                    PickUp Point</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblPickUpId" runat="server"></asp:Label>
                                    <asp:HiddenField ID="hdnPickUpId" Value="0" runat="server" />
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <%-- <div class="well well-sm custom_color" id="divCkhavl" runat="server" visible="false">
                                        <asp:Label ID="lblchk" runat="server" Text=""></asp:Label>
                                    </div>--%>
                            <h3 class="heading-text">
                                Vehicle Details
                            </h3>
                            <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover"
                                AutoGenerateColumns="false" DataKeyNames="PriceId">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                        <ItemStyle Width="5%" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CatS" HeaderText="Vehicle Name" />
                                    <asp:BoundField DataField="dcmPrice" HeaderText="Price" />
                                    <asp:BoundField DataField="intNoofAdlt" HeaderText="Total Seat No" />
                                    <asp:BoundField DataField="intNoofChlid" HeaderText="Back Seat No" />
                                    <asp:BoundField DataField="vchChqueDDNo" HeaderText="Bus Name" />
                                </Columns>
                            </asp:GridView>
                            <h3 class="heading-text">
                                Price Detail</h3>
                            <asp:GridView ID="grdPrice" runat="server" class="table table-bordered table-condensed"
                                AutoGenerateColumns="false" DataKeyNames="intTourPackageId">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="vchCategory" HeaderText="Vehicle" />
                                    <asp:BoundField DataField="intSeatNo" HeaderText="Total Seat" />
                                     <asp:TemplateField HeaderText="Bus Seat No(s)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSeatNO" runat="server" Text='<%#Eval("intNoOfNight") %>'></asp:Label>
                                            <asp:HiddenField ID="hdnCatid" runat="server" Value='<%#Eval("intCategory") %>' />
                                            <asp:HiddenField ID="hdnPriceId" runat="server" Value='<%#Eval("intpriceid") %>' />
                                            <asp:HiddenField ID="hdnVehclePrc" runat="server" Value='<%#Eval("decvehiclePrc") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="intAdult" HeaderText="Adult" />
                                    <asp:BoundField DataField="intChild" HeaderText="Child" />
                                </Columns>
                            </asp:GridView>
                            <div runat="server" id="divGst">
                            <h3 class="heading-text">
                                GST Number for this booking (optional)</h3>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtReceiverName">
                                    Name</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblReceiverName" runat="server" Text="Label"></asp:Label>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="txtReceAddress">
                                    Address</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblReceAddress" runat="server" Text=""></asp:Label>
                                    <asp:HiddenField ID="hdnRecv" runat="server" />
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="ddlState">
                                    State</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblStateNm" runat="server" Text=""></asp:Label>
                                    <asp:HiddenField ID="hdnStateId" runat="server" />
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="txtReceivStateCode">
                                    State Code</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblReceivStateCode" runat="server" Text=""></asp:Label>
                                    <%--<asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>--%>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtGSTIN">
                                    GSTIN</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblGSTIN" runat="server" Text=""></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            </div>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPaymentDetails_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Payment Detail
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("vchInvoiceNo") %>'></asp:Label>
                                                <%-- (--%>
                                                <%-- <asp:Label ID="lblTaxPercentage" runat="server" Text='<%# Eval("TaxPercentage") %>'></asp:Label>%)--%>
                                                <%--(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)--%>
                                            </ItemTemplate>
                                            <%--<FooterTemplate>
                                <asp:Label ID="lblTotal" runat="server" Text="Total Payable"></asp:Label>
                                (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                            </FooterTemplate>--%>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("numbaseAmt") %>'></asp:Label>
                                            </ItemTemplate>
                                            <%--<FooterTemplate>
                                <asp:Label ID="lblTotalPayable" runat="server"></asp:Label>
                            </FooterTemplate>--%>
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
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <h3 class="heading-text">
                                    Passenger Details</h3>
                                <div class="row">
                                    <div class="col-sm-12 col-xs-12 no-padding">
                                        <div class="table-responsive">
                                            <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                                                HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="intBookingId">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="45px">
                                                        <ItemTemplate>
                                                            <%#Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Title" DataField="Title" />
                                                    <asp:BoundField HeaderText="Name" DataField="Name" />
                                                    <asp:BoundField HeaderText="Age" HeaderStyle-Width="75px" DataField="Age" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div>
                        <asp:Button ID="btnNext" runat="server" Text="Next &raquo;" CssClass="btn btn-success btn-sm"
                            OnClick="btnNext_Click"></asp:Button>
                        <asp:LinkButton ID="lnkBtn" runat="server" CssClass="btn btn-danger btn-sm" OnClick="lnkBtn_Click">Cancel</asp:LinkButton>
                        <asp:HiddenField ID="hddnvchBookingTypeId" runat="server" />
                        <asp:HiddenField ID="hddnintUserType" runat="server" />
                        <asp:HiddenField ID="hddnUserId" runat="server" />
                        <asp:HiddenField ID="hddnlocalPkgId" runat="server" />
                        <asp:HiddenField ID="hddnintLevelDetailId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnValidFrm" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnValidTo" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnPrice" runat="server" Value="0.00" />
                        <asp:HiddenField ID="hdnGst" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
</html>
