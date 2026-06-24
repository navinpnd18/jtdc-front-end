<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AlertApplicationStatusTransport" CodeFile="AlertApplicationStatusTransport.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript" language="javascript">

     MasterTitle = "Transporter Alert";
     indicate = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 
            <div class="srvc_hdr_nav pull-right">
			<a href="javascript:void(0);" class="btn btn-info btn-sm active" style="margin-right: 1px;">View Application Status</a>
             <%--<a href="viewTICStaff.aspx" class="btn btn-info btn-sm">TIC Staff</a>--%>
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
            <%--<div class="top_tab_container"> <a href="addTIC.aspx" class="btn btn-info">Add</a> <a href="viewTIC.aspx" class="btn btn-info active">View</a> </div>--%>
            <div id="loadComponents"></div>
            <div class="hr hrLine"></div>

            <div class="searchTable">
              <table border="0" cellspacing="0" cellpadding="0">
                <tbody><tr>
                    
                <td>SMS</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:RadioButton ID="RadioButton1" runat="server" Checked="true"/> 
                  </td>
                   <td>Email</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:RadioButton ID="RadioButton2" runat="server" /> 
                  </td>
                  </tr>
                <tr>
                  <td>SMS Text/Email Text</td>
                  <td width="10" align="center">:</td>
                  <td><asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" Width="300" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="lblchar" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed) </td>
                      </tr>
                      <tr>
                  <td>To</td>
                  <td width="10" align="center">:</td>
                  <td><asp:TextBox ID="TextBox5" CssClass="form-control" runat="server"></asp:TextBox>
                     </td>
                  
                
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
                    <th>Application No</th>
                    <th>Application Details</th>
                     <th>Application Category</th>
                     
                      <th>Status</th>
                    
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <th class="noPrint"><input id="ctl00" type="checkbox"></th>
                    <td>1</td>
                    <td>HO01234</td>
                    <td>Swasti Jena,Swasti Travel,Jharkhand</td>
                     <td>Transport</td>
                     
                      <td>Approved  <asp:Label ID="Label2" runat="server" Text="(11/18/2015)-(11/18/2017)" ForeColor="Red"></asp:Label></td>
                    <%--<td class="noPrint"><a  href="#" title="Take Action" data-toggle="modal" data-target="#myModal" class="btn btn-success btn-sm"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
              </table>
            </div>
			<input type="submit" name="ctl02" value="Send" class="btn btn-danger btn-sm">

            <div class="pull-right">
              <ul class="pagination">
                <li class="disabled"> <a href="#"> <i class="ace-icon fa fa-angle-double-left"></i> </a> </li>
                <li class="active"> <a href="#">1</a> </li>
                <li> <a href="#">2</a> </li>
                <li> <a href="#"> <i class="ace-icon fa fa-angle-double-right"></i> </a> </li>
              </ul>
            </div>
 
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Approve</h4>
      </div>
      <div class="modal-body">
      <%--<a href="#" id="hrefPrint" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print"></span></a>--%>
       <div class="table-responsive">
              <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0" >
               
                  <tr>
                    <td width="150">Affiliation From</td>
                    <td>:</td>
                    <td width="250">
                        <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                 
                  
                  <tr>
                    <td width="150">Affiliation To</td>
                    <td>:</td>
                    <td width="250">
                        <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td width="150">Payment</td>
                    <td>:</td>
                    <td width="250">
                        <asp:Label ID="TextBox3" CssClass="form-control" runat="server" Text="Pending"></asp:Label>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td width="150">Approve Date</td>
                    <td>:</td>
                    <td width="250">
                        <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server"></asp:TextBox>
                      <span class="requireed"> *</span> </td>
                  </tr>
                  <tr>
                    <td>Remarks</td>
                    <td>:</td>
                    <td><asp:TextBox ID="TextBox10" CssClass="form-control" runat="server" TextMode="MultiLine" Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed"> *</span>
                      (Maximum&nbsp;
                      <asp:Label ID="Label1" runat="server" Text="500" ForeColor="Red"></asp:Label>
                      &nbsp; characters allowed) </td>
                  </tr>
                  <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                    <td><asp:Button ID="Submit" cssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                      <asp:Button ID="Reject" cssClass="btn btn-danger btn-sm" runat="server" Text="Reject" />  
                      <asp:Button ID="Cancel" cssClass="btn btn-danger btn-sm" runat="server" Text="Cancel" />                   </td>
                  </tr>
                </table>
              </div>
            </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
</asp:Content>
