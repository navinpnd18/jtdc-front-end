<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="updateConfigTaxPercentage, App_Web_updateconfigtaxvalue.aspx.ca1c2a65" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "View Configuration Tax Value";
   
     printMe = true;
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

   <%-- <div class="srvc_hdr_nav pull-right">
                <a class="btn btn-info btn-sm active" href="#" 
                    style="margin-right: 1px;">Configure Tax</a>
                <a class="btn btn-info btn-sm " href="entryConfigTaxValue.aspx" 
                    style="margin-right: 1px;">Configure Tax Value</a>
                 
                    </div>
                     <div class="clearfix"></div>
<div class="top_tab_container">
 <a href="entryConfigTaxValue.aspx" class="btn btn-info" >Add
        </a>&nbsp;<a class="btn btn-info active" href="#">View</a>
      
    </div>
     <div id="loadComponents"></div>
            <div class="hr hrLine"> </div>
    <br />
    <br />--%>
    <div class="addTable table-responsive">
        <table border="0" cellpadding="0" cellspacing="0" >
            <tr>
                <td width="25%">
                Select Revenue Head</td>
                <td width="1%">
                    :</td>
                <td width="20%">
                 <asp:DropDownList ID="DropDownList1" runat="server"  CssClass="form-control" >
                <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Tour Package</asp:ListItem>
                <asp:ListItem>Hotel</asp:ListItem>
                <asp:ListItem>Restaurant</asp:ListItem>
                <asp:ListItem>Outsource Properties</asp:ListItem>
                <asp:ListItem>Rope way</asp:ListItem>
                <asp:ListItem>Sound and light</asp:ListItem>
                <asp:ListItem>Booking Cancellation</asp:ListItem>
                 <asp:ListItem>Miscellaneous</asp:ListItem>

                </asp:DropDownList>
                </td>
                   
                    <td>
                          <asp:Button ID="Button5" runat="server" cssClass="btn btn-success btn-sm" 
                              Text="Show" />
                </td>
            </tr>
            </table>
    </div>

    <div class="text-right">
       
        <a href="#">All</a> Results 1 - 7 Of 7</div>
    <br />
      <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
                <tr>
            <th width="5%" rowspan="2" valign="top">
                Sl #</th>
            <th rowspan="2" valign="top">
                Tax 
                Type</th>
            <th colspan="2">
                Range</th>
            <th class="noPrint" rowspan="2" valign="top">
                Tax(in %)</th>
            <th class="noPrint" rowspan="2" valign="top">
                Effective From</th>
            <th class="noPrint" rowspan="2" valign="top">
                          Effective 
                          Upto</th>
            <th class="noPrint" rowspan="2" width="10%">
                Edit</th>
            <th rowspan="2" width="10%">
                Delete</th>
                </tr>
                <tr>
            <th>
                From</th>
            <th>
                To</th>
                </tr>
                <tr>
            <td width="5%">
                1</td>
            <td rowspan="4" valign="middle">
                Luxury</td>
            <td>
                0</td>
            <td>
                1000</td>
            <td >
                    Nill</td>
            <td >
                    03/12/2015</td>
            <td >
                    06/12/2015</td>
            <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                </td>

            <td>
    <input class="btn btn-danger btn-sm" name="ctl02" type="submit" 
        value="Delete" /></td>
                </tr>
                <tr>
            <td width="5%">
                2</td>
            <td>
                1001</td>
            <td>
                3000</td>
            <td >
                    6%</td>
            <td >
                    03/12/2015</td>
            <td >
                    06/12/2015</td>
            <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
            <td>
                <input class="btn btn-danger btn-sm" name="ctl5" type="submit" value="Delete" /></td>
                </tr>
                <tr>
            <td width="5%">
                3</td>
            <td>
                3001</td>
            <td>
                5000</td>
            <td >
                    9%</td>
            <td >
                    03/12/2015</td>
            <td >
                    06/12/2015</td>
            <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
            <td>
                <input class="btn btn-danger btn-sm" name="ctl6" type="submit" value="Delete" /></td>
                </tr>
                <tr>
            <td width="5%">
                4</td>
            <td>
                5000</td>
            <td>
                Above</td>
            <td >
                    12%</td>
            <td >
                    03/12/2015</td>
            <td >
                    06/12/2015</td>
            <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
            <td>
                <input class="btn btn-danger btn-sm" name="ctl7" type="submit" value="Delete" /></td>
                </tr>
                <tr>
            <td width="5%">
                5</td>
            <td rowspan="2" valign="middle">
                Sevice </td>
            <td>
                0</td>
            <td>
                1000</td>
            <td >
                    Nill</td>
            <td >
                    03/12/2015</td>
            <td >
                    06/12/2015</td>
            <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
                <td>
                    <input class="btn btn-danger btn-sm" name="ctl8" type="submit" value="Delete" /></td>
                </tr>
                <tr>
            <td width="5%">
                6</td>
            <td>
                1001</td>
            <td>
                Above</td>
            <td >
                    8.4%</td>
            <td >
                    03/12/2015</td>
            <td >
                    06/12/2015</td>
            <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a></td>
                <td>
                    <input class="btn btn-danger btn-sm" name="ctl9" type="submit" value="Delete" /></td>
                </tr>
                <tr>
            <td width="5%">
                2</td>
            <td valign="middle">
                Vat</td>
            <td>
                1001</td>
            <td>
                Above</td>
            <td >
                    14%</td>
            <td >
                    03/12/2015</td>
            <td >
                    09/12/2015</td>
            <td class="noPrint">
                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">
                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                </td>
                <td>
    <input class="btn btn-danger btn-sm" name="ctl4" type="submit" 
        value="Delete" /></td>
                </tr>
                </table>
                </div>

    &nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>






    </div>
</asp:Content>
