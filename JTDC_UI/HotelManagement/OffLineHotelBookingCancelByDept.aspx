<%--#region Page Info
//**********************************************************************************************
// File Name             : OffLineHotelBookingCancelByDept.aspx.cs
// Description           :  Off Line HotelBooking Cancel By Dept
// Created by            : Subhashree Chinaray
// Created on            : 14-Nov-2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
// Procedures Used       :  USP_HM_Offline_CANCELBYDEPT
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="HotelManagement_OffLineHotelBookingCancelByDept" CodeFile="OffLineHotelBookingCancelByDept.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Display Off Line HotelBooking" 
    </script>
    <style type="text/css">
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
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
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Hotel Name</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5">
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-lg-2 col-sm-2">
                            Check In Date</label>
                        <div class="col-md-3 col-sm-4">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtChkIn" runat="server" CssClass="form-control date-picker" AutoPostBack="true"
                                    data-date-format="dd-M-yyyy" OnTextChanged="txtChkIn_TextChanged"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                OnClick="btnShow_Click" OnClientClick="return validate();" />
                        </div>
                    </div>
                </div>
            </div>
            <div style="float: right" id="divPagingShow" runat="server">
                <span class="text-muted">
                    <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                    -
                    <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                    of
                    <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
                    <asp:DropDownList ID="ddlsize" runat="server" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged"
                        AutoPostBack="true">
                        <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                        <asp:ListItem Value="20">20</asp:ListItem>
                        <asp:ListItem Value="50">50</asp:ListItem>
                        <asp:ListItem Value="100">100</asp:ListItem>
                        <asp:ListItem Value="500">500</asp:ListItem>
                    </asp:DropDownList>
                </span>
                <asp:HiddenField ID="hdnTotalCount" runat="server" />
            </div>
            <div id="viewTable">
                <div id="divReport" runat="server">
                    <asp:GridView ID="grdConsolidated" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        DataKeyNames="BookingID" HeaderStyle-CssClass="GVHeader">
                        <Columns>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                </ItemTemplate>
                                <FooterStyle CssClass="noPrint" />
                                <HeaderStyle Width="35px" />
                                <ItemStyle Width="35px" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Sl#" DataField="SlNo"></asp:BoundField>
                            <asp:TemplateField HeaderText="Hotel Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblEHotelName" runat="server" Text='<%#Eval("PropertyName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Customer Name" DataField="CustomerName"></asp:BoundField>
                            <asp:TemplateField HeaderText="Date and Time of Booking">
                                <ItemTemplate>
                                    <asp:Label ID="lblEDate" runat="server" Text='<%#Eval("BillDate") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total No. of Room Booked">
                                <ItemTemplate>
                                    <asp:Label ID="lblETotalRomBkd" runat="server" Text='<%#Eval("TotalNoOfRoom") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Checkin Date" DataField="CheckinDate"></asp:BoundField>
                            <asp:BoundField HeaderText="Checkout Date" DataField="CheckOutDate"></asp:BoundField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Booking Refrerence No.</HeaderTemplate>
                                <ItemTemplate>
                                    <a href="#" class="viewDetail" data-bookingid='<%#String.Format("{0}",Eval("BookingID"))%>'>
                                        <%#String.Format("{0}", Eval("BookingRefNo"))%></a>
                                </ItemTemplate>
                                <HeaderStyle Width="150px" />
                                <ItemStyle Width="150px" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Booking Source" DataField="PaymentMode"></asp:BoundField>
                            <asp:TemplateField HeaderText="Booked By">
                                <ItemTemplate>
                                    <asp:Label ID="lblExtraPersonName" runat="server" Text='<%#Eval("ExtraPersonName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total Amount">
                                <ItemTemplate>
                                    <asp:Label ID="lblTotalAmount" runat="server" Text='<%#Eval("TotalAmount") %>'></asp:Label>
                                </ItemTemplate>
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
            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
            </div>
            <div class="clearfix">
                    </div>
                    <br />

            <div class="addTable form-horizontal" id="divContent" runat="server">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        SMS Content</label>
                    <div class="col-lg-3 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtSMSCont" CssClass="form-control" TextMode="MultiLine" runat="server" TabIndex="1"
                            MaxLength="160"></asp:TextBox>
                        <div class="chrtr_lmt">
                            <span id="Span1" style="color: Red; float: left;">Maximum 160 characters are allowed.</span></div>
                        <span class="requireed">*</span>
                    </div>
                    <label class=" col-sm-2 control-label col-sm-offset-1 no-padding-right" for="Mobile">
                        Email Content</label>
                    <div class="col-lg-3 col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtEmailCont" TextMode="MultiLine" runat="server" TabIndex="2"
                            MaxLength="500"></asp:TextBox>
                        <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: left;">Maximum 500 characters are allowed.</span></div>
                        <span class="requireed">*</span>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
            </div>
            <br />
            <asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel" ID="btncancel"
                OnClick="btncancel_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
        });
        Sys.Application.add_load(function () {
            $('.date-picker').datepicker({

                autoclose: true,
                todayHighlight: true
            });
            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });

            $("#mainContent_btncancel").click(function (e) {

                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Cancel');
                    e.preventDefault();
                    return;
                }

                if (!BlankTextBox('mainContent_txtSMSCont', 'SMS Content')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtSMSCont')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtEmailCont', 'Email Content')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtEmailCont')) {
                    return false;
                };

                if (!confirm('Are you sure you want to Cancel?')) {
                    return false;
                }
                else {
                    return true;
                }
            });

        });
        function validate() {
            if (!ValidateDropdown('mainContent_ddlHotelName', 'Hotel Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkIn', 'Check In Date')) {
                return false;
            };
            if (!CheckLessDate('mainContent_txtChkIn', 'Check In Date')) {
                return false;
            };

        }
        function pageLoad() {

            ///////// --------------------------------------- SMS Content ---------------------------------------
            $("#mainContent_txtSMSCont").bind('input propertychange', function () {
                chkMaxLength(this, 160, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtSMSCont'), 160, 'Span1');

            ///////// --------------------------------------- Email Content ---------------------------------------
            $("#mainContent_txtEmailCont").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtEmailCont'), 500, 'Span2');


            var location_detl_hdr = 'View Hotel Booking Details';
            var location_detl_body_cnt = 'HotelBookingDetails.aspx';
            var frm_hit = 350;
            var location_detl_ftr = '<button type="button" class="btn btn-default" data-dismiss="modal">Ok</button>';
            $('.viewDetail').click(function () {
                var thisId = $(this).attr('data-bookingid');
                openPageModal(location_detl_hdr, location_detl_body_cnt + "?BID=" + thisId, location_detl_ftr, frm_hit);
            });
        }
      

      
    </script>
</asp:Content>
