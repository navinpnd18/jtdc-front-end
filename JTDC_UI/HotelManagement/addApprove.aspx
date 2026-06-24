<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addApprove" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="srvc_hdr_nav pull-right">
        <a href="viewBookingCancellation.aspx" class="btn btn-info btn-sm">Booking Cancellation</a>
        <a href="viewForward.aspx" class="btn btn-info btn-sm">Forward</a> <a href="javascript:void(0);"
            class="btn btn-info btn-sm active">Approve</a> <a href="viewReceiveCheque.aspx" class="btn btn-info btn-sm">
                Receive Cheque</a>
    </div>
    <div class="clearfix">
    </div>
    <!-- PAGE CONTENT BEGINS -->
    <div class="top_tab_container">
        <a href="#" class="btn btn-info active">Add</a> <a href="viewApprove.aspx" class="btn btn-info">
            View</a>
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    <div class="table-responsive">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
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
                        Cancellation Charge
                    </th>
                    <th>
                        Bill Amount
                    </th>
                    <th>
                        Refund Amount
                    </th>
                    <th>
                        Approve
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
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
                        19540
                    </td>
                    <td>
                        <a href="#" data-toggle="modal" data-target="#myModal">Approve</a>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <!-- Modal -->
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H1">
                        Forward History</h4>
                </div>
                <div class="modal-body">
                    <table class="table table-striped table-bordered table-hover table-responsive">
                        <thead>
                            <tr>
                                <th width="50">
                                    SL #
                                </th>
                                <th>
                                    Forward By
                                </th>
                                <th>
                                    Designation
                                </th>
                                <th>
                                    Forwarded On
                                </th>
                                <th>
                                    Remarks
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    1
                                </td>
                                <td>
                                    Mahesh Kar
                                </td>
                                <td>
                                    TIC Manager
                                </td>
                                <td>
                                    12-Nov-2015
                                </td>
                                <td>
                                    ok
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <div class="addTable">
                        <table>
                            <tr>
                                <td>
                                    Refund Amount
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <asp:Label ID="Label2" runat="server" Text="19540"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Check No.
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <asp:TextBox runat="server" CssClass="form-control"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Upload Cheque
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td width="300">
                                    <asp:FileUpload ID="FileUpload1" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <tr>
                                    <td>
                                        Remarks
                                    </td>
                                    <td align="center">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                </tr>
                                <td>
                                </td>
                                <td width="10" align="center">
                                </td>
                                <td>
                                    <asp:Button ID="Button3" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                                    <asp:Button ID="Button4" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
