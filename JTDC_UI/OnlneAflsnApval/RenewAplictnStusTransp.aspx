<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RenewAplictnStusTransp, App_Web_renewaplictnstustransp.aspx.e02242b2" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript" language="javascript">
     MasterTitle = "Renew application";
     printMe = true;
     backMe = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
  
			<div class="text-right"><a href="#">All</a> Results 1 - 3 Of 3</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <%--<th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>--%>
                    <th width="50">SL #</th>
                    <th>Application No</th>
                    <th>Transport</th>
                     <th width="150">From-To</th>
                      <th>Status</th>
                       <th>Details</th>
                    <th width="70" class="noPrint">Renew</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>1</td>
                    <td>TR01234</td>
                    <td>Sagar Jena,Sanjay Transport Agency</td>
                     <td>1/1/2013-1/11/2015</td>
                      <td><asp:Label ID="Label2" runat="server" Text="Expired" ForeColor="Red"></asp:Label></td>
                       <td><a href="#" data-toggle="modal" data-target="#Div2" class="btn btn-success btn-sm">View</a></td>
                    <td><a  href="#" title="Make Payment" data-toggle="modal" data-target="#myModal" class="btn btn-success btn-sm"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>2</td>
                    <td>TR01234</td>
                    <td>Ananya Jena,Dtrans Transport Solutions</td>
                     <td>1/1/2013-1/11/2015</td>
                      <td><asp:Label ID="Label3" runat="server" Text="Expired" ForeColor="Red"></asp:Label></td>
                      <td><a href="#" data-toggle="modal" data-target="#Div2" class="btn btn-success btn-sm">View</a></td>
                    <td><a  href="#" title="Make Payment" data-toggle="modal" data-target="#myModal" class="btn btn-success btn-sm"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>3</td>
                    <td>TR01234</td>
                    <td>Swasti Jena,Bhola Packers & Movers</td>
                     <td>1/1/2013-1/11/2015</td>
                      <td><asp:Label ID="Label4" runat="server" Text="Expired" ForeColor="Red"></asp:Label></td>
                      <td><a href="#" data-toggle="modal" data-target="#Div2" class="btn btn-success btn-sm">View</a></td>
                    <td><a  href="#" title="Make Payment" data-toggle="modal" data-target="#myModal" class="btn btn-success btn-sm"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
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
 
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="myModalLabel">Renew</h4>
      </div>
      <div class="modal-body">
      <%--<a href="#" id="hrefPrint" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print"></span></a>--%>
       <div class="table-responsive">
              <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0" >
                 
                  <tr>
                    <td width="150">Payment Amount</td>
                    <td>:</td>
                    <td width="250">
                        <asp:Label ID="TextBox3" CssClass="form-control" runat="server" Text="10000"></asp:Label>
                      <span class="requireed"> *</span> </td>
                  </tr>
                   <tr>
                    <td width="150">Payment Date</td>
                    <td>:</td>
                    <td width="250">
                        <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox8" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div> </td>
                  </tr>
                  <tr>
                    <td width="150">Contract From</td>
                    <td>:</td>
                    <td width="250">
                        <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div> </td>
                  </tr>
                  <tr>
                    <td width="150">Contract To</td>
                    <td>:</td>
                    <td width="250">
                        <div class="input-group" style="width:100%;">
                          <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                          <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span> </div> </td>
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
                    <td><asp:Button ID="Submit" cssClass="btn btn-success btn-sm" runat="server" Text="Approve" />
                    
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

<div class="modal fade" id="Div2" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
        <h4 class="modal-title" id="H2">Transporter Details</h4>
      </div>
      <div class="modal-body">
      <a href="#" id="hrefPrint" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print"></span></a>
        <div class="addTable" id="printdiv">
       
        <table class="table table-bordered">
            <tr>
              <td width="150">Transporter Name</td>
              <td width="10" align="center" >:</td>
              <td ><asp:Label ID="Label5" runat="server" Text="Dolphin"></asp:Label> </td>
              <td width="150" >Address</td>
            <td width="10" align="center">:</td>
            <td width="300">
                <asp:Label ID="Label6" runat="server" Text="BBSR"></asp:Label>
            </td>
            </tr>
            <tr>
              <td>Mobile No.</td>
              <td align="center">:</td>
              <td>83773477773</td>
              <td>Contact Person Name </td>
              <td align="center">:</td>
              <td>Swasti</td>
            </tr>
           <tr>
              <td width="150">Coupan No</td>
              <td width="20" align="center">:</td>
              <td>OD84573</td>
              <td width="150">Operation Status</td>
              <td width="20" align="center">:</td>
              <td>Delux</td>
            </tr>
             <tr>
              <td width="150">Contract From</td>
              <td width="20" align="center">:</td>
              <td>01/01/2015</td>
              <td width="150">Contract To</td>
              <td width="20" align="center">:</td>
              <td>01/01/2016</td>
            </tr>
             <tr>
              <td width="150">Bank Name</td>
              <td width="20" align="center">:</td>
              <td>PNB</td>
              <td width="150">Branch Name</td>
              <td width="20" align="center">:</td>
              <td>Bhubaneswar</td>
            </tr>
            <tr>
              <td width="150">IFSC Code</td>
              <td width="20" align="center">:</td>
              <td>6754645</td>
              <td width="150">Account No</td>
              <td width="20" align="center">:</td>
              <td>6457675676</td>
            </tr>
            </table>
           
        </div>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>
      </div>
    </div>
  </div>
</div>
</asp:Content>
