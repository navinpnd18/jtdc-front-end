<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ExtendedBooking" CodeFile="ExtendedBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "Extended Booking";
        backMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive" runat="server" id="div1">
        <div class="addTable">
            <table border="0" cellspacing="0" cellpadding="0">
                <%--   <h4>Visitor Details&nbsp;&nbsp;&nbsp;<a href="#" data-toggle="modal" data-target="#Div2" >Cancelation Policy</a></h4>--%>
                <%-- <table border="0" cellspacing="0" cellpadding="0" >--%>
                <tr>
                    <td colspan="7">
                        <h4>
                            Visitor Details</h4>
                    </td>
                </tr>
                <tr>
                    <td width="140">
                        Ticket No
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="250">
                        <asp:Label ID="lblTicketNo" runat="server" Font-Bold="true"></asp:Label>
                    </td>
                    <td width="10">
                    </td>
                    <%-- <td width="150">Cancellation Policy</td>
            <td width="10" align="center">:</td>
            <td width="250"><h5><a class="viewDetail" href="#" title="View Policy">View Policy</a></h5></td>--%>
                </tr>
                <tr>
                    <td width="150">
                        Name
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="250">
                        <asp:Label ID="lblVisitorName" runat="server"></asp:Label>
                    </td>
                    <td width="40">
                    </td>
                    <td width="140">
                        Address
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="250">
                        <asp:Label ID="lblAddress" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Mobile No.
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblMob" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        Pick up From-To
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblFrom" runat="server"></asp:Label>
                        -
                        <asp:Label ID="lblTo" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        Pick up Date
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblPickUpDate" runat="server"></asp:Label>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        Pick up Time
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblTime" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="7">
                        <h4>
                            Transporter Details</h4>
                    </td>
                </tr>
                <tr>
                    <td width="140">
                        Name
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="250">
                        <asp:Label ID="lblTrns" runat="server"></asp:Label>
                    </td>
                    <td width="10">
                    </td>
                    <td width="150">
                        Contact Person
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="250">
                        <asp:Label ID="lblContact" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="150">
                        Mobile No.
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="250">
                        <asp:Label ID="lblMbl" runat="server"></asp:Label>
                    </td>
                    <td width="40">
                    </td>
                    <td width="140">
                        Address
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="250">
                        <asp:Label ID="lblAdds" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <h4>
                            Bill Details</h4>
                    </td>
                </tr>
                <tr>
                    <td>
                        Extended Date
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <div class="input-group">
                            <asp:TextBox ID="txtIssueDate" Style="cursor: pointer" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        Extended Time
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtPickUpTime" Style="cursor: pointer" runat="server" class="form-control input-small timepicker1"
                                TabIndex="4"></asp:TextBox>
                            <span class="input-group-addon timeaddon"><i class="glyphicon glyphicon-time"></i>
                            </span>
                        </div>
                    </td>
                </tr>
            </table>
        </div>
        <div class="form-group">
            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                <asp:Button ID="btnCancel" CssClass="btn btn-success btn-sm" runat="server" Text="Extend Booking"
                    OnClick="btnCancel_Click" />
                <%-- <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" 
                            Text="Reset" TabIndex="14" />--%>
                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                <asp:HiddenField ID="hdnType" runat="server" Value="0" />
                <asp:HiddenField ID="hdnPickUpDate" runat="server" Value="0" />
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function pageLoad() {


            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                autoclose: true,
                dateFormat: 'dd-M-yy'

            });
            $('.timeaddon').click(function () {
                $(this).prev('.timepicker1').focus();
                $(this).focusNextInputField();
            });
        }
    </script>
    <script type="text/javascript" language="javascript">
        function OpenPopupNew1(SId) {
            try {
                $('.close').removeAttr("disabled");
                try { MaintainScroll(); } catch (e) { }
                var location_detl_hdr = 'Money Receipt';
                var location_detl_body_cnt = 'cancelinvoiceGenerate.aspx?SId=' + SId + '';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            } catch (e) {

            }
        }


        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $('.timeaddon').click(function () {
                $(this).prev('.timepicker1').focus();

            });
            $("#mainContent_btnCancel").click(function (e) {



                if (!BlankTextBox('mainContent_txtIssueDate', 'Pickup Date')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtIssueDate')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtIssueDate', 'Pickup Date')) {
                    return false;
                };
                debugger;
                if (!CompareTwoDateGreater('mainContent_hdnPickUpDate', 'mainContent_txtIssueDate', 'Pick up Date', 'Extended Date')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPickUpTime', 'Pickup Time')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPickUpTime')) {
                    return false;
                };
                if (!confirm('Are you sure you want to Extend the booking?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        });

    </script>
</asp:Content>
