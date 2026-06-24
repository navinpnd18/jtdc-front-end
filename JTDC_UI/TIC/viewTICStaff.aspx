<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="viewTICStaff, App_Web_viewticstaff.aspx.856ebdcb" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript">
        printMe = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 
            <div class="srvc_hdr_nav pull-right">
			<a href="javascript:void(0);" class="btn btn-info btn-sm active" style="margin-right: 1px;">TIC</a>
             <a href="viewTICStaff.aspx" class="btn btn-info btn-sm">TIC Staff</a>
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
            <div class="top_tab_container"> <a href="addTICStaff.aspx" class="btn btn-info">Add</a> <a href="viewTICStaff.aspx" class="btn btn-info active">View</a> </div>
            <div id="loadComponents"></div>
            <div class="hr hrLine"></div>

            <div class="searchTable">
              <table border="0" cellspacing="0" cellpadding="0">
                <tbody><tr>
                  <td>Office Name</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:DropDownList ID="ddlVecle" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Delhi Office</asp:ListItem>
                      </asp:DropDownList>
                  </td>
                  
                  <td width="15">&nbsp;</td>
                  <td><input type="submit" value="Show" class="btn btn-success btn-sm"></td>
                </tr>
              </tbody></table>
            </div>
			<div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>
                    <th width="50">SL #</th>
                    <th>Office Name</th>
                    <th>Staff Name</th>
                     <th>Staff Details</th>
                    <th width="70" class="noPrint">Edit</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <th class="noPrint"><input id="ctl00" type="checkbox"></th>
                    <td>1</td>
                    <td>Delhi Office</td>
                    <td>Swasti Jena</td>
                     <td>Bhubaneswar</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                </tbody>
              </table>
            </div>
			<input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">

            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
 
        
</asp:Content>
