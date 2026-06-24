<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="reportOnCatagoryWiseTax.aspx.cs" Inherits="JTDC_UI.Taxes_Revenue.reportOnCatagoryWiseTax" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     MasterTitle = "Catagory Tax Details ";
     printMe = true;
     backMe = true;  
        </script>
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   
     <div class="clearfix"></div>
   <%--  <div class="srvc_hdr_nav pull-right">
			
			<a href="report.aspx" class="btn btn-info btn-sm">Report</a>
            
			</div>--%>
             <div class="form-horizontal">

    <div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td width="20%">
                    From date</td>
                <td align="center" width="10">
                    :</td>
                <td width="20%">
                  <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
              
                </td>
                <td width="20%">
                    To date</td>
                <td width="1%">
                    :</td>
                <td width="20%">
                    <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox3" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td width="20%">
                Catagory Taxes </td>
                <td align="center" width="10">
                    :</td>
                <td width="20%">
                 
                <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control" >
                     <asp:ListItem>--Select--</asp:ListItem>
                    <asp:ListItem Selected="True">Luxury</asp:ListItem>
                    <asp:ListItem>Vat</asp:ListItem>
                    <asp:ListItem>Service</asp:ListItem>
                </asp:DropDownList>
              
                </td>
                <td width="20%">
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
                <td width="1%">
                    &nbsp;</td>
                <td width="20%">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </div>
    </div>
      <div id="viewTable">
        <h4 id="H1" class="modal-title">
            &nbsp;Luxury Tax</h4>

              <table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Amount</th>
                    <th>Tax (In %)</th>
                    <th>Effective From</th>
                    <th>Effective To</th>
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>0-1000</td>
                    <td>Nill</td>
                    <td>02-11-2015</td>
            <td>
                09-11-2015</td>
                  </tr>
                    <tr>
                    <td>2</td>
                    <td>1001-3000</td>
                    <td>6%</td>
                    <td>20-12-2015</td>
            <td>
                25-12-2015</td>
                  </tr>
                    <tr>
                    <td>3</td>
                    <td>3001-5000</td>
                    <td>9%</td>
                    <td>20-12-2015</td>
            <td>
                25-12-2015</td>
                  </tr>
                    <tr>
                    <td>4</td>
                    <td>5000-Above</td>
                    <td>12%</td>
                    <td>20-12-2015</td>
            <td>
                25-12-2015</td>
                  </tr>
                </tbody>
              </table>
      


                  </div>
</asp:Content>
