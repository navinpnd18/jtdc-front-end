<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addForward, App_Web_addforward.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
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
                    <h4 class="modal-title" id="myModalLabel">
                        Letter Forwarded</h4>
                </div>
                <div class="modal-body">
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
                                    <asp:Label ID="Label1" runat="server" Text="19540"></asp:Label>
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
                                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                </tr>
                                <td>
                                </td>
                                <td width="10" align="center">
                                </td>
                                <td>
                                    <asp:Button ID="Button1" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                                    <asp:Button ID="Button2" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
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
