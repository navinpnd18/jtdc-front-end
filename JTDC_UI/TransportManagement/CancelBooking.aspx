<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="CancelBooking" CodeFile="CancelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Cancel Booking";
        backMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <table border="0" cellspacing="0" cellpadding="0">
            <tbody>
                <tr>
                    <%--  <td width="150">Transporter</td>
                    <td>:</td>
                    <td width="250">
                          <asp:DropDownList ID="ddlTransporter" runat="server" CssClass="form-control">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
          <asp:HiddenField ID="hdnEntity" runat="server" Value="0" />
                       </td>
                       <td width="10"></td>--%>
                    <td width="150">
                        Ticket No
                    </td>
                    <td>
                        :
                    </td>
                    <td width="250">
                        <asp:TextBox ID="txtTickt" runat="server" CssClass="form-control" />
                        <span class="requireed">*</span>
                    </td>
                    <td>
                        <asp:Button ID="Submit" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                            OnClick="Submit_Click" />
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div class="table-responsive" runat="server" id="div1">
        <h4>
            Visitor Details</h4>
        <div class="addTable">
            <table border="0" cellspacing="0" cellpadding="0">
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
                    <td width="150">
                        Cancellation Policy
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td width="250">
                        <h5>
                            <a class="viewDetail" href="#" title="View Policy">View Policy</a></h5>
                    </td>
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
                <%--<tr>
            <td colspan="7"><h4>Transporter Details</h4></td>
          </tr>--%>
                <tr>
                    <td>
                        Vehicle Type
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblVcategory" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        Bill Date
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblBillDate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <%--   <tr>
          <td width="140">Name</td>
            <td width="10" align="center">:</td>
            <td width="250"><asp:Label ID="lblTrns" runat="server" ></asp:Label></td>
           <td width="10"></td>
          <td width="150">Contact Person</td>
            <td width="10" align="center">:</td>
            <td width="250"><asp:Label ID="lblContact" runat="server" ></asp:Label> </td>
           
           
          </tr>
                  <tr>
            <td width="150"> Mobile No.</td>
            <td width="10" align="center">:</td>
            <td width="250"><asp:Label ID="lblMbl" runat="server"></asp:Label></td>
            <td width="40"></td>
            <td width="140">Address </td>
            <td width="10" align="center">:</td>
            <td width="250"><asp:Label ID="lblAdds" runat="server" ></asp:Label></td>
          </tr>--%>
        </div>
    </div>
    <h4>
        Transporter Details</h4>
    <div class="addTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                    Name</label>
                <div class="col-lg-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblTrns" runat="server"></asp:Label>
                </div>
                <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                    Contact Person
                </label>
                <div class="col-lg-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblContact" runat="server"></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                    Mobile No.
                </label>
                <div class="col-lg-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblMbl" runat="server"></asp:Label>
                </div>
                <label class="col-lg-1 col-sm-2 col-lg-offset-1 col-sm-offset-0 control-label no-padding-right">
                    Address
                </label>
                <div class="col-lg-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblAdds" runat="server"></asp:Label>
                </div>
            </div>
        </div>
    </div>
    <h4>
        Bill Details</h4>
    <div class="addTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                    Tot.Bill Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                </label>
                <div class="col-lg-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblTotBillAmt" runat="server"></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                    Paid Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                </label>
                <div class="col-lg-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblPaidAmt" runat="server"></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                    Deducted Amt. (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                </label>
                <div class="col-lg-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblDeductedAmt" runat="server"></asp:Label>
                </div>
            </div>
            <div class="form-group">
                <label class="col-lg-2 col-sm-2 control-label no-padding-right">
                    Refund Amount (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                </label>
                <div class="col-lg-3 col-sm-4">
                    <span class="colon">:</span>
                    <asp:Label ID="lblRefundAmt" runat="server"></asp:Label>
                </div>
            </div>
        </div>
    </div>
    <div class="form-group">
        <div class="col-sm-12 text-center" style="padding-top: 10px;">
            <asp:Button ID="btnCancel" CssClass="btn btn-success btn-sm" runat="server" Text="Cancel Booking"
                OnClick="btnCancel_Click" />
           <%-- <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                TabIndex="14" />--%>
            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
            <asp:HiddenField ID="hdnType" runat="server" Value="0" />
            <asp:HiddenField ID="hdnVisitorEmail" runat="server" Value="0" />
        </div>
    </div>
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
            $('.viewDetail').click(function () {
                var location_detl_hdr = 'View Cancelation Policy';
                var location_detl_body_cnt = 'CancelationPolicy.aspx';
                var frm_hit = 250;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt, location_detl_ftr, frm_hit);
            });
            $('#mainContent_btnCancel').click(function () {
                if (!confirm('Are you sure you want to Cancel the booking?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        });
    
    </script>
</asp:Content>
