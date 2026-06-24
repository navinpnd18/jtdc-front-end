<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="ViewGenerateBill.aspx.cs" Inherits="JTDC_UI.TransportManagement.ViewGenerateBill" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

<script type="text/javascript" language="javascript">

    MasterTitle = "View Generate Bill";
    indicate = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   <div class="srvc_hdr_nav pull-right">
            <a href="javascript:void(0);" class="btn btn-info btn-sm active" style="margin-right: 1px;">Check Availability of Vehicle</a>
            <a href="BookVehicle.aspx" class="btn btn-info btn-sm">Book Vehicle</a>
             <a href="CancelBooking.aspx" class="btn btn-info btn-sm">Cancel Booking</a>
             <a href="MakePayment.aspx" class="btn btn-info btn-sm">Make Payment</a>
            <%--<a href="ViewVehicleSubCategory.aspx" class="btn btn-info btn-sm">Vehicle Sub-Category</a>
			 <a href="viewVehicleDetails.aspx" class="btn btn-info btn-sm">Vehicle Details</a>
             <a href="viewVehicleRateConfig.aspx" class="btn btn-info btn-sm">Vehicle Rate Config</a>--%>
			<%--<a href="viewItemSubCategory.aspx" class="btn btn-info btn-sm">Item Sub Category</a>
			<a href="viewItemMaster.aspx" class="btn btn-info btn-sm">Item Master</a>
            <a href="viewTypeTaxes.aspx" class="btn btn-info btn-sm">Type of Taxes</a>
            <a href="veiwCancellationCharge.aspx" class="btn btn-info btn-sm">Cancellation Charge</a>--%>
			</div>
            <div class="clearfix"></div>
            <!-- PAGE CONTENT BEGINS -->
           <div class="top_tab_container"> 
            <a href="MakePayment.aspx" class="btn btn-info active">Payment</a> <a href="ViewGenerateBill.aspx"
                    class="btn btn-info">Generate Bill</a> 
                    </div>
            <div id="loadComponents"></div>
            <div class="hr hrLine"></div>

            <div class="searchTable">
              <table border="0" cellspacing="0" cellpadding="0">
                <tbody><tr>
                  <td>Ticket No</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control"></asp:TextBox>
                  </td>
                  <td width="15">&nbsp;</td>
                  <td><input type="submit" value="Show" class="btn btn-success btn-sm"></td>
                </tr>
              </tbody></table>
            </div>
			<div class="text-right"><a href="#">All</a> Results 1 - 1 Of 1</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                   <%-- <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>--%>
                    <th width="50">SL #</th>
                    <th>Ticket No</th>
                    <th>Description</th>
                    <th width="70" class="noPrint">Generate Bill</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>1</td>
                    <td>454545</td>
                    <td>dfggf</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="GenerateBill.aspx" title="Generate"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                </tbody>
              </table>
            </div>
			<%--<input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">--%>

            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
 
        
</asp:Content>
