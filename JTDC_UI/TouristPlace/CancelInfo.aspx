<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_CancelInfo, App_Web_cancelinfo.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Cancel Package";
        printMe = true;
        backMe = true;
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
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <h4 class="heading-text">
                Cancellation Policy</h4>
            <%--<h4 class="pab-amnt">--%>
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
            <%-- </h4>--%>
            <%--<h4 class="pab-amnt">--%>
            <%-- </h4>--%>
            <%--<h4 class="pab-amnt">--%>
            <%-- </h4>--%>
            <%--<h4 class="pab-amnt">--%>
            <h4 class="heading-text">
                Primary Guest Details</h4>
            <div class="row">
                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                    <table class="table table-striped table-bordered table-hover table-responsive">
                        <tbody>
                            <tr>
                                <td width="120px">
                                    Guest Name
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="lblCustNm" runat="server"></asp:Label>
                                </td>
                                <td width="120px">
                                    Address&nbsp;&nbsp;
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="lblAddr" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="120px">
                                    Mobile No
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="lblMob" runat="server"></asp:Label>
                                </td>
                                <td width="120px">
                                    Email
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="lblEmail" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
            <h4 class="heading-text">
                Booking Information</h4>
            <div class="row">
                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                    <table class="table table-striped table-bordered table-hover table-responsive">
                        <tbody>
                            <tr>
                                <td width="120px">
                                    Package Name
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="lblPakgNm" runat="server"></asp:Label>
                                </td>
                                <td width="130px">
                                    Booking Ref No.&nbsp;&nbsp;
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <%--<asp:Label ID="lblvalidity" runat="server"></asp:Label>--%>
                                    <asp:Label ID="lblbookref" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="120px">
                                    Booking Date
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="lblBookingdt" runat="server"></asp:Label>
                                </td>
                                <td width="120px">
                                    Booked Date
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="lblBookeddt" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="120px">
                                    Billing Date
                                </td>
                                <td width="8px">
                                    :
                                </td>
                                <td>
                                    <asp:Label ID="lblBillingDate" runat="server"></asp:Label>
                                </td>
                                <td width="120px">
                                    &nbsp;
                                </td>
                                <td width="8px">
                                    &nbsp;
                                </td>
                                <td>
                                    &nbsp;
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                    <table class="table table-striped table-bordered table-hover table-responsive">
                        <tbody>
                            <tr>
                                <td width="140px">
                                    <%-- </h4>--%>Booking Amount
                                    <%--  ========================================= End Booking Information    =================================================================--%>&nbsp;<i
                                        class="ace-icon fa fa-inr icon-only bigger-110"></i>
                                </td>
                                <td>
                                    <asp:Label ID="lblAmount" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="140px">
                                    <%--<h4 class="pab-amnt">--%>
                                    Tax Amount <i class="ace-icon fa fa-inr icon-only bigger-110"></i>
                                    <%-- </h4>--%>
                                </td>
                                <td>
                                    <asp:Label ID="lblTaxAmount" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="200px">
                                    <%--<h4 class="pab-amnt">--%>
                                    Cancellation Charges <i class="ace-icon fa fa-inr icon-only bigger-110"></i>
                                    <%-- </h4>--%>
                                </td>
                                <td>
                                    <asp:Label ID="lblCancellAmount" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="140px">
                                    <%--<h4 class="pab-amnt">--%>
                                    Total Refund Amount <i class="ace-icon fa fa-inr icon-only bigger-110"></i>
                                    <%-- </h4>--%>
                                </td>
                                <td>
                                    <asp:Label ID="lblTotalAmount" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="140px">
                                    Cancel Remark
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCanclRemrk" runat="server" CssClass="form-control" TextMode="MultiLine"
                                        MaxLength="500" Width="30%"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span1" style="color: Red; float: left;">Maximum 500 characters are allowed.</span></div>
                                    <asp:HiddenField ID="hdnRemainCharPartl" runat="server" />
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div class="row" align="center">
                    <asp:Button ID="btnCancel" CssClass="btn btn-success" runat="server" Text="Cancel"
                        OnClick="btnCancel_Click" />
                    <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnUser" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnStax" runat="server" Value="0.00" />
                    <asp:HiddenField ID="hdnLtax" runat="server" Value="0.00" />
                    <asp:HiddenField ID="hdnBookingRefno" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnUserMailId" runat="server" Value="" />
                    <asp:HiddenField ID="hdnMob" runat="server" Value="0" />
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
    <%--  ========================================= End Booking Information    =================================================================--%>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#mainContent_txtCanclRemrk").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtCanclRemrk'), 500, 'Span1');
        }

        Sys.Application.add_load(function () {
            loadNavigation('TourpackageCancel', 'glOther', 'Tourpackage cancel', '', '');
            $('#mainContent_btnCancel').click(function () {

                if (!BlankTextBox('mainContent_txtCanclRemrk', 'Remarks')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtCanclRemrk')) {
                    return false;
                };
                if (!confirm('Are you sure you want to Cancel the booking?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        });



     
   

    </script>
</asp:Content>
