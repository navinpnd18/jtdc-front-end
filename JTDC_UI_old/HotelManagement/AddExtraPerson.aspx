<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="~/HotelManagement/AddExtraPerson.aspx.cs" EnableEventValidation="false" EnableViewState="true" Inherits="AddExtraPerson" MaintainScrollPositionOnPostback="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" lang="javascript">
        indicate = true;
        MasterTitle = "Room Booking"
    </script>
    <style type="text/css">
        .divWaiting {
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
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"  >
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
       <ContentTemplate>
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Booking Ref No.
                </label>
                <div class="col-md-3 col-sm-4">
                    <asp:TextBox ID="txtBookingRefNo" runat="server" CssClass="form-control">
                    </asp:TextBox>
                </div>
                <div class="col-sm-2">
                    <asp:Button runat="server" ID="btnShow" Text="Show" CssClass="btn btn-success btn-sm" OnClick="btnShow_Click" />
                </div>
            </div>
        </div>
    </div>
    <div class="clearfix">
    </div>
            <div class="addTable table-responsive">
                <table border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td>Hotel Name
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtHotelName" ReadOnly="true" runat="server" CssClass="form-control" TabIndex="5">
                            </asp:TextBox>
                        </td>
                        <td>Primary Guest Name
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtCustomerNm" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                        </td>
                         <td>Mob No
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtMobNo" ReadOnly="true" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                        </td>
                        </tr>
                    <tr>
                        <td>Primary Guest Address
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtAddress" ReadOnly="true" CssClass="form-control" runat="server" TextMode="MultiLine"
                                Rows="3"></asp:TextBox>
                            <div class="chrtr_lmt">
                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                                </div>
                        </td>
                       <td>Email Id
                        </td>
                        <td>:
                        </td>
                        <td>
                            <asp:TextBox ID="txtEmailId" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Check In Date
                        </td>
                        <td>:
                        </td>
                        <td>
                                <asp:TextBox ID="txtOldChkInDate" CssClass="form-control" ReadOnly="true" runat="server"></asp:TextBox>
                        </td>
                        <td>Old Check Out Date
                        </td>
                        <td>:
                        </td>
                        <td>
                             <div class="input-group">
                                <asp:TextBox ID="txtOldCheckOutDate"  CssClass="form-control" ReadOnly="true" runat="server"></asp:TextBox>
                            </div>
                        </td>
                        <%--<td width="140"></td>--%>
                    </tr>
                    <tr>
                        <td>New Check in Date
                        </td>
                        <td>:
                        </td>
                        <td>
                             <div class="input-group">
                                <asp:TextBox ID="txtNewCheckinDate" AutoPostBack="true" OnTextChanged="ddlRoomType_SelectedIndexChanged" runat="server" CssClass="form-control date-picker-ExtraCheckIn"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </td>
                        <td>New Check Out Date</td>
                        <td>:
                        </td>
                        <td>
                            <div class="input-group">
                                <asp:TextBox ID="txtNewCheckOutDate" AutoPostBack="true" OnTextChanged="ddlRoomType_SelectedIndexChanged" runat="server" CssClass="form-control date-picker-1"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </td>
                        <td>
                            <asp:Button ID="btnCheckAvialability" Visible="false" CssClass="btn btn-success btn-sm" runat="server"
                                Text="Check Availability" TabIndex="16" OnClick="btnCheckAvialability_Click"
                                OnClientClick="return validateDate();" />
                        </td>
                </table>
                <asp:TextBox runat="server" Visible="false"  ID="txtCheckinTime" ></asp:TextBox>
                <div id="divBookingInformation" runat="server">
                <h4 class="sml_hdng">Booking Information</h4>
                <div class="well well-sm custom_color">
                    <div class="table-responsive">
                        <table class="table table-striped table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th  width="500px">Room Type
                                    </th>
                                    <th id="thNoOfExtraPerson" runat="server">No. Of Extra Person
                                    </th>
                                    <th style="width:80px" class="noPrint" id="thAction" runat="server">Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                     <td>
                                         <%--<asp:UpdatePanel runat="server" ID="upnl" UpdateMode="Conditional">
                                             <ContentTemplate>--%>
                                        <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" AutoPostBack="True"
                                          OnSelectedIndexChanged="ddlRoomType_SelectedIndexChanged" >
                                        </asp:DropDownList>
                                                <%-- </ContentTemplate>
                                             <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" EventName="SelectedIndexChanged" />
                                                  <asp:AsyncPostBackTrigger ControlID="ddlNoOfExtraPerson" EventName="SelectedIndexChanged" />
                                             </Triggers>
                                         </asp:UpdatePanel>--%>
                                    </td>
                                    <td id="tdNoOfExtraPerson" runat="server">
                                       <%-- <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional">
                                             <ContentTemplate>--%>
                                        <asp:DropDownList ID="ddlNoOfExtraPerson" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                                <%-- </ContentTemplate>
                                                 <Triggers>
                                                 <asp:AsyncPostBackTrigger ControlID="ddlNoOfExtraPerson" EventName="SelectedIndexChanged" />
                                                       <asp:AsyncPostBackTrigger ControlID="ddlRoomType" EventName="SelectedIndexChanged" />
                                             </Triggers>
                                     </asp:UpdatePanel>--%>
                                    </td>
                                    <td class="noPrint" id="tdAction" runat="server">
                                        <a class="btn btn-xs bigger btn-primary" title="Add More" id="ancAddMore" runat="server"
                                            onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="fa fa-plus"></i>Add Person</a>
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
                    <div>
                        <%-- <asp:UpdatePanel runat="server">
                        <ContentTemplate>--%>
                    <div class="form-horizontal">
                        
            <div class="form-group">
                    <asp:CheckBox runat="server"   Visible="false" ID="chkGST" Text="GST in (%)" AutoPostBack="true" Checked="false" OnCheckedChanged="chkGST_CheckedChanged" />
                    <asp:DropDownList runat="server"  style="width:10%"  ID="ddlGst" Visible="false">
                        <asp:ListItem Selected="True" Value="0">--Select</asp:ListItem>
                        <asp:ListItem Selected="True" Value="12">12%</asp:ListItem>
                        <asp:ListItem Selected="True" Value="18">18%</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button runat="server" ID="btnCalGst" CssClass="btn btn-success btn-sm"  Visible="false" Text="Calculate GST"  OnClick="btnCalGst_Click"/>
                </div>
                        </div>
                <div id="viewTable">
                    <asp:GridView ID="grdBookingDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                         CssClass="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdBookingDetails_RowDataBound" >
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
                             <asp:BoundField HeaderText="Check in Date" DataField="dtCheckinDate" DataFormatString="{0:dd-MM-yyyy}"></asp:BoundField>
                             <asp:BoundField HeaderText="Check Out Date" DataField="dtCheckOutDate" DataFormatString="{0:dd-MM-yyyy}"></asp:BoundField>
                            <asp:BoundField HeaderText="Price Per Day" DataField="dcExtraPerson_Rate"></asp:BoundField>
                             <asp:BoundField HeaderText="No Of Person" DataField="inNo_Person"></asp:BoundField>
                             <asp:BoundField HeaderText="No of day(s)" DataField="inTotalDays"></asp:BoundField>
                            <asp:BoundField HeaderText="Amt." DataField="dcAmount"></asp:BoundField>
                             <asp:TemplateField>
                            <ItemTemplate>
                                    <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("inRoomTypeId") %>' />
                                    <asp:HiddenField ID="hdnAmount" runat="server" Value='<%# Eval("dcAmount") %>' />
                                 <asp:HiddenField ID="hfGST" runat="server" Value='<%# Eval("dcGST") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                         <%--   <asp:TemplateField HeaderText="Edit">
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
                                    <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("inRoomTypeId") %>' />
                                    <asp:HiddenField ID="hdnAmount" runat="server" Value='<%# Eval("intAmount") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                        </Columns>
                       <%-- <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Records Founds.
                            </div>
                        </EmptyDataTemplate>--%>
                        <HeaderStyle Font-Bold="True" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
                      
                  <%--  <asp:UpdatePanel runat="server" UpdateMode="Conditional">
                        <ContentTemplate>--%>
                    <div id="divPaymentDetails" runat="server">
                        <h4 class="sml_hdng">Payment Details</h4>
                        <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                              CssClass="table table-bordered table-responsive"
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
                           <%-- </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnCalGst" EventName="Click" />
                        </Triggers>
                    </asp:UpdatePanel>--%>
                </div>
                           <%-- </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnAddmore" EventName="Click" />
                        </Triggers>
                        </asp:UpdatePanel>--%>
                    </div>
                <h4 class="sml_hdng" style="display:none;">Extra Person Information</h4>
                <div class="well well-sm custom_color" style="display:none;">
                    <div class="table-responsive">
                        <table class="table table-striped table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th>Name
                                    </th>
                                    <th>Age
                                    </th>
                                    <th>Relation
                                    </th>
                                    <th width="80" class="noPrint"></th>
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
                                            onclick="document.getElementById('mainContent_btnAddmore1').click();"><i class="fa fa-plus"></i>Add Extra Person Details </a>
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
                        CellPadding="0" 
                        CssClass="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                        OnRowDeleting="grdExtraPersonDetails_RowDeleting" OnRowUpdating="grdExtraPersonDetails_RowUpdating">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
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
                       <%-- <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Records Found grdExtraPersonDetails.
                            </div>
                        </EmptyDataTemplate>--%>
                        <HeaderStyle Font-Bold="True" />
                        <PagerStyle CssClass="paging" />
                    </asp:GridView>
                </div>
                <table align="center" runat="server">
                    <tr>
                        <td align="center">
                            <asp:LinkButton ID="lnkRateBreakUp" CssClass="btn btn-success btn-sm" Font-Underline="false"
                                PostBackUrl="#pageModal" data-toggle="modal" Visible="false" runat="server">Rate Break Up</asp:LinkButton>
                            <asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-success btn-sm" OnClick="btnSubmit_Click"
                                OnClientClick="return validateSubmit();" TabIndex="16" Text="Submit" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                TabIndex="17" OnClick="btnShow_Click" />
                            <asp:HiddenField ID="hdnSubTotalAmount" runat="server" Value="0" />
                        </td>
                    </tr>
                </table>
                    </div>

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
                                     CssClass="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader" ShowFooter="true" OnRowDataBound="GrdRateBreakUp_RowDataBound">
                                    <RowStyle CssClass="gridrow" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                                  <ItemTemplate>
                                             <span>'<%# Container.DataItemIndex + 1 %>'></span> 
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
                                        <asp:TemplateField HeaderText="Tax Amount (in &#8377;)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalAmount" runat="server" Text='<%#Eval("TotalAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTTotalAmount" runat="server"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                   <%-- <EmptyDataTemplate>
                                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                            No Records Found.
                                        </div>
                                    </EmptyDataTemplate>--%>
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
    <asp:HiddenField runat="server" ID="hfGstAmt" />
            <asp:HiddenField runat="server" ID="hfPropertyID" Value="0" />
    <asp:HiddenField runat="server" ID="hfCheckOutDate" Value="0" />
        <asp:HiddenField runat="server" ID="hfRoomType" Value="0" />
       </ContentTemplate>
   <%-- <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnShow" EventName="Click" />
    </Triggers>--%>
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
            date.setDate(new Date(Date.parse($('#<%=txtOldChkInDate.ClientID%>').val())).getDate());
              let EndDate = new Date();
              EndDate.setDate(new Date(Date.parse($('#<%=txtOldCheckOutDate.ClientID%>').val())).getDate());
            $('.date-picker-ExtraCheckIn').datepicker({
                startDate:date,
                endDate: EndDate,
                autoclose: true
            });
            $('.date-picker-1').datepicker({
                startDate: date,
                endDate: EndDate,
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
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        }

        function validateAvailability() {
            if (!ValidateDropdown('mainContent_ddlHotelName', 'Hotel Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkIn', 'Check In Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkOut', 'Check Out Date')) {
                return false;
            };
        }
        function validateAddmore() {

            if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                return false;
            };
        }
        function validateDate() {
            if (!BlankTextBox('#<%=txtHotelName.ClientID%>', 'Hotel Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkIn', 'Check In Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtChkOut', 'Check Out Date')) {
                return false;
            };
            if (!CompareDateRange('mainContent_txtChkIn', 'mainContent_txtChkOut', 'Check In Date', 'Check Out Date')) {
                return false;
            };
            if ($('#mainContent_txtChkIn').val() == $('#mainContent_txtChkOut').val()) {
                alert('Check In Date & Check Out Date should not be same.');
                return false;
            };
            <%--let lDtCheckOutDate = $('#<%=txtChkOut.ClientID%>');
            lDtCheckOutDate = new Date($(lDtCheckOutDate).val());
            let loTotalday = parseInt((new Date(new Date() - $(lDtCheckOutDate).val()) / 1000 / 60 / 60 / 24));
            if (loTotalday > 0) {
                alert('Check Out Date sholud be greather than ');
                return false;
            };--%>
        }
    </script>
</asp:Content>
