<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="RptonVehicleAvlblDtl, App_Web_rptonvehicleavlbldtl.aspx.77f6ee84" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

  <script type="text/javascript" language="javascript">

      MasterTitle = "Vehicle Avalability";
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
                     <th>Address</th>
                     <th>No of Vehicle Availability</th>
                     <th>Vehicle Type</th>
                    <%--<th width="70" class="noPrint">Edit</th>--%>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>1</td>
                    <td>Triranga Transport</td>
                    <td>Lane 4,815,Ranchi</td>
                     <td>8</td>
                      <td>4 Indigo,4Innova</td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>2</td>
                    <td>Sagar Transport</td>
                    <td>Lane 34,House 209,Ranchi</td>
                     <td>2</td>
                      <td>2 car</td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>3</td>
                    <td>Swasti Transport</td>
                    <td>Lane 34,House 209,Ranchi</td>
                     <td>3</td>
                     <td>3 Figo</td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
              </table>
            </div>
			<%--<input type="submit" name="ctl02" value="Delete" class="btn btn-danger btn-sm">--%>

           
 
        
</asp:Content>
