<%@ page language="C#" autoeventwireup="true" inherits="JTDC_UI.WebPortal.OnlineBooking.HotelBooking.BookHotel" CodeFile="BookHotel.aspx.cs" enableviewstatemac="false" enableeventvalidation="false" viewstateencryptionmode="Never" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC :: Hotel Booking</title>
    <script src="../../js/jquery-1.10.2.min.js" type="text/javascript"></script>
    <link href="../../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../css/datepicker.min.css" />
    <link href="../../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../../css/contrast.css" />
    <script type="text/javascript" src="../../js/custom.js"></script>
    <script src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap.min.js")%>" type="text/javascript"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/WebPortal/js/bootstrap-datepicker.min.js")%>"></script>
   
    <style type="text/css">
        .modal12345
        {
            position: fixed;
            z-index: 999;
            height: 100%;
            width: 100%;
            top: 0;
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
            -moz-opacity: 0.8;
        }
        
        .center
        {
            z-index: 1000;
            margin: 300px auto;
            padding: 10px;
            width: 130px;
            background-color: White;
            border-radius: 10px;
            filter: alpha(opacity=100);
            opacity: 1;
            -moz-opacity: 1;
        }
        .center img
        {
            height: 128px;
            width: 128px;
        }
        .emClass
        {
            margin-top: 40px;
        }
    </style>
</head>
<body class="contentpage page-cont">
    <form id="form2" runat="server">
    <style type="text/css">
        .datepicker.dropdown-menu
        {
            z-index: 99999 !important;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnl1">
        <ProgressTemplate>
            <div class="modal12345">
                <div class="center">
                    <b>Processing.....</b>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <%--<div id="main-slider-in">
        <img src="../../images/hotelbooking-banner-small.jpg" alt="" width="100%" class="slider-img" />
    </div>--%>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone" id="divFirst" runat="server">
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container">
                <div id="divUserNm" style="font-weight: bold; font-size: 15px; text-align: right"
                    runat="server">
                    Welcome
                    <asp:Label runat="server" ID="lbluserNm" CssClass="lblUserNm"></asp:Label>
                </div>
                <!--/Navigation end-->
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="marginb-15">
                </div>
                <asp:UpdatePanel runat="server" ID="upnl1">
                    <ContentTemplate>
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="text-danger pd-10">
                                    <p class="text-center emClass" id="Pem" runat="server">
                                        <em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall
                                            be 100 % of the Amount of the period of Booking."</em></p>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <div id="crumbs">
                                    <ul>
                                        <li><a href="#" class="active" title="Hotel Booking"><span>Booking</span></a></li>
                                        <li><a href="#" title="Preview Details"><span>Preview Details</span></a></li>
                                        <li><a href="#" title="Payment"><span>Terms & Condition</span></a></li>
                                        <li><a href="#" title="Confirmation"><span>Confirmation</span></a></li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                        <%--  =========================================  START  Hotel Information    =================================================================--%>
                        <%--   <div class="marginb-15">--%>
                        <h3 class="heading-text">
                            Hotel Information</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding table-responsive">
                                <table class="table table-striped table-bordered table-hover ">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div>
                                                    <asp:Literal ID="ltrlHotelName" runat="server"></asp:Literal>
                                                </div>
                                                <div>
                                                    <asp:Literal ID="ltrlAddress" runat="server"></asp:Literal>
                                                </div>
                                            </td>
                                            <td>
                                                Phone No :<asp:Literal ID="ltrlPhoneNo" runat="server"></asp:Literal>
                                            </td>
                                            <td>
                                                Email ID :
                                                <asp:Literal ID="ltrlEmail" runat="server"></asp:Literal>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                        <%--  ========================================= END   Hotel Information    =================================================================--%>
                        <%--  =========================================  START  Customer Information    =================================================================--%>
                        <h3 class="heading-text">
                            Primary Guest Details</h3>
                        <div class="row">
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="">
                                           Primary Guest Name</label>
                                        <%--<asp:Label ID="lblUserType" runat="server"></asp:Label>--%>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <%--<asp:Label ID="lblname" runat="server" Text="" CssClass="mrgn-top-4"></asp:Label>--%>
                                            <asp:TextBox ID="lblname" runat="server" Text="" autocomplete="off" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtMobileNo">
                                            Mobile No</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtMobileNo" runat="server" autocomplete="off" Text="" CssClass="form-control"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="ddlIdentity">
                                            Identity Type</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:DropDownList ID="ddlIdentity" class="form-control" runat="server">
                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                <asp:ListItem Value="1">Voter Identity Card</asp:ListItem>
                                                <asp:ListItem Value="2">Adhaar Card</asp:ListItem>
                                                <asp:ListItem Value="3">Passport</asp:ListItem>
                                                <asp:ListItem Value="4">PAN Card</asp:ListItem>
                                                <asp:ListItem Value="5">Driving License</asp:ListItem>
                                                <asp:ListItem Value="6">Photo ID card issued by Central/ State Govt.</asp:ListItem>
                                                <asp:ListItem Value="7">Student Identity Card with photograph</asp:ListItem>
                                                <asp:ListItem Value="8">Other</asp:ListItem>
                                            </asp:DropDownList>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCustAddress">
                                            Primary Guest Address</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtCustAddress" runat="server" autocomplete="off" Text="" CssClass="form-control"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtEmailId">
                                            Email Id</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtEmailId" runat="server" autocomplete="off" Text="" CssClass="form-control"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtIdentity">
                                            Identity No</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtIdentity" runat="server" Text="" autocomplete="off" CssClass="form-control"></asp:TextBox>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <%--  =========================================  END  Customer Information    =================================================================--%>
                        <%--  =========================================  START  Receiver Information    =================================================================--%>
                        <h3 class="heading-text">
                            <asp:CheckBox ID="chkGST" runat="server" 
                                oncheckedchanged="chkGST_CheckedChanged" AutoPostBack="true" />
                            Add GST Number for this booking (optional)</h3>
                        <div class="row" id="divGST" runat="server">
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="">
                                           Company Name</label>
                                        <%--<asp:Label ID="lblUserType" runat="server"></asp:Label>--%>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <%--<asp:Label ID="lblname" runat="server" Text="" CssClass="mrgn-top-4"></asp:Label>--%>
                                            <asp:HiddenField ID="hdnGST" runat="server" />
                                            <asp:TextBox ID="txtReceiverName" runat="server" autocomplete="off" Text="" MaxLength="150"
                                                CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCustAddress">
                                            State
                                        </label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="5"
                                                AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <%--<asp:TextBox ID="txtState" runat="server" Text="" autocomplete="off" placeholder="State" MaxLength="50"
                                                CssClass="form-control"></asp:TextBox>--%>
                                            <%--<span class="requireed">*</span>--%>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtEmailId">
                                            GSTIN</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtGSTIN" runat="server" Text="" autocomplete="off" MaxLength="15"
                                                CssClass="form-control"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                                                FilterType="UppercaseLetters,Numbers,LowercaseLetters" TargetControlID="txtGSTIN"
                                                ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                            <%--<span class="requireed">*</span>--%>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well " style="height: 130px">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCustAddress">
                                           Company Address</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtReceiverAddress" runat="server" autocomplete="off" Text="" MaxLength="500"
                                                CssClass="form-control"></asp:TextBox>
                                            <%--<span class="requireed">*</span>--%>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCustAddress">
                                            State Code
                                        </label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtStateCode" runat="server" Text="" Enabled="false" autocomplete="off"
                                                MaxLength="4" placeholder="StateCode" CssClass="form-control"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                                FilterType="Numbers" TargetControlID="txtStateCode" ValidChars=" ">
                                            </cc1:FilteredTextBoxExtender>
                                            <%--
                                            <span class="requireed">*</span>--%>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCustAddress">
                                        </label>
                                        <div class="col-sm-6">
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <%--  =========================================  END  Receiver Information    =================================================================--%>
                        <%--  =========================================  START  Booking and Avalibility Information    =================================================================--%>
                        <h3 class="heading-text">
                            Booking Information</h3>
                        <div class="row">
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well set-height">
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCheckInDate">
                                            Check-In Date</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <div class="input-group">
                                                <%--<asp:TextBox ID="txtCheckInDate" runat="server" CssClass="form-control date-picker"
                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>--%>
                                                <asp:Label ID="txtCheckInDate" runat="server"></asp:Label>
                                            </div>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-4 control-label no-padding-right" for="txtCheckOutDate">
                                            Check-Out Date</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <div class="input-group">
                                                <%--  <asp:TextBox ID="txtCheckOutDate" runat="server" CssClass="form-control date-picker"
                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>--%>
                                                <asp:Label ID="txtCheckOutDate" runat="server"></asp:Label>
                                            </div>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                        <div class="form-group">
                                            <div class="col-sm-6 col-sm-offset-4 pading-top-12">
                                                <asp:LinkButton ID="lnkdetail" CssClass="" Font-Bold="true" href="#pageModal" data-toggle="modal"
                                                    runat="server">Check Availability</asp:LinkButton></div>
                                            <div class="clearfix">
                                            </div>
                                        </div>
                                        <%--  =========================================  END  Booking and Avalibility Information    =================================================================--%>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                <div class="bg-well no-bottom-border no-btm-margin">
                                    <div class="form-group no-btm-margin" style="padding-bottom: 10px;">
                                        <label class="col-sm-4 control-label no-padding-right" for="ddlRoomType">
                                            Room Type</label>
                                        <div class="col-sm-6">
                                            <span class="colon">:</span>
                                            <asp:DropDownList ID="ddlRoomType" class="form-control" runat="server" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlRoomType_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Text="-Service Load Failed-" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                            <br />
                                            <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" Visible="false" />
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                                <div class="table-responsive">
                                    <table class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <%--<th width="100px"></th>--%>
                                                <th width="65px" class="normal-font-style">
                                                    Adult
                                                </th>
                                                <th class="normal-font-style">
                                                    Child
                                                </th>
                                                <th class="normal-font-style" style="display: none;" id="thChild1">
                                                    Age (Child 1)
                                                </th>
                                                <th class="normal-font-style" style="display: none;" id="thChild2">
                                                    Age (Child 2)
                                                </th>
                                                <th class="normal-font-style" style="display: none;" id="thexPerson">
                                                    Extra Person
                                                </th>
                                                <th class="normal-font-style" id="thNoOfExtraPerson" runat="server">
                                                    No.Of Extra Person
                                                </th>
                                                <th class="normal-font-style" style="display: none;" id="thexBed">
                                                    Extra Bed
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <%--<td></td>--%>
                                                <td>
                                                    <asp:DropDownList ID="ddlAdult" Width="50px" class="form-control" runat="server">
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:HiddenField ID="hdnExtraPerson" Value="0" runat="server" />
                                                    <asp:HiddenField ID="hdnExtraBed" Value="0" runat="server" />
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlChild" Width="50px" class="form-control" runat="server">
                                                        <asp:ListItem>0</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td id="tdChild1" style="display: none;">
                                                    <asp:DropDownList ID="ddlChild1" Width="50px" class="form-control" runat="server">
                                                        <asp:ListItem>0</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                        <asp:ListItem>3</asp:ListItem>
                                                        <asp:ListItem>4</asp:ListItem>
                                                        <asp:ListItem>5</asp:ListItem>
                                                        <asp:ListItem>6</asp:ListItem>
                                                        <asp:ListItem>7</asp:ListItem>
                                                        <asp:ListItem>8</asp:ListItem>
                                                        <asp:ListItem>9</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td id="tdChild2" style="display: none;">
                                                    <asp:DropDownList ID="ddlChild2" Width="50px" class="form-control" runat="server">
                                                        <asp:ListItem>0</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                        <asp:ListItem>3</asp:ListItem>
                                                        <asp:ListItem>4</asp:ListItem>
                                                        <asp:ListItem>5</asp:ListItem>
                                                        <asp:ListItem>6</asp:ListItem>
                                                        <asp:ListItem>7</asp:ListItem>
                                                        <asp:ListItem>8</asp:ListItem>
                                                        <asp:ListItem>9</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td id="tdExPerson" style="display: none;">
                                                    <asp:RadioButtonList RepeatDirection="Horizontal" Style="display: inline;" ID="rdoExtraPerson"
                                                        runat="server" AutoPostBack="True" OnSelectedIndexChanged="rdoExtraPerson_SelectedIndexChanged">
                                                        <asp:ListItem Value="1">Yes</asp:ListItem>
                                                        <asp:ListItem Value="0" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                                <td id="tdNoOfExtraPerson" runat="server">
                                                    <asp:DropDownList ID="ddlNoOfExtraPerson" Width="50px" class="form-control" runat="server">
                                                    </asp:DropDownList>
                                                </td>
                                                <td id="tdExBed" style="display: none;">
                                                    <asp:RadioButtonList ID="rdoExtraBed" runat="server" RepeatDirection="Horizontal"
                                                        Style="display: inline">
                                                        <asp:ListItem Value="1">Yes</asp:ListItem>
                                                        <asp:ListItem Value="0" Selected="True">No</asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="8">
                                                    <div style="text-align: right;">
                                                        <asp:Button ID="btnAdd" CssClass="" Font-Bold="true" OnClick="btnAdd_Click" runat="server"
                                                            Text="Add Room" />
                                                    </div>
                                                    <asp:Label ID="lblMsgAvalability" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="clearfix">
                            </div>
                            <%--  =========================================  END  Room Information    =================================================================--%>
                            <%--  ========================================= START Sumaary Of Room Information    =================================================================--%>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <div id="viewTable" class="table-responsive">
                                    <asp:HiddenField ID="hdnDiscount" Value="0" runat="server" />
                                    <asp:HiddenField ID="hiddenDiscAmt" Value="0" runat="server" />
                                    <asp:HiddenField ID="TotalAmt" Value="0" runat="server" />
                                    <div runat="server" id="divNote" visible="false" style="text-align: right; font-weight: bold">
                                        * Note :- (A : Price Per Night) , (B : Price Per Extra Person) , (C : No Of Nights),
                                        (D : No.Of Extra Person)</div>
                                    <asp:GridView ID="grdRoomDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered"
                                        HeaderStyle-CssClass="GVHeader">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Room Type" DataField="RoomType"></asp:BoundField>
                                            <asp:BoundField HeaderText="No.of Adults" ItemStyle-HorizontalAlign="Right" DataField="Adult">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="No.of Children" ItemStyle-HorizontalAlign="Right" DataField="child">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Age(Child1)" ItemStyle-HorizontalAlign="Right" DataField="Age1">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Age(Child2)" ItemStyle-HorizontalAlign="Right" DataField="Age2">
                                            </asp:BoundField>
                                            <asp:BoundField HeaderText="Extra Person" DataField="ExtraPerson"></asp:BoundField>
                                            <asp:BoundField HeaderText="No. Of Extra Person" DataField="NoOfExtraPerson"></asp:BoundField>
                                            <asp:BoundField HeaderText="Extra Bed" Visible="false" DataField="ExtraBed"></asp:BoundField>
                                            <asp:BoundField HeaderStyle-CssClass="text-right" HeaderText="B (Extra Person) (in &#8377;)"
                                                DataFormatString="{0:#,0.00}" HtmlEncode="false" ItemStyle-HorizontalAlign="Right"
                                                DataField="ExtraPersonRate"></asp:BoundField>
                                            <asp:BoundField HeaderStyle-CssClass="text-right" HeaderText="A (Per Night) (in &#8377;)"
                                                DataFormatString="{0:#,0.00}" HtmlEncode="false" ItemStyle-HorizontalAlign="Right"
                                                DataField="Price"></asp:BoundField>
                                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-Font-Bold="true" ControlStyle-CssClass="noPrint"
                                                FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnRemove" runat="server" Text="Remove" Font-Size="Smaller" OnClick="btnRemove_Click" />
                                                    <asp:HiddenField runat="server" ID="hiddenExtraPerson" Value='<%#Eval("ExtraPerson") %>'>
                                                    </asp:HiddenField>
                                                    <asp:HiddenField runat="server" ID="hdnSlno" Value='<%#Eval("SlNo") %>'></asp:HiddenField>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle Font-Bold="True" />
                                        <PagerStyle CssClass="paging" />
                                    </asp:GridView>
                                </div>
                                <%--  ========================================= END Sumaary Of Room Information    =================================================================--%>
                            </div>
                        </div>
                        <%--  ========================================= START Bill Calculation    =================================================================--%>
                        <div class="row">
                            <div class="col-lg-7 col-md-7 col-sm-7 col-xs-12 no-padding col-sm-offset-5 tablewidth ">
                                <asp:GridView ID="grdAmountCalc" ViewStateMode="Enabled" runat="server" HorizontalAlign="Right"
                                    AutoGenerateColumns="False" Width="100%" ShowFooter="true" ItemStyle-VerticalAlign="Top"
                                    OnRowCreated="grdRoomDtls_RowCreated" CssClass="table table-bordered table-responsive no-btm-margin no-bottom-border"
                                    OnRowDataBound="grdAmountCalc_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Room Type" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <%#Eval("RoomType")%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                SubTotal
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderStyle-Width="50%" HeaderStyle-CssClass="text-center" HeaderText=" (A + (B x D)) x C"
                                            DataField="NoOfRoom" ItemStyle-HorizontalAlign="Center"></asp:BoundField>
                                        <asp:TemplateField HeaderStyle-Width="20%" HeaderText="Price (in &#8377;) " HeaderStyle-CssClass="text-right"
                                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <%#String.Format("{0:#,0.00}", Eval("Price"))%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle HorizontalAlign="Right" Font-Bold="true" />
                                    <HeaderStyle Font-Bold="true" />
                                    <RowStyle HorizontalAlign="Right" />
                                    <PagerStyle CssClass="paging" />
                                </asp:GridView>
                                <asp:GridView ID="grdTaxDetails" runat="server" HorizontalAlign="Right" AutoGenerateColumns="False"
                                    Width="100%" ItemStyle-VerticalAlign="Top" ShowHeader="false" ShowFooter="false"
                                    OnRowCreated="grdRoomDtls_RowCreated" CssClass="table table-bordered table-responsive no-btm-margin no-bottom-border">
                                    <Columns>
                                        <%-- <asp:BoundField ItemStyle-Width="60%"  ItemStyle-HorizontalAlign="Right"  DataField="TaxType"></asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Room Type" HeaderStyle-Width="30%" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <%#Eval("TaxType")%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                Total Payble Amount
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:BoundField ItemStyle-Width="50%" ItemStyle-HorizontalAlign="Right" DataField="TaxInPercnt">
                                        </asp:BoundField>--%>
                                        <asp:TemplateField HeaderStyle-Width="20%" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                <%#String.Format("{0:#,0.00}", Eval("TaxAmount"))%>
                                            </ItemTemplate>
                                            <ItemStyle Width="130px" />
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle HorizontalAlign="Right" Font-Bold="true" />
                                    <HeaderStyle Font-Bold="True" />
                                    <PagerStyle CssClass="paging" />
                                </asp:GridView>
                            </div>
                        </div>
                        <%--<div class="row">
                            
                        </div>
                       </div>--%>
                        <div class="row">
                            <asp:Button ID="btnShowParent" CssClass="btn btn-success" runat="server" Style="display: none"
                                OnClick="btnShow_Click" />
                        </div>
                        <%--  ========================================= END Bill Calculation    =================================================================--%>
                        <%--  ========================================= START Modal Popup    =================================================================--%>
                        <div class="modal fade bs-example-modal-lg" id="pageModal" tabindex="-1" role="dialog"
                            aria-labelledby="myModalLabel" aria-hidden="true">
                            <div class="modal-dialog modal-lg">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <img src="<%=Page.ResolveUrl("~/img/jtdc-logo-new.png")%>" width="250" alt="" />
                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                                            &times;</button>
                                        <%--<h4 class="modal-title pull-left" id="myModalLabel"></h4>--%>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div id="Div1" class="modal-body" runat="server">
                                        <div class="sec-box searchbox no-border marginb-25">
                                            <table border="0" cellspacing="0" cellpadding="0">
                                                <tbody>
                                                    <tr>
                                                        <td>
                                                            Check In
                                                        </td>
                                                        <td>
                                                            <div class="input-group" style="width: 100%">
                                                                <%--<input type="text" id="TextBox1" runat="server" class="form-control date-picker12" data-date-format="dd-M-yyyy" />--%>
                                                                <asp:TextBox ID="txtCheckInSearch" runat="server" CssClass="form-control date-picker"
                                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                                            </div>
                                                        </td>
                                                        <td width="10">
                                                        </td>
                                                        <td>
                                                            Check Out
                                                        </td>
                                                        <td>
                                                            <div class="input-group" style="width: 100%">
                                                                <%--<input type="text" id="TextBox2" runat="server" class="form-control date-picker12" data-date-format="dd-M-yyyy" />--%>
                                                                <asp:TextBox ID="txtCheckOutSearch" runat="server" CssClass="form-control date-picker-1"
                                                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                                                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                                            </div>
                                                        </td>
                                                        <td width="10">
                                                        </td>
                                                        <td width="10">
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnHide"  Visible="false" CausesValidation="false"  OnClick="btnHide_Click" runat="server"
                                                                Text="" />
                                                            <asp:Button ID="btnShow" CausesValidation="false" runat="server" CssClass="btn btn-success btn-sm" Text="Show"
                                                                OnClick="btnShow_Click"></asp:Button>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </div>
                                        <div class="table-bordered table-striped table-responsive">
                                            <asp:GridView ID="grdCheckAvailability" runat="server" AutoGenerateColumns="False"
                                                CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                                                class="table table-bordered table-responsive" DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader"
                                                OnRowDataBound="grdCheckAvailability_RowDataBound">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Sl #">
                                                        <HeaderStyle Width="55px" />
                                                        <ItemStyle Width="55px" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Room Type" DataField="RoomConfig"></asp:BoundField>
                                                    <asp:BoundField HeaderText="No. of Rooms" DataField="TotalRooms"></asp:BoundField>
                                                    <asp:BoundField HeaderText="No. of Rooms Available" DataField="AvailableRooms"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Price Per Day (in &#8377;)" DataField="PricePerDay">
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Extra Person Rate (in &#8377;)" DataField="ExtraPersonRate">
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                                        <HeaderTemplate>
                                                            Book</HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:LinkButton runat="server" ID="lnkSelect" OnClick="lnkSelect_Click" data-profileid='<%#String.Format("{0}",Eval("PropertyID"))%>'
                                                                Text="Select"></asp:LinkButton>
                                                            <asp:HiddenField ID="hdnRoomId" runat="server" Value='<%#Eval("RoomConfigID")%>' />
                                                            <asp:HiddenField ID="hdnAvailableRooms" runat="server" Value='<%#Eval("AvailableRooms")%>' />
                                                            <asp:HiddenField ID="hdnRoomType" Value='<%#Eval("RoomConfig")%>' runat="server" />
                                                        </ItemTemplate>
                                                        <HeaderStyle Width="75px" />
                                                        <ItemStyle Width="75px" />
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
                                        <strong>Note :</strong>
                                        <ul>
                                            <li>Applicable Taxes extra as per Govt. order.</li>
                                            <li>Children under 9 years of age will not chargeable.</li>
                                            <li>Tariff is subject to change without any notice .</li></ul>
                                    </div>
                                    <div class="modal-footer">
                                    </div>
                                </div>
                            </div>
                        </div>
                        <asp:HiddenField ID="hdnGridAvailableRooms" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnGridRoomType" runat="server" Value=" " />
                        <asp:HiddenField ID="hdnBookingMode" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnGSTIN" runat="server" />
                        <%--  ========================================= END Modal Popup    =================================================================--%>
                        <%--  ========================================= START Rate Break Up    =================================================================--%>
                        <div class="modal fade bs-example-modal-lg" id="RateBreakUpModal" tabindex="-1" role="dialog"
                            aria-labelledby="myModalLabel" aria-hidden="true">
                            <div class="modal-dialog modal-lg">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <img src="<%=Page.ResolveUrl("~/img/jtdc-logo.png")%>" width="250" alt="" />
                                        <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                                            &times;</button>
                                        <%--<h4 class="modal-title pull-left" id="myModalLabel"></h4>--%>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div id="Div2" class="modal-body" runat="server">
                                        <p>
                                            <asp:Label ID="lblRateBrkp" ForeColor="Red" runat="server" Text=" NB :- Tax Amount = ((Price+Extra Person Price)* Tax %) * No of Days"></asp:Label>
                                        </p>
                                        <div class="table-responsive">
                                            <asp:GridView ID="GrdRateBreakUp" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered"
                                                HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="GrdRateBreakUp_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Sl#">
                                                        <ItemTemplate>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Room Type">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblRoomType" runat="server" Text='<%# Eval("RoomTypeName") %>'></asp:Label>
                                                            <asp:Label ID="lblRoomId" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                                            <asp:HiddenField ID="hdnNoOfExtraPerson" runat="server" Value='<%# Eval("RoomID") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Check In Date" DataField="CheckinDate"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Check Out Date" DataField="CheckOutDate"></asp:BoundField>
                                                    <asp:BoundField HeaderText="No Of Days" DataField="NoOfDay"></asp:BoundField>
                                                    <%-- <asp:BoundField HeaderText="Price Per Day" ItemStyle-HorizontalAlign="Right" DataField="Price">
                                                 </asp:BoundField>--%>
                                                    <asp:BoundField HeaderText="Price Per Day (in &#8377;)" DataFormatString="{0:#,0.00}"
                                                        HtmlEncode="false" DataField="PricePerDay"></asp:BoundField>
                                                    <%--<asp:BoundField HeaderText="Extra Person Rate" DataField="ExtraPersonRate"></asp:BoundField>--%>
                                                    <asp:BoundField HeaderText="Extra Person (in &#8377;)" DataFormatString="{0:#,0.00}"
                                                        HtmlEncode="false" DataField="ExtraPersonRate"></asp:BoundField>
                                                    <asp:BoundField HeaderText="No of Extra Person" DataField="NoOfPerson"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Amount (in &#8377;)" DataFormatString="{0:#,0.00}" HtmlEncode="false"
                                                        DataField="Amount"></asp:BoundField>
                                                    <asp:BoundField HeaderText="Tax Type" Visible="false" DataField="TaxType"></asp:BoundField>
                                                    <asp:TemplateField HeaderText="Tax Type">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTaxType" runat="server" Text='<%#Eval("TaxType") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblTTaxType" Text="Total Tax" runat="server"></asp:Label>
                                                        </FooterTemplate>
                                                    </asp:TemplateField>
                                                    <%-- <asp:BoundField HeaderText="Tax Amount" DataField="TotalAmount"></asp:BoundField>--%>
                                                    <%--<asp:BoundField HeaderStyle-CssClass="text-right" HeaderText="Tax Amount (in &#8377;)"
                                                        DataFormatString="{0:#,0.00}" HtmlEncode="false" ItemStyle-HorizontalAlign="Right"
                                                        DataField="TotalAmount"></asp:BoundField>--%>
                                                    <asp:TemplateField HeaderText="Tax Amount (in &#8377;)">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTotalAmount" runat="server" Text='<%#Eval("TotalAmount") %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            <asp:Label ID="lblTTotalAmount" runat="server"></asp:Label>
                                                        </FooterTemplate>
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
                                    </div>
                                    <div class="modal-footer">
                                    </div>
                                </div>
                            </div>
                        </div>
                        <%--  ========================================= End Rate Break Up     =================================================================--%>
                        <script type="text/javascript" src="../../js/jquery.fancybox.js"></script>
                        <link rel="stylesheet" type="text/css" href="../../css/jquery.fancybox.css" media="screen" />
                        <script src="../../js/jquery.scrollbox.js"></script>
                        <script src="../../js/jquery.slickhover.js" type="text/javascript"></script>
                        <script type="text/javascript" language="javascript">
                            function keydown(e) {
                                if ((e.which || e.keyCode) == 116 || ((e.which || e.keyCode) == 82 && ctrlKeyDown)) {
                                    // Pressing F5 or Ctrl+R
                                    e.preventDefault();
                                } else if ((e.which || e.keyCode) == 17) {
                                    // Pressing only Ctrl
                                    ctrlKeyDown = true;
                                }
                            };
                            function keyup(e) {
                                // Key up Ctrl
                                if ((e.which || e.keyCode) == 17)
                                    ctrlKeyDown = false;
                            };

                            

                            function checkAvailability() {
                               
                                if($("#txtCheckInDate").text() != "" && $("#txtCheckOutDate").text() != "") {

                                    $("#btnHide").click();
                                }
                            }
                            function ExtraFieldChange() {

                                if ($("#hdnExtraPerson").val() == 1) {
                                    $("#tdExPerson").css("display", "");
                                    $("#thexPerson").css("display", "");
                                }
                                else {
                                    $("#tdExPerson").css("display", "none");
                                    $("#thexPerson").css("display", "none");

                                    $("#thNoOfExtraPerson").css("display", "none");
                                    $("#tdNoOfExtraPerson").css("display", "none");
                                }

                                if ($("#hdnExtraBed").val() == 1) {
                                    $("#tdExBed").css("display", "");
                                    $("#thexBed").css("display", "");
                                }
                                else {
                                    $("#tdExBed").css("display", "none");
                                    $("#thexBed").css("display", "none");
                                }
                            }
                            $('document').ready(function () {
                                $(document).on("keydown", keydown);
                                $(document).on("keyup", keyup);
                                //Right-click disable
                                $(document).bind("contextmenu", function (e) {
                                    e.preventDefault();
                                });
                                //Disable key press F12
                                $(document).keydown(function (e) {
                                    if (e.which === 123) {
                                        return false;
                                    }
                                });
                            });

                            Sys.Application.add_load(function () {

                                ExtraFieldChange();
                                loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');

                                groupTable($('#GrdRateBreakUp tr:has(td)'), 0, 9);

                                $('#GrdRateBreakUp .deleted').remove();

                              

                                $("#btnShow").click(function (e) {
                                    if (!BlankTextBox('txtCheckInSearch', 'Check In Date')) {
                                        return false;
                                    };
                                    if (!CheckLessDate('txtCheckInSearch', 'Check In Date')) {
                                        return false;
                                    };
                                    if (!BlankTextBox('txtCheckOutSearch', 'Check-Out Date')) {
                                        return false;
                                    };
                                    if (!CheckLessDate('txtCheckOutSearch', 'Check-In Date')) {
                                        return false;
                                    };
                                    if (!CompareDateRange('txtCheckInSearch', 'txtCheckOutSearch', 'Check In Date', 'Check Out Date')) {
                                        return false;
                                    };
                                    if ($('#txtCheckInSearch').val() == $('#txtCheckOutSearch').val()) {
                                        alert('Check In Date & Check Out Date should not be equal.');
                                        return false;
                                    };
                                });

                                //subhashree chinaray on 08-09-2017
                                $(document).on('change', '#txtCheckInSearch', function () {

                                    var date2 = $('#txtCheckInSearch').datepicker('getDate');
                                    date2.setDate(date2.getDate() + 1);
                                    $('#txtCheckOutSearch').datepicker('setDate', date2);
                                });




                                $("#btnNext").click(function (e) {
                                    if (!BlankTextBox('lblname', 'Customer Name')) {
                                        return false;
                                    };
                                    if (!IsSpecialCharacter1stPalce('lblname')) {
                                        return false;
                                    };
                                    if (!BlankTextBox('txtCustAddress', 'Customer Address')) {
                                        return false;
                                    };
                                    if (!IsSpecialCharacter1stPalce('txtCustAddress')) {
                                        return false;
                                    };
                                    if (!BlankTextBox('txtMobileNo', 'Mobile No.')) {
                                        return false;
                                    };
                                    if (!IsSpecialCharacter1stPalce('txtMobileNo')) {
                                        return false;
                                    };
                                    if (!MinimumLengthValidation('txtMobileNo', 10)) {
                                        return false;
                                    };


                                    if (!BlankTextBox('txtEmailId', 'Email Id')) {
                                        return false;
                                    };

                                    if (!IsSpecialCharacter1stPalce('txtEmailId')) {
                                        return false;
                                    };
                                    var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
                                    var res = $("#txtEmailId").val();
                                    if ($.trim(res).length != 0) {
                                        if (!emailReg.test(res)) {
                                            $('#txtEmailId').focus();
                                            alert('Enter a valid email address.');
                                            return false;
                                        }

                                    }
                                    if (!ValidateDropdown('ddlIdentity', 'Identity Type')) {
                                        return false;
                                    };
                                    if (!BlankTextBox('txtIdentity', 'Identity No.')) {
                                        return false;
                                    };

                                    if (!IsSpecialCharacter1stPalce('txtIdentity')) {
                                        return false;
                                    };

                                    if ($('#chkGST').is(":checked")) {
                                        if (!BlankTextBox('txtReceiverName', 'Name')) {
                                            return false;
                                        };
                                        if (!IsSpecialCharacter1stPalce('txtReceiverName')) {
                                            return false;
                                        };
                                        if (!BlankTextBox('txtReceiverAddress', 'Address')) {
                                            return false;
                                        };
                                        if (!IsSpecialCharacter1stPalce('txtReceiverAddress')) {
                                            return false;
                                        };
                                        if (!ValidateDropdown('ddlState', 'State')) {
                                            return false;
                                        };
                                        if (!BlankTextBox('txtGSTIN', 'GSTIN')) {
                                            return false;
                                        };
                                        if (!IsSpecialCharacter1stPalce('txtGSTIN')) {
                                            return false;
                                        };
                                        if ((GSTIN.substring(0, 2) != statecode) || (GSTIN.length < 15)) {
                                            $('#txtGSTIN').focus();
                                            alert('Invalid GSTIN No.');
                                            return false;
                                        }
                                    }
                                    if ($('#txtCheckInDate').text() == '') {
                                        alert('Check-In Date can not be blank');
                                        return false;
                                    }
                                    if ($('#txtCheckOutDate').text() == '') {
                                        alert('Check-Out Date can not be blank');
                                        return false;
                                    }
                                    if ($('#txtCheckInDate').text() == $('#txtCheckOutDate').text()) {
                                        alert('Check-In & Check-Out Date should not be equal.');
                                        return false;
                                    };

                                    var GridRows = $("[id*=grdRoomDtls] td").closest("tr").length;
                                    if (GridRows == '0') {
                                        alert('Please add room details');
                                        $("#btnAdd").focus();
                                        return false;
                                    }
                                    if (!confirm('Are you sure you want to proceed for payment?')) {
                                        return false;
                                    }
                                    else {
                                        return true;
                                    }

                                });
                                $("#btnAdd").click(function (e) {
                                    if (!BlankTextBox('lblname', 'Customer Name')) {
                                        return false;
                                    };
                                    if (!IsSpecialCharacter1stPalce('lblname')) {
                                        return false;
                                    };
                                    if (!BlankTextBox('txtCustAddress', 'Customer Address')) {
                                        return false;
                                    };
                                    if (!IsSpecialCharacter1stPalce('txtCustAddress')) {
                                        return false;
                                    };
                                    if (!BlankTextBox('txtMobileNo', 'Mobile No.')) {
                                        return false;
                                    };
                                    if (!IsSpecialCharacter1stPalce('txtMobileNo')) {
                                        return false;
                                    };
                                    if (!MinimumLengthValidation('txtMobileNo', 10)) {
                                        return false;
                                    };


                                    if (!BlankTextBox('txtEmailId', 'Email Id')) {
                                        return false;
                                    };

                                    if (!IsSpecialCharacter1stPalce('txtEmailId')) {
                                        return false;
                                    };
                                    var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
                                    var res = $("#txtEmailId").val();
                                    if ($.trim(res).length != 0) {
                                        if (!emailReg.test(res)) {
                                            $('#txtEmailId').focus();
                                            alert('Enter a valid email address.');
                                            return false;
                                        }

                                    }
                                    if (!ValidateDropdown('ddlIdentity', 'Identity Type')) {
                                        return false;
                                    };
                                    if (!BlankTextBox('txtIdentity', 'Identity No.')) {
                                        return false;
                                    };

                                    if (!IsSpecialCharacter1stPalce('txtIdentity')) {
                                        return false;
                                    };

                                    if ($('#txtCheckInDate').text() == '') {
                                        alert('Check-In Date can not be blank');
                                        return false;
                                    }
                                    if ($('#txtCheckOutDate').text() == '') {
                                        alert('Check-Out Date can not be blank');
                                        return false;
                                    }
                                    if ($('#txtCheckInDate').text() == $('#txtCheckOutDate').text()) {
                                        alert('Check-In & Check-Out Date should not be equal.');
                                        return false;
                                    };
                                    if (!ValidateDropdown('ddlRoomType', 'Room Type')) {
                                        return false;
                                    };
                                    if (!ValidateDropdown('ddlAdult', 'Adult')) {
                                        return false;
                                    };

                                    if ($('#ddlChild').val() == '1') {
                                        if (!ValidateDropdown('ddlChild1', 'Age (Child 1)')) {
                                            return false;
                                        };
                                        if ($('#ddlChild1').val() == '0') {
                                            alert('Please select child age');
                                            $('#ddlChild1').focus();
                                            return false;
                                        }
                                    }
                                    if ($('#ddlChild').val() == '2') {
                                        if (!ValidateDropdown('ddlChild1', 'Age (Child 1)')) {
                                            return false;
                                        };
                                        if ($('#ddlChild1').val() == '0') {
                                            alert('Please select child age');
                                            $('#ddlChild1').focus();
                                            return false;
                                        }
                                        if (!ValidateDropdown('ddlChild2', 'Age (Child 2)')) {
                                            return false;
                                        };
                                        if ($('#ddlChild2').val() == '0') {
                                            alert('Please select child age');
                                            $('#ddlChild2').focus();
                                            return false;
                                        }
                                    }
                                    if ($("#<%= rdoExtraPerson.ClientID %> input:checked").val() == "1") {
                                        if (!ValidateDropdown('ddlNoOfExtraPerson', 'No.Of Extra Person')) {
                                            return false;
                                        };
                                    }
                                });
                                var forbidden = ['2/25/2016', '2/24/2016']
                                var date = new Date();
                                var todate = new Date();
                                var todate1 = new Date();
                                var date2 = new Date();
                                todate.setDate(date.getDate() + 180);
                                todate1.setDate(date.getDate() + 181);
                                date2.setDate(date.getDate() + 1);
                                $('.date-picker').datepicker({
                                    startDate: date,
                                    endDate: todate,
                                    autoclose: true,
                                    todayHighlight: true
                                });
                                $('.date-picker-1').datepicker({
                                    startDate: date2,
                                    endDate: todate1,
                                    autoclose: true
                                });




                                $('#demo5').scrollbox({
                                    direction: 'h',
                                    distance: 450,
                                    autoPlay: false
                                });
                                $('#demo5-backward').click(function () {
                                    $('#demo5').trigger('backward');
                                });
                                $('#demo5-forward').click(function () {
                                    $('#demo5').trigger('forward');
                                });

                                $('#btnShowParent').click(function () {
                                    //                debugger;
                                    //                alert('2');
                                });

                                $("a[id*=lnkSelect]").click(function (e) {

                                    $("#pageModal").modal("hide");
                                    // return false;
                                });
                                $("a[id*=lnkRateBreakUp]").click(function (e) {

                                    $("#RateBreakUpModal").modal("hide");
                                    // return false;
                                });
                                $('.check-status').click(function () {
                                    openModal();

                                });


                                $("#ddlChild").change(function () {


                                    childChange();


                                });

                                $("#txtCheckInDate").change(function () {


                                    $("#txtCheckInSearch").val($("#txtCheckInDate").text());

                                    checkAvailability();
                                });

                                $("#txtCheckOutDate").change(function () {


                                    $("#txtCheckOutSearch").val($("#txtCheckOutDate").val());

                                    checkAvailability();
                                });






                                function childChange() {

                                    if ($("#ddlChild").val() == 1) {
                                        $("#thChild1").css("display", "");
                                        $("#tdChild1").css("display", "");
                                        $("#thChild2").css("display", "none");

                                        $("#tdChild2").css("display", "none");

                                        $("#ddlChild2").prop('selectedIndex', 0);
                                    }
                                    else if ($("#ddlChild").val() == 2) {
                                        $("#thChild1").css("display", "");
                                        $("#tdChild1").css("display", "");
                                        $("#thChild2").css("display", "");

                                        $("#tdChild2").css("display", "");
                                    }
                                    else {
                                        $("#thChild1").css("display", "none");
                                        $("#tdChild1").css("display", "none");

                                        $("#thChild2").css("display", "none");

                                        $("#tdChild2").css("display", "none");

                                        $("#ddlChild1").prop('selectedIndex', 0);
                                        $("#ddlChild2").prop('selectedIndex', 0);
                                    }
                                }
                                childChange();
                            });


                        </script>
                        <div class="row">
                            <asp:LinkButton ID="lnkRateBreakUp" Font-Underline="false" CssClass="btn btn-success"
                                href="#RateBreakUpModal" data-toggle="modal" runat="server">Rate Break Up</asp:LinkButton>
                            <asp:Button ID="btnNext" CssClass="btn btn-success" runat="server" Text="Next" OnClick="btnNext_Click" />
                            <asp:Label ID="lblMsg" runat="server" Visible="false"></asp:Label>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnNext" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
</html>
