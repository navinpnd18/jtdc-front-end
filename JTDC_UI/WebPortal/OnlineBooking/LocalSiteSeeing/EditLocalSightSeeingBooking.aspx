<%--#region Page Info
//****************************************************************************************************************************
// File Name             :  EditLocalSightSeeingBooking.aspx
// Description           :  Booking local package
// Created by            :  Subhashree Chinaray
// Created on            :  25/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LocalSightSeeing,USP_JTDC_Tour_DynamicPayment
// **********************************************************************************************'*****************************
#endregion
--%>

<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_Local_Site_Seeing_EditLocalSightSeeingBooking" CodeFile="EditLocalSightSeeingBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head" runat="server">
    <title>Local Sightseeing</title>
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
    <%-- <script type="text/javascript">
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
    </script>--%>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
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
                            <p class="text-center">
                                <em>The Amount receivable in Advance from the Customers towards Booking of Rooms shall
                                    be 100 % of the Amount of the period of Booking."</em></p>
                        </div>
                    </div>
                </div>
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
                                    <asp:TextBox ID="txtVisitorNm" CssClass="form-control" MaxLength="50" runat="server"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtVisitorNm"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                        ValidChars=" .">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                    Mobile</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtMobile" CssClass="form-control" MaxLength="12" runat="server"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMobile"
                                        FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="-">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Email-Id</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtEmail"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars="@_.">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                    Address</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                                        MaxLength="500"></asp:TextBox>
                                         <div class="chrtr_lmt">
                                <span id="Span1" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtAddress"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" .,-/">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                    <%--<asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>--%>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 " for="ddlIdentity">
                                    Identity Type</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:DropDownList ID="ddlIdentity" class="form-control" runat="server">
                                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                                        <asp:ListItem Value="1">Voter Identity Card</asp:ListItem>
                                        <asp:ListItem Value="2">Aadhaar Card</asp:ListItem>
                                        <asp:ListItem Value="3">Passport</asp:ListItem>
                                        <asp:ListItem Value="4">PAN Card</asp:ListItem>
                                        <asp:ListItem Value="5">Driving License</asp:ListItem>
                                        <asp:ListItem Value="6">Photo ID card issued by Central/ State Govt.</asp:ListItem>
                                        <asp:ListItem Value="7">Student Identity Card with photograph</asp:ListItem>
                                        <asp:ListItem Value="8">Other</asp:ListItem>
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="txtIdentity">
                                    Identity No</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtIdentity" runat="server" Text="" autocomplete="off" CssClass="form-control"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <%--<div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    No of Adult</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtnoofAdult" CssClass="form-control" MaxLength="2" runat="server"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtnoofAdult"
                                        FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                    No of Child</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtnoofchild" CssClass="form-control" MaxLength="2" runat="server"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtnoofchild"
                                        FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>--%>
                            <h3 class="heading-text">
                                Booking Details
                            </h3>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Package Name</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblPkgNm" runat="server" Text=""></asp:Label>
                                    <%--<asp:DropDownList ID="ddlPackage" CssClass="form-control" runat="server" OnSelectedIndexChanged="ddlPackage_SelectedIndexChanged"
                                                AutoPostBack="True">
                                            </asp:DropDownList>--%>
                                </div>
                                <%--<label class="col-sm-3 col-sm-offset-1" for="txtEmailId">
                                    No of Package for visit</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtnoOfpkg" CssClass="form-control" MaxLength="1" runat="server"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtnoOfpkg"
                                        FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </div>--%>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2">
                                    Valid From</label>
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblvalidFrm" runat="server" Text=""></asp:Label>
                                </div>
                                <label class="col-sm-3 col-sm-offset-1">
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
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lbldeptime" runat="server" Text=""></asp:Label>
                                </div>
                                <label class="col-sm-3 col-sm-offset-1">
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
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblFoodPrice" runat="server" Text=""></asp:Label>
                                </div>
                                <label class="col-sm-3 col-sm-offset-1">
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
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblpkgIter" runat="server" Text="Label"></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2" for="txtEmailId">
                                    Snippet</label>
                                <div class="col-sm-10">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblsnpt" runat="server" Text="Label"></asp:Label>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2">
                                    Booking Date</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <div class="input-group">
                                        <asp:TextBox ID="txtBookingdt" runat="server" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy" OnTextChanged="txtBookingdt_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                        </span>
                                    </div>
                                    <span class="requireed">*</span>
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <%-- <div class="form-group">
                                    <label class="col-sm-2" for="txtEmailId">
                                        Description</label>
                                    <div class="col-sm-9">
                                        <span class="colon">:</span>
                                        <asp:Label ID="lbldesc" runat="server" Text="Label"></asp:Label>
                                    </div>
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
                            <table class="table table-striped table-bordered table-hover">
                                <thead>
                                    <tr>
                                        <th id="thvehicle" runat="server">
                                            Vehicle<span style="color: #FF0000">*</span>
                                        </th>
                                        <th id="thseat" runat="server">
                                            <asp:Label ID="lblthSeat" runat="server" Text="Total Seat"></asp:Label>
                                        </th>
                                        <th id="thAvailble" runat="server" visible="False" width="20%">
                                            Bus Seat
                                        </th>
                                        <th width="200">
                                            Adult (+9)<span style="color: #FF0000">*</span>
                                        </th>
                                        <th>
                                            Child (0-9)
                                        </th>
                                        <th width="15%">
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td id="tdvehicle" runat="server">
                                            <asp:DropDownList ID="ddlprice" runat="server" class="form-control" AutoPostBack="true"
                                                OnSelectedIndexChanged="ddlprice_SelectedIndexChanged">
                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:HiddenField ID="hdnPricee" runat="server" Value="0" />
                                            <asp:HiddenField ID="hdnCatId" Value="0" runat="server" />
                                        </td>
                                        <td style="margin-left: 80px" id="tdseat" runat="server">
                                            <asp:TextBox ID="txtSeat" CssClass="form-control" MaxLength="2" runat="server"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtSeat"
                                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td id="tdAvail" runat="server" visible="False">
                                            <asp:DropDownList ID="ddlAvailableSt" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtadult" CssClass="form-control" runat="server" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtadult"
                                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtchild" CssClass="form-control" runat="server" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" TargetControlID="txtchild"
                                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td align="right">
                                            <%-- <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="ancAddMore"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddmore').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                            <asp:Button ID="btnAdd" CssClass="btn btn-xs bigger btn-primary" runat="server" Text="Add"
                                                OnClick="btnAdd_Click" />
                                            &nbsp;&nbsp;&nbsp;<asp:Button ID="btnAccomoAddmoreCncle" CssClass="btn btn-xs bigger btn-danger"
                                                runat="server" Text="Cancel" OnClick="btnAccomoAddmoreCncle_Click" />
                                        </td>
                                    </tr>
                                </tbody>
                                <asp:HiddenField ID="hdnSeatsBooked" runat="server" Value="" />
                                </tbody>
                            </table>
                            <h6 id="hSeat" runat="server" visible="false">
                                Select Seat</h6>
                            <div style="width: 100%" class="addTable table-responsive" id="DivSeat" visible="false"
                                runat="server">
                                <asp:CheckBoxList ID="chkBus" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                    TabIndex="19">
                                </asp:CheckBoxList>
                            </div>
                            <%--<div style="width: 50%">
                                        <asp:CheckBoxList ID="chkBus" Visible="false" runat="server" RepeatDirection="Horizontal">
                                        </asp:CheckBoxList>
                                    </div>--%>
                            <asp:GridView ID="grdPrice" runat="server" class="table table-bordered table-condensed"
                                AutoGenerateColumns="false" OnRowUpdating="grdPrice_RowUpdating" OnRowDeleting="grdPrice_RowDeleting"
                                DataKeyNames="intTourPackageId">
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
                                <asp:CheckBox ID="chkGST" runat="server" AutoPostBack="true" OnCheckedChanged="chkGST_CheckedChanged" />
                                Add GST Number for this booking (optional)</h3>
                            <div id="divGst" runat="server">
                                <div class="form-group">
                                    <label class="col-sm-2" for="txtReceiverName">
                                        Name</label>
                                    <div class="col-sm-3">
                                        <span class="colon">:</span>
                                        <asp:TextBox ID="txtReceiverName" runat="server" autocomplete="off" Text="" MaxLength="150"
                                            CssClass="form-control"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtReceiverName"
                                            FilterType="Custom, UppercaseLetters, LowercaseLetters " Enabled="True" FilterMode="ValidChars"
                                            ValidChars=" .-/">
                                        </cc1:FilteredTextBoxExtender>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="txtReceAddress">
                                        Address</label>
                                    <div class="col-sm-3">
                                        <span class="colon">:</span>
                                        <asp:TextBox ID="txtReceAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                                            Rows="3" MaxLength="500"></asp:TextBox>
                                        <%-- <div class="chrtr_lmt">
                                                <span id="SpanRecv" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>--%>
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
                                        <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <label class="col-sm-2 col-sm-offset-1" for="txtReceivStateCode">
                                        State Code</label>
                                    <div class="col-sm-3">
                                        <span class="colon">:</span>
                                        <asp:TextBox ID="txtReceivStateCode" runat="server" Enabled="false" MaxLength="6"
                                            CssClass="form-control"></asp:TextBox>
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
                                        <asp:TextBox ID="txtGSTIN" runat="server" CssClass="form-control" MaxLength="15"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                            FilterType="UppercaseLetters,Numbers,LowercaseLetters" TargetControlID="txtGSTIN"
                                            ValidChars="">
                                        </cc1:FilteredTextBoxExtender>
                                    </div>
                                    <div class="clearfix">
                                    </div>
                                </div>
                            </div>
                            <h3 class="heading-text">
                                Check Availability</h3>
                            <div class="form-group">
                                <label class="col-sm-2" for="ddlPickUp">
                                    Select PickUp Point</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:DropDownList ID="ddlPickUp" CssClass="form-control" runat="server">
                                        <asp:ListItem>--Select--</asp:ListItem>
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>
                                <div style="color: #FF0000;" id="divtagPick" runat="server">
                                    Tag PickUp point with local Sightseeing</div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="form-group">
                                <div class="col-sm-4">
                                    <asp:Button ID="btnChkavl" CssClass="btn btn-success btn-sm" runat="server" Text="Check Available"
                                        OnClick="btnChkavl_Click" />
                                    <asp:Button ID="btnCalPrice" Visible="false" CssClass="btn btn-success btn-sm" runat="server"
                                        Text="Calculate Package Price" OnClick="btnCalPrice_Click" />
                                </div>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div class="well well-sm custom_color" id="divCkhavl" runat="server" visible="false">
                                <asp:Label ID="lblchk" runat="server" Text=""></asp:Label>
                            </div>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding" id="divPay" runat="server">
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
                            <div class="col-sm-12 col-xs-12 no-padding">
                                <h3 class="heading-text">
                                    Passenger Details</h3>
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
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtName"
                                                    FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                                    ValidChars=" .">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAge" CssClass="form-control" Width="50px" runat="server" MaxLength="2"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtAge"
                                                    FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td align="right">
                                                <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                                                    onclick="document.getElementById('btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                                    </i></a>
                                                <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                                    Style="display: none;" OnClick="btnAddmore_Click" />
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                                <div class="table-responsive">
                                    <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                                        HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="intBookingId"
                                        OnRowUpdating="grvTarif_RowUpdating" OnRowDeleting="grvTarif_RowDeleting">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="45px">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Title" DataField="Title" />
                                            <asp:BoundField HeaderText="Name" DataField="Name" />
                                            <asp:BoundField HeaderText="Age" HeaderStyle-Width="75px" DataField="Age" />
                                            <asp:TemplateField HeaderText="Edit" HeaderStyle-Width="65px" Visible="false">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                                        CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                                    </asp:LinkButton>
                                                    <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("intBookingId") %>' />
                                                    <asp:HiddenField ID="HiddenField1" runat="server" Value='<%#Eval("Title") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Delete">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnPssDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                                        OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div>
                        <asp:Button ID="btnNext" runat="server" Text="Next &raquo;" CssClass="btn btn-success btn-sm"
                            OnClick="btnNext_Click"></asp:Button>
                        <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
                        <asp:HiddenField ID="hddnvchBookingTypeId" runat="server" />
                        <asp:HiddenField ID="hddnintUserType" runat="server" />
                        <asp:HiddenField ID="hddnUserId" runat="server" />
                        <asp:HiddenField ID="hddnlocalPkgId" runat="server" />
                        <asp:HiddenField ID="hddnintLevelDetailId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnValidFrm" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnValidTo" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnGSTIN" Value="0" runat="server" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
<script type="text/javascript" language="javascript">
    //    function valueChanged() {
    //        if ($('#chkGST').is(":checked"))
    //            $("#divGst").show();
    //        else
    //            $("#divGst").hide();
    //        $('#txtReceiverName').val("");
    //        $('#txtReceAddress').val("");
    //        $("#ddlState").prop('selectedIndex', 0);
    //        $('#txtReceivStateCode').val("");
    //        $('#txtGSTIN').val("");


    //    }


    $('document').ready(function () {

     


        $("#divGst").hide();
        loadNavigation('LocalSite Seeing', 'glOther', 'LocalSite Seeing', '', '');

        // Right-click disable
        //        $(document).bind("contextmenu", function (e) {
        //            e.preventDefault();
        //        });
        //Disable key press F12
        $(document).keydown(function (e) {
            if (e.which === 123) {
                return false;
            }
        });

        window.history.forward();


        //             if (sessionStorage.getItem("Status")) {
        //                 window.location = '<%=ConfigurationManager.AppSettings["LocalSiteURL"].ToString() %>';
        //                 sessionStorage.clear();
        //             }
        //             else {
        //                 sessionStorage.setItem("Status", 5)
        //             }


        //prevent key pressing F5 and Ctrl+R 
        //        $(document).on("keydown", keydown);
        //        $(document).on("keyup", keyup);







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




    Sys.Application.add_load(function () {

        $("#txtAddress").bind('input propertychange', function () {
            chkMaxLength(this, 500, 'Span1');
        });
        chkMaxLength(document.getElementById('txtAddress'), 500, 'Span1');


        //        $('.date-picker').datepicker({
        //            autoclose: true,
        //            todayHighlight: true
        //        });


        var date = new Date();

        date.setDate(date.getDate() + 1);

        var todate = $('#hdnValidTo').val();

        $('.date-picker').datepicker({
            startDate: date,
            endDate: todate,
            autoclose: true


        });
        function ValidateBus() {
            var oItems;

            oItems = document.getElementById("chkBus");
            var chkList = oItems.getElementsByTagName("input");
            chkFlag = 0;

            for (var i = 0; i < chkList.length; i++) {
                if (chkList[i].checked) {
                    chkFlag = 1;

                }
            }

            if (chkFlag == 0) {
                alert("Please select seat !")
                return false;
            }
            else {
                return true;
            }

        }

        $("#btnAdd").click(function (e) {
            if ($("#ddlprice").length != 0) {

            }
            if (!ValidateDropdown('ddlprice', 'Vehicle')) {
                return false;
            };
            if ($("#hdnCatId").val() == '38') {
                if (!ValidateDropdown('ddlAvailableSt', 'Bus Seat')) {
                    return false;
                };

            }
            if (!BlankTextBox('txtadult', 'Adult')) {
                return false;
            };

        });
        $("#btnAccomoAddmoreCncle").click(function (e) {
            if ($("#ddlprice").length != 0) {
                $("#ddlprice").prop("selectedIndex", 0);
            }
            if ($("#txtSeat").length != 0) {
                $("#txtSeat").val("");
            }
            $("#txtadult").val("");
            $("#txtchild").val("");



        });


        $("#btnChkavl").click(function (e) {
            if (!BlankTextBox('txtVisitorNm', 'Guest Name')) {
                return false;
            };
            if (!MinimumLengthValidation('txtVisitorNm', 5)) {
                return false;
            };

            if (!IsSpecialCharacter1stPalce('txtVisitorNm')) {
                return false;
            };


            if (!BlankTextBox('txtMobile', 'Mobile')) {
                return false;
            };
            if (!MinimumLengthValidation('txtMobile', 10)) {
                return false;
            };

            if (!IsSpecialCharacter1stPalce('txtMobile')) {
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
                    $('#txtEmail').focus();
                    alert('Enter a valid email address.');
                    return false;
                }

            }
            if (!BlankTextBox('txtAddress', 'Address')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtAddress')) {
                return false;
            };

            if (!ValidateDropdown('ddlIdentity', 'Identity Type')) {
                return false;
            };
            if (!BlankTextBox('txtIdentity', 'Identity No.')) {
                return false;
            };

            if (!IsSpecialCharacter1stPalce('txtIdentity')) {
                return false;
            };
            if (!BlankTextBox('txtBookingdt', 'Booking Date')) {
                return false;
            };
            if ($('#grdPrice').length == 0) {

                alert('Please add Price Detail !');

                $('#btnAdd').focus();
                return false;
            }

            if (!ValidateDropdown('ddlPickUp', 'PickUp Point')) {
                return false;
            };



        });
    });
    $("#btnNext").click(function (e) {

        if (!BlankTextBox('txtVisitorNm', 'Guest Name')) {
            return false;
        };
        if (!MinimumLengthValidation('txtVisitorNm', 5)) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtVisitorNm')) {
            return false;
        };
        if (!BlankTextBox('txtMobile', 'Mobile')) {
            return false;
        };
        if (!MinimumLengthValidation('txtMobile', 10)) {
            return false;
        };

        if (!IsSpecialCharacter1stPalce('txtMobile')) {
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
                $('#txtEmail').focus();
                alert('Enter a valid email address.');
                return false;
            }

        }

        if (!BlankTextBox('txtAddress', 'Address')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtAddress')) {
            return false;
        };

        if (!ValidateDropdown('ddlIdentity', 'Identity Type')) {
            return false;
        };
        if (!BlankTextBox('txtIdentity', 'Identity No.')) {
            return false;
        };

        if (!IsSpecialCharacter1stPalce('txtIdentity')) {
            return false;
        };
        if (!BlankTextBox('txtBookingdt', 'Booking Date')) {
            return false;
        };
        if ($('#grdPrice').length == 0) {

            alert('Please add Price Detail !');

            $('#btnAdd').focus();
            return false;
        }

        if ($('#chkGST').attr('checked')) {
            var receiverName = $('#txtReceiverName').val();

            if (receiverName != null && receiverName != '') {

                if (!BlankTextBox('txtReceiverName', 'Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtReceiverName')) {
                    return false;
                };
                if (!BlankTextBox('txtReceAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtReceAddress')) {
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
            }
            var receiverAdd = $('#txtReceAddress').val();
            if (receiverAdd != null && receiverAdd != '') {

                if (!BlankTextBox('txtReceiverName', 'Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtReceiverName')) {
                    return false;
                };
                if (!BlankTextBox('txtReceAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtReceAddress')) {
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
            }
            var state = $('#ddlState :selected').val();
            if (state != '0') {

                if (!BlankTextBox('txtReceiverName', 'Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtReceiverName')) {
                    return false;
                };
                if (!BlankTextBox('txtReceAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtReceAddress')) {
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
            }
            var gstin = $('#txtGSTIN').val();
            var statecode = $('#txtReceivStateCode').val();

            if (gstin != null && gstin != '') {

                if (!BlankTextBox('txtReceiverName', 'Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtReceiverName')) {
                    return false;
                };
                if (!BlankTextBox('txtReceAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('txtReceAddress')) {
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
                if ((gstin.substring(0, 2) != statecode) || (gstin.length < 15)) {
                    $('#txtGSTIN').focus();
                    alert('Invalid GSTIN No.');

                    return false;
                }
            }

        }


        if (!ValidateDropdown('ddlPickUp', 'PickUp Point')) {
            return false;
        };


        if ($('#lblchk').length == 0) {
            alert('Check availability of package!')
            $('#btnChkavl').focus();

            return false;
        }


        var lblcolor = "rgb(255, 0, 0)";

        if ($('#lblchk').css('color') == lblcolor) {
            alert('Local Sightseeing is not available !')
            return false;
        }


        if ($('#grdPaymentDetails').length == 0) {

            alert('Please calculate package price !');

            $('#btnCalPrice').focus();
            return false;
        }



        if ($('#grvTarif').length == 0) {

            alert('Please add passenger details !');
            $('#ddlTitle').focus();
            return false;

        }


        if (!confirm('Are you sure you want to proceed for payment?')) {
            return false;
        }
        else {
            return true;
        }
    });
</script>
</html>
