<%-- <%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ManageOnlineHotelBooking" CodeFile="ManageOnlineHotelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %> --%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ExtendHotelBooking" CodeFile="ExtendHotelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Room Booking"    
    </script>
    <style type="text/css">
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
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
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
    <div class="addTable table-responsive" id="divBookingDetails" runat="server">
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td>
                    Hotel Name
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5">
                    </asp:DropDownList>
                    <asp:HiddenField ID="hdnBookingID" runat="server" />
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td>
                    Customer Name
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtCustomerNm" runat="server" CssClass="form-control"></asp:TextBox>
                    <span class="requireed">*</span> <span class="requireed">*</span><cc1:FilteredTextBoxExtender
                        ID="FilteredTextBoxExtender6" runat="server" Enabled="True" FilterType="Custom,LowercaseLetters,UppercaseLetters"
                        TargetControlID="txtCustomerNm" ValidChars=" ">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td width="70">
                </td>
                <td rowspan="2">
                    Address
                </td>
                <td rowspan="2">
                    :
                </td>
                <td colspan="2" rowspan="2">
                    <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                        Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed">*</span>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    Mob No
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtMobNo" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                        FilterType="Custom, Numbers" TargetControlID="txtMobNo" ValidChars="-">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td>
                    Email Id
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtEmailId" runat="server" CssClass="form-control"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtMobNo"
                        ValidChars=".@">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td>
                </td>
                <td>
                    Identity Type
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:DropDownList ID="ddlIdentityType" runat="server" CssClass="form-control" TabIndex="5">
                       <%-- <asp:ListItem Value="0">-Select-</asp:ListItem>
                        <asp:ListItem Value="1">Pan Card</asp:ListItem>
                        <asp:ListItem Value="2">Adhar Card</asp:ListItem>
                        <asp:ListItem Value="3">Driving License</asp:ListItem>--%>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td>
                    Identity No.
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtIdentiFicationNo" runat="server" CssClass="form-control"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtIdentiFicationNo" ValidChars="-/\ ">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td>
                </td>
                <td>
                    <%-- Identity Upload--%>
                    Nationallity
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <%--<asp:FileUpload ID="FluIdentityUpld" runat="server" CssClass="form-control" onChange="return checkForFileType1(this);" />--%>
                    <asp:DropDownList ID="ddlNationality" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Indian"></asp:ListItem>
                        <asp:ListItem Value="2" Text="Others"></asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <%--<tr>
                <td>
                    Nationallity
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                  
                </td>
                <td>
                </td>
            </tr>--%>
            <tr>
                <td>
                    Check In Date/Time
                </td>
                <td>
                    :
                </td>
                <td width="150">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtChkInDt" runat="server"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td width="140">
                    <div class="input-group timepicker">
                        <asp:TextBox ID="txtCheckinTime" runat="server" class="form-control input-small timepicker1"></asp:TextBox>
                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td>
                    Check Out Date/Time
                </td>
                <td>
                    :
                </td>
                <td width="150">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtChkOutDt" runat="server"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td width="140">
                    <%--                    <div class="input-group timepicker">
                        <input type="text" class="form-control input-small timepicker1" />
                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                    </div>--%>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <%-- <tr>
                <td>
                </td>
                <td>
                    <asp:Button ID="btnCheckAvialability" CssClass="btn btn-success btn-sm" runat="server"
                        Text="Check Availability" TabIndex="16" OnClick="btnCheckAvialability_Click" />
                </td>
                <td colspan="7">
                    <p>
                        Check Availability of Room Type</p>
                </td>
            </tr>--%>
        </table>
        <h4 class="sml_hdng">
            Booking Information</h4>
        <div id="viewTable">
            <asp:GridView ID="grdBookingDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                HeaderStyle-CssClass="GVHeader">
                <RowStyle CssClass="gridrow" />
                <Columns>
                    <asp:TemplateField HeaderText="Sl.#">
                        <ItemTemplate>
                            <span>
                                <%#Container.DataItemIndex + 1%>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Status" DataField="Remarks"></asp:BoundField>
                    <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                    <asp:BoundField HeaderText="Adult" DataField="NoOfAdult"></asp:BoundField>
                    <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>
                    <asp:BoundField HeaderText="Extra Person Allowed" DataField="AllowedExtraPerson">
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Room No.">
                        <ItemTemplate>
                            <asp:RadioButtonList ID="rbnRooms" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                RepeatColumns="5">
                            </asp:RadioButtonList>
                            <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                            <asp:HiddenField ID="hdnRoomBookingID" runat="server" Value='<%# Eval("RoomBookingID") %>' />
                            <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("RoomType") %>' />
                            <asp:HiddenField ID="hdnAdult" runat="server" Value='<%# Eval("NoOfAdult") %>' />
                            <asp:HiddenField ID="hdnchild" runat="server" Value='<%# Eval("NoOfChild") %>' />
                            <asp:HiddenField ID="hdnChildAge1" runat="server" Value='<%# Eval("ChildAge1") %>' />
                            <asp:HiddenField ID="hdnChildAge2" runat="server" Value='<%# Eval("ChildAge2") %>' />
                            <asp:HiddenField ID="hdnExtraPersonAllowed" runat="server" Value='<%# Eval("ExtraPersonAllowed") %>' />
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
        <h4 class="sml_hdng">
            Extend Hotel Staying Information</h4>
        <div class="well well-sm custom_color">
            <div class="table-responsive">
                <table border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td>
                            Extend Staying From
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtExtendDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </td>
                        <td>
                            <asp:Button ID="btnCheckAvialability" CssClass="btn btn-success btn-sm" runat="server"
                                Text="Check Availability" TabIndex="16" OnClick="btnCheckAvialability_Click"
                                OnClientClick="return validateExtendBooking();" />
                            <asp:Label ID="lblAvailablity" runat="server" Visible="false"></asp:Label>
                        </td>
                    </tr>
                </table>
                <%--<div id="viewTable1">
                    <asp:GridView ID="grdExtendBookingDetails" runat="server" AutoGenerateColumns="False"
                        CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                        class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                        OnRowDataBound="grdExtendBookingDetails_RowDataBound">
                        <RowStyle CssClass="gridrow" />
                        <Columns>
                            <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                </ItemTemplate>
                                <ItemStyle Width="25px" />
                                <HeaderStyle Width="25px" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                            <asp:BoundField HeaderText="Adult" DataField="NoOfAdult"></asp:BoundField>
                            <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>
                            <asp:BoundField HeaderText="Extra Person Allowed" DataField="AllowedExtraPerson">
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Available Room(s)">
                                <ItemTemplate>
                                    <asp:RadioButtonList ID="rbnRooms" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                        RepeatColumns="5">
                                    </asp:RadioButtonList>
                                    <asp:HiddenField ID="hdnRoomBookingID" runat="server" Value='<%# Eval("RoomBookingID") %>' />
                                    <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("RoomType") %>' />
                                    <asp:HiddenField ID="hdnAdult" runat="server" Value='<%# Eval("NoOfAdult") %>' />
                                    <asp:HiddenField ID="hdnchild" runat="server" Value='<%# Eval("NoOfChild") %>' />
                                    <asp:HiddenField ID="hdnChildAge1" runat="server" Value='<%# Eval("ChildAge1") %>' />
                                    <asp:HiddenField ID="hdnChildAge2" runat="server" Value='<%# Eval("ChildAge2") %>' />
                                    <asp:HiddenField ID="hdnExtraPersonAllowed" runat="server" Value='<%# Eval("ExtraPersonAllowed") %>' />
                                    <asp:HiddenField ID="hdnExtraPersonRate" runat="server" Value='<%# Eval("ExtraPersonRate") %>' />
                                    <asp:HiddenField ID="hdnPricePerDay" runat="server" Value='<%# Eval("PricePerDay") %>' />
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
                </div>--%>
            </div>
        </div>
        <table align="center">
            <tr>
                <td align="center">
                    <asp:HiddenField ID="hdnCheckInDate" runat="server" />
                    <asp:HiddenField ID="hdnExtend" runat="server" Value="0" />
                    <asp:HiddenField ID="hdnReferenceNo" runat="server" />
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Extend Booking"
                        TabIndex="16" OnClick="btnSubmit_Click" OnClientClick="return validate();" Visible="false" />
                </td>
            </tr>
        </table>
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
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 400, 'Span2');
        }
        Sys.Application.add_load(function () {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            //            $('.timepicker1').timepicker();
            CheckUncheckGrid();
        });


        function validateExtendBooking() {
            debugger;
            if (!BlankTextBox('mainContent_txtExtendDate', 'Extend Hotel Staying Upto')) {
                return false;
            };
            if (!CompareTwoDateGreater('mainContent_txtChkOutDt', 'mainContent_txtExtendDate', 'Check Out Date', 'Extend Staying From')) {
                return false;
            };

        }
        function validate() {
           
            if (!confirm('Are you sure you want to Extend Hotel Booking?')) {
                return false;
            }
            else {
                return true;
            }
        }       
    </script>
</asp:Content>
