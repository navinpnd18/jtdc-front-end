<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="VwVclRtCnfigMnthRntl, App_Web_vwvclrtcnfigmnthrntl.aspx.77f6ee84" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

 <script type="text/javascript" language="javascript">

     MasterTitle = "View Monthly Rental";
     printMe = true;
     backMe = true;
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 
       

            <div class="searchTable">
              <table border="0" cellspacing="0" cellpadding="0">
                <tbody><tr>
                  <td>Category</td>
                  <td width="10" align="center">:</td>
                  <td width="200">
                      <asp:DropDownList ID="ddlVecle" runat="server" CssClass="form-control">
                        <asp:ListItem>--All--</asp:ListItem>
                        <asp:ListItem>Small Segment</asp:ListItem>
                        <asp:ListItem>Mid Segment Category 1</asp:ListItem>
                        <asp:ListItem>Mid Segment Category 2</asp:ListItem>
                        <asp:ListItem>Upper Segment</asp:ListItem>
                        <asp:ListItem>MUVs</asp:ListItem>
                        <asp:ListItem>SUVs</asp:ListItem>
                        <asp:ListItem>Bus</asp:ListItem>
                      </asp:DropDownList>
                  </td>
                 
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
                    <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>
                    <th width="50">SL #</th>
                    <th>Category</th>
                    <th>Upto 2000 km/26 days/12hr(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</th>
                     <th>Upto 2500 km/26 days/12hr(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</th>
                     <th>Extra/Km(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</th>
                      <th>Extra/hr(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</th>
                    <th width="70" class="noPrint">Edit</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <th class="noPrint"><input id="ctl00" type="checkbox"></th>
                    <td>1</td>
                    <td>Small Segment</td>
                    <td>56456.00</td>
                    <td>45345.00</td>
                    <td>45433.00</td>
                    <td>43345.00</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addVehicleDetails.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
                  </tr>
                </tbody>
                <tbody>
                  <tr>
                    <th class="noPrint"><input id="Checkbox2" type="checkbox"></th>
                    <td>2</td>
                    <td>Upper Segment</td>
                    <td>56456.00</td>
                    <td>45345.00</td>
                    <td>45433.00</td>
                    <td>43345.00</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="addVehicleDetails.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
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
