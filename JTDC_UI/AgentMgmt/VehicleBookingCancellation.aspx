<%--#region Page Info
//**********************************************************************************************
// File Name             : VehicleBookingCancellation.aspx
// Description           : This page used to cancel Bus booking 
// Created by            :  Subhashree Chinaray
// Created on            :  03/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TM_VehicleBooking]
// ***************************************************************************************************************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_VehicleBookingCancellation" CodeFile="VehicleBookingCancellation.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>



<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Cancel Vehicle";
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
                                                <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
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
                                                 Pick up Date
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                
                                           <asp:Label ID="lblPickupDate" runat="server" Text=""></asp:Label>
                                            <td width="120px">
                                                 Pick up Time</td>
                                            <td width="8px">
                                                :</td>
                                            <td>
                                                
                                           <asp:Label ID="lblPickUpTime" runat="server" Text=""></asp:Label>
                                        </tr>
                                       
                                    </tbody>
                                </table>
                                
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
                                                VAT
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
                                                Refund Amount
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
                                    Text="Cancel Booking" onclick="btnCancel_Click" />
                                <asp:HiddenField ID="hdnBookingId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnUser" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnTicketNo" runat="server" />
                                <asp:HiddenField ID="hdnEmailId" runat="server" />
                                <asp:HiddenField ID="hdnMob" runat="server" />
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

