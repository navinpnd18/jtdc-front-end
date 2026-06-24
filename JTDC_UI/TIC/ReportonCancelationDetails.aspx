<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ReportonCancelationDetails, App_Web_reportoncancelationdetails.aspx.856ebdcb" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    MasterTitle = "Cancelation Details";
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
                    <th>Office Name</th>
                    <th>Cancel Date</th>
                     <th>From - To</th>
                     <th>No of Cancel</th>
                    <%--<th width="70" class="noPrint">Edit</th>--%>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>1</td>
                    <td>Delhi Office</td>
                    <td>11/18/2015</td>
                     <td>Ranchi to Netraghat</td>
                      <td>3</td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>2</td>
                    <td>Jharkhand Office</td>
                    <td>11/25/2015</td>
                     <td>Ranchi to Netraghat</td>
                      <td>5</td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>3</td>
                    <td>Odisha Office</td>
                    <td>11/30/2015</td>
                     <td>Ranchi to Netraghat</td>
                      <td>8</td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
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
