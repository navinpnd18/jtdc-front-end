
<%--#region Page Info
//**********************************************************************************************
// File Name             : BusBookingExtend.aspx
// Description           : This page is for extend Bus booking
// Created by            : Subhashree Chinaray
// Created on            :  02/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_BusBookingExtend" CodeFile="BusBookingExtend.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Extended Bus Booking";
    printMe = true;
    backMe = true;
    </script>
    <style type="text/css">
         .form-group .input-group .input-group-addon span
        {
            line-height: 16px;
        }
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
 
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">


<asp:UpdatePanel ID="udpupdocu" runat="server" UpdateMode="Conditional">
     <ContentTemplate>
    
                      
                        <h4 class="heading-text">
                            Booking Information</h4>
                        
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td width="120px">
                                               Location From
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td width="50%">
                                                <asp:Label ID="lblFrom" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Location To&nbsp;&nbsp;
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                
                                                <asp:Label ID="lblTo" runat="server" Text=""></asp:Label>
                                                
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Bus Name
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                
                                           <asp:Label ID="lblBusName" runat="server" Text=""></asp:Label>
                                            <td width="120px">
                                                 Date Of Journey</td>
                                            <td width="8px">
                                                :</td>
                                            <td>
                                                
                                           <asp:Label ID="lblBookingDate" runat="server" Text=""></asp:Label>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Departure Time <%-- </h4>--%>
                                            </td>
                                            <td width="8px">
                                                :</td>
                                            <td>
                                                <asp:Label ID="lblDepature" runat="server" Text=""></asp:Label>
                                                <td width="120px">
                                                    Arrival Time 
                                                </td>
                                                <td width="8px">
                                                    :</td>
                                                <td>
                                                    <asp:Label ID="lblArrival" runat="server" Text=""></asp:Label>
                                                </td>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Seat Nos</td>
                                            <td width="8px">
                                                :</td>
                                            <td>
                                                <asp:Label ID="lblSeatNo" runat="server" Text=""></asp:Label>
                                                <td width="120px">
                                                    Invoice No.</td>
                                                <td width="8px">
                                                    :</td>
                                                <td>
                                                    <asp:Label ID="lblInvoice" runat="server" Text=""></asp:Label>
                                                </td>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Paid Amount</td>
                                            <td width="8px">
                                                :</td>
                                            <td>
                                                <asp:Label ID="lblPaymentAmt" runat="server" Text=""></asp:Label>
                                                <td width="120px">
                                                    Ticket No.</td>
                                                <td width="8px">
                                                    :</td>
                                                <td>
                                                    <asp:Label ID="lblTktNo" runat="server" Text=""></asp:Label>
                                                </td>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                                
                            </div>
                            <h3 class="heading-text">
                                Extended Booking Information</h3>
                            <div class="row">
                                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <tbody>
                                            <tr>
                                                <td width="120px">
                                                    Extended Booking Date
                                                </td>
                                                <td width="8px">
                                                    :
                                                </td>
                                                <td>
                                                    <div class="col-sm-3">
                                                        <div class="input-group">
                                                            <asp:TextBox ID="txtPickupDate" runat="server" CssClass="form-control date-picker"
                                                                data-date-format="dd-M-yyyy"></asp:TextBox>
                                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                                        </div>
                                                    </div>
                                                    <div id="divMsg" runat="server" class="col-sm-3" style="font-weight:bold">
                                                        <asp:Label ID="lblMsg" runat="server" Text=" "></asp:Label></div>
                                                </td>
                                                <td>
                                                <asp:Button ID="btnCheck" CssClass="btn btn-success" runat="server" 
                                    Text="Check Availabilities" onclick="btnCheck_Click"/>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <div class="row" align="center">
                               <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" 
                                    Text="Extend Booking" onclick="btnCancel_Click" />
                                <asp:HiddenField ID="hdnBookingId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnUser" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnUserId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnBusId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnSeatAvl" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnSS" runat="server" Value="0"/>
                            </div>
                        </ContentTemplate>
                            </asp:UpdatePanel>

                            <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpupdocu"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

     <script type="text/javascript" language="javascript">
         Sys.Application.add_load(function () {
             loadNavigation('BusBook', 'glOther', 'Extend Bus Booking', '', '');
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
             $('.timepicker1').timepicker();



             $("#mainContent_btnCheck").click(function (e) {
                 if (!BlankTextBox('mainContent_txtPickupDate', 'Extended Booking Date')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtPickupDate')) {
                     return false;
                 };
                 if (!CheckLessDate('mainContent_txtPickupDate', 'Extended Booking Date')) {
                     return false;
                 };
             });
             $("#mainContent_btnCancel").click(function (e) {
                 if (!BlankTextBox('mainContent_txtPickupDate', 'Extended Booking Date')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtPickupDate')) {
                     return false;
                 };
                 if (!CheckLessDate('mainContent_txtPickupDate', 'Extended Booking Date')) {
                     return false;
                 };
                 if (!confirm('Are you sure you want to Extend the booking?')) {
                     return false;
                 }
                 else {
                     return true;
                 }
             });


         });
         function pageLoad() {

             $('.date-picker').datepicker({
                 autoclose: true,
                 todayHighlight: true





             });


         }
         
     
   

    </script>
</asp:Content>

