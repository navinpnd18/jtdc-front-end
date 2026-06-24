<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="addBookingCancellation.aspx.cs" Inherits="addBookingCancellation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Cancel Hotel Booking"    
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="addTable">
                <div class="searchTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <%-- <label class="col-lg-2 col-sm-2">
                                Cancellation Type</label>--%>
                            <div class="col-md-3 col-sm-4">
                                <%--  <span class="colon">:</span>--%>
                                <div class="input-group" style="width: 100%">
                                    <asp:RadioButtonList ID="rbnCancellationType" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="1" Selected="True">Total Cancel</asp:ListItem>
                                        <asp:ListItem Value="2">Partial Cancel</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <label class="col-lg-2 col-sm-2">
                                Reference No.</label>
                            <div class="col-md-3 col-sm-4">
                                <span class="colon">:</span>
                                <div class="input-group" style="width: 100%">
                                    <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRefNo"
                                        FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                                        ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                    OnClick="btnShow_Click" />
                                <div id="divMsg" runat="server" style="height: 20px; padding: 5px; font-weight: bold;
                                    font-size: medium; color: silver">
                                    <p>
                                        No Records Found.</p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="divMsg1" runat="server" style="height: 20px; padding: 5px; font-weight: bold;
                    font-size: medium; color: Red">
                    <p>
                        As per cancellation policy cancellation is not allowed.Please check your checkin
                        date.
                    </p>
                </div>
                <div class="table-responsive" id="divDetails" runat="server">
                    <div width="250" align="right">
                        <a href="#" data-toggle="modal" data-target="#myModal">View Cancellation Policy</a>
                    </div>
                    <div id="div1" runat="server" style="height: 50px; float: right; padding: 5px; font-size: small;
                        color: Red">
                        <p>
                            * Before cancellation view cancellation policy
                        </p>
                    </div>
                    <div class="addTable">
                        <h4>
                            Consumer Details</h4>
                        <table border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td width="150" valign="top">
                                    Hotel Name
                                </td>
                                <td width="10" align="center" valign="top">
                                    :
                                </td>
                                <td width="250" valign="top">
                                    <asp:Label ID="ltrlHotelName" runat="server"></asp:Label>
                                    <asp:HiddenField ID="hdnBookingID" Value="0" runat="server" />
                                </td>
                                <td width="10">
                                </td>
                                <td width="150" valign="top">
                                    Customer Name
                                </td>
                                <td width="10" align="center" valign="top">
                                    :
                                </td>
                                <td width="250" valign="top">
                                    <asp:Label ID="lblCustomer" runat="server"></asp:Label>
                                </td>
                                <td width="10">
                                </td>
                                <td width="150" valign="top">
                                    Customer Address
                                </td>
                                <td width="10" align="center" valign="top">
                                    :
                                </td>
                                <td width="250" valign="top">
                                    <asp:Label ID="ltrlAddress" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="150" valign="top">
                                    Mobile No.
                                </td>
                                <td width="10" align="center" valign="top">
                                    :
                                </td>
                                <td width="250" valign="top">
                                    <asp:Label ID="ltrlPhoneNo" runat="server"></asp:Label>
                                </td>
                                <td width="10">
                                </td>
                                <td width="140" valign="top">
                                    Email ID
                                </td>
                                <td width="10" align="center" valign="top">
                                    :
                                </td>
                                <td width="250" valign="top">
                                    <asp:Label ID="ltrlEmail" runat="server"></asp:Label>
                                </td>
                                <td width="10" valign="top">
                                </td>
                                <td width="240" valign="top">
                                    CheckIn & CheckOut Date
                                </td>
                                <td width="10" align="center" valign="top">
                                    :
                                </td>
                                <td width="250" valign="top">
                                    <asp:Label runat="server" ID="lblCheckInDate"></asp:Label>
                                    &
                                    <asp:Label runat="server" ID="lblCheckOutDate"></asp:Label>
                                    <asp:HiddenField ID="hdnPartialCancelStatus" runat="server" Value="0" />
                                </td>
                            </tr>
                            <%--  <tr>
                                <td>
                                    Checkin Date
                                </td>
                                <td align="center">
                                    :
                                </td>
                                <td>
                                    
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                                <td>
                                    Checkout Date
                                </td>
                                <td align="center">
                                    :
                                </td>
                                <td>
                                    
                                </td>
                            </tr>--%>
                        </table>
                        <div id="divRoomDetails" runat="server">
                            <h4>
                                Room Details</h4>
                            <div id="viewTable">
                                <asp:GridView ID="grdBookingDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdBookingDetails_RowDataBound">
                                    <RowStyle CssClass="gridrow" />
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                            ItemStyle-CssClass="noPrint">
                                            <%-- <HeaderTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" />
                                            </HeaderTemplate>--%>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" AutoPostBack="true"
                                                    OnCheckedChanged="chkSelectSingle_CheckedChanged" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="35px" />
                                            <ItemStyle Width="35px" />
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                                        <asp:BoundField HeaderText="Adult" DataField="NoOfAdult"></asp:BoundField>
                                        <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>
                                        <asp:BoundField HeaderText="Extra Person" DataField="AllowedExtraPerson"></asp:BoundField>
                                        <asp:BoundField HeaderText="Extra Person Price (in RS)" DataField="ExtraPersonRate">
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="Price Per Day (in RS)" DataField="PricePerDay"></asp:BoundField>
                                        <asp:BoundField HeaderText="Total Price (in RS)" DataField="TaxPercentage"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Room No.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                                                <asp:HiddenField ID="hdnRoomBookingID" runat="server" Value='<%# Eval("RoomBookingID") %>' />
                                                <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("RoomType") %>' />
                                                <asp:HiddenField ID="hdnAdult" runat="server" Value='<%# Eval("NoOfAdult") %>' />
                                                <asp:HiddenField ID="hdnchild" runat="server" Value='<%# Eval("NoOfChild") %>' />
                                                <asp:HiddenField ID="hdnChildAge1" runat="server" Value='<%# Eval("ChildAge1") %>' />
                                                <asp:HiddenField ID="hdnChildAge2" runat="server" Value='<%# Eval("ChildAge2") %>' />
                                                <asp:HiddenField ID="hdnExtraPersonAllowed" runat="server" Value='<%# Eval("ExtraPersonAllowed") %>' />
                                                <asp:HiddenField ID="hdnExtraPersonPrice" runat="server" Value='<%# Eval("ExtraPersonRate") %>' />
                                                <asp:HiddenField ID="hdnTotalPrice" runat="server" Value='<%# Eval("TaxPercentage") %>' />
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
                        <div id="divPaymentDetail" runat="server">
                            <h4>
                                Payment Details</h4>
                            <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                                <RowStyle CssClass="gridrow" />
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                            (in RS)
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("TaxAmount") %>'></asp:Label>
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
                        <div id="divBillDetails" runat="server">
                            <h4>
                                Bill Details</h4>
                               
                            <table border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="150" valign="top">
                                        Total Booking Amount
                                    </td>
                                    <td width="10" align="center">
                                        :
                                    </td>
                                    <td width="250" valign="top">
                                        <asp:Label ID="lblAmount" runat="server"></asp:Label>
                                    </td>
                                    <td width="40">
                                    </td>
                                    <td width="140" valign="top">
                                        Total Tax Amount
                                    </td>
                                    <td width="10" align="center">
                                        :
                                    </td>
                                    <td valign="top">
                                        <asp:Label ID="lblTaxAmount" runat="server" Text="928823443"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        Total Paid Amount
                                    </td>
                                    <td align="center" valign="top">
                                        :
                                    </td>
                                    <td valign="top">
                                        <asp:Label ID="lblAdvanceAmount" runat="server"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                    <td valign="top">
                                        Total Cancellation Charges
                                    </td>
                                    <td align="center" valign="top">
                                        :
                                    </td>
                                    <td valign="top">
                                        <asp:Label ID="lblCancellAmount" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        Total Refund Amount
                                    </td>
                                    <td align="center" valign="top">
                                        :
                                    </td>
                                    <td valign="top">
                                        <asp:Label ID="lblTotalAmount" runat="server"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                    <div id="divCancelRemarks" runat="server">
                                        <td valign="top">
                                            Cancel Remarks
                                        </td>
                                        <td align="center" valign="top">
                                            :
                                        </td>
                                        <td valign="top">
                                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"
                                                MaxLength="400"></asp:TextBox>
                                            <div class="chrtr_lmt">
                                                <span id="Span2" style="color: Red; float: right;">Maximum 300 characters are allowed.</span></div>
                                            <asp:HiddenField ID="hdnRemainChar" runat="server" />
                                            <span class="requireed">*</span>
                                        </td>
                                    </div>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Cancel Booking"
                                            OnClick="btnSubmit_Click" />
                                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                            OnClick="btnReset_Click" />
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div id="divPartial" runat="server">
                            <h4>
                                Bill Details</h4>
                                 <div style="color:Red; float:left">
                                    <asp:Label ID="Label1" runat="server" Text=" * Note:-  (A -Total Amount),    (B -Total Cancellation Charges),   (C -Total Refund Amount).  C = A - B"></asp:Label>
                              
                                 </div>
                                 <br />
                            <table border="0" cellspacing="0" cellpadding="0">
                                <tr visible="false" runat="server">
                                    <td width="150" valign="top">
                                        Total Amount
                                    </td>
                                    <td width="10" align="center" valign="top">
                                        :
                                    </td>
                                    <td width="250" valign="top">
                                        <asp:Label ID="lblPartlAmt" runat="server"></asp:Label>
                                    </td>
                                    <td width="40">
                                    </td>
                                    <td width="140" valign="top">
                                        &nbsp;
                                    </td>
                                    <td width="10" align="center" valign="top">
                                        &nbsp;
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr visible="false" runat="server">
                                    <td valign="top" width="250">
                                        Total Cancellation Charges
                                    </td>
                                    <td align="center" valign="top" width="10">
                                        :
                                    </td>
                                    <td valign="top" width="250">
                                        <asp:Label ID="lblPartlCanclCharges" runat="server"></asp:Label>
                                    </td>
                                    <td width="40">
                                        &nbsp;
                                    </td>
                                    <td valign="top" width="140">
                                        &nbsp;
                                    </td>
                                    <td align="center" valign="top" width="10">
                                        &nbsp;
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr visible="false" runat="server">
                                    <td>
                                        Total Refund Amount
                                    </td>
                                    <td align="center">
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPartlRefAmt" runat="server"></asp:Label>
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                    <td align="center" valign="top">
                                        &nbsp;
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="6" valign="top" width="650">
                                        <asp:GridView ID="GridBillDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                            class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" ShowHeader="False">
                                            <RowStyle CssClass="gridrow" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTaxType0" runat="server" Text='<%# Eval("CustomerName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                    <ControlStyle Width="65%" />
                                                    <ItemStyle Width="55%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTaxAmount0" runat="server" Text='<%# Eval("PropertyName") %>'></asp:Label>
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
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr id="trPartlCanlRmk" runat="server">
                                    <td valign="top">
                                        Cancel Remarks
                                    </td>
                                    <td align="center" valign="top">
                                        :
                                    </td>
                                    <td valign="top" colspan="5">
                                        <asp:TextBox ID="txtCanclRemrk" runat="server" CssClass="form-control" TextMode="MultiLine"
                                            MaxLength="400"></asp:TextBox>
                                        <div class="chrtr_lmt">
                                            <span id="SpanPartl" style="color: Red; float: right;">Maximum 300 characters are allowed.</span></div>
                                        <asp:HiddenField ID="hdnRemainCharPartl" runat="server" />
                                        <span class="requireed">*</span> &nbsp;
                                        <%-- <asp:CheckBox ID="CheckBox1" runat="server" 
                                                oncheckedchanged="CheckBox1_CheckedChanged" />--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:Button ID="btnPartlcancel" CssClass="btn btn-success btn-sm" runat="server"
                                            Text="Cancel Booking" OnClick="btnPartlcancel_Click" />
                                        <asp:Button ID="btnPartlReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                            OnClick="btnPartlReset_Click" />
                                        <asp:HiddenField ID="hdnTotalBookingAmount" runat="server" Value="0" />
                                        <asp:HiddenField ID="hdnHtlMgrMob" Value="0" runat="server" />
                                        <asp:HiddenField ID="hdnHtlMgrEmailId"  runat="server" />
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
                <asp:HiddenField ID="hdnBookingRef" runat="server" />
                <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span></button>
                                <h4 class="modal-title" id="myModalLabel">
                                    Cancellation Policy</h4>
                            </div>
                            <div class="modal-body">
                                <div class="addTable">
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
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                                    Close</button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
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
        function pageLoad() {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            //            $('[id$=chkSelectAll]').change(function () {

            //                if ($(this).is(':checked')) {
            //                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
            //                } else {
            //                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
            //                }
            //            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if ($('#<%=rbnCancellationType.ClientID %> input:checked').val() != 2) {
                    if (totChecked == totChk) {
                        $('[id$=chkSelectAll]').prop('checked', true);
                    } else {
                        $('[id$=chkSelectAll]').prop('checked', false);
                    }

                }
            });
            $("#mainContent_txtRemarks").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 400, 'Span2');


            $("#mainContent_txtCanclRemrk").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'SpanPartl');
            });
            chkMaxLength(document.getElementById('mainContent_txtCanclRemrk'), 400, 'SpanPartl');


        }
        Sys.Application.add_load(function () {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $("#mainContent_btnSubmit").click(function (e) {

                if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                    return false;
                };
                if (!confirm('Do you want to Cancel booking?')) {
                    return false;
                }

                else {
                    return true;
                }
            });



            $("#mainContent_btnPartlcancel").click(function (e) {

                if (!BlankTextBox('mainContent_txtCanclRemrk', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtCanclRemrk')) {
                    return false;
                };
                if (!confirm('Do you want to Partial Cancel booking?')) {
                    return false;
                }

                else {
                    return true;
                }
            });


        });  
    </script>
</asp:Content>
