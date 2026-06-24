<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="reportOnCategoryWiseTaxCollected.aspx.cs" Inherits="JTDC_UI.Taxes_Revenue.reportOnCategoryWiseTaxCollected" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
    .style1
    {
        width: 100%;
    }
</style>
 <script type="text/javascript">
     MasterTitle = "Tax Collected";
  
     printMe = true;
     backMe = true;  
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
<%--  <div class="srvc_hdr_nav pull-right">
			
			<a href="report.aspx" class="btn btn-info btn-sm">Report</a>
            
			</div>--%>
     <div class="clearfix"></div>
<div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                  Catagory Taxes  </td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control" >
                   <asp:ListItem>--Select--</asp:ListItem>
                    <asp:ListItem>Luxury</asp:ListItem>
                    <asp:ListItem>Vat</asp:ListItem>
                    <asp:ListItem>Service</asp:ListItem>
                </asp:DropDownList>
              
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>



    <table class="style1">
        <tr>
            <td colspan="2">
              </td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        </table>



            <div id="viewTable">
              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Tax Name</th>
                    <th>Tax Collected(in %)</th>
                    <th>Date</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>Service Tax</td>
                    <td>12%</td>
                    <td>02-11-2015</td>
                  </tr>
                    <tr>
                    <td>2</td>
                    <td>Luxury</td>
                    <td>12.2%</td>
                    <td>20-12-2015</td>
                  </tr>
                    <tr>
                    <td>3</td>
                    <td>Vat</td>
                    <td>14%</td>
                    <td>04-11-2015</td>
                  </tr>
                </tbody>
              </table>
            </div>


</asp:Content>
