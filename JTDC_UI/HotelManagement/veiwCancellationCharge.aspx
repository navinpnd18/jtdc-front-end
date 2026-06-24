<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="veiwCancellationCharge, App_Web_veiwcancellationcharge.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="3%" class="noPrint">
                        <span title="Check All">
                            <input id="CheckBox1" type="checkbox" name="CheckBox1"></span>
                    </th>
                    <th width="50">
                        SL #
                    </th>
                    <th>
                        Scheme Name
                    </th>
                    <th>
                        Package Name
                    </th>
                    <th>
                        No. of days before booking
                    </th>
                    <th>
                        Deductible Amount (in %)
                    </th>
                    <th>
                        Refundable Amount (in %)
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
                        Scheme1
                    </td>
                    <td>
                        Luxury
                    </td>
                    <td>
                        15
                    </td>
                    <td>
                        10
                    </td>
                    <td>
                        90
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="addCancellationCharge.aspx" title="Edit">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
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
