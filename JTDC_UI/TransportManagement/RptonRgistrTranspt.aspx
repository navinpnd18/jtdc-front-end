<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RptonRgistrTranspt, App_Web_rptonrgistrtranspt.aspx.77f6ee84" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

  <script type="text/javascript" language="javascript">

      MasterTitle = "Register Transport";
      printMe = true;
      backMe = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 
            <div class="searchTable">
              <table border="0" cellspacing="0" cellpadding="0">
                <tbody><tr>
                  <td>Place Name</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:DropDownList ID="ddlVecle" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem Selected="True">Ranchi</asp:ListItem>
                        <asp:ListItem>Jharkhand</asp:ListItem>
                      </asp:DropDownList>
                  </td>
                 
                  
                  <td width="15">&nbsp;</td>
                  <td><input type="submit" value="Show" class="btn btn-success btn-sm"></td>
                </tr>
              </tbody></table>
            </div>
		
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <%--<th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>--%>
                    <th width="50">SL #</th>
                    <th>Transporter Name</th>
                    <th>Place</th>
                     <th>Address</th>
                     <th>Status</th>
                     <th>Agreement Periord</th>
                     <th>Details</th>
                    <%--<th width="70" class="noPrint">Edit</th>--%>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>1</td>
                    <td>Triranga Transport</td>
                    <td>Ranchi</td>
                     <td>Lane 4,815,Jharkhand</td>
                      <td>Continue</td>
                      <td>Jun/2015 to Jun/2017</td>
                       <td><a href="#" data-toggle="modal" data-target="#Div2" class="btn btn-success btn-sm">View</a></td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>2</td>
                    <td>Sagar Transport</td>
                    <td>Ranchi</td>
                     <td>Lane 34,House 209,Ranchi</td>
                      <td>Expired</td>
                      <td>Jun/2013 to Jun/2015</td>
                       <td><a href="#" data-toggle="modal" data-target="#Div2" class="btn btn-success btn-sm">View</a></td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>3</td>
                    <td>Swasti Transport</td>
                    <td>Ranchi</td>
                     <td>Lane 34,House 209,Ranchi</td>
                     <td>Expired</td>
                     <td>Jun/2013 to Jun/2015</td>
                      <td><a href="#" data-toggle="modal" data-target="#Div2" class="btn btn-success btn-sm">View</a></td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
              </table>
            </div>
			<%--<input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">--%>

           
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
                <asp:Label ID="Label6" runat="server" Text="Ranchi"></asp:Label>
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
              <td>Ranchi</td>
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
