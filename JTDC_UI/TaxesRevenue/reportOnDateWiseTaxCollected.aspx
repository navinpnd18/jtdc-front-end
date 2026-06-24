<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="reportOnDateWiseTaxCollected.aspx.cs" Inherits="JTDC_UI.Taxes_Revenue.reportOnDateWiseTaxCollected" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>
     <script type="text/javascript">
         MasterTitle = "Date Wise Tax Collected";
      
         printMe = true;
         backMe = true;  
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

         
<div class="searchTable">
      
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                Select Date </td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                    <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
              
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
             <tr>
                <td>
                    Select Tax </td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                 
                <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control">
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
                    <td>2&nbsp;</td>
                    <td>Luxury</td>
                    <td>12.2%</td>
                    <td>20-12-2015</td>
                  </tr>
                </tbody>
              </table>
            </div>
</asp:Content>
