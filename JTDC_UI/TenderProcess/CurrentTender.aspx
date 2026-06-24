<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="CurrentTender" CodeFile="CurrentTender.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Current Tender";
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Select Template
                </td>
                <td align="center" width="10">
                    :
                </td>
                <td width="200">
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--All--</asp:ListItem>
                        <asp:ListItem Value="1">Single Cover- Open Tender</asp:ListItem>
                        <asp:ListItem Value="2">Two Cover- Open Tender</asp:ListItem>
                        <asp:ListItem Value="3">Three Cover- Open Tender</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td width="15">
                    &nbsp;
                </td>
                <td>
                    <asp:Button ID="btnShow" runat="server" Text="Show" OnClick="btnShow_Click" class="btn btn-success btn-sm" />
                </td>
            </tr>
        </table>
    </div>
    <div class="text-right">
        <div style="float: right" id="divPagingShow" runat="server" class="noPrint">
            <span class="text-muted">
                <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                -
                <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                of
                <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal></span>
            <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
            <asp:HiddenField ID="hdnTotalCount" runat="server" />
        </div>
    </div>
    <div class="text-left">
        <asp:CheckBoxList ID="chkList" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="chkList_SelectedIndexChanged"
            AutoPostBack="True" ClientIDMode="AutoID">
            <asp:ListItem Value="0">EMD &nbsp;</asp:ListItem>
            <asp:ListItem Value="1">Cost of BOQ &nbsp;</asp:ListItem>
            <asp:ListItem Value="2">Estimated Cost &nbsp;</asp:ListItem>
            <asp:ListItem Value="3">Service Charge &nbsp;</asp:ListItem>
            <asp:ListItem Value="4">COT &nbsp;</asp:ListItem>
        </asp:CheckBoxList>
    </div>
    <div id="viewTable">
        <asp:GridView ID="grdTender" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered table-hover table-responsive"
            DataKeyNames="TenderId,NoofStage,WorkNo,AuthenticationStatus" OnRowDataBound="grdTender_RowDataBound"
            EmptyDataText="No Record(s) Found..." EmptyDataRowStyle-CssClass="norecords-found">
            <Columns>
                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="2%" ItemStyle-Width="2%">
                    <ItemTemplate>
                        <%#Container.DataItemIndex + 1%>
                        <asp:HiddenField ID="hdnPayStatus" runat="server" Value='<%#Eval("Status") %>' />
                        <%--<asp:HiddenField ID="hdnStatus" runat="server" Value='<%#Eval("ConfirmStatus") %>' />--%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TenderNo" HeaderText="Tender No." />
                <asp:BoundField DataField="WorkDec" HeaderText="Tender Description" />
                <asp:BoundField DataField="TenderCreationDate" HeaderText="Creation Date" HeaderStyle-Width="10%"
                    ItemStyle-Width="10%" />
                <asp:TemplateField HeaderText="Work No." HeaderStyle-Width="7%" ItemStyle-Width="7%">
                    <ItemTemplate>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lbtnShowDocument" runat="server" OnClick="lbtnD_Click" ToolTip="Show Doc"><%#Eval("WorkNo")%></asp:LinkButton>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="lbtnShowDocument" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TenderRequestTo" HeaderText="Tender Request To" HeaderStyle-Width="10%"
                    ItemStyle-Width="10%" />
                <asp:BoundField DataField="EMD" HeaderText="EMD" HeaderStyle-Width="7%" ItemStyle-Width="7%" />
                <asp:BoundField DataField="CostofBOQ" HeaderText="Cost of BOQ" HeaderStyle-Width="7%"
                    ItemStyle-Width="7%" />
                <asp:BoundField DataField="EstimatedCost" HeaderText="Estimated Cost" HeaderStyle-Width="7%"
                    ItemStyle-Width="7%" />
                <asp:BoundField DataField="ServiceCharge" HeaderText="Service Charge" HeaderStyle-Width="7%"
                    ItemStyle-Width="7%" />
                <asp:BoundField DataField="COTDesc" HeaderText="COT" HeaderStyle-Width="12%" ItemStyle-Width="12%" />
                <asp:BoundField DataField="AuthorizedDate" HeaderText="Authorized Date" HeaderStyle-Width="10%"
                    ItemStyle-Width="10%" />
                <asp:TemplateField HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderText="Action">
                    <ItemTemplate>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hdnEmdStatus" runat="server" Value='<%#Eval("EMDStatus") %>' />
                                <asp:HiddenField ID="hdnBoqStatus" runat="server" Value='<%#Eval("BOQStatus") %>' />
                                <%--<a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Open</a>--%>
                                <asp:LinkButton ID="lbtnOpen" runat="server" OnClick="lbtnOpen_Click" class="btn btn-xs bigger btn-primary">Open</asp:LinkButton>
                                <asp:Label ID="lblOpenStatus" runat="server" Text="Opened"></asp:Label>
                                <asp:LinkButton ID="lbtnAuth" runat="server" OnClick="lbtnAuth_Onclick" class="btn btn-xs bigger btn-primary"
                                    Visible="false">Authenticate </asp:LinkButton>
                                <asp:LinkButton ID="lbtnCancel" runat="server" OnClick="lbtnCancel_Onclick" class="btn btn-xs bigger btn-primary">Cancel </asp:LinkButton>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="lbtnOpen" />
                                <asp:PostBackTrigger ControlID="lbtnAuth" />
                                <asp:PostBackTrigger ControlID="lbtnCancel" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
        <cc1:ModalPopupExtender ID="popup" runat="server" DropShadow="false" PopupControlID="pnlPopup"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <cc1:ModalPopupExtender ID="OpenPopUp" runat="server" DropShadow="false" PopupControlID="Panel1"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <cc1:ModalPopupExtender ID="AuthPopup" runat="server" DropShadow="false" PopupControlID="Panel2"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <cc1:ModalPopupExtender ID="CancelPopup" runat="server" DropShadow="false" PopupControlID="Panel3"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <cc1:ModalPopupExtender ID="MsgPopup" runat="server" DropShadow="false" PopupControlID="Panel4"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
    </div>
    <div class="pull-right">
        <div style="float: right;" class="noPrint" id="divPaging" runat="server">
            <uc1:Pagingnation ID="uclPager" runat="server" />
            <%--<uc1:pagingusercontrol id="uclPager" runat="server" />--%>
            <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
        </div>
        <%--<ul class="pagination">
                    <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
                    </li>
                    <li class="active"><a href="#">1</a> </li>
                    <li><a href="#">2</a> </li>
                    <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
                </ul>--%>
    </div>
    <asp:Panel ID="pnlPopup" runat="server" CssClass="modalPopup" Style="display: none"
        Width="950px" Height="600px" ScrollBars="Vertical">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton1" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <%--<asp:ImageButton ID="ImageButton1" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:ImageButton>--%>
                <%-- <asp:Button ID="close1" runat="server"  class="close"
                            OnClientClick="Javascript:window.close();" ><span aria-hidden="true">&times;</span></asp:Button>--%>
                <%--  <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span></button>--%>
                <h4 class="modal-title" id="myModalLabel">
                    Tender Details</h4>
            </div>
            <div class="modal-body">
                <div class="addTable" id="printdiv">
                    <div class="form-horizontal">
                        <h4 class="sml_hdng">
                            Tender Header</h4>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Tender Creation Date</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderDate" runat="server" TabIndex="1"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Tender Number</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderNo" runat="server" TabIndex="2" MaxLength="100"></asp:Label>
                                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                                            TargetControlID="txtTenderNo" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                            ValidChars=".-/">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Work No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtWorkNo" runat="server" TabIndex="3" MaxLength="100"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                            TargetControlID="txtWorkNo" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                            ValidChars=".-/">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Tender Type</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblTYpe" runat="server"></asp:Label>
                                <%-- <asp:DropDownList ID="ddlProcurementId" runat="server" CssClass="form-control" TabIndex="4">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">A</asp:ListItem>
                                            <asp:ListItem Value="2">B</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                No of stages</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtNoofStages" runat="server" TabIndex="5" MaxLength="2"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                            TargetControlID="txtNoofStages" FilterType="Numbers">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                Document Category</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblDocCat" runat="server"></asp:Label>
                                <%-- <asp:DropDownList ID="ddlDocCatId" runat="server" CssClass="form-control" TabIndex="6">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">A</asp:ListItem>
                                            <asp:ListItem Value="2">B</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Tender Category</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderCalledFor" runat="server" TabIndex="7" MaxLength="100"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                                            TargetControlID="txtTenderCalledFor" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                            ValidChars=". ">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Mobile No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtMobileNo" runat="server" TabIndex="8" MaxLength="16"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                                            TargetControlID="txtMobileNo" FilterType="Numbers">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Email ID</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtEmailId" runat="server" TabIndex="9" MaxLength="50"> </asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True"
                                            TargetControlID="txtEmailId" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                            ValidChars=".-_@">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Phone No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtPhoneNo" runat="server" TabIndex="10" MaxLength="16"> </asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                                            TargetControlID="txtPhoneNo" FilterType="Numbers,Custom" ValidChars="+-">
                                        </cc1:FilteredTextBoxExtender>--%>
                                <%-- <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Tender Details</h4>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Estimated Cost</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtEstimatedCost" runat="server" TabIndex="11" MaxLength="9" onchange="makeDecimal(this.id,2)"></asp:Label>
                                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                                            TargetControlID="txtEstimatedCost" FilterType="Numbers,Custom" ValidChars=".">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                EMD</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtEMD" runat="server" TabIndex="12" onchange="makeDecimal(this.id,2)"
                                    MaxLength="9"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                                            TargetControlID="txtEMD" FilterType="Numbers,Custom" ValidChars=".">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Cost of BOQ</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtCostofBOQ" onchange="makeDecimal(this.id,2)" runat="server" TabIndex="13"
                                    MaxLength="9"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                            TargetControlID="txtCostofBOQ" FilterType="Numbers,Custom" ValidChars=".">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Service Charge</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtServiceCharge" onchange="makeDecimal(this.id,2)" runat="server"
                                    TabIndex="14" MaxLength="9"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                            TargetControlID="txtServiceCharge" FilterType="Numbers,Custom" ValidChars=".">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                Region</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblRegion" runat="server"></asp:Label>
                                <%-- <asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-control" TabIndex="15">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">HQ,Ranchi</asp:ListItem>
                                            <asp:ListItem Value="2">Netrahat</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                COT</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblCOT" runat="server"></asp:Label>
                                <%-- <asp:DropDownList ID="ddlCOT" runat="server" CssClass="form-control" TabIndex="16">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">Civil</asp:ListItem>
                                            <asp:ListItem Value="2">Electrical</asp:ListItem>
                                            <asp:ListItem Value="3">IT</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Multiple Submission</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblMultipleSubmission" runat="server"></asp:Label>
                                <%--<asp:RadioButtonList ID="rbtnMultipleSubmission" RepeatDirection="Horizontal" runat="server"
                                            TabIndex="17">
                                            <asp:ListItem Value="1">Yes</asp:ListItem>
                                            <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                                        </asp:RadioButtonList>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                General Document upload required</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblGenDoc" runat="server"></asp:Label>
                                <%--  <asp:RadioButtonList ID="rbtnGenDoc" RepeatDirection="Horizontal" runat="server"
                                            TabIndex="18">
                                            <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                                            <asp:ListItem Value="2">No</asp:ListItem>
                                        </asp:RadioButtonList>--%>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Description of work</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtDescWork" runat="server" TextMode="MultiLine" Height="100px" TabIndex="19"></asp:Label>
                                <span class="requireed">*</span>
                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Remarks If Any</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtRemarks" runat="server" TextMode="MultiLine" Height="100px" TabIndex="20"></asp:Label>
                                <%--<span class="requireed">*</span>--%>
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Tender Dates</h4>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Request of Tender Document From</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <%--  <div class="input-group" style="width: 100%">--%>
                                <asp:Label ID="txtTenderReq" runat="server"></asp:Label>
                                <%-- <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>--%>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderReqTimeFr" runat="server"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Request of Tender Document To</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderReqTo" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderReqTimeTo" runat="server"></asp:Label>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                BOQ Creation date and time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtBOQCreationDate" runat="server"> </asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtBOQCreationTime" runat="server"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Bid Clarification Date and Time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtBidDate" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtBidTime" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Tender Closing Date and Time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderClosingDate" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderClosingTime" runat="server"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Cost Bid Open date and time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtCostBidDate" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtCostBidTime" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div id="error-messages" style="display: none;">
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnclose" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <%-- <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Select Template </td>
                <td align="center" width="10">
                    :</td>
                <td width="200">
                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                        <asp:ListItem>--All--</asp:ListItem>
                        <asp:ListItem>Single Bid- Open Tender</asp:ListItem>
                        <asp:ListItem>Two Bid- Open Tender</asp:ListItem>
                        <asp:ListItem>Three Bid- Open Tender</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td width="15">
                    &nbsp;</td>
                <td>
                    <input class="btn btn-success btn-sm" type="submit" value="Show" /></td>
            </tr>
        </table>
    </div>
    <div class="text-right">
        <a href="#">All</a> Results 1 - 2 Of 2</div>
        <div class="text-left">
        <a>EMD<asp:RadioButton ID="RadioButton1" runat="server" /></a><a>Cost of BOQ<asp:RadioButton ID="RadioButton2" runat="server" /></a></div>
    
    <div id="viewTable">
        <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th >
                        SL #</th>
                    <th>
                        Tender Name</th>
                    <th >
                        Work No</th>
                    <th >
                        EMD</th>
                   
                    <th>
                        Cost of BOQ</th>
                    <th >
                        COT</th>
                        <th >
                        Tender Authorized Date</th>
                        
                        <th >
                        Action</th>
                   
                </tr>
            </thead>
            <tr>
                <td>


                    1</td>
                <td>
                    Test</td>
                <td>
                   <asp:LinkButton 
                        ID="LinkButton1" runat="server" >1</asp:LinkButton>
                </td>
          <td>
                    50000</td>
               
                <td>
                1000</td>
                <td>
                Civil</td>
                <td>
                28/11/2015</td>

                <td class="noPrint">
                    
                   <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Open</a>
                    <a href="#" data-toggle="modal" data-target="#Div1" class="btn btn-xs bigger btn-primary"/>Authenticate</a>
                    <a href="#" data-toggle="modal" data-target="#Div3" class="btn btn-xs bigger btn-primary"/>Cancel</a>
                    
                </td>
                
            </tr>
            <tr>
                <td>


                    2</td>
                <td>
                    Test2</td>
                <td>
                   <asp:LinkButton 
                        ID="LinkButton3" runat="server" >2</asp:LinkButton>
                </td>
          <td>
                    60000</td>
               
                <td>
                7000</td>
                <td>
                Civil</td>
                <td>
               28/11/2015</td>
                <td class="noPrint">
                  <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Open</a>
                  <a href="#" data-toggle="modal" data-target="#Div1" class="btn btn-xs bigger btn-primary"/>Authenticate</a>
                   <a href="#" data-toggle="modal" data-target="#Div3" class="btn btn-xs bigger btn-primary"/>Cancel</a>
                </td>
                
            </tr>
            
        </table>
    </div>
    &nbsp;<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>
    <br />--%>
    <%--<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog modal-lg" role="document">--%>
    <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton2" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="myModalLabel">
                    Open Tender</h4>
            </div>
            <div class="modal-body">
                <div class="addTable" id="printdiv">
                    <table class="table table-bordered">
                        <tr>
                            <td>
                                Tender No
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtOpenTenderNo" runat="server" CssClass="form-control" onkeypress="return false;"></asp:TextBox>
                            </td>
                            <td>
                                Line No.
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtLineNo" runat="server" CssClass="form-control" onkeypress="return false;"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                No of Vendor Requested.
                            </td>
                            <td align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtVenRequested" runat="server" onkeypress="return false;" CssClass="form-control"
                                    Text="122"></asp:TextBox>
                            </td>
                            <td>
                                No of Vendor request rejected
                            </td>
                            <td align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtVenRejected" runat="server" onkeypress="return false;" CssClass="form-control"
                                    Text="10"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                No of Vendor received
                            </td>
                            <td width="20" align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtVenReceived" runat="server" onkeypress="return false;" CssClass="form-control"
                                    Text="28"></asp:TextBox>
                            </td>
                            <td>
                                No of vendor submitted
                            </td>
                            <td width="20" align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtVenSubmitted" runat="server" onkeypress="return false;" CssClass="form-control"
                                    Text="11"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                No of vendor withdraw
                            </td>
                            <td width="20" align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtVenWithDraw" onkeypress="return false;" runat="server" CssClass="form-control"
                                    Text="34"></asp:TextBox>
                            </td>
                            <td width="150">
                                Remarks
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtAuthRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                <span class="requireed">*</span>
                            </td>
                        </tr>
                    </table>
                    <div>
                        <asp:UpdatePanel runat="server" ID="U11">
                            <ContentTemplate>
                                <asp:Button ID="btnConfirm" runat="server" Text="Confirm" class="btn btn-xs bigger btn-primary"
                                    OnClick="btnConfirm_Click" OnClientClick="return validate();" />
                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClientClick="return confirm('Are you sure you want to Cancel?');"
                                    class="btn btn-xs bigger btn-primary" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnConfirm" />
                                <asp:PostBackTrigger ControlID="btnCancel" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button1" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <%--</div>--%>
    <asp:Panel ID="Panel2" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton3" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H1">
                    Authorization</h4>
            </div>
            <div class="modal-body">
                <div class="addTable" id="Div2">
                    <div>
                        <table width="500">
                            <tr>
                                <td width="150">
                                    Remarks
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td>
                                    <asp:HiddenField ID="hdnTNo" runat="server" />
                                    <asp:HiddenField ID="hdnNoofStatge" runat="server" />
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div>
                        <asp:Button ID="btnApprove" runat="server" Text="Approve" class="btn btn-xs bigger btn-primary"
                            OnClientClick="return ValidateAuth();" OnClick="btnApprove_Onclick" />
                        <asp:Button ID="Button4" runat="server" Text="Cancel" OnClientClick="return confirm('Are you sure you want to Cancel?');"
                            class="btn btn-xs bigger btn-primary" /></div>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button5" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="Panel3" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton4" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H2">
                    Cancel Tender</h4>
            </div>
            <div class="modal-body">
                <table width="500">
                    <tr>
                        <td width="150">
                            Remarks
                        </td>
                        <td width="10" align="center">
                            :
                        </td>
                        <td>
                            <asp:TextBox ID="txtCancelRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                            <span class="requireed">*</span>
                        </td>
                    </tr>
                </table>
                &nbsp;&nbsp;
                <div>
                    <asp:Button ID="btnCancelTender" runat="server" OnClick="btnCancelTender_Onclick"
                        OnClientClick="return ValidateCancel();" Text="Cancel Tender" class="btn btn-xs bigger btn-primary" />
                    <asp:Button ID="btnReset" runat="server" OnClientClick="return confirm('Are you sure you want to Cancel?');"
                        Text="Cancel" class="btn btn-xs bigger btn-primary" /></div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button3" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="Panel4" runat="server" CssClass="modalPopup" Style="display: none"
        Width="350px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton5" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H3">
                    Message</h4>
            </div>
            <div class="modal-body">
                <div width="100%" height="70px">
                    <asp:Label ID="lblMessage" runat="server" Font-Size="12px"></asp:Label></div>
                <br />
                <div align="center">
                    <asp:Button ID="btnOk" runat="server" Text="Ok" class="btn btn-xs bigger btn-primary" />
                </div>
            </div>
        </div>
    </asp:Panel>
    <style>
        body
        {
            margin: 0px;
        }
        #modalPage
        {
            display: none;
            position: absolute;
            width: 100%;
            height: 100%;
            top: 0px;
            left: 0px;
        }
        .modalBackground
        {
            filter: Alpha(Opacity=40);
            -moz-opacity: 0.4;
            opacity: 0.4;
            width: 100%;
            height: 100%;
            background-color: #999999;
            position: absolute;
            z-index: 500;
            top: 0px;
            left: 0px;
        }
        .modalContainer
        {
            position: absolute;
            width: 300px;
            left: 50%;
            top: 50%;
            z-index: 750;
        }
        .modal
        {
            background-color: white;
            border: solid 4px black;
            position: relative;
            top: -150px;
            left: -150px;
            z-index: 1000;
            width: 300px;
            height: 300px;
            padding: 0px;
        }
        .modalTop
        {
            width: 292px;
            background-color: #000099;
            padding: 4px;
            color: #ffffff;
            text-align: right;
        }
        .modalTop a, .modalTop a:visited
        {
            color: #ffffff;
        }
        .modalBody
        {
            padding: 10px;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function validate() {
            if (!BlankTextBox('mainContent_txtAuthRemarks', 'Remarks')) {
                $("#mainContent_txtAuthRemarks").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtAuthRemarks')) {
                return false;
            };
            if (!confirm('Are you sure you want to Confirm?')) {
                return false;
            }
            else {
                return true;
            }
        }
        function ValidateCancel() {
            if (!BlankTextBox('mainContent_txtCancelRemarks', 'Remarks')) {
                $("#mainContent_txtCancelRemarks").focus()
                return false;
            }
            if (!confirm('Are you sure you want to Cancel Tender?')) {
                return false;
            }
            else {
                return true;
            }
        }
        //        function ValidateAuth() {
        //            
        //            if (!confirm('Are you sure you want to Authenticate?')) {
        //                return false;
        //            }
        //            else {
        //                return true;
        //            }
        //        }
    </script>
</asp:Content>
