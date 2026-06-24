
<%--#region Page Info
//**********************************************************************************************
// File Name             : VehicleBookingExtended.aspx
// Description           : This page used to Extend Vehicle booking 
// Created by            :  Subhashree Chinaray
// Created on            :  03/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : [USP_JTDC_TM_VehicleBooking]
// ***************************************************************************************************************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_VehicleBookingExtended" CodeFile="VehicleBookingExtended.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Extended Vehicle";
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
                            <h3 class="heading-text">
                            Booking Information</h3>
                        <div class="row">
                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                                <table class="table table-striped table-bordered table-hover table-responsive">
                                   
                                        <tr>
                                            <td width="170px">
                                                Location From
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblFrom" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="170px">
                                                Location To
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
                                            </td>
                                            <td width="120px">
                                                Pick up Time
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblPickUpTime" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Vehicle Category
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblCategory" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Vehicle SubCategory
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblSubCategory" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Estimated Time (Hrs)
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblEstimatedTime" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Distance (Km)
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblDistance" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="120px">
                                                Ticket No
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblTktNo" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td width="120px">
                                                Booking Date
                                            </td>
                                            <td width="8px">
                                                :
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBokingDate" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <td width="120px">
                                            Tot. Amt.
                                        </td>
                                        <td width="8px">
                                            :
                                        </td>
                                        <td>
                                             <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label>
                                        </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <h3 class="heading-text">
                                 Extended Booking Information</h3>
                         
                                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 ">
                                    <table class="table table-striped table-bordered table-hover table-responsive">
                                        <tbody>
                                            <tr>
                                                <td width="220px">
                                                    Extended Pickup Date/Time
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
                                                    <div class="col-sm-3">
                                                        <div class="input-group timepicker">
                                                            <asp:TextBox ID="txtEndTime" runat="server" class="form-control input-small timepicker1"></asp:TextBox>
                                                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                         
                            <div class="row" align="center">
                              <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" Text="Extend Booking"
                                    OnClick="btnCancel_Click" />
                                <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnUserId" runat="server" Value="0" />
                            </div>
                        </div>




                         <%--   
                            <div class="row" align="center">
                                <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" 
                                    Text="Cancel Booking" onclick="btnCancel_Click" />
                                <asp:HiddenField ID="hdnBookingId" runat="server" Value="0"/>
                                <asp:HiddenField ID="hdnUser" runat="server" Value="0"/>
                            </div>--%>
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
                                loadNavigation('VehicleBook', 'glOther', 'Vehicle Booking', '', '');

                                $('.timepicker1').timepicker();
                              

                                $("#mainContent_btnCancel").click(function (e) {
                                    if (!BlankTextBox('mainContent_txtPickupDate', 'Pickup Date')) {
                                        return false;
                                    };
                                    if (!IsSpecialCharacter1stPalce('mainContent_txtPickupDate')) {
                                        return false;
                                    };
                                    if (!CheckLessDate('mainContent_txtPickupDate', 'Pickup Date')) {
                                        return false;
                                    };
                                    if (!BlankTextBox('mainContent_txtEndTime', 'Pickup Time')) {
                                        return false;
                                    };
                                    if (!IsSpecialCharacter1stPalce('mainContent_txtEndTime')) {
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

                                $('.input-group-addon').click(function () {
                                    $(this).prev('.timepicker1').focus();
                                    $(this).focusNextInputField();
                                });
                            }

                         

    </script>







                      <%--   <script type="text/javascript" language="javascript">
                             Sys.Application.add_load(function () {
                                 loadNavigation('VehicleCancel', 'glOther', 'Vehicle cancel', '', '');
                                 $('#mainContent_btnCancel').click(function () {
                                     if (!confirm('Are you sure you want to Extend the booking?')) {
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
                              </script>--%>


</asp:Content>

