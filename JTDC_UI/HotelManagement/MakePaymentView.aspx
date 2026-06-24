<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="MakePaymentView, App_Web_makepaymentview.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Make Payment" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    O.R.S No.</label>
                <div class="col-lg-3 col-sm-4">
                <span class="colon">:</span>
                    <asp:DropDownList ID="ddlBookNo" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="1">101234</asp:ListItem>
                        <asp:ListItem Value="2">101235</asp:ListItem>
                        <asp:ListItem Value="3">101236</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                </div>
            </div>
        </div>
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive white-bg">
            <thead>
                <tr>
                    <th width="3%" class="noPrint">
                        <span title="Check All">
                            <input id="CheckBox1" type="checkbox" name="CheckBox1" /></span>
                    </th>
                    <th width="50">
                        SL #
                    </th>
                    <th>
                        Customer Name
                    </th>
                    <th>
                        Money Receipt No.
                    </th>
                    <th>
                        Paid Amount
                    </th>
                    <th>
                        Bill Date
                    </th>
                    <th>
                        ORS No.
                    </th>
                    <th>
                        Remarks
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <th class="noPrint">
                        <input id="ctl00" type="checkbox" />
                    </th>
                    <td>
                        1
                    </td>
                    <td>
                        Suraj Patra
                    </td>
                    <td>
                        1121
                    </td>
                    <td>
                        900
                    </td>
                    <td>
                        21-Nov-2015
                    </td>
                    <td>
                        400
                    </td>
                    <td>
                        Ok
                    </td>
                </tr>
                <tr>
                    <th class="noPrint">
                        <input id="Checkbox2" type="checkbox" />
                    </th>
                    <td>
                        2
                    </td>
                    <td>
                        Manish Pal
                    </td>
                    <td>
                        1122
                    </td>
                    <td>
                        300
                    </td>
                    <td>
                        21-Nov-2015
                    </td>
                    <td>
                        401
                    </td>
                    <td>
                        Ok
                    </td>
                </tr>
                <tr>
                    <th class="noPrint">
                        <input id="Checkbox3" type="checkbox" />
                    </th>
                    <td>
                        3
                    </td>
                    <td>
                        Srikant Jena
                    </td>
                    <td>
                        1123
                    </td>
                    <td>
                        500
                    </td>
                    <td>
                        21-Nov-2015
                    </td>
                    <td>
                        403
                    </td>
                    <td>
                        Ok
                    </td>
                </tr>
                <tr>
                    <th class="noPrint">
                        <input id="Checkbox4" type="checkbox" />
                    </th>
                    <td>
                        4
                    </td>
                    <td>
                        Mannat Singh
                    </td>
                    <td>
                        1124
                    </td>
                    <td>
                        1100
                    </td>
                    <td>
                        21-Nov-2015
                    </td>
                    <td>
                        404
                    </td>
                    <td>
                        Ok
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
