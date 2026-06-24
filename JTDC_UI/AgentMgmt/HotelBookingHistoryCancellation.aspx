<%--#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingHistoryCancellation.aspx
// Description           : This page is used to cancel hotel booking
// Created by            :  Subhashree Chinaray
// Created on            :  05/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_GET_BOOKING_HISTORY]
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_HotelBookingHistoryCancellation" CodeFile="HotelBookingHistoryCancellation.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Cancel Hotel Booking";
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
                            Cancellation Policy</h4>
                        <%--  =========================================  Cancellation Policy    =================================================================--%>
                        <div id="viewTable" class="table-responsive">
                            <asp:GridView ID="grvCancell" runat="server" class="table table-bordered table-condensed"
                                AutoGenerateColumns="false" DataKeyNames="CancellID">
                                <RowStyle CssClass="gridrow" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="BeforeDays" HeaderText="Before Days" />
                                    <asp:BoundField DataField="Deduction" HeaderText="Deduction in (%)" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                </Columns>
                            </asp:GridView>
                        </div>




                          <%--  =========================================  Hotel Information    =================================================================--%>
                        <h3 class="heading-text">
                            Hotel Information</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div>
                                                    <asp:HiddenField ID="hdnBookingID" runat="server" />
                                                    <asp:HiddenField ID="hdnUserID" runat="server" />
                                                    <asp:Literal ID="ltrlHotelName" runat="server"></asp:Literal>
                                                </div>
                                                <div>
                                                    <asp:Literal ID="ltrlAddress" runat="server"></asp:Literal>
                                                </div>
                                            </td>
                                            <td>
                                                Phone No :<asp:Literal ID="ltrlPhoneNo" runat="server"></asp:Literal>
                                            </td>
                                            <td>
                                                Email ID :
                                                <asp:Literal ID="ltrlEmail" runat="server"></asp:Literal>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                        <%--  ========================================= End Hotel Information    =================================================================--%>





                      <%--  =========================================  Booking Information    =================================================================--%>
                        <h3 class="heading-text">
                            Booking Information</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td width="120px">
                                                Check-In Date
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCheckInDate" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Check-Out Date
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCheckOutDate" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                                <div id="viewTable1" class="table-responsive">
                                    <asp:GridView ID="grdRoomDetails" runat="server" class="table table-bordered table-condensed"
                                        AutoGenerateColumns="false">
                                        <RowStyle CssClass="gridrow" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Sl#">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName" />
                                            <asp:BoundField HeaderText="No.of Room" HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Right"
                                                DataField="PageSize" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                    <tbody>
                                        <tr>
                                            <td width="140px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Booking Amount
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="140px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Tax Amount
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblTaxAmount" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="140px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Cancellation Charges
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblCancellAmount" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="140px">
                                                <%--<h4 class="pab-amnt">--%>
                                                Total Amount
                                                <%-- </h4>--%>
                                            </td>
                                            <td>
                                                <h4 class="pab-amnt">
                                                    <asp:Label ID="lblTotalAmount" runat="server" Text=""></asp:Label></h4>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="row" align="center">
                                <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" 
                                    Text="Cancel" onclick="btnCancel_Click" />
                                     <asp:HiddenField ID="hdnBookingRefno" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnVisitorMob" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnUserMailId" runat="server" Value="" />
                            </div>
                        </div>
                        <%--  ========================================= End Booking Information    =================================================================--%>




                               <%-- <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" 
                                    Text="Cancel Booking" onclick="btnCancel_Click" />--%>
                               
                                                
                         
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

     <%--  ========================================= End Booking Information    =================================================================--%>
                         <script type="text/javascript" language="javascript">
                             Sys.Application.add_load(function () {
                                 loadNavigation('VehicleCancel', 'glOther', 'Vehicle cancel', '', '');
                                 $('#mainContent_btnCancel').click(function () {
                                     if (!confirm('Are you sure you want to Cancel the booking?')) {
                                         return false;
                                     }
                                     else {
                                         return true;
                                     }
                                 });
                             });

                             window.onunload = function () {
                                 window.opener.location.reload();
                             }
                              </script>

</asp:Content>

