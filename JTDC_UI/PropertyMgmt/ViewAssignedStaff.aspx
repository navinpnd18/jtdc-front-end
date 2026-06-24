<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="ViewAssignedStaff.aspx.cs" Inherits="JTDC_UI.HotelMng.ViewAssignedStaff" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript">
    printMe = true;    
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
		     <div class="searchTable">
            <div class="form-horizontal">
					<div class="form-group">
                        <label class="col-lg-1 col-sm-2">Property Name</label>
                        <div class="col-md-3 col-sm-4">
                          <asp:DropDownList ID="ddlPropertyType" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                             <asp:ListItem Value="1">Self Run Hotel</asp:ListItem>
                              <asp:ListItem Value="2">Out Source Hotel</asp:ListItem>
                              <asp:ListItem Value="3">Sound and Light</asp:ListItem>
                               <asp:ListItem Value="4">Rope Way</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-2">
                            <asp:Button ID="Button1" runat="server" Text="Show" CssClass="btn btn-success btn-sm" />
                        </div>
                   </div>
           </div>
            </div>
			<div class="text-right"><a href="#">All</a> Results 1 - 7 Of 7</div>
            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="3%" class="noPrint"><span title="Check All"><input id="CheckBox1" type="checkbox" name="CheckBox1"></span></th>
                    <th width="50">SL #</th>
                    <th>Property Name</th>
                    <th>Staff Name</th>
                    <th width="70" class="noPrint">Edit</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <th class="noPrint"><input id="ctl00" type="checkbox"></th>
                    <td>1</td>
                    <td>Mahavir Pvt. Ltd.</td>
                    <td>Suresh</td>
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="AssignStaff.aspx" title="Edit"> <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> </a> </td>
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
