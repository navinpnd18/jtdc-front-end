<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="HotelManagement_HotelInvoiceDetails" CodeFile="HotelInvoiceDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        //printMe = true;
        backMe = true;
        MasterTitle = "Invoice" 
    </script>
    <style>
        .print-header
        {
            margin-top: 0px;
        }
        .print-header h1
        {
            font-size: 19px;
            margin-top: 5px;
            margin-bottom: 5px;
        }
        .print-header img
        {
            height: 70px;
        }
        .print-header p
        {
            font-size: 15px;
        }
        .print-header p span
        {
            margin-left: 10px;
            padding-bottom: 2px;
        }
        .leftsec
        {
            float: left;
            border: 1px solid #b7b7b7;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
        }
        
        
        .rightsec
        {
            float: right;
            border: 1px solid #b7b7b7;
            margin-bottom: 15px;
            padding: 5px 18px 0px 18px;
            margin-right: 5px;
        }
        
        .heading
        {
            margin: 20px 0 10px 0px;
            background: #f5bebe;
            text-align: center;
            font-size: 22px;
            padding: 5px;
            margin-right: 5px;
        }
        
        .maindiv
        {
            float: left;
            text-align: center;
            margin-left: 377px;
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
        .nodisplay
        {
            display: none;
        }
    </style>
    <script type="text/javascript" language="javascript">

        function pageLoad() {

            var location_detl_hdr = 'Print Hotel Invoice Details';
            var location_detl_body_cnt = 'PrintHotelInvoice.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {

                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + '<%=Request.QueryString["BID"] %>', location_detl_ftr, frm_hit);
            });


            groupTable($('#mainContent_grdRoomDetails tr:has(td)'), 0, 8);
            groupTable($('#mainContent_grdRoomDetails tr:has(td)'), 10, 1);
            $('#mainContent_grdRoomDetails .deleted').remove();



        }
    
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <br />
    <%-- <div class="print-option">
        <a href="javascript:void();" onclick="window.print();" title="Click here to take Print"
            class="btn btn-sm btn-info"><i class="fa fa-print" aria-hidden="true"></i></a>
    </div>--%>
    <div style="float: right;">
        <a class="btn btn-xs bigger btn-primary viewDetail" href="#" title="View Detail"><i
            class="fa fa-print"></i></a>
    </div>
    <div class="clearfix">
    </div>
    <div class="addTable" id="viewTable">
        <%--  <div>
            <asp:Label ID="lblServicetaxNo" runat="server" ForeColor="Red" Text=" Service Tax Number - AABCJ4014DSD002 "></asp:Label></div>--%>
        <br />
        <div class="print-header">
            <img src="../img/Dept_of_tourism_L.png" class="pull-left" />
            <div class="maindiv">
                <h1>
                    Jharkhand Tourism Development Corporation Ltd.</h1>
                <div>
                    A Govt. of Jharkhand Undertaking</div>
                <!-- <p runat="server" id="PServiceTax">
                    Service Tax Number :
                    </p>-->
                <div>
                    Tourist Complex, 5, Mahatma Gandhi Marg Ranchi-834001</div>
            </div>
            <img src="../img/jtdclogo.png" class="pull-right" />
            <div class="clearfix">
            </div>
            <h2 class="heading">
                Invoice</h2>
            <div class="leftsec">
                <p>
                    Unit Name :
                    <asp:Label ID="lblUnit" runat="server"></asp:Label>
                </p>
                <p>
                    <asp:Label ID="lblServicetaxNo" Text="" runat="server"></asp:Label></p>
            </div>
            <div class="rightsec">
                <p>
                    Invoice No. :
                    <asp:Label ID="lblBillNo" runat="server"></asp:Label>
                </p>
                <p>
                    Invoice Date. :
                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                </p>
            </div>
            <div class="clearfix">
            </div>
        </div>
        <table class="table">
            <tr>
                <td width="150">
                    O.R.S. /Booking No.
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblORSNo" runat="server"></asp:Label>
                </td>
                <td>
                    Booking Date and Time
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblBookingTm" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="200">
                    Check In Date andTime
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblCheckInDate" runat="server"></asp:Label>
                    <asp:Label ID="lblCheckInTime" runat="server"></asp:Label>
                </td>
                <td>
                    Check Out Date and Time
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblCheckOutDate" runat="server"></asp:Label>
                    <asp:Label ID="lblCheckOutTime" runat="server"></asp:Label>
                </td>
            </tr>
            <%--<tr>
                <td width="150">
                    Check In Time
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td>
                    &nbsp;</td>
                <td>
                    Check Out Time
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    &nbsp;</td>
            </tr>--%>
            <tr>
                <td>
                    Customer Name
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblName" runat="server"></asp:Label>
                </td>
                <td>
                    Address
                </td>
                <td align="center">
                    :
                </td>
                <td>
                    <asp:Label ID="lblAddress" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
        <asp:GridView ID="grdRoomDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="grdRoomDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl.#">
                    <ItemTemplate>
                        <span>
                            <asp:Label ID="lblSlNo" runat="server" Text='<%# Eval("SlNo") %>'></asp:Label>
                        </span>
                        <headerstyle width="5px" />
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText=" Room Type" DataField="RoomTypeName"></asp:BoundField>--%>
                <asp:TemplateField HeaderText=" Room Type">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomTypeName" runat="server" Text='<%# Eval("RoomTypeName") %>'></asp:Label>
                        <asp:Label ID="lblRoomTypeName1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="Room No." DataField="RoomNo"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Room No.">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                        <asp:Label ID="lblRoomNo1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="No. Of Person" DataField="NoOfPerson"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="No. Of Person">
                    <ItemTemplate>
                        <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("NoOfPerson") %>'></asp:Label>
                        <asp:Label ID="lblRoomNo1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField HeaderText="Price (&#8377;)" DataField="PricePerDay"></asp:BoundField>--%>
                <asp:TemplateField HeaderText="Price (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblPricePerDay" runat="server" Text='<%# Eval("PricePerDay") %>'></asp:Label>
                        <asp:Label ID="lblPricePerDay1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="Extra Person">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("ExtraPerson") %>'></asp:Label>
                        <asp:Label ID="lblExtraPerson1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Extra Person Rate (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblExtraPerson" runat="server" Text='<%# Eval("Extrapersonrate") %>'></asp:Label>
                        <asp:Label ID="lblExtraPersoR1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total Price (&#8377;)">
                    <ItemTemplate>
                        <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                        <asp:Label ID="lblTotalP1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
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
                        <asp:Label ID="Label1" runat="server" Class="nodisplay" Text='<%# Eval("RoomID") %>'></asp:Label>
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
        <div style="width: 50%; float: right;">
            <table class="table">
                <tr>
                    <td width="150">
                        Discount
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblDiscount" runat="server"></asp:Label>
                    </td>
                    <td width="150">
                    </td>
                    <td width="10" align="center">
                    </td>
                    <td>
                        <asp:HiddenField ID="hdnHotelID" runat="server" />
                        <asp:HiddenField ID="hdnAmount" runat="server" />
                    </td>
                </tr>
            </table>
            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                            (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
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
        <br />
        <br />
        <br />
        <div class="clearfix">
        </div>
        <div class="bottomleft" style="float: left;">
            <p>
                Guests Signature</p>
        </div>
        <div class="bottomright" style="float: right;">
            <p>
                Authorised Siganture For JTDC LTD.</p>
        </div>
        <div class="clearfix">
        </div>
        <!-- <table class="table">
            <tr>
                <td width="150">
                    Guests Signature
                </td>
                <td width="10" align="center">
                </td>
                <td>
                </td>
                <td width="150">
                </td>
                <td width="10" align="center">
                </td>
                <td>
                    Authorised Siganture For JTDC LTD.
                </td>
            </tr>
        </table>-->
    </div>
    <asp:HiddenField ID="hdnMblNo" runat="server" />
    <asp:HiddenField ID="hdnEmailId" runat="server" />
</asp:Content>
