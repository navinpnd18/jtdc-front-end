<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="AvailabilityofVehicles.aspx.cs" Inherits="JTDC_UI.TransportManagement.AvailabilityofVehicles" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript" language="javascript">

     MasterTitle = "Availability of Vehicle";
     indicate = true;
     printMe = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 
            <div class="srvc_hdr_nav pull-right">
			<a href="javascript:void(0);" class="btn btn-info btn-sm active" style="margin-right: 1px;">Check Availability of Vehicle</a>
            <a href="BookVehicle.aspx" class="btn btn-info btn-sm">Book Vehicle</a>
             <a href="CancelBooking.aspx" class="btn btn-info btn-sm">Cancel Booking</a>
            <%--<a href="viewVehicleDetails.aspx" class="btn btn-info btn-sm">Vehicle Details</a>
            <a href="viewVehicleRateConfig.aspx" class="btn btn-info btn-sm">Vehicle Rate Config</a>--%>
			<%--<a href="viewItemCategory.aspx" class="btn btn-info btn-sm">Item Category</a>
			<a href="viewItemSubCategory.aspx" class="btn btn-info btn-sm">Item Sub Category</a>
			<a href="viewItemMaster.aspx" class="btn btn-info btn-sm">Item Master</a>
            <a href="viewTypeTaxes.aspx" class="btn btn-info btn-sm">Type of Taxes</a>
            <a href="veiwCancellationCharge.aspx" class="btn btn-info btn-sm">Cancellation Charge</a>--%>
			</div>
            <div class="clearfix"></div>
            <!-- PAGE CONTENT BEGINS -->
            <div class="top_tab_container"> 
            <%--<a href="addVehicleSubCategory.aspx" class="btn btn-info">Add</a>
             <a href="ViewVehicleSubCategory.aspx" class="btn btn-info active">View</a>--%> 
             </div>
            <div id="loadComponents"></div>
            <div class="hr hrLine"></div>

            <div class="searchTable">
              <table border="0" cellspacing="0" cellpadding="0">
                <tbody><tr>
                  <td>Place</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:DropDownList ID="ddlVecle" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Jharkhand</asp:ListItem>
                      </asp:DropDownList>
                  </td>
                 <%-- <td>Vehicle Sub-Category</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Small Segment</asp:ListItem>
                      </asp:DropDownList>
                  </td>--%>
                  <td width="15">&nbsp;</td>
                  <td><input type="submit" value="Show" class="btn btn-success btn-sm"></td>
                </tr>
              </tbody></table>
            </div>
			<div class="text-right"><a href="#">All</a> Results 1 - 2 Of 2</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <%--<th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>--%>
                    <th width="50">SL #</th>
                    <th>Place Name</th>
                    <th>Transpoter Name</th>
                    <th>Vehicle Category</th>
                    <th>Sub-Category</th>
                    <th>Available</th>
                    <th width="70" class="noPrint">Book</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>1</td>
                    <td>Ranchi</td>
                    <td>Ajanta Travel</td>
                    <td>Small Segment</td>
                    <td>Car</td>
                    <td>2</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="BookVehicle.aspx" title="Book"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="Checkbox2" type="checkbox"></th>--%>
                    <td>2</td>
                    <td>Jharkhand</td>
                    <td>Swasti Travel</td>
                    <td>Small Segment</td>
                    <td>Indigo</td>
                    <td>2</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="BookVehicle.aspx" title="Book"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                </tbody>
              </table>
            </div>
			

            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
 
        
</asp:Content>
