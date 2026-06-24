<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="UploadPackageView, App_Web_uploadpackageview.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Upload Package" 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2">
                    Hotel Name</label>
                <div class="col-md-3 col-sm-4">
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                        <asp:ListItem Value="1">Hotel Ratan Vihar, Dhanbad</asp:ListItem>
                        <asp:ListItem Value="2">Hotel Basuki Vihar, Dumka</asp:ListItem>
                        <asp:ListItem Value="3">Tourist Complex, Urwan</asp:ListItem>
                        <asp:ListItem Value="4">Hotel Prabhat Vihar, Netrahat</asp:ListItem>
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
                        Name of Hotel
                    </th>
                    <th>
                        Package Title
                    </th>
                    <th>
                        Price
                    </th>
                    <th>
                        No. of Days
                    </th>
                    <th>
                        No. of Nights
                    </th>
                    <th>
                        Package Details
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
                        Hotel Basuki Vihar, Dumka
                    </td>
                    <td>
                        3D/4N Package
                    </td>
                    <td>
                        2300
                    </td>
                    <td>
                        3
                    </td>
                    <td>
                        4
                    </td>
                    <td>
                        Package Information of Jharkhand
                        <asp:LinkButton ID="LinkButton1" runat="server">more...</asp:LinkButton>
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="addRoomType.aspx" title="Edit"><i
                            class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                    </td>
                </tr>
                <tr>
                    <th class="noPrint">
                        <input id="Checkbox2" type="checkbox">
                    </th>
                    <td>
                        2
                    </td>
                    <td>
                        Vennus Inn hotel
                    </td>
                    <td>
                        3D/4N Package
                    </td>
                    <td>
                        1700
                    </td>
                    <td>
                        2
                    </td>
                    <td>
                        3
                    </td>
                    <td>
                        Package Information of Jharkhand
                        <asp:LinkButton ID="LinkButton2" runat="server">more...</asp:LinkButton>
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
