<%--#region Page Info
//**********************************************************************************************
// File Name             :  TermsCondition.aspx
// Description           :  Terms and Conditions of local site seeing booking
// Created by            :  Subhashree Chinaray
// Created on            :  26/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion
--%>

<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_Local_Site_Seeing_TermsCondition" CodeFile="TermsCondition.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <div class="text-center hdr-bg">
                            <h2>
                                <span id="pageTitleid"></span>
                            </h2>
                        </div>
                        <div class="marginb-15">
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <div id="crumbs">
                                    <ul>
                                        <li><a href="#" class="active" title="Booking Details"><span>Booking Details</span></a></li>
                                        <li><a href="#" class="active" title="Preview"><span>Preview</span></a></li>
                                        <li><a href="#" class="active" title="Make Payment"><span>Make Payment</span></a></li>
                                        <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                        <div class="marginb-15">
                        </div>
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
                                            <asp:GridView ID="grdCancellationPolicy" runat="server" AutoGenerateColumns="False"
                                                CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                                                class="table table-bordered table-responsive" DataKeyNames="CancellID" HeaderStyle-CssClass="GVHeader">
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
                                            <asp:GridView ID="grdChildPolicy" runat="server" AutoGenerateColumns="False" CellPadding="0"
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
                                            <%--  </div>--%>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div>
                            <asp:CheckBox ID="chk" runat="server" />
                            I have read and agree to the <a href="http://localhost:7001/ITA-JTDC/content/policy"
                                target="_blank" title="Terms & Conditions" id="aterms" runat="server">Terms & Conditions</a>
                            with <a href="http://localhost:7001/ITA-JTDC/content/terms" id="aprivate" runat="server"
                                target="_blank" title="Privacy Policy">Privacy Policy</a>.
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div class="pd-10">
                </div>
                <div class="text-right">
                    <asp:Button ID="btnNext" OnClick="btnNext_Click" runat="server" Text="Make Payment &raquo;"
                        CssClass="btn btn-success btn-sm"></asp:Button>
                </div>
            </div>
        </div>
    </div>
    <asp:Panel Style="display: none" runat="server" ID="pnl1">
        <div class="marginb-15">
            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                <h3 class="heading-text">
                    User Details</h3>
                <div class="bg-well">
                    <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblVisitorNm" runat="server" Text="Label"></asp:Label>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                            Mobile</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblMbl" runat="server" Text="Label"></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Email-Id</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblEmailid" runat="server" Text="Label"></asp:Label>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                            Address</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lbladdress" runat="server" Text="Label"></asp:Label>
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
                </div>
            </div>
            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                <h3 class="heading-text">
                    Booking Details
                </h3>
                <div class="bg-well">
                    <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Package Name</label>
                        <div class="col-sm-4">
                            <asp:Label ID="lblPkgNm" runat="server" CssClass="form-control" Text="Label"></asp:Label>
                        </div>
                        <label class="col-sm-2" for="txtEmailId">
                        </label>
                        <div class="col-sm-3">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Valid From</label>
                        <div class="col-sm-4">
                            <asp:Label ID="lblvalidFrm" runat="server" CssClass="form-control" Text="Label"></asp:Label>
                        </div>
                        <label class="col-sm-2" for="txtEmailId">
                            Valid To</label>
                        <div class="col-sm-3">
                            <asp:Label ID="lblvalidTo" runat="server" CssClass="form-control" Text="Label"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Departure Time</label>
                        <div class="col-sm-4">
                            <asp:Label ID="lbldeptime" runat="server" CssClass="form-control" Text="Label"></asp:Label>
                        </div>
                        <label class="col-sm-2" for="txtEmailId">
                            Arrival Time</label>
                        <div class="col-sm-3">
                            <asp:Label ID="lblaritime" runat="server" CssClass="form-control" Text="Label"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Fooding Charge(per head)</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="lblFoodPrice" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-sm-2" for="txtEmailId">
                            Recreation Charge(per head)</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblRecreationPrice" runat="server" Text=""></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2" for="txtEmailId">
                            Package Iteration</label>
                        <div class="col-sm-4">
                            <asp:Label ID="lblpkgIter" runat="server" CssClass="form-control" Text="Label"></asp:Label>
                        </div>
                        <label class="col-sm-2" for="txtEmailId">
                            Snippet</label>
                        <div class="col-sm-3">
                            <asp:Label ID="lblsnpt" runat="server" CssClass="form-control" Text="Label"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2" for="ddlPickUp">
                            Select PickUp Point</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblPickUpId" runat="server" Text=""></asp:Label>
                            <asp:HiddenField ID="hdnPickUpId" Value="0" runat="server" />
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-3">
                            Booking Date</label>
                        <div class="col-sm-5">
                            <asp:Label ID="lblbookingdt" runat="server" Text="Label"></asp:Label>
                        </div>
                        <div class="col-sm-4">
                            <%-- <asp:Button ID="btnChkavl" runat="server" Text="Check Available" OnClick="btnChkavl_Click" />--%>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <%-- <div class="well well-sm custom_color" id="divCkhavl" runat="server" visible="false">
                                        <asp:Label ID="lblchk" runat="server" Text=""></asp:Label>
                                    </div>--%>
                </div>
            </div>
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
                           
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="intAdult" HeaderText="Adult" />
                    <asp:BoundField DataField="intChild" HeaderText="Child" />
                    <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delete">
                        <ItemTemplate>
                            <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                            <asp:HiddenField ID="hdnCatid" runat="server" Value='<%#Eval("intCategory") %>' />
                             <asp:HiddenField ID="hdnPriceId" runat="server" Value='<%#Eval("intpriceid") %>' />
                            <asp:HiddenField ID="hdnVehclePrc" runat="server" Value='<%#Eval("decvehiclePrc") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <h3 class="heading-text">
                Receiver Details (Optional)</h3>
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
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-Width="65px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                            CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                        </asp:LinkButton>
                                        <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("intBookingId") %>' />
                                        <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("Title") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
            <asp:HiddenField ID="lbltotBill" runat="server" Value="0" />
            <asp:HiddenField ID="lblAftrDisAmt" runat="server" Value="0" />
            <asp:HiddenField ID="lblLuxuryTax" runat="server" Value="0" />
            <asp:HiddenField ID="lblServiceTax" runat="server" Value="0" />
            <asp:HiddenField ID="lblPaybleAmt" runat="server" Value="0" />
            <asp:HiddenField ID="hdnBookingdt" runat="server" Value="0" />
            <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
            <asp:HiddenField ID="hdnLevelDetlId" runat="server" Value="0" />
            <asp:HiddenField ID="hdnUserId" runat="server" Value="0" />
            <asp:HiddenField ID="hdnTourPkgId" runat="server" Value="0" />
            <asp:HiddenField ID="hdnvchTypeId" runat="server" Value="0" />
        </div>
    </asp:Panel>
    <div>
        <asp:HiddenField ID="hddnvchBookingTypeId" runat="server" />
        <asp:HiddenField ID="hddnintUserType" runat="server" />
        <asp:HiddenField ID="hddnUserId" runat="server" />
        <asp:HiddenField ID="hddnlocalPkgId" runat="server" />
        <asp:HiddenField ID="hddnintLevelDetailId" runat="server" Value="0" />
        <asp:HiddenField ID="hdnValidFrm" runat="server" Value="0" />
        <asp:HiddenField ID="hdnValidTo" runat="server" Value="0" />
        <asp:HiddenField ID="hdnPrice" runat="server" Value="0.00" />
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
        loadNavigation('Local Sight Seeing', 'glOther', 'Local Sight Seeing', '', '');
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
