<%--#region Page Info
//**********************************************************************************************
// File Name             : HotelBookingHistoryExtend.aspx
// Description           : This page used to Extend Hotel booking 
// Created by            :  Subhashree Chinaray
// Created on            :  06/08/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       : USP_JTDC_HM_OFFLINE_HOTELBOOKING_VIEW,[usp_get_HotelDetails]
// ***************************************************************************************************************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentMgmt_HotelBookingHistoryExtend" CodeFile="HotelBookingHistoryExtend.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Extend Hotel Booking";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="udpupdocu" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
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
                <div class="bg-well set-height">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtCheckOutDate">
                            Extend Booking Date</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtEBookingOut" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <div class="col-sm-4">
                            <asp:LinkButton ID="lnkdetail" CssClass="success" Font-Bold="true" runat="server"
                                OnClick="lnkdetail_Click" OnClientClick="return validateAvailability();">Check Availability</asp:LinkButton></div>
                        <asp:Label ID="lblAvailablity" runat="server" Visible="false"></asp:Label>
                        <div class="clearfix">
                        </div>
                        <%--  =========================================  END  Booking and Avalibility Information    =================================================================--%>
                    </div>
                </div>
                <div class="row" align="right">
                    <asp:HiddenField ID="hdnCheckInDate" runat="server" />
                    <asp:HiddenField ID="hdnExtend" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnReferenceNo" runat="server" />
                    <asp:HiddenField ID="hdnVisitorEmail" runat="server" />
                    <asp:HiddenField ID="hdnVisitorMob" runat="server" />
                    <asp:HiddenField ID="hdnOldBookingRef" runat="server" />
                    <asp:Button ID="btnExtend" CssClass="btn btn-success" runat="server" Text="Extend Booking"
                        OnClientClick="return validateExtendBooking();" OnClick="btnExtend_Click" />
                </div>
            </div>
            <%--  ========================================= End Booking Information    =================================================================--%>
            <asp:HiddenField ID="HdnCustomerId" runat="server" Value="0" />
            <asp:HiddenField ID="hdnHtlId" runat="server" Value="0" />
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
            //            loadNavigation('HotelBook', 'glOther', 'Hotel Booking', '', '');
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        });

        function validateAvailability() {
            if (!BlankTextBox('mainContent_txtEBookingOut', 'Extend Booking Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_hdnCheckInDate', 'mainContent_txtEBookingOut', 'Check In Date', 'Extend Booking Date')) {
                return false;
            };
        }

        function validateExtendBooking() {
            if (!BlankTextBox('mainContent_txtEBookingOut', 'Extend Booking Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_hdnCheckInDate', 'mainContent_txtEBookingOut', 'Check In Date', 'Extend Booking Date')) {
                return false;
            };
            if ($('#hdnExtend').val() == '0') {
                alert('Click on check availability button first');
                return false;
            }
            if (!confirm('Are you sure you want to extend the booking?')) {
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</asp:Content>
