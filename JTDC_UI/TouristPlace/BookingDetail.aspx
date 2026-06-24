<%@ page language="C#" autoeventwireup="true" inherits="TouristPlace_BookingDetail, App_Web_bookingdetail.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Booking Detail</title>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <style type="text/css">
        body
        {
            font-family: Arial;
            font-size: 10pt;
            margin-top: 2;
        }
        .modalBackground
        {
            background-color: Black;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            width: 400px;
            height: 150px;
            border: 3px solid #ec4444;
            border-radius: 12px;
            padding: 0;
        }
        .modalPopup .header
        {
            background-color: #ec4444;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
            padding-top: 0px;
            margin-top: 0;
        }
        .modalPopup .body
        {
            padding: 10px;
            min-height: 50px;
            text-align: center;
            font-weight: bold;
        }
        .modalPopup .footer
        {
            padding: 0px;
        }
        .modalPopup .yes, .modalPopup .no
        {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }
        .modalPopup .yes
        {
            background-color: #ec4444;
            border: 1px solid #0DA9D0;
        }
        .modalPopup .no
        {
            background-color: #ec4444;
            border: 1px solid #5C5C5C;
        }
    </style>
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div>
        <div class="table-responsive">
            <div id="viewTable">
                <h5 class="heading-text">
                    Visitor Detail</h5>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Name</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblName" runat="server" Text=""></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="Mobile">
                                Mobile</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblMbl" runat="server" Text=""></asp:Label>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Email-Id</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblEmailId" runat="server" Text=""></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                Address</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                    </div>
                </div>
                <h5 class="heading-text">
                    Booking Detail</h5>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-3 control-label ">
                                Ticket No/Acknowledgement No</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblInvNo" runat="server" Text=""></asp:Label>
                            </div>
                            <label class="col-sm-3 control-label no-padding-right" for="Mobile">
                                Package Name</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblPkgNm" runat="server" Text=""></asp:Label>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-3 control-label ">
                                Couple Package</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblcouple" runat="server" Text=""></asp:Label>
                            </div>
                            <label class="col-sm-3 control-label no-padding-right" for="Mobile">
                                No of People Allowed</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblAdult" runat="server" Text=""></asp:Label>&nbsp;&nbsp;
                                <asp:Label ID="lblChild" runat="server" Text=""></asp:Label>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <div class="form-group" runat="server" visible="false">
                            <label class="col-sm-3 control-label ">
                                Extra Person Allowed</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblExtraperson" runat="server" Text=""></asp:Label>
                            </div>
                            <label class="col-sm-3 control-label no-padding-right" for="Mobile">
                                Extra 
                            Person Price</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblExtraPrice" runat="server" Text=""></asp:Label>&nbsp;&nbsp;
                               
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-3 control-label no-padding-right">
                                Booking date</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblbkgdt" runat="server" Text=""></asp:Label>
                            </div>
                            <label class="col-sm-3 control-label no-padding-right" for="txtAddress">
                                PickUp Point</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblpickup" runat="server" Text=""></asp:Label>
                            </div>
                            <div class="clearfix">
                            </div>
                        </div>
                        <div class="form-group" runat="server">
                            <label class="col-sm-3 control-label no-padding-right">
                                Billing date</label>
                            <div class="col-sm-3">
                                <span class="colon">:</span>
                                <asp:Label ID="lblBilldt" runat="server" Text=""></asp:Label>
                            </div>
                            <div id="divCancl" runat="server">
                                <label class="col-sm-3 control-label no-padding-right">
                                    Cancellation Status</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:Label ID="lblcancelsts" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <h5 class="heading-text">
                    Transporter and Driver Detail</h5>
                <div class="addTable form-horizontal">
                    <div class="form-group">
                        <label class="col-sm-3 control-label ">
                            Transporter Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTransPorterNm" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-sm-3 control-label no-padding-right" for="Mobile">
                            Contact Person</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTrContactPrsn" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-3 control-label ">
                            Transporter Address</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTransporterAdd" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-sm-3 control-label no-padding-right" for="Mobile">
                            Contact No</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblTrMoble" runat="server" Text=""></asp:Label>&nbsp;&nbsp;
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-3 control-label no-padding-right">
                            Driver Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblDriverNm" runat="server" Text=""></asp:Label>
                        </div>
                        <label class="col-sm-3 control-label no-padding-right" for="txtAddress">
                            Mobile No</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblDriverMbl" runat="server" Text=""></asp:Label>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group" runat="server">
                        <label class="col-sm-3 control-label no-padding-right">
                            Vehicle No</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:Label ID="lblVehicleNo" runat="server" Text=""></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="form-group">
            <h5 class="heading-text">
                Accomodation
            </h5>
            <div class="table-responsive">
                <asp:GridView ID="grvAccomm" runat="server" class="table table-striped table-bordered table-hover"
                    AutoGenerateColumns="false" DataKeyNames="intTourPackageId">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="5%">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="vchBookingRefNo" HeaderText="Booking RefNo" />
                        <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
                        <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
                        <asp:BoundField DataField="dtmCheckIn" HeaderText="CheckIn Date" />
                        <asp:BoundField DataField="dtmCheckOut" HeaderText="CheckOut Date" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <div class="table-responsive">
            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPaymentDetails_RowDataBound">
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Payment Detail
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TaxAmount") %>'></asp:Label>
                        </ItemTemplate>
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
    <asp:HiddenField ID="lblBillAmnt" runat="server" Value="0.00" />
    </div> </div>
    </form>
</body>
</html>
