<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewReceiveCheque, App_Web_viewreceivecheque.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="srvc_hdr_nav pull-right">
        <a href="viewBookingCancellation.aspx" class="btn btn-info btn-sm">Booking Cancellation</a>
        <a href="viewForward.aspx" class="btn btn-info btn-sm">Forward</a> <a href="viewApprove.aspx"
            class="btn btn-info btn-sm">Approve</a> <a href="javascript:void(0);" class="btn btn-info btn-sm active">
                Receive Cheque</a>
    </div>
    <div class="clearfix">
    </div>
    <!-- PAGE CONTENT BEGINS -->
    <div class="top_tab_container">
        <a href="addReceiveCheque.aspx" class="btn btn-info">Add</a> <a href="#" class="btn btn-info active">
            View</a>
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="3%" class="noPrint">
                        <span title="Check All">
                            <input id="CheckBox1" type="checkbox" name="CheckBox1">
                        </span>
                    </th>
                    <th width="50">
                        SL #
                    </th>
                    <th>
                        Book No.
                    </th>
                    <th>
                        Consumer Name
                    </th>
                    <th>
                        Book Cancel Type
                    </th>
                    <th>
                        Bill Amount
                    </th>
                    <th>
                        Refund Amount
                    </th>
                    <th>
                        Cheque No.
                    </th>
                    <th>
                        Receive Status
                    </th>
                    <th width="70" class="noPrint">
                        Edit
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <th class="noPrint">
                        <input id="ctl00" type="checkbox">
                    </th>
                    <td>
                        1
                    </td>
                    <td>
                        432234
                    </td>
                    <td>
                        Suresh Mishra
                    </td>
                    <td>
                        TIC
                    </td>
                    <td>
                        20000
                    </td>
                    <td>
                        460
                    </td>
                    <td>
                        234232
                    </td>
                    <td>
                        Received
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="addReceiveCheque.aspx" title="Edit"><i
                            class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                    </td>
                </tr>
                <tr>
                    <th class="noPrint">
                        <input id="ctl00" type="checkbox">
                    </th>
                    <td>
                        1
                    </td>
                    <td>
                        788843
                    </td>
                    <td>
                        Mahima Das
                    </td>
                    <td>
                        Travel Agent
                    </td>
                    <td>
                        40000
                    </td>
                    <td>
                        788
                    </td>
                    <td>
                        899877
                    </td>
                    <td>
                        Received
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="addReceiveCheque.aspx" title="Edit"><i
                            class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">
    <div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
            </li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
</asp:Content>
