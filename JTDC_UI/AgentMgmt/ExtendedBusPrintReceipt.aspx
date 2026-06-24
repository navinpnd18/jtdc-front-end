<%--#region Page Info
//**********************************************************************************************
// File Name             : ExtendedBusPrintReceipt.aspx
// Description           : This page is for Extended Message Bus booking
// Created by            : Subhashree Chinaray
// Created on            :  01/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_ExtendedBusPrintReceipt" CodeFile="ExtendedBusPrintReceipt.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = " ";
    printMe = true;
    backMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">

<div class="row">
    <div class="col-sm-8 col-sm-offset-2">
    <div class="bg-info text-center pd-15" >
 <p>Thank you for your booking.<br />
 Your Extended booking is CONFIRMED with Acknowledgement 
    <asp:Label ID="lblAck" runat="server" Text=" " Font-Bold="true"></asp:Label> and is subject to the booking terms and conditions.</p>
 </div>
    </div>
    <div class="col-sm-2"><a href="javascript:PrintConfmPage();void(0)" id="print-link" title="Click aere to take Print" class="btn btn-lg btn-primary print-link">Print <i class="fa fa-print"></i></a></div>
          <div class="clearfix"></div>
 </div>
 <div id="print-confirmed">
 <h3 class="heading-text">User Details</h3>
 <div class="bg-white addTable table-responsive">
 <div class="bg-white">
            <table class="table table-striped table-bordered table-hover table-responsive">
              <tr>
                <td width="25%"> Name</td>
                <td width="25%"> <asp:Label ID="lblVisitorNm" runat="server" Text=" "></asp:Label> </td>
                <td width="25%"> Mobile </td>
                <td> <asp:Label ID="lblMobile" runat="server" Text=" "></asp:Label> </td>
                </tr>
                <tr>
                <td>Address</td>
                <td> <asp:Label ID="lblAddress" runat="server" Text=" "></asp:Label> </td>
                 <td>Email-Id</td>
                <td><asp:Label ID="lblEmail" runat="server" Text=" "></asp:Label></td>
              </tr>
            </table>
          </div>

          <h3 class="heading-text">Booking Details</h3>
          <div class="bg-white">
          <table class="table table-striped table-bordered table-hover table-responsive">
            <tr>
                <td width="25%">Location From</td>
                <td width="25%"><asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label></td>
                <td width="25%">Location To</td>
                <td><asp:Label ID="lblTo" runat="server" Text=" "></asp:Label> </td>
            </tr>
            <tr>
                <td>Bus Name </td>
                <td><asp:Label ID="lblBusNm" runat="server" Text=" "></asp:Label>      </td>
                <td>Date Of Journey </td>
                <td><asp:Label ID="lblDateJourny" runat="server" Text=" "></asp:Label> </td>
            </tr>
             <tr>
                <td>Departure Time </td>
                <td><asp:Label ID="txtDeparture" runat="server" Text=" "></asp:Label>  </td>
                <td>Arrival Time </td>
                <td><asp:Label ID="txtArrival" runat="server" Text=" "></asp:Label>    </td>
            </tr>
             <tr>
                <td>Seat Nos </td>
                <td><asp:Label ID="lblNoOfPerson" runat="server" Text=" "></asp:Label> </td>
                <td>Invoice No. </td>
                <td><asp:Label ID="lblInvoice" runat="server" Text=" "></asp:Label>    </td>
            </tr>
             <tr>
                <td>Payable Amount  </td>
                <td><asp:Label ID="lblFare" runat="server" Text=" "></asp:Label> </td>
                <td>Ticket No. </td>
                <td><asp:Label ID="lblTkt" runat="server" Text=" "></asp:Label> </td>
            </tr>
          </table>
          </div>
          <h3 class="heading-text">Passenger Details</h3>
          <div class="bg-white">
          <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                                        HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="BookingId">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Title" DataField="Title" />
                                            <asp:BoundField HeaderText="Name" DataField="Name" />
                                            <asp:BoundField HeaderText="Age" DataField="Age" />
                                        </Columns>
                                    </asp:GridView>
                                    <asp:HiddenField ID="hdnOldTicketNo" runat="server" />
          </div>

</div>

                    
 </div>


        
<script type="text/javascript" language="javascript">
    $('document').ready(function () {
        loadNavigation('BusBook', 'glOther', 'Bus Booking', '', '');
        // Right-click disable
        $(document).bind("contextmenu", function (e) {
            e.preventDefault();
        });
        //Disable key press F12
        $(document).keydown(function (e) {
            if (e.which === 123) {
                return false;
            }
        });
        window.history.forward();
        printHeader = "Confirmation Receipt for Bus Booking"
    });


    $('.date-picker').datepicker({
        autoclose: true,
        todayHighlight: true
    });

</script>
</asp:Content>

