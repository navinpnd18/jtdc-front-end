<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="RptonStatusHotelTranspt.aspx.cs" Inherits="JTDC_UI.OnlneAflsnApval.RptonStatusHotelTranspt" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript" language="javascript">
     MasterTitle = "Status of Hotel/Transport/Agent";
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
                  <td>
                  </td>
                  <td>Resource</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Hotel</asp:ListItem>
                        <asp:ListItem>Transport</asp:ListItem>
                      </asp:DropDownList>
                  </td>
                  
                  <td width="15">&nbsp;</td>
                  <td><input type="submit" value="Show" class="btn btn-success btn-sm"></td>
                </tr>
              </tbody></table>
            </div>
			<div class="text-right"><a href="#">All</a> Results 1 - 3 Of 3</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <%--<th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>--%>
                    <th width="50">SL #</th>
                    <th>Hotel/Transporter/Agent Name</th>
                    <th>Place</th>
                     <th>Address</th>
                     <th>Status</th>
                     <th>Agreemnt Periord</th>
                    <%--<th width="70" class="noPrint">Edit</th>--%>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>1</td>
                    <td>Mayfair Hotel</td>
                    <td>Ranchi</td>
                     <td>Lane 4,815,Jharkhand</td>
                      <td>Continue</td>
                      <td>Jun/2015 to Jun/2017</td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
                 <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>2</td>
                    <td>Sagar Hotel</td>
                    <td>Ranchi</td>
                     <td>Lane 34,House 209,Ranchi</td>
                      <td>Expaired</td>
                      <td>Jun/2013 to Jun/2015</td>
                    <%--<td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addTIC.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>--%>
                  </tr>
                </tbody>
                <tbody>
                  <tr>
                    <%--<th class="noPrint"><input id="ctl00" type="checkbox"></th>--%>
                    <td>3</td>
                    <td>Swasti travel</td>
                    <td>Ranchi</td>
                     <td>Lane 34,House 209,Ranchi</td>
                     <td>Expaired</td>
                     <td>Jun/2013 to Jun/2015</td>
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
