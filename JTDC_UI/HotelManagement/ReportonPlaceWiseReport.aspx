<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ReportonPlaceWiseHotel, App_Web_reportonplacewisereport.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Place Wise Hotel Report"   
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="form-group">
                <label class="col-sm-1 control-label no-padding-right">
                    Hotel Name
                </label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="1">Mahavir Hotel Pvt. Ltd.</asp:ListItem>
                        <asp:ListItem Value="2">Hotel Venus Inn</asp:ListItem>
                        <asp:ListItem Value="3">Radission Blue Hotel</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" Text="Show"
                        ValidationGroup="Search" TabIndex="1" OnClientClick="return validateshow();" />
                </div>
            </div>
        </div>
        <div id="viewTable">
            <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                    <tr>
                        <th width="50">
                            SL #
                        </th>
                        <th>
                            Place Name
                        </th>
                        <th>
                            Hotel Name
                        </th>
                        <th>
                            Contact Person
                        </th>
                        <th>
                            Mobile No.
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            1
                        </td>
                        <td>
                            Dhanbad
                        </td>
                        <td>
                            Hotel Ratan Vihar
                        </td>
                        <td>
                            Suresh
                        </td>
                        <td>
                            8772888233
                        </td>
                    </tr>
                    <tr>
                        <td>
                            2
                        </td>
                        <td>
                            Deoghar
                        </td>
                        <td>
                            Hotel Natraj Vihar
                        </td>
                        <td>
                            Mahesh
                        </td>
                        <td>
                            8772888233
                        </td>
                    </tr>
                    <tr>
                        <td>
                            2
                        </td>
                        <td>
                            Urwan
                        </td>
                        <td>
                            Tourist Complex
                        </td>
                        <td>
                            Sandeep
                        </td>
                        <td>
                            8772888233
                        </td>
                    </tr>
                    <tr>
                        <td>
                            2
                        </td>
                        <td>
                            Gharshila
                        </td>
                        <td>
                            Hotel Bibhuti Vihar
                        </td>
                        <td>
                            Mahesh
                        </td>
                        <td>
                            8772888233
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
