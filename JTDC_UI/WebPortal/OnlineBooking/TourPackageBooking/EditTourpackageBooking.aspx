<%@ page language="C#" autoeventwireup="true" inherits="EditTourpackageBooking" CodeFile="EditTourpackageBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../../includes/header.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head" runat="server">
    <title></title>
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
    <link href="../../css/bootstrap-timepicker.css" type="text/css" rel="stylesheet" />
    <link href="../../js/bootstrap-timepicker.js" type="text/javascript" />
    <link href="../../js/bootstrap-timepicker.min.js" type="text/javascript" />
    <script src="../../js/script.min.js" type="text/javascript"></script>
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
    </style>
</head>
<body>
    <form id="form2" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <%-- <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnl2">
        <ProgressTemplate>
            <div class="modal12345">
                <div class="center">
                    <b>Processing.....</b>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>--%>
    <%--<div class="loading" align="center">
        Loading. Please wait.<br />
        <br />
        <img src="../../Image/turningArrow.gif" alt="" />
    </div>--%>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <!--<div id="main-slider-in">
        <img src="../../images/inner-banner-small.jpg" alt="" width="100%" class="slider-img" />
    </div>-->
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
                <div class="marginb-15">
                </div>
                <div class="row">
                    <asp:UpdatePanel ID="upnl2" EnablePartialRendering="true" runat="server">
                        <ContentTemplate>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <h3 class="heading-text">
                                    Primary Guest Details</h3>
                                <div class="bg-well">
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Guest Name</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtVisitorNm" CssClass="form-control" MaxLength="50" runat="server"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtVisitorNm"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters " Enabled="True" FilterMode="ValidChars"
                                                ValidChars=" .-/">
                                            </cc1:FilteredTextBoxExtender>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                            Mobile</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtMobile" CssClass="form-control" MaxLength="12" runat="server"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMobile"
                                                FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Email-Id</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtEmail"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                                FilterMode="ValidChars" ValidChars="@_.">
                                            </cc1:FilteredTextBoxExtender>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                            Address</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                                                MaxLength="500"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtAddress"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                                FilterMode="ValidChars" ValidChars=" @#()$^&*.-,/">
                                            </cc1:FilteredTextBoxExtender>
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
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="txtIdentity">
                                            Identity No</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtIdentity" runat="server" Text="" autocomplete="off" CssClass="form-control"></asp:TextBox>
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
                                            Select Package</label>
                                        <div class="col-sm-3">
                                            <asp:DropDownList ID="ddlPackage" CssClass="form-control" runat="server" OnSelectedIndexChanged="ddlPackage_SelectedIndexChanged"
                                                AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1">
                                            Booking Date</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <div class="input-group">
                                                <asp:TextBox ID="txtBookingdt" runat="server" Style="cursor: pointer;" CssClass="form-control date-picker"
                                                    data-date-format="dd-M-yyyy" OnTextChanged="txtBookingdt_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                                </span>
                                            </div>
                                            <span class="requireed">*</span>
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <h3 class="heading-text">
                                    Accomodation Details
                                </h3>
                                <asp:GridView ID="grvAccomm" runat="server" class="table table-striped table-bordered table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="intRoomType,intHotelName">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="50px">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                                <asp:HiddenField ID="hdnRmId" runat="server" Value='<%#Eval("intRoomType") %>' />
                                                <asp:HiddenField ID="hdnHtlId" runat="server" Value='<%#Eval("intHotelName") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
                                        <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
                                        <asp:BoundField DataField="intNoOfNight" HeaderText="No. of Night" />
                                        <asp:BoundField DataField="intNoOfDays" HeaderText="No. of Days" />
                                        <asp:TemplateField HeaderText="Sl#">
                                            <HeaderTemplate>
                                                Room Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblroomprc" runat="server" Text='<%#Eval("dcmRoomPrice") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <HeaderTemplate>
                                                Ext Pax Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblextprc" runat="server" Text='<%#Eval("dcmExtPaxPrice") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <h3 class="heading-text" id="hVehicle" runat="server">
                                    Vehicle Details
                                </h3>
                                <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="intPriceId">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="vchCategoryName" HeaderText="Vehicle Name" />
                                        <asp:TemplateField HeaderText="Sl#">
                                            <HeaderTemplate>
                                                Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblprc" runat="server" Text='<%#Eval("vchPrice") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="intSeatNo" HeaderText="Total Seat No" />
                                        <asp:BoundField DataField="intBackSeatNo" HeaderText="Back Seat No" />
                                        <%--<asp:BoundField DataField="vchPrice" HeaderText="Price " />--%>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <h3 class="heading-text">
                                Price Detail</h3>
                            <div class="table-responsive">
                                <table class="table table-striped table-bordered table-hover">
                                    <thead>
                                        <tr>
                                            <th id="thvehicle" runat="server" width="20%">
                                                Vehicle<%--<span style="color: #FF0000">*</span>--%>
                                            </th>
                                            <th id="thseat" runat="server" width="10%">
                                                <asp:Label ID="lblthSeat" runat="server" Text="Total Seat"></asp:Label>
                                            </th>
                                            <th id="thAvailble" runat="server" visible="False" width="20%">
                                                Bus Seat
                                            </th>
                                            <th width="10%">
                                                Adult (+9)<span style="color: #FF0000">*</span>
                                            </th>
                                            <th width="10%">
                                                Child (0-9)
                                            </th>
                                            <th width="10%">
                                                Extra Pax
                                            </th>
                                            <th width="10%">
                                                Room
                                            </th>
                                            <th width="10%">
                                            </th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td id="tdvehicle" runat="server">
                                                <asp:DropDownList ID="ddlprice" runat="server" class="form-control" AutoPostBack="true"
                                                    TabIndex="14" OnSelectedIndexChanged="ddlprice_SelectedIndexChanged">
                                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:HiddenField ID="hdnPrice" Value="0" runat="server" />
                                                <asp:HiddenField ID="hdnCatId" Value="0" runat="server" />
                                            </td>
                                            <td style="margin-left: 80px" id="tdseat" runat="server">
                                                <asp:TextBox ID="txtSeat" CssClass="form-control" runat="server" TabIndex="9"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtSeat"
                                                    FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td id="tdAvail" runat="server" visible="False">
                                                <asp:DropDownList ID="ddlAvailableSt" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtadult" CssClass="form-control" runat="server" TabIndex="9" AutoPostBack="True"
                                                    OnTextChanged="txtadult_TextChanged"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtadult"
                                                    FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtchild" CssClass="form-control" runat="server" TabIndex="9"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtchild"
                                                    FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td style="margin-left: 40px">
                                                <asp:TextBox ID="txtextpax" CssClass="form-control" runat="server" TabIndex="10"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtextpax"
                                                    FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td style="margin-left: 40px">
                                                <asp:TextBox ID="txtroom" runat="server" CssClass="form-control" TabIndex="10"></asp:TextBox>
                                                <asp:HiddenField ID="hdnroomNo" Value="0" runat="server" />
                                                <cc1:FilteredTextBoxExtender ID="txtroomPrice_FilteredTextBoxExtender" runat="server"
                                                    Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtroom"
                                                    ValidChars="">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                            <td align="right">
                                                <%-- <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="ancAddMore"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddmore').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                                <asp:Button ID="btnAddmore" OnClick="btnAddmore_Click" CssClass="btn btn-xs bigger btn-primary"
                                                    runat="server" Text="Add" TabIndex="11" />
                                                &nbsp;&nbsp;&nbsp;<asp:Button ID="btnAccomoAddmoreCncle" CssClass="btn btn-xs bigger btn-danger"
                                                    runat="server" Text="Cancel" TabIndex="12" OnClick="btnAccomoAddmoreCncle_Click" />
                                            </td>
                                        </tr>
                                        <div style="width: 50%">
                                            <asp:CheckBoxList ID="chkBus" Visible="false" runat="server" RepeatDirection="Horizontal">
                                            </asp:CheckBoxList>
                                        </div>
                                        <asp:HiddenField ID="hdnSeatsBooked" Value="" runat="server" />
                                    </tbody>
                                </table>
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
                                       <%-- <asp:BoundField DataField="intSeatNo" HeaderText="Seats" />--%>
                                        <asp:BoundField DataField="intAdult" HeaderText="Adult" />
                                        <asp:BoundField DataField="intChild" HeaderText="Child" />
                                        <asp:BoundField DataField="intExtPax" HeaderText="Extra Pax" />
                                        <asp:BoundField DataField="intRoomNo" HeaderText="Room" />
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
                            </div>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <h3 class="heading-text">
                                     <asp:CheckBox ID="chkGST" runat="server" AutoPostBack="true" OnCheckedChanged="chkGST_CheckedChanged" />
                                Add GST Number for this booking (optional)</h3>
                                <div class="bg-well" id="divGst" runat="server">
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            Name</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtReceiverName" runat="server" autocomplete="off" Text="" MaxLength="150"
                                                CssClass="form-control"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtReceiverName"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters " Enabled="True" FilterMode="ValidChars"
                                                ValidChars=" .-/">
                                            </cc1:FilteredTextBoxExtender>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                                            Address</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:TextBox ID="txtReceAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                                                Rows="3" onkeyup="return textedit(txtReceAddress);" MaxLength="500"></asp:TextBox>
                                            <%-- <div class="chrtr_lmt">
                                                <span id="SpanRecv" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>--%>
                                            <asp:HiddenField ID="hdnRecv" runat="server" />
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <label class="col-sm-2" for="txtEmailId">
                                            State</label>
                                        <div class="col-sm-3">
                                            <span class="colon">:</span>
                                            <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="5"
                                                AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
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
                                        <label class="col-sm-2" for="txtEmailId">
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
                            </div>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding">
                                    <div class="bg-well" style="min-height: 259px;">
                                        <%--  <div class="form-group">
                                            <label class="col-sm-3" for="lblPrice">
                                                Select Vehicle</label>
                                            <div class="col-sm-5">
                                                <asp:DropDownList ID="ddlprice" CssClass="form-control" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="clearfix">
                                            </div>
                                        </div>--%>
                                        <div class="form-group">
                                            <label class="col-sm-4" for="lblPrice">
                                                Select PickUp Point</label>
                                            <div class="col-sm-5">
                                                <span class="colon">:</span>
                                                <asp:DropDownList ID="ddlPickUp" CssClass="form-control" runat="server">
                                                    <asp:ListItem>--Select--</asp:ListItem>
                                                </asp:DropDownList>
                                                <span class="requireed">*</span>
                                            </div>
                                            <div class="clearfix">
                                            </div>
                                        </div>
                                        <%-- <div class="form-group">
                                            <label class="col-sm-3" for="lblPrice">
                                                No of Adult</label>
                                            <div class="col-sm-5">
                                                <asp:DropDownList ID="ddlAdult" CssClass="form-control" runat="server" AutoPostBack="true"
                                                    OnSelectedIndexChanged="ddlAdult_SelectedIndexChanged">
                                                    <asp:ListItem>--Select--</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="clearfix">
                                            </div>
                                        </div>--%>
                                        <%-- <div class="form-group">
                                            <label class="col-sm-3" for="lblPrice">
                                                No of Child</label>
                                            <div class="col-sm-5">
                                                <asp:DropDownList ID="ddlChild" CssClass="form-control" runat="server">
                                                    <asp:ListItem>--Select--</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="clearfix">
                                            </div>
                                        </div>--%>
                                        <div style="color: #FF0000;" id="divtagPick" runat="server">
                                            Tag PickUp point with package</div>
                                        <div class="form-group col-sm-8">
                                            <asp:HiddenField ID="hddnintTypeId" runat="server" />
                                            <asp:HiddenField ID="hddnintUserType" runat="server" />
                                            <asp:HiddenField ID="hddnintLevelDetailId" runat="server" />
                                            <asp:HiddenField ID="hddnBoking" runat="server" />
                                            <asp:HiddenField ID="hddnUserId" runat="server" />
                                            <asp:HiddenField ID="hddnTourPkgId" runat="server" />
                                            <asp:HiddenField ID="hddnTourPkgName" runat="server" />
                                            <asp:HiddenField ID="hdnGSTIN" Value="0" runat="server" />
                                            <asp:Button ID="btnChkavl" CssClass="btn btn-success btn-sm" runat="server" Text="Check Available"
                                                OnClick="btnChkavl_Click" />
                                            <asp:Button ID="btnCalPrice" Visible="false" CssClass="btn btn-success btn-sm" runat="server"
                                                Text="Calculate Package Price" OnClick="btnCalPrice_Click" />
                                        </div>
                                        <div class="clearfix">
                                        </div>
                                        <div class="form-group col-sm-8 " id="divCkhavl" runat="server" visible="false">
                                            <asp:Label ID="lblchk" runat="server" Text=""></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12 no-padding" id="divPay" runat="server">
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
                                <div class="clearfix">
                                </div>
                            </div>
                              </ContentTemplate>
                    </asp:UpdatePanel>
                            </div>
                      
                    <div>
                        <asp:Button ID="btnNext" runat="server" Text="Next &raquo;" CssClass="btn btn-success btn-sm"
                            OnClick="btnNext_Click"></asp:Button>
                        <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnvchTypeId" runat="server" />
                        <asp:HiddenField ID="HiddenField1" runat="server" Value="0" />
                        <asp:HiddenField ID="HiddenField2" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnExtraPrice" Value="0" runat="server" />
                        <asp:HiddenField ID="hdnNoofAdult" Value="0" runat="server" />
                        <asp:HiddenField ID="hdnNoofChild" Value="0" runat="server" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer1" runat="server" />
    </form>
</body>
<script type="text/javascript" language="javascript">

    $('document').ready(function () {



        loadNavigation('TourPackageBooking', 'glOther', 'TourPackage Booking', '', '');
////        //Right-click disable
////        $(document).bind("contextmenu", function (e) {
////            e.preventDefault();
////        });
        //Disable key press F12
        $(document).keydown(function (e) {
            if (e.which === 123) {
                return false;
            }
        });

        window.history.forward();

        //        Prevent Reloading page and redirect to specified url

        //        if (sessionStorage.getItem("Status")) {
        //          
        //        }
        //        else {
        //            sessionStorage.setItem("Status", 5)
        //        }


        //prevent key pressing F5 and Ctrl+R 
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






    Sys.Application.add_load(function () {

        //        $('.date-picker').datepicker({
        //            
        //            autoclose: true,
        //            todayHighlight: true
        //           
        //        });


        var date = new Date();

        date.setDate(date.getDate() + 1);

        var todate = $('#HiddenField2').val();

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

        $("#btnAddmore").click(function (e) {


            if (!BlankTextBox('txtBookingdt', 'Booking Date')) {
                return false;
            };
            if ($("#ddlAvailableSt").length != 0) {
                if (!ValidateDropdown('ddlAvailableSt', 'Bus Seat')) {
                    return false;
                };

            }
            //            var opt = 'Bus';
            //            if (($("#ddlprice").val() == '38') || ($('#ddlprice option:contains(' + opt + ')').length)) {

            //                if (!ValidateDropdown('ddlprice', 'Vehicle')) {
            //                    return false;
            //                };

            //                if (!ValidateBus()) {
            //                    return false;
            //                }
            //            }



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
            $("#txtextpax").val("");
            $("#txtroom").val("");

        });
        //            todayHighlight: true
        $("#btnChkavl").click(function (e) {

            if (!BlankTextBox('txtVisitorNm', 'Guest Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtVisitorNm')) {
                return false;
            };

            if (!MinimumLengthValidation('txtMobile', 10)) {
                return false;
            };
            if (!BlankTextBox('txtMobile', 'Mobile')) {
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

            if (!ValidateDropdown('ddlPackage', 'Select Package')) {
                return false;
            };
            //            if (!ValidateDropdown('ddlprice', 'Vehicle')) {
            //                return false;
            //            };

            if (!BlankTextBox('txtBookingdt', 'Booking Date')) {
                return false;
            };

            if ($('#grdPrice').length == 0) {

                alert('Please add Price Detail !');

                $('#btnAddmore').focus();
                return false;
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
            if (!ValidateDropdown('ddlPickUp', ' PickUp Point')) {
                return false;
            };
            //            if (!ValidateDropdown('ddlAdult', 'No of Adult')) {
            //                return false;
            //            };



        });
    });
    function pageLoad() {


        $("#txtdis").blur(function () {
            makeDecimal(this);

        });
    }





    $("#btnNext").click(function (e) {

        if (!BlankTextBox('txtVisitorNm', 'Guest Name')) {
            return false;
        };
        if (!IsSpecialCharacter1stPalce('txtVisitorNm')) {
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
        if (!ValidateDropdown('ddlPackage', 'Select Package')) {
            return false;
        };

        //        if (!ValidateDropdown('ddlprice', 'Vehicle')) {
        //            return false;
        //        };

        if (!BlankTextBox('txtBookingdt', 'Booking Date')) {
            return false;
        };

        if ($('#grdPrice').length == 0) {

            alert('Please add Price Detail !');

            $('#btnAddmore').focus();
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
                //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                //                    return false;
                //                };

                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                //                    return false;
                //                };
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
                //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                //                    return false;
                //                };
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
                //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                //                    return false;
                //                };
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
                //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                //                    return false;
                //                };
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



        if (!ValidateDropdown('ddlIdentity', 'Identity Type')) {
            return false;
        };
        if (!BlankTextBox('txtIdentity', 'Identity No.')) {
            return false;
        };

        if (!IsSpecialCharacter1stPalce('txtIdentity')) {
            return false;
        };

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
            alert('Tour Package is not available !')
            return false;
        }

        if ($('#grdPaymentDetails').length == 0) {

            alert('Please calculate package price !');

            $('#btnCalPrice').focus();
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
