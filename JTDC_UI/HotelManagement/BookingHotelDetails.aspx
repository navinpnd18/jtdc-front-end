<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="HotelManagement_BookingHotelDetails" CodeFile="BookingHotelDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        //printMe = true;
        backMe = true;
        MasterTitle = "Hotel Booking Details" 
    </script>
    <style>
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
    </style>
    <script type="text/javascript" language="javascript">

        function pageLoad() {


            groupTable($('#mainContent_grdRoomDetails tr:has(td)'), 0, 9);
            groupTable($('#mainContent_grdRoomDetails tr:has(td)'), 11, 1);

            $('#mainContent_grdRoomDetails .deleted').remove();


            var location_detl_hdr = 'Print Booking receipt';
            var location_detl_body_cnt = 'PrintBookingReceiptt.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?RefNo=" + '<%=Request.QueryString["RefNo"] %>' + "&Amount=" + '<%=Request.QueryString["Amount"] %>' + "&Extend=" + '<%=Request.QueryString["Extend"] %>' + "&OldRef=" + '<%=Request.QueryString["OldRef"] %>', location_detl_ftr, frm_hit);
            });

        }
    
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div style="float: right;">
        <%--<a href="javascript:PrintPage_BookingReceipt();" id="print-linkf" title="Click aere to take Print"
                class="btn btn-lg btn-primary print-link" 
        style="float:right;"><i class="fa fa-print"></i></a>--%>
        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
            class="fa fa-print"></i></a>
    </div>
    <div class="clearfix">
    </div>
    <div class="addTable" id="viewTable">
        <div class="print-header">
            <div class="row">
                <div class="col-sm-3 col-xs-3 sm3">
                    <center class="imag">
                        <img src="../img/jtdclogo.png" /></center>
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
                        <h3>
                            <asp:Label ID="lblServicetaxNo" Text="" ForeColor="Black" runat="server"></asp:Label></h3>
                    </div>
                </div>
                <div class="col-sm-3 col-xs-3 sm3">
                    <center>
                        <img src="../img/Dept_of_tourism_L.png" /></center>
                </div>
            </div>
            <div class="clearfix">
            </div>
            <h2 class="heading print-propose">
                Booking Receipt Voucher</h2>
            <div class="leftsec">
                <div class="row">
                    <div class="col-sm-6">
                        <div class="left-p">
                            <p>
                                Unit Name :
                                <asp:Label ID="lblUnit" runat="server"></asp:Label>
                            </p>
                            <p>
                                MR No :<asp:Label ID="lblMRNO" Text="" runat="server"></asp:Label></p>
                            <p>
                                MR Date :<asp:Label ID="lblMRDt" Text="" runat="server"></asp:Label></p>
                        </div>
                    </div>
                    <div class="col-sm-6">
                        <div class="left-p">
                            <%-- <p>Place of Supply :<asp:Label ID="lblPlaceOfSuppl" Text="" runat="server"></asp:Label></p>--%>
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
        <table class="table table-bordered">
            <tr>
                <td width="200">
                    O.R.S. No./Booking No.
                </td>
                <td>
                    <asp:Label ID="lblORSNo" runat="server"></asp:Label>
                </td>
                <td width="270px">
                    Booking Date Time
                </td>
                <td>
                    <asp:Label ID="lblBookingDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Primary Guest Name
                </td>
                <td>
                    <asp:Label ID="lblName" runat="server"></asp:Label>
                </td>
                <td>
                   Primary Guest Address
                </td>
                <td>
                    <asp:Label ID="lblAddress" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="">
                    Mobile No.
                </td>
                <td>
                    <asp:Label ID="lblMobileNo" runat="server"></asp:Label>
                </td>
                <td width="">
                    Email-ID
                </td>
                <td>
                    <asp:Label ID="lblEmail" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="">
                    Check In Date &amp; Time
                </td>
                <td>
                    <asp:Label ID="lblCheckInDate" runat="server"></asp:Label>
                    <asp:Label ID="lblCheckInTime" runat="server"></asp:Label>
                </td>
                <td>
                    Check Out Date &amp; Time
                </td>
                <td>
                    <asp:Label ID="lblCheckOutDate" runat="server"></asp:Label>
                    <asp:Label ID="lblCheckOutTime" runat="server"></asp:Label>
                    <asp:HiddenField ID="hdnHotelID" runat="server" />
                    <asp:HiddenField ID="hdnBookingID" runat="server" />
                    <asp:HiddenField ID="hdnTotalAmount" runat="server" />
                </td>
            </tr>
            <tr>
                <td width="">
                    No of day(s)
                </td>
                <td>
                    <asp:Label ID="lblNoofDay" runat="server"></asp:Label>
                </td>
                <td>
                    <p class="western" style="margin-bottom: 0in; line-height: 100%">
                        Booking Type
                    </p>
                </td>
                <td>
                    <asp:Label ID="lblBookingType" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="">
                    Mode Of Payment
                </td>
                <td>
                    <asp:Label ID="lblModeOfPay" runat="server"></asp:Label>
                </td>
                <td>
                    Cheque/DD/Card Swipe Number/NEFT
                </td>
                <td>
                    &nbsp;<asp:Label ID="lblCardNo" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
        <h4 class="sml_hdng">
            Room Details</h4>
        <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered"
            HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="grdRoomDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <asp:Label ID="lblSlNo" runat="server" Text='<%# Eval("SlNo") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Remarks") %>'></asp:Label>
                        <asp:Label ID="lblStatus1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText=" Room Type">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomTypeName" runat="server" Text='<%# Eval("RoomTypeName") %>'></asp:Label>
                        <asp:Label ID="lblRoomTypeName1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderText="No. of Room">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("NoOfDay") %>'></asp:Label>
                        <asp:Label ID="lblRoomNo1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Adult">
                    <ItemTemplate>
                        <asp:Label ID="lblNoOfPerson" runat="server" Text='<%# Eval("NoOfPerson") %>'></asp:Label>
                        <asp:Label ID="lblNoOfPerson1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Child">
                    <ItemTemplate>
                        <asp:Label ID="lblChild" runat="server" Text='<%# Eval("IdentityFile") %>'></asp:Label>
                        <asp:Label ID="lblChild1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Ext. Pax">
                    <ItemTemplate>
                        <asp:Label ID="lblNationalityType" runat="server" Text='<%# Eval("NationalityType") %>'></asp:Label>
                        <asp:Label ID="lblNationalityType1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RR/Day (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblPricePerDay" runat="server" Text='<%# Eval("PricePerDay") %>'></asp:Label>
                        <asp:Label ID="lblPricePerDay1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Ext.Pax/day (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("Extrapersonrate") %>'></asp:Label>
                        <asp:Label ID="lblExtraPerson1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Price (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                        <asp:Label ID="LabelRoomId" ForeColor="White" runat="server" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotAmount" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Tax Type" DataField="TaxType"></asp:BoundField>
                <asp:BoundField HeaderText="Tax Amount (&#8377;)" DataField="TotalAmount"></asp:BoundField>
                <asp:TemplateField HeaderText="Total Amt. (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblTotAmount" runat="server" Text='<%# Eval("TaxPercentage") %>'></asp:Label>
                        <asp:Label ID="Label1" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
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
        <div class="row">
            <div class="col-sm-6 paymnt-lft">
                <div class="leftsec min-pd">
                    <div class="left-p">
                        <p>
                            GST Number for this booking (optional)
                        </p>
                        <p>
                           Company Name : <span class="recv">
                                <asp:Label ID="lblRecvName" runat="server"></asp:Label></span>
                        </p>
                        <p>
                           Company Address : <span class="recv">
                                <asp:Label ID="lblRecvAddress" runat="server"></asp:Label></span>
                        </p>
                        <p>
                            GSTIN : <span class="recv">
                                <asp:Label ID="lblGSTIN" Text="" runat="server"></asp:Label>
                            </span>
                        </p>
                        <p>
                            State : <span class="recv">
                                <asp:Label ID="lblRecvState" Text="" runat="server"></asp:Label></span></p>
                        <p>
                            State Code : <span class="recv">
                                <asp:Label ID="lblRecvStateCode" Text="" runat="server"></asp:Label></span></p>
                    </div>
                </div>
            </div>
            <div class="col-sm-6 paymnt-rt">
                <!--<h4 class="sml_hdng">
                    Payment Details</h4>-->
                <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                    <RowStyle CssClass="gridrow" />
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                (&#8377;)
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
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
        </div>
        <div class="clearfix">
        </div>
        <h4 class="sml_hdng">
            Extra Person Information</h4>
        <asp:GridView ID="grdExtraPersonDetails" runat="server" AutoGenerateColumns="False"
            CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
            class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader">
            <Columns>
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <span>
                            <%#Container.DataItemIndex + 1%>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Name" DataField="ExtraPersonName"></asp:BoundField>
                <asp:BoundField HeaderText="Age" DataField="Age"></asp:BoundField>
                <asp:BoundField HeaderText="Relation" DataField="Relation"></asp:BoundField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
        <asp:HiddenField ID="hdnRoomType" runat="server" />
        <asp:HiddenField ID="HdnNoofRoom" runat="server" />
        <asp:HiddenField ID="hdnAmountPaid" runat="server" />
        <asp:HiddenField ID="hdnHtlManagerMail" runat="server" />
        <asp:HiddenField ID="hdnManagerMbl" runat="server" />
        <br />
        <div style="font-size: 14px; font-weight: bold; text-decoration: underline">
            Important Notes</div>
        <ul>
            <li>This is electronically generated receipt and valid only with valid Identity Proof
                i.e Voter Identity Card, Adhaar, Passport, PAN Card, Driving License , Photo ID
                card issued by Central/ State Govt., Student Identity Card with photograph issued
                by recognized School or College for their students.</li>
            <li>Customer has to show their electronic receipt and one of above original valid Identity
                proof mentioned during Hotel Booking to hotel manager or during their Check In at
                the Hotel.</li>
            <li>Check In time is <asp:Label ID="lblChkInTime" runat="server"></asp:Label> and Check out time is <asp:Label ID="lblChkOutTime" runat="server"></asp:Label> in hotel .</li>
            <li>If the customer has booked the room with extra person, customer has to provide the
                details of extra person like name, age, and relation with customer to hotel manager
                during their visit.</li>
            <li>The accommodation booked is not transferable to other person.</li>
            <li>Cancellation will be permitted as per JTDC cancellation policy.</li>
            <li>Any refund amount will be credited only in the same account through booking was
                made by user. Customer is advised not to close that account so that refund amount
                will be credited back. Tariff will be subjected to change any time.</li>
            <li>For any query and information please contact Hotel Manager and concerned TIC.</li>
            <li>This is computer generated receipt and do not required signature or stamp</li>
        </ul>
        <div class="clearfix">
        </div>
        <div class="row">
            <div class="col-sm-5">
                <span class="signature">Guests Signature</span>
            </div>
            <div class="col-sm-6 text-right">
                <span class="signature">Authorised Signature For JTDC LTD.</span>
            </div>
        </div>
        <div class="clearfix">
        </div>
        <br />
        <div class="row" style="text-align:center">
            <div class="col-sm-4">
                <img src="../img/webLogo.jpg" width="4%"  /><a href="http://jharkhandtourism.gov.in/"
                    target="_blank">www.jharkhandtourism.gov.in</a></div>
            <div class="col-sm-4">
                <img src="../img/facebook-icon.png" width="4%"  /><a href="https://www.facebook.com/jharkhandtourismdepartment"
                    target="_blank">/jharkhandtourismdepartment</a></div>
            <div class="col-sm-4">
                <img src="../img/Twitter-icon.png" width="4%"  /><a href="https://twitter.com/visitjharkhand"
                    target="_blank">#visitjharkhand</a></div>
        </div>
    </div>
    <div align="center">
        <asp:Button ID="btnPayment" Visible="false" CssClass="btn btn-success btn-sm" runat="server"
            Text="Make Payment" OnClick="btnPayment_Click" />
        <asp:HiddenField ID="hdnbookingDate" runat="server" />
    </div>
</asp:Content>
