<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeBehind="reportOnAllTaxDetails.aspx.cs" Inherits="JTDC_UI.Taxes_Revenue.reportOnAllTaxDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
     <script type="text/javascript">
         MasterTitle = "Tax Details";
        
         printMe = true;
         backMe = true;  
        </script>
     <style type="text/css">
         .form-control
         {}
     </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
     <%--  <div class="srvc_hdr_nav pull-right">
			
			<a href="report.aspx" class="btn btn-info btn-sm">Report</a>
            
			</div>--%>
     <div class="clearfix"></div>

<div class="searchTable">
       
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td width="20%">
                    From date</td>
                <td align="center" width="10">
                    :</td>
                <td width="20%">
                  <div class="input-group" style="width:100%">
                        <asp:TextBox ID="TextBox6" runat="server" CssClass="form-control date-picker" 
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
                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control date-picker" 
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td width="20%">
                Revenue Heads</td>
                <td align="center" width="10">
                    :</td>
                <td width="20%">
                 
                 <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control"  >
                <asp:ListItem>--Select--</asp:ListItem>
                <asp:ListItem>Tour Package</asp:ListItem>
                <asp:ListItem Selected="True">Hotel</asp:ListItem>
                <asp:ListItem>Restaurant</asp:ListItem>
                <asp:ListItem>Outsource Properties</asp:ListItem>
                <asp:ListItem>Rope way</asp:ListItem>
                <asp:ListItem>Sound and light</asp:ListItem>
                <asp:ListItem>Booking Cancellation</asp:ListItem>
                 <asp:ListItem>Miscellaneous</asp:ListItem>

                </asp:DropDownList>
              
                </td>
                <td width="20%">
                    Catagory Taxes</td>
                <td width="1%">
                    :</td>
                <td width="20%">
                    <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control"
                        >
                        <asp:ListItem>--Select--</asp:ListItem>
                        <asp:ListItem>Luxury</asp:ListItem>
                        <asp:ListItem>Vat</asp:ListItem>
                        <asp:ListItem>Service</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>






     <div id="viewTable">
     <h4 id="H4" class="modal-title">
            &nbsp;Hotel</h4>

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
          

            <h4 id="H2" class="modal-title">
                &nbsp;Service Tax</h4>
             <div id="Div1">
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
                    <td>1001-Above</td>
                    <td>8.4%</td>
                    <td>20-12-2015</td>
            <td>
                25-12-2015</td>
                  </tr>
                </tbody>
              </table>
            </div>

              </div>


            </asp:Content>
