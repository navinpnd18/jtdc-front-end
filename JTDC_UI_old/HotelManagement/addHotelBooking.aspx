<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="addHotelBooking.aspx.cs" Inherits="addHotelBooking" %>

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
            <div class="addTable table-responsive">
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
                            <span class="requireed">*</span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Primary Guest Name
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
                            Primary Guest Address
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
                                FilterType="Custom, Numbers" TargetControlID="txtMobNo" ValidChars="">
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
                            <%--<span class="requireed">*</span>--%>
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
                        <td>
                            <asp:DropDownList ID="ddlIdentityType" runat="server" CssClass="form-control" TabIndex="5"
                                AutoPostBack="True" OnSelectedIndexChanged="ddlIdentityType_SelectedIndexChanged">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:TextBox ID="txtOtherIdentityType" runat="server" CssClass="form-control" Visible="false"></asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                                FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtOtherIdentityType"
                                ValidChars=" ">
                            </cc1:FilteredTextBoxExtender>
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
                            <asp:TextBox ID="txtIdentiFicationNo" runat="server" CssClass="form-control" MaxLength="25"></asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                                FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtIdentiFicationNo"
                                ValidChars="-">
                            </cc1:FilteredTextBoxExtender>
                        </td>
                        <td>
                        </td>
                        <td>
                            Identity Upload
                        </td>
                        <td>
                            :
                        </td>
                        <td colspan="2">
                            <asp:FileUpload ID="FluIdentityUpld" runat="server" CssClass="form-control" onChange="return checkForFileType1(this);" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Nationallity
                        </td>
                        <td>
                            :
                        </td>
                        <td colspan="2">
                            <asp:DropDownList ID="ddlNationality" runat="server" CssClass="form-control">
                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                <asp:ListItem Value="1">Indian</asp:ListItem>
                                <asp:ListItem Value="2">Others</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Check In Date/Time
                        </td>
                        <td>
                            :
                        </td>
                        <td width="150">
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtChkInDt" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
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
                                <asp:TextBox ID="txtChkOutDt" runat="server" CssClass="form-control date-picker-1"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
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
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Button ID="btnCheckAvialability1" CssClass="btn btn-success btn-sm" runat="server"
                                Text="Check Availability" TabIndex="16" OnClick="btnCheckAvialability_Click"
                                OnClientClick="return validateAvailability();" />
                        </td>
                        <td colspan="7">
                            <p>
                                Check Availability of Room Type</p>
                        </td>
                    </tr>
                </table>
                <h4 class="sml_hdng">
                    <asp:CheckBox ID="chkGST" runat="server" OnCheckedChanged="chkGST_CheckedChanged"
                        AutoPostBack="true" />
                    Add GST Number for this booking (optional)</h4>
                <div class="well well-sm custom_color" id="divGST" runat="server">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="100px" valign="top">
                                &nbsp;Company Name
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtReceiverName" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                                    FilterType="Custom,LowercaseLetters,UppercaseLetters" TargetControlID="txtReceiverName"
                                    ValidChars=" ,.">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td width="70">
                            </td>
                            <td valign="top" width="100">
                                Company Address
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top" width="200px" height="150px">
                                <asp:TextBox ID="txtReceAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                                    Rows="3" onkeyup="return textedit(txtReceAddress);" MaxLength="500"></asp:TextBox>
                                <div class="chrtr_lmt">
                                    <span id="SpanRecv" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                                <asp:HiddenField ID="hdnRecv" runat="server" />
                            </td>
                           
                        </tr>
                        <tr>
                         <td valign="top" width="100px">
                                State
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="5"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <%-- <asp:TextBox ID="txtRecevState" runat="server" MaxLength="50" CssClass="form-control"></asp:TextBox>--%>
                                <%--<span class="requireed">*</span>--%>
                                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                                    FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtRecevState"
                                    ValidChars=" -">
                                </cc1:FilteredTextBoxExtender>--%>
                            </td>
                            <td valign="top" width="100px">
                                State Code
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtReceivStateCode" runat="server" Enabled="false" MaxLength="6"
                                    CssClass="form-control"></asp:TextBox>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                    FilterType="Numbers" TargetControlID="txtReceivStateCode" ValidChars=" ">
                                </cc1:FilteredTextBoxExtender>--%>
                            </td>
                            <td valign="top" width="100px">
                                GSTIN
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtGSTIN" runat="server" CssClass="form-control" MaxLength="15"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                                    FilterType="UppercaseLetters,Numbers,LowercaseLetters" TargetControlID="txtGSTIN"
                                    ValidChars="">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                        </tr>
                    </table>
                </div>
                <h4 class="sml_hdng">
                    Booking Information</h4>
                <div class="well well-sm custom_color">
                    <div class="table-responsive">
                        <table class="table table-striped table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th>
                                        Room Type
                                    </th>
                                    <%--  <th>
                                No. Of Person
                            </th>--%>
                                    <th>
                                        Adult
                                    </th>
                                    <th>
                                        Children/Age
                                    </th>
                                    <%-- <th>
                                Choose Room(s)
                            </th>--%>
                                    <th id="thExtraPerson" runat="server">
                                        Extra Person Allowed
                                    </th>
                                    <th id="thNoOfExtraPerson" runat="server">
                                        No. Of Extra Person
                                    </th>
                                    <th width="80" class="noPrint">
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlRoomType_SelectedIndexChanged">
                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                        </asp:DropDownList>
                                        <br />
                                        <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" Visible="false" />
                                    </td>
                                    <%--  <td>
                                <asp:TextBox ID="txtNoOfPerson" CssClass="form-control" runat="server"></asp:TextBox>
                            </td>--%>
                                    <td>
                                        <asp:DropDownList ID="ddlAdult" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">-Select-</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlChild" runat="server" CssClass="form-control" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlChild_SelectedIndexChanged">
                                            <asp:ListItem Value="0">0</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2">2</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="ddlChildAge1" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">-Age-</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2">2</asp:ListItem>
                                            <asp:ListItem Value="3">3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                            <asp:ListItem Value="5">5</asp:ListItem>
                                            <asp:ListItem Value="6">6</asp:ListItem>
                                            <asp:ListItem Value="7">7</asp:ListItem>
                                            <asp:ListItem Value="8">8</asp:ListItem>
                                            <asp:ListItem Value="9">9</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="ddlChildAge2" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">-Age-</asp:ListItem>
                                            <asp:ListItem Value="1">1</asp:ListItem>
                                            <asp:ListItem Value="2">2</asp:ListItem>
                                            <asp:ListItem Value="3">3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                            <asp:ListItem Value="5">5</asp:ListItem>
                                            <asp:ListItem Value="6">6</asp:ListItem>
                                            <asp:ListItem Value="7">7</asp:ListItem>
                                            <asp:ListItem Value="8">8</asp:ListItem>
                                            <asp:ListItem Value="9">9</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <%-- <td>
                                <asp:RadioButtonList ID="rbnRooms" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                    RepeatColumns="5">
                                </asp:RadioButtonList>
                            </td>--%>
                                    <td id="tdExtraPerson" runat="server">
                                        <asp:RadioButtonList ID="rbtnExtraPersonAllowed" runat="server" RepeatDirection="Horizontal"
                                            AutoPostBack="True" OnSelectedIndexChanged="rbtnExtraPersonAllowed_SelectedIndexChanged">
                                            <asp:ListItem Value="1">Yes</asp:ListItem>
                                            <asp:ListItem Value="0" Selected="True">No</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td id="tdNoOfExtraPerson" runat="server">
                                        <asp:DropDownList ID="ddlNoOfExtraPerson" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </td>
                                    <td class="noPrint">
                                        <a class="btn btn-xs bigger btn-primary" title="Add More" id="ancAddMore" runat="server"
                                            onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="fa fa-plus">
                                            </i>Add Room Details </a>
                                        <asp:Button ID="btnAddmore" OnClick="btnAddmore_Click" CssClass="btn btn-xs bigger btn-primary"
                                            runat="server" Text="Add More" Style="display: none;" TabIndex="11" OnClientClick="return validateAddmore();" />
                                        <asp:HiddenField ID="hdnPricePerDay" runat="server" />
                                        <asp:HiddenField ID="hdnExtraPersonRate" runat="server" />
                                        <asp:HiddenField ID="hdnTotalAmount" runat="server" />
                                        <asp:HiddenField ID="hdnGridAvailableRooms" runat="server" />
                                        <asp:HiddenField ID="hdnGridRoomType" runat="server" />
                                        <asp:HiddenField ID="hdnGSTIN" Value="0" runat="server" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
                <div id="viewTable">
                    <asp:GridView ID="grdBookingDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" OnRowDeleting="grdBookingDetails_RowDeleting"
                        OnRowUpdating="grdBookingDetails_RowUpdating" OnRowDataBound="grdBookingDetails_RowDataBound">
                        <RowStyle CssClass="gridrow" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sl.#">
                                <ItemTemplate>
                                    <span>
                                        <%#Container.DataItemIndex + 1%>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                            <asp:BoundField HeaderText="Price Per Day" DataField="PricePerDay"></asp:BoundField>
                            <asp:BoundField HeaderText="Extra Person Rate" DataField="ExtraPersonRate"></asp:BoundField>
                            <asp:BoundField HeaderText="Adult" DataField="NoOfAdult"></asp:BoundField>
                            <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>
                            <%--<asp:BoundField HeaderText="Room No." DataField="RoomNo"></asp:BoundField>--%>
                            <asp:BoundField HeaderText="Extra Person Allowed" DataField="AllowedExtraPerson">
                            </asp:BoundField>
                            <asp:BoundField HeaderText="No. Of Extra Person" DataField="TotalCount"></asp:BoundField>
                            <asp:BoundField HeaderText="Price" DataField="Amount"></asp:BoundField>
                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                        CommandName="Update">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                        CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete ?')">
                                                 <i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                    <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("RoomType") %>' />
                                    <asp:HiddenField ID="hdnAdult" runat="server" Value='<%# Eval("NoOfAdult") %>' />
                                    <asp:HiddenField ID="hdnchild" runat="server" Value='<%# Eval("NoOfChild") %>' />
                                    <asp:HiddenField ID="hdnChildAge1" runat="server" Value='<%# Eval("ChildAge1") %>' />
                                    <asp:HiddenField ID="hdnChildAge2" runat="server" Value='<%# Eval("ChildAge2") %>' />
                                    <asp:HiddenField ID="hdnExtraPersonAllowed" runat="server" Value='<%# Eval("ExtraPersonAllowed") %>' />
                                    <asp:HiddenField ID="hdnRoomID" runat="server" Value='<%# Eval("RoomID") %>' />
                                    <asp:HiddenField ID="hdnAmount" runat="server" Value='<%# Eval("Amount") %>' />
                                    <asp:HiddenField ID="hdnNoOfExtraPerson" runat="server" Value='<%# Eval("TotalCount") %>' />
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
                    <div id="divPaymentDetails" runat="server">
                        <h4 class="sml_hdng">
                            Payment Details</h4>
                        <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                            HeaderStyle-CssClass="GVHeader" ShowHeader="false" ShowFooter="false">
                            <RowStyle CssClass="gridrow" />
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("TaxType") %>'></asp:Label>
                                        (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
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
                </div>
                <h4 class="sml_hdng">
                    Extra Person Information</h4>
                <div class="well well-sm custom_color">
                    <div class="table-responsive">
                        <table class="table table-striped table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th>
                                        Name
                                    </th>
                                    <th>
                                        Age
                                    </th>
                                    <th>
                                        Relation
                                    </th>
                                    <th width="80" class="noPrint">
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtName" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAge" CssClass="form-control" runat="server" MaxLength="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                            FilterType="Custom, Numbers" TargetControlID="txtAge">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRelation" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                    <td class="noPrint">
                                        <a class="btn btn-xs bigger btn-primary" title="Add More" id="a1" runat="server"
                                            onclick="document.getElementById('mainContent_btnAddmore1').click();"><i class="fa fa-plus">
                                            </i>Add Extra Person Details </a>
                                        <asp:Button ID="btnAddmore1" OnClick="btnAddmore1_Click" CssClass="btn btn-xs bigger btn-primary"
                                            runat="server" Text="Add More" Style="display: none;" TabIndex="11" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
                <div id="viewTable1">
                    <asp:GridView ID="grdExtraPersonDetails" runat="server" AutoGenerateColumns="False"
                        CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                        class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                        OnRowDeleting="grdExtraPersonDetails_RowDeleting" OnRowUpdating="grdExtraPersonDetails_RowUpdating">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl.#">
                                <ItemTemplate>
                                    <span>
                                        <%#Container.DataItemIndex + 1%>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Name" DataField="ExtraPersonName"></asp:BoundField>
                            <asp:BoundField HeaderText="Age" DataField="Age"></asp:BoundField>
                            <asp:BoundField HeaderText="Relation" DataField="Relation"></asp:BoundField>
                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                        CommandName="Update">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                        CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete ?')">
                                                 <i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                    <asp:HiddenField ID="hdnExtraPersonName" runat="server" Value='<%# Eval("ExtraPersonName") %>' />
                                    <asp:HiddenField ID="hdnAge" runat="server" Value='<%# Eval("Age") %>' />
                                    <asp:HiddenField ID="hdnRelation" runat="server" Value='<%# Eval("Relation") %>' />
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
                <table align="center">
                    <tr>
                        <td align="center">
                            <asp:LinkButton ID="lnkRateBreakUp" CssClass="btn btn-success btn-sm" Font-Underline="false"
                                href="#pageModal" data-toggle="modal" runat="server">Rate Break Up</asp:LinkButton>
                            <asp:Button ID="btnSubmit1" runat="server" CssClass="btn btn-success btn-sm" OnClick="btnSubmit1_Click"
                                OnClientClick="return validateSubmit();" TabIndex="16" Text="Submit" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                TabIndex="17" />
                            <asp:HiddenField ID="hdnSubTotalAmount" runat="server" Value="0" />
                        </td>
                    </tr>
                </table>
                <%--  ========================================= START Modal Popup    =================================================================--%>
                <div class="modal fade bs-example-modal-lg" id="pageModal" tabindex="-1" role="dialog"
                    aria-labelledby="myModalLabel" aria-hidden="true">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <img src="<%=Page.ResolveUrl("~/img/jtdc-logo-new.png")%>" width="250" class="pull-left"
                                    alt="" />
                                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                                    &times;</button>
                                <%--<h4 class="modal-title pull-left" id="myModalLabel"></h4>--%>
                                <div class="clearfix">
                                </div>
                            </div>
                            <div id="Div1" class="modal-body" runat="server">
                                <p>
                                    <asp:Label ID="lblRateBrkp" ForeColor="Red" runat="server" Text=" NB :- Tax Amount = ((Price+Extra Person Price)* Tax %) * No of Days"></asp:Label>
                                </p>
                                <asp:GridView ID="GrdRateBreakUp" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="GrdRateBreakUp_RowDataBound">
                                    <RowStyle CssClass="gridrow" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl.#">
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Room Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRoomType" runat="server" Text='<%# Eval("RoomTypeName") %>'></asp:Label>
                                                <asp:Label ID="lblRoomId" runat="server" ForeColor="White" Text='<%# Eval("RoomID") %>'></asp:Label>
                                                <asp:HiddenField ID="hdnNoOfExtraPerson" runat="server" Value='<%# Eval("RoomID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Check In Date" DataField="CheckinDate"></asp:BoundField>
                                        <asp:BoundField HeaderText="Check Out Date" DataField="CheckOutDate"></asp:BoundField>
                                        <asp:BoundField HeaderText="No Of Days" DataField="NoOfDay"></asp:BoundField>
                                        <asp:BoundField HeaderText="Price Per Day (in &#8377;)" DataFormatString="{0:#,0.00}"
                                            HtmlEncode="false" DataField="PricePerDay"></asp:BoundField>
                                        <asp:BoundField HeaderText="Extra Person (in &#8377;)" DataFormatString="{0:#,0.00}"
                                            HtmlEncode="false" DataField="ExtraPersonRate"></asp:BoundField>
                                        <%--  <asp:TemplateField HeaderText="Extra Person (in &#8377;)">
                                <ItemTemplate>
                                    <asp:Label ID="lblExtraPersonRate" runat="server" Text='<%#Eval("ExtraPersonRate") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTExtraPersonRate" runat="server"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>--%>
                                        <%--<asp:BoundField HeaderText="Tax Type" DataField="TaxType"></asp:BoundField>--%>
                                        <asp:BoundField HeaderText="No of Extra Person" DataField="NoOfPerson"></asp:BoundField>
                                        <asp:BoundField HeaderText="Amount (in &#8377;)" DataFormatString="{0:#,0.00}" HtmlEncode="false"
                                            DataField="Amount"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Tax Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTaxType" runat="server" Text='<%#Eval("TaxType") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTTaxType" Text="Total Tax" runat="server"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <%-- <asp:BoundField  HeaderText="Tax Amount (in &#8377;)"
                                DataFormatString="{0:#,0.00}" HtmlEncode="false" DataField="TotalAmount"></asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Tax Amount (in &#8377;)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalAmount" runat="server" Text='<%#Eval("TotalAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTTotalAmount" runat="server"></asp:Label>
                                            </FooterTemplate>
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
                            <div class="modal-footer">
                            </div>
                        </div>
                    </div>
                </div>
                <%--  ========================================= End Modal Popup    =================================================================--%>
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
        Sys.Application.add_load(pageLoad);

        function pageLoad() {
            var date = new Date();
            var todate = new Date();
            var todate1 = new Date();
            var date2 = new Date();
            todate.setDate(date.getDate() + 90);
            todate1.setDate(date.getDate() + 91);
            date2.setDate(date.getDate() + 1);
            $('.date-picker').datepicker({
                startDate: date,
                endDate: todate,
                autoclose: true,
                todayHighlight: true
            });
            $('.date-picker-1').datepicker({
                startDate: date2,
                endDate: todate1,
                autoclose: true
            });
            $('.timepicker1').timepicker();
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 400, 'Span2');



            $("#mainContent_txtReceAddress").bind('input Receiver Address', function () {
                chkMaxLength(this, 400, 'SpanRecv');
            });
            chkMaxLength(document.getElementById('mainContent_txtReceAddress'), 400, 'SpanRecv');



            groupTable($('#mainContent_GrdRateBreakUp tr:has(td)'), 0, 9);

            $('#mainContent_GrdRateBreakUp .deleted').remove();
        }
        $("a[id*=mainContent_lnkRateBreakUp]").click(function (e) {

            $("#mainContent_pageModal").modal("hide");
            // return false;
        });
        function validateSubmit() {
            if (!ValidateDropdown('mainContent_ddlHotelName', 'Hotel Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtCustomerNm', 'Customer Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtCustomerNm')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtMobNo', 'Mobile Number')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtMobNo')) {
                return false;
            };
            if (!MinimumLengthValidation('mainContent_txtMobNo', 10)) {
                return false;
            };
            var chkMbl = /^[789]\d{9}$/;
            if ($('#mainContent_txtMobNo').val().trim() != '') {
                if (!chkMbl.test($('#mainContent_txtMobNo').val().trim())) {
                    alert("Please enter valid Mobile Number !");
                    $("#mainContent_txtMobNo").focus();
                    return false;
                }
            }
            //            if (!BlankTextBox('mainContent_txtEmailId', 'Email_Id')) {
            //                return false;
            //            };
            if ($('#mainContent_txtEmailId').val().trim() != '') {
                if (!ValidateEmail('mainContent_txtEmailId')) {
                    return false;
                };
            }
            if (!ValidateDropdown('mainContent_ddlIdentityType', 'Identity Type')) {
                return false;
            };
            if ($('#mainContent_ddlIdentityType option:selected').val() == '8') {
                if (!BlankTextBox('mainContent_txtOtherIdentityType', 'Identity Type')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtOtherIdentityType')) {
                    return false;
                };
            }
            if (!BlankTextBox('mainContent_txtIdentiFicationNo', 'Identity Number')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtIdentiFicationNo')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlNationality', 'Nationality')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkInDt', 'Check In Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtCheckinTime', 'Check In Time')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkOutDt', 'Check Out Date')) {
                return false;
            };
            if ($('#mainContent_txtChkInDt').val() == $('#mainContent_txtChkOutDt').val()) {
                alert('Check In Date & Check Out Date should not be same.');
                return false;
            };
            var receiverName = $('#mainContent_txtReceiverName').val();

            if (receiverName != null && receiverName != '') {

                if (!BlankTextBox('mainContent_txtReceiverName', 'Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtReceiverName')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtReceAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtReceAddress')) {
                    return false;
                };

                if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                    return false;
                };
                //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                //                    return false;
                //                };

                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                //                    return false;
                //                };
                if (!BlankTextBox('mainContent_txtGSTIN', 'GSTIN')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtGSTIN')) {
                    return false;
                };
            }
            var receiverAdd = $('#mainContent_txtReceAddress').val();
            if (receiverAdd != null && receiverAdd != '') {

                if (!BlankTextBox('mainContent_txtReceiverName', 'Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtReceiverName')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtReceAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtReceAddress')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                    return false;
                };
                //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                //                    return false;
                //                };
                if (!BlankTextBox('mainContent_txtGSTIN', 'GSTIN')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtGSTIN')) {
                    return false;
                };
            }

            var state = $('#mainContent_ddlState :selected').val();
            if (state != '0') {

                if (!BlankTextBox('mainContent_txtReceiverName', 'Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtReceiverName')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtReceAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtReceAddress')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                    return false;
                };
                //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                //                    return false;
                //                };
                if (!BlankTextBox('mainContent_txtGSTIN', 'GSTIN')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtGSTIN')) {
                    return false;
                };
            }




            var gstin = $('#mainContent_txtGSTIN').val();
            var statecode = $('#mainContent_txtReceivStateCode').val();

            if (gstin != null && gstin != '') {

                if (!BlankTextBox('mainContent_txtReceiverName', 'Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtReceiverName')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtReceAddress', 'Address')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtReceAddress')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                    return false;
                };
                //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                //                    return false;
                //                };
                if (!BlankTextBox('mainContent_txtGSTIN', 'GSTIN')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtGSTIN')) {
                    return false;
                };
                if ((gstin.substring(0, 2) != statecode) || (gstin.length < 15)) {
                    $('#mainContent_txtGSTIN').focus();
                    alert('Invalid GSTIN No.');

                    return false;
                }
            }



            var rowscount = $(".gridrow").length;
            if (rowscount == "0") {
                alert("Please click on Add Room Details button first!");
                $("#mainContent_ancAddMore").focus();
                return false;
            }
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        }

        function validateAvailability() {
            debugger;
            if (!ValidateDropdown('mainContent_ddlHotelName', 'Hotel Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkInDt', 'Check In Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkOutDt', 'Check Out Date')) {
                return false;
            };
        }
        function validateAddmore() {

            if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlAdult', 'Adult')) {
                return false;
            };
            if ($("#mainContent_ddlChild").val() == '1') {
                if (!ValidateDropdown('mainContent_ddlChildAge1', 'Age')) {
                    return false;
                };
            };
            if ($("#mainContent_ddlChild").val() == '2') {
                if (!ValidateDropdown('mainContent_ddlChildAge1', 'Age')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlChildAge2', 'Age')) {
                    return false;
                };
            };
            if ($("#<%= rbtnExtraPersonAllowed.ClientID %> input:checked").val() == "1") {
                if (!ValidateDropdown('mainContent_ddlNoOfExtraPerson', 'No.Of Extra Person')) {
                    return false;
                };
            }
        }
    </script>
</asp:Content>
