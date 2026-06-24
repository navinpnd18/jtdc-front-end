<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_TourpackageInvoice, App_Web_tourpackageinvoice.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Tourpackage Invoice";
        
    </script>
    <style type="text/css">
        .print-header
        {
            margin-top: 0px;
        }
        .print-header h1
        {
            font-size: 25px;
            margin-top: 5px;
            margin-bottom: 5px;
            font-weight: bold;
        }
        
        /* .print-header p { font-size: 15px; }
        .print-header p span{ margin-left: 10px; padding-bottom: 2px; }*/
        
        .leftsec
        {
            float: left;
            border: 4px solid #545454;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            width: 100%;
        }
        .rightsec
        {
            float: right;
            border: 1px solid #b7b7b7;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            margin-right: 5px;
            height: 250px;
            width: 330px;
        }
        .left-p
        {
            font-size: 20px;
            color: #006EC8;
            font-weight: bold;
        }
        .heading
        {
            margin: 20px 0 10px 0px;
            background: #f5bebe;
            text-align: center;
            font-size: 22px;
            padding: 5px;
        }
        .maindiv
        {
            text-align: center;
            color: Red;
            margin-left: 9px;
        }
        .bottomleft
        {
            border: 1px solid #ccc;
            float: left;
            padding: 15px 15px 5px 15px;
        }
        .bottomright
        {
            border: 1px solid #ccc;
            float: right;
            padding: 15px 15px 5px 15px;
        }
        span.signature
        {
            font-weight: 600;
            font-size: 16px;
            margin-top: 24px;
            display: block;
        }
        .leftsec.min-pd
        {
            padding: 34px;
        }
        span.recv
        {
            color: #123;
        }
        .signature
        {
            font-weight: 600;
            font-size: 16px;
            margin-top: 24px;
            display: block;
            margin-bottom: 30px;
        }
        .table tr td
        {
            border: 1px solid #ccc !important;
            background: #f5f5f5;
        }
        .nodisplay
        {
            display: none;
        }
        .sm3 img
        {
            max-width: 100%;
        }
        .sm4 img
        {
            max-width: 124%;
        }
        .leftsec.btm
        {
            width: 55%;
        }
        img.social
        {
            width: 10%;
            margin-right: 5px;
        }
        img.twiter
        {
            width: 10%;
            margin-right: 5px;
        }
        img.dept
        {
            width: 10%;
            margin-right: 5px;
        }
        @media print
        {
            .sm3 img
            {
                max-width: 100%;
            }
            .sm4 img
            {
                max-width: 124%;
            }
            .table tr td
            {
                border: 1px solid #ccc !important;
                background: #f5f5f5;
            }
            .heading
            {
                margin: 10px 0;
                background: #f5bebe !important;
                text-align: center;
                font-size: 22px;
                padding: 5px;
                margin-right: 5px;
            }
            .nodisplay
            {
                display: none;
            }
            .print-header h1
            {
                font-size: 20px;
            }
            .table-bordered
            {
                border: 1px solid #ddd;
            }
            .col-sm-7
            {
                width: 58.3333%;
            }
            .col-sm-5
            {
                width: 41.6666%;
            }
            .col-sm-1, .col-sm-2, .col-sm-3, .col-sm-4, .col-sm-5, .col-sm-6, .col-sm-7, .col-sm-8, .col-sm-9, .col-sm-10, .col-sm-11, .col-sm-12
            {
                float: left;
            }
            .left-p
            {
                font-size: 20px;
                color: #006EC8;
                font-weight: bold;
            }
            span.recv
            {
                color: #123;
            }
            .break
            {
                page-break-after: always;
            }
            .text-right
            {
                text-align: right;
            }
            .col-sm-6
            {
                width: 50%;
            }
            img.social
            {
                width: 8%;
                margin-right: 5px;
            }
            img.twiter
            {
                width: 8%;
                margin-right: 5px;
            }
            img.dept
            {
                width: 8%;
                margin-right: 5px;
            }
            .col-sm-4
            {
                width: 33.3333%;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div class="table-responsive">
        <div>
            <div style="float: right;">
                <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
                    class="fa fa-print"></i></a>
            </div>
            <div class="clearfix">
            </div>
            <div class="print-header" id="viewTable">
                <div class="row">
                    <div class="col-sm-3 col-xs-3 sm3">
                        <div class="imag">
                            <img src="../img/jtdc-logo.png" /></div>
                    </div>
                    <div class="col-sm-6 col-xs-6">
                        <div class="maindiv print-center">
                            <h1>
                                Jharkhand Tourism Development Corporation Ltd.</h1>
                            <div>
                                A Govt. of Jharkhand Undertaking</div>
                            <!-- <p runat="server" id="PServiceTax">
                    Service Tax Number :
                    </p>-->
                            <div>
                                (Tourist Complex, 5, Mahatma Gandhi Marg Ranchi-834001)</div>
                            <h1>
                                <asp:Label ID="lblServicetaxNo" Text="" ForeColor="Black" runat="server"></asp:Label></h1>
                        </div>
                    </div>
                    <div class="col-sm-3 col-xs-3 sm3">
                        <img src="../img/Dept_of_tourism_L.png" />
                    </div>
                </div>
                <div class="clearfix">
                </div>
                <h2 class="heading print-propose">
                    Tour Package Booking Receipt Voucher</h2>
                <div class="leftsec">
                    <div class="row">
                        <div class="col-sm-7">
                            <div class="left-p">
                                <p>
                                    Tour Package Name :
                                    <asp:Label ID="lblPkgNm" runat="server" Text=""></asp:Label>
                                </p>
                                <p>
                                    MR No :<asp:Label ID="lblMRNO" Text="" runat="server"></asp:Label></p>
                                <p>
                                    MR Date :<asp:Label ID="lblMRDt" Text="" runat="server"></asp:Label></p>
                            </div>
                        </div>
                        <div class="col-sm-5">
                            <div class="left-p">
                                <p>
                                    HSN Code :</p>
                                <p>
                                    State :<asp:Label ID="lblstate" Text="" runat="server"></asp:Label></p>
                                <p>
                                    State Code :<asp:Label ID="lblStateCode" Text="" runat="server"></asp:Label></p>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div id="print-confirmed">
                <h3 class="heading-text">
                    Booking Details :</h3>
                <div class="bg-white">
                    <table class="table table-striped table-bordered table-hover table-responsive">
                        <tr style="height: 15px;">
                            <th colspan="4">
                                <h4 class="margin0 pull-left" style="font-size: 15px;">
                                    Booking Details:</h4>
                            </th>
                        </tr>
                        <tr>
                            <td>
                                Booking No.
                            </td>
                            <td>
                                <asp:Label ID="lblInvNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Booking Date and Time
                            </td>
                            <td>
                                <asp:Label ID="lblbkgdt" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Guest Name
                            </td>
                            <td>
                                <asp:Label ID="lblName" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Address
                            </td>
                            <td>
                                <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Duration of Tour Package
                            </td>
                            <td>
                                <asp:Label ID="lblTourDuration" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                Pick-up point
                            </td>
                            <td>
                                <asp:Label ID="lblPick" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Mode Of Payment
                            </td>
                            <td>
                                <asp:Label ID="lblModePay" runat="server"></asp:Label>
                            </td>
                            <td>
                                DD/Cheque/Card Swipe/Transaction No.
                            </td>
                            <td>
                                <asp:Label ID="lblCardNo" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Booking Type
                            </td>
                            <td>
                                <asp:Label ID="lblBkgType" runat="server"></asp:Label>
                            </td>
                            <td>
                                Booking Status
                            </td>
                            <td>
                                <asp:Label ID="lblBookingSts" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="bg-white table-responsive">
                    <asp:GridView ID="grdVehicleDetails" runat="server" class="table table-bordered table-responsive"
                        AutoGenerateColumns="false" DataKeyNames="intTourPackageId">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Eval("slno") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="vchCategory" HeaderText="Vehicle Type" />
                             <asp:BoundField DataField="intNoOfNight" HeaderText="No of Vehicles" />
                            <%-- <asp:BoundField DataField="intSeatNo" HeaderText="Bus Seat No(s)" />--%>
                            <asp:TemplateField HeaderText="Bus Seat No(s)">
                                <ItemTemplate>
                                    <asp:Label ID="lblSEatNo" runat="server" Text='<%#Eval("intSeatNo").ToString()=="0"?" ":Eval("intSeatNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="intAdult" HeaderText="Adult(9+Year)" />
                            <%--    <asp:BoundField DataField="intChild" HeaderText="Child(0-9 Year)" />--%>
                            <asp:TemplateField HeaderText="Child(0-9 Year)">
                                <ItemTemplate>
                                    <asp:Label ID="lblchild" runat="server" Text='<%#Eval("intChild").ToString()=="0"?" ":Eval("intChild") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--   <asp:BoundField DataField="intExtPax" HeaderText="Ext. Pax." />--%>
                            <asp:TemplateField HeaderText="Ext. Pax.">
                                <ItemTemplate>
                                    <asp:Label ID="lblExtPax" runat="server" Text='<%#Eval("intExtPax").ToString()=="0"?" ":Eval("intExtPax") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="intRoomNo" HeaderText="No of Rooms" />
                           
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="bg-white table-responsive">
                    <h3 class="heading-text">
                        Accommodation Details :</h3>
                    <asp:GridView ID="grvAccomm" runat="server" class="table table-bordered table-responsive"
                        AutoGenerateColumns="false" DataKeyNames="intTourPackageId">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="vchBookingRefNo" HeaderText="Booking RefNo" />
                            <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
                            <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
                            <asp:BoundField DataField="intNoOfNight" HeaderText="No of Room(s)" />
                            <asp:BoundField DataField="dtmCheckIn" HeaderText="Check-In Date" />
                            <asp:BoundField DataField="dtmCheckOut" HeaderText="Check-Out Date" />
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="leftsec btm">
                    <div class="left-p">
                        <p>
                            GST Number for this booking (optional)
                        </p>
                        <p>
                            Name : <span class="recv">
                                <asp:Label ID="lblRecvName" runat="server"></asp:Label></span>
                        </p>
                        <p>
                            Address : <span class="recv">
                                <asp:Label ID="lblRecvAddress" runat="server"></asp:Label></span>
                        </p>
                        <p>
                            GSTIN : <span class="recv">
                                <asp:Label ID="lblGSTIN" Text="" runat="server"></asp:Label>
                            </span>
                        </p>
                        <p>
                            State : <span class="recv">
                                <asp:Label ID="lblRecvState" Text="" runat="server"></asp:Label></span>
                        </p>
                        <p>
                            State Code : <span class="recv">
                                <asp:Label ID="lblRecvStateCode" Text="" runat="server"></asp:Label>
                            </span>
                        </p>
                    </div>
                </div>
                <div style="width: 40%; float: right;">
                    <div class="bg-white table-responsive">
                        <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                            HeaderStyle-CssClass="GVHeader">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        Payment Detail
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%-- <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("vchInvoiceNo") %>'></asp:Label>--%>
                                        <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%-- <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("numbaseAmt") %>'></asp:Label>--%>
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
                        <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnUserId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnLevelDtlId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnTourPkgId" runat="server" />
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <asp:HiddenField ID="hdnPickUp" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnMobile" runat="server" />
                        <asp:HiddenField ID="hdnEmail" runat="server" />
                        <asp:HiddenField ID="lblBillAmnt" runat="server" Value="0.00" />
                    </div>
                </div>
                <div style="font-size: 14px; font-weight: bold; text-decoration: underline">
                    Important Notes</div>
                <ul>
                    <li>This is electronically generated receipt and valid only with valid Identity Proof
                        i.e Voter Identity Card, Aadhaar, Passport, PAN Card, Driving License , Photo ID
                        card issued by Central/ State Govt., Student Identity Card with photograph issued
                        by recognized School or College for their students.</li>
                    <li>Customer has to show their electronic receipt and one of above original valid Identity
                        proof mentioned during their Check In at the Hotel.</li>
                    <li>Check In and Check out time in hotel is 12:00 noon.</li>
                    <li>If the customer has booked the room with extra person, customer has to provide the
                        details of extra person like name, age, and relation with customer to hotel manager
                        during their visit.</li>
                    <li>The package booked is not transferable to other person.</li>
                    <li>Cancellation will be permitted as per JTDC cancellation rule.</li>
                    <li>Any refund amount will be credited only in the same account through booking was
                        made by user. Customer is advised not to close that account so that refund amount
                        will be credited back.</li>
                    <li>Tariff will be subjected to change any time.</li>
                    <li>For any query and information please contact Hotel Manager and concerned TIC.</li>
                    <li>This is computer generated receipt and do not required signature or stamp</li>
                </ul>
            </div>
            <div class="row">
                <div class="col-sm-5">
                    <span class="signature">Guests Signature</span>
                </div>
                <div class="col-sm-6 ">
                    <span class="signature text-right">Authorized Signature For JTDC LTD.</span>
                </div>
            </div>
            <div class="clearfix">
            </div>
            <asp:HiddenField ID="hdnEmailId" runat="server" />
            <asp:HiddenField ID="hdnMbl" runat="server" />
            <div class="row" style="text-align: center">
                <div class="col-sm-4">
                    <img src="../img/webLogo.jpg" width="6%" /><a href="http://jharkhandtourism.gov.in/"
                        target="_blank">www.jharkhandtourism.gov.in</a></div>
                <div class="col-sm-4">
                    <img src="../img/facebook-icon.png" width="6%" /><a href="https://www.facebook.com/jharkhandtourismdepartment"
                        target="_blank">/jharkhandtourismdepartment</a></div>
                <div class="col-sm-4">
                    <img src="../img/Twitter-icon.png" width="6%" /><a href="https://twitter.com/visitjharkhand"
                        target="_blank">#visitjharkhand</a></div>
            </div>
            <div class="clearfix">
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">
        var location_detl_hdr = 'Print Tour Package Booking Receipt';

        var location_detl_body_cnt = 'PrintPackageInvoice.aspx';
        //var location_detl_body_cnt = 'PrintTourpackageInvoice.aspx';
        //var location_detl_body_cnt = 'PrintBookingDetail.aspx';

        var frm_hit = 350;
        var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
        $('.viewDetail').click(function () {

            openPageModal(location_detl_hdr, location_detl_body_cnt + "?Boking=" + '<%=Request.QueryString["Boking"] %>', location_detl_ftr, frm_hit);
        });
        $('document').ready(function () {
            loadNavigation('Tourpackage Booking', 'glOther', 'Tourpackage Booking', '', '');
            groupTable($('#mainContent_grdVehicleDetails tr:has(td)'), 0, 3);
//            groupTable($('#mainContent_grdVehicleDetails tr:has(td)'), 7, 1);
            $('#mainContent_grdVehicleDetails .deleted').remove();
        });
    </script>
</asp:Content>
