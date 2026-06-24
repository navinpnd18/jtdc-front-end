<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewRoomType, App_Web_viewroomtype.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="srvc_hdr_nav pull-right">
        <a href="javascript:void(0);" class="btn btn-info btn-sm active" style="margin-right: 1px;">
            Room Type</a> <a href="viewFacilityMaster.aspx" class="btn btn-info btn-sm">Facility
                Master</a> <a href="viewItemCategory.aspx" class="btn btn-info btn-sm">Item Category</a>
        <a href="viewItemSubCategory.aspx" class="btn btn-info btn-sm">Item Sub Category</a>
        <a href="viewItemMaster.aspx" class="btn btn-info btn-sm">Item Master</a> <a href="viewTypeTaxes.aspx"
            class="btn btn-info btn-sm">Type of Taxes</a> <a href="veiwCancellationCharge.aspx"
                class="btn btn-info btn-sm">Cancellation Charge</a>
    </div>
    <div class="clearfix">
    </div>
    <!-- PAGE CONTENT BEGINS -->
    <div class="top_tab_container">
        <a href="addRoomType.aspx" class="btn btn-info">Add</a> <a href="#" class="btn btn-info active">
            View</a>
    </div>
    <div id="loadComponents">
    </div>
    <div class="hr hrLine">
    </div>
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Room Type</label>
                <div class="col-md-3 col-sm-4">
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>-- Select --</asp:ListItem>
                        <asp:ListItem>Delux</asp:ListItem>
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
                        Room Type
                    </th>
                    <th>
                        Description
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
                        Delux
                    </td>
                    <td>
                        ADC
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="addRoomType.aspx" title="Edit"><i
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
