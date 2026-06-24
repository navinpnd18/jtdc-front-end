<%--#region Page Info
//**********************************************************************************************
// File Name             : VehiclePrintReceipt.aspx
// Description           : This page used to view Extended Vehicle booking 
// Created by            :  Subhashree Chinaray
// Created on            :  03/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TM_VehicleBooking]
// ***************************************************************************************************************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_VehiclePrintReceipt" CodeFile="VehiclePrintReceipt.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Extended Vehicle";
    printMe = true;
    backMe = true;
    </script>
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
 <div class="row">
<div class="col-sm-8 col-sm-offset-2">
    <div class="bg-info text-center pd-15" >
<p>Thank you for your booking.<br />
Your booking is Extended with Acknowledgement 
    <asp:Label ID="lblAck" runat="server" Text=" " Font-Bold="true"></asp:Label> and is subject to the booking terms and conditions.
</p>
</div>
    </div>
    </div>

    <div id="print-confirmed">
     
        <div class="col-sm-7 " style="width:100%">
            <h3 class="heading-text">Visitor Details</h3>
       
           <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 ">
            <table style="font-weight:bold" class="table table-striped table-bordered table-hover table-responsive">
                <tr>
                    <td >Visitor Name</td>
                    <td >:</td>
                    <td ><asp:Label ID="lblVisitorNm" runat="server" Text=" "></asp:Label></td>
                    <td >Mobile</td>
                    <td >:</td>
                    <td><asp:Label ID="lblMobile" runat="server" Text=" "></asp:Label></td>
                </tr>
                <tr>
                    <td>Email-Id</td>
                    <td>:</td>
                    <td><asp:Label ID="lblEmail" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label></td>
                    <td>Address</td>
                    <td >:</td>
                    <td><asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label></td>
                </tr>
            </table>
           </div>
             <h3 class="heading-text">Booking Details</h3>
        
          <div class="bg-white">
          <table style="font-weight:bold" class="table table-striped  table-bordered table-responsive">
            <tr>
                    <td >Ticket No/Acknowledgement No</td>
                    <td >:</td>
                    <td ><asp:Label ID="lblTkt" runat="server" Text=" " Font-Bold="true"></asp:Label></td>
                    <td>Distance</td>
                    <td >:</td>
                    <td><asp:Label ID="lblDistance" runat="server"></asp:Label> (KM)</td>
                </tr>
                <tr>
                    <%--<td>Invoice No</td>
                    <td width="7px">:</td>
                    <td><asp:Label ID="lblInvoice" runat="server" Text=" "></asp:Label></td>--%>
                    <td >Bill date</td>
                    <td >:</td>
                    <td ><asp:Label ID="lblDate" runat="server" Text=" "></asp:Label></td>
                     <td >Duration</td>
                    <td >:</td>
                    <td><asp:Label ID="lblDuration" runat="server"></asp:Label> (Hrs)</td>
                </tr>
                <tr>
                    <td class="style1">Location From</td>
                    <td  class="style1">:</td>
                    <td class="style1"><asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label></td>
                    <td class="style1">Location To</td>
                    <td class="style1">:</td>
                    <td class="style1"><asp:Label ID="lblTo" runat="server" Text=" "></asp:Label></td>
                </tr>
                <tr>
                    <td>Pickup Date</td>
                    <td >:</td>
                    <td><asp:Label ID="lblPickUpDate" runat="server" Text=" "></asp:Label></td>
                    <td>Pickup Time</td>
                    <td >:</td>
                    <td> <asp:Label ID="lblPickUpTime" runat="server" Text=" "></asp:Label></td>
                </tr>
            </table>
          </div>
      

        <div class="col-sm-5" style="width:50%">
        <h3 class="heading-text">Payment Details</h3>

          <div class="bg-white">
            
            <table class="table table-striped  table-bordered full-table margnbot0">
                                                
                                                <tr>
                                                    <th class="adjst-wdth"> Payment Amount</th>
                                                    <th align="right" width="100px">(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</th>
                                                </tr>
                                               
                                                <tr>
                                                    <td >
                                                        Base Amount
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbltotBill" runat="server" ></asp:Label> 
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td >
                                                        Discount (<asp:Label ID="lblDixPer" runat="server" Text=" "></asp:Label> <asp:Label ID="lblDiscountIn" runat="server" Text=" "></asp:Label>)
                                                    </td>
                                                    
                                                    <td align="left">
                                                        <asp:Label ID="lblDiscount" runat="server" Text=" "></asp:Label>
                                                        <asp:HiddenField ID="hdnDiscountPer" runat="server" Value="0"/>
                                                    </td>
                                                </tr>
                                               <%-- <tr>
                                                    <td>
                                                        After Discount Amount
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblAftrDisAmt" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        Service Tax (<asp:Label ID="lblTaxPer" runat="server" Text=" "></asp:Label> % )
                                                    </td>
                                                    
                                                    <td align="right">
                                                         <asp:Label ID="lblServiceTax" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="font-weight:bold">
                                                        Tot. Payable Amount 
                                                    </td>
                                                    
                                                    <td align="right">
                                                        <asp:Label ID="lblAmt" runat="server"></asp:Label>
                                                    </td>
                                                </tr>--%>
                                                
                                            </table>
                                             <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("DESC") %>'></asp:Label>
                                    
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("ActualPrice") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle Width="100px" />
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Records Found.
                            </div>
                        </EmptyDataTemplate>
                        <HeaderStyle Font-Bold="True" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
        </div>

        
      </div>
        </div>
        </div>
        
      
        <div class="clearfix"></div>
      

       

 <div>
          <%--<asp:Button ID="btnNext" OnClick="btnNext_Click" runat="server" Text="Next &raquo;" CssClass="btn btn-success btn-sm"></asp:Button>--%>
        <asp:HiddenField ID="hdnBookingId" runat="server" Value="0"/>
            <asp:HiddenField ID="hdnUser" runat="server" Value="0"/>
            <asp:HiddenField ID="hdnAmt" runat="server" Value="0"/>
     <asp:HiddenField ID="hdnOldTicketNo" runat="server" />
        </div>

        <script type="text/javascript" language="javascript">
            $('document').ready(function () {
                loadNavigation('VehicleBooking', 'glOther', 'Vehicle Booking', '', '');
//                // Right-click disable
//                $(document).bind("contextmenu", function (e) {
//                    e.preventDefault();
//                });
                //Disable key press F12
                $(document).keydown(function (e) {
                    if (e.which === 123) {
                        return false;
                    }
                });

                window.history.forward();
                printHeader = "Confirmation Receipt for Vehicle Booking"
            });
   

</script>

</asp:Content>

