<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="CancelTender, App_Web_canceltender.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Publish Tender";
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
                    <asp:DropDownList ID="ddSelectTemplate" runat="server" CssClass="form-control">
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
                    <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                        OnClick="btnShow_Click" />
            </tr>
        </table>
    </div>
    <div style="float: right" id="divPagingShow" runat="server">
        <span class="text-muted">Results
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
    <div>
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
        <div id="viewTable" >
            <asp:GridView ID="grdTender" runat="server" AutoGenerateColumns="False" CellPadding="0"
                DataKeyNames="TenderId" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                class="table table-striped table-bordered table-hover table-responsive" HeaderStyle-CssClass="GVHeader"
                Width="100%" EmptyDataText="No Record Found!">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="2%"
                        ItemStyle-Width="2%">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="TenderNo" HeaderText="Tender No." />
                     <asp:BoundField DataField="WorkDec" HeaderText="Tender Description" />
                    <asp:BoundField DataField="TenderCreationDate" HeaderText="Creation Date" HeaderStyle-Width="10%"
                        ItemStyle-Width="10%" />
                    <asp:TemplateField HeaderText="Work No." HeaderStyle-Width="7%" ItemStyle-Width="7%">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnShowDocument" runat="server" OnClick="lbtnD_Click" ToolTip="Show Doc"><%#Eval("WorkNo")%></asp:LinkButton>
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
                    <asp:BoundField DataField="CancelTender" HeaderText="Cancelled Date" HeaderStyle-Width="10%"
                        ItemStyle-Width="10%" />
                </Columns>
                <%--<EmptyDataTemplate>
                                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                    No Records Found.
                                </div>
                            </EmptyDataTemplate>--%>
                <HeaderStyle Font-Bold="True" />
                <PagerSettings FirstPageText="First" LastPageText="Last" PageButtonCount="4" />
                <PagerStyle CssClass="paging" />
            </asp:GridView>
            <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
            <cc1:ModalPopupExtender ID="popup" runat="server" DropShadow="false" PopupControlID="pnlPopup"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
        </div>
        <div style="float: right;" class="noPrint" id="divPaging" runat="server">
            <uc1:Pagingnation ID="uclPager" runat="server" />
            <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
        </div>
    </div>
    <asp:Panel ID="pnlPopup" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px" Height="600px" ScrollBars="Vertical">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton1" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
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
                                <asp:Label ID="txtTenderDate" CssClass="form-control" runat="server" TabIndex="1"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Tender Number</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderNo" CssClass="form-control" runat="server" TabIndex="2" MaxLength="100"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Work No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtWorkNo" CssClass="form-control" runat="server" TabIndex="3" MaxLength="100"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Tender Type</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblTYpe" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                No of stages</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtNoofStages" CssClass="form-control" runat="server" TabIndex="5"
                                    MaxLength="2"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                Document Category</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblDocCat" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Tender Category</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderCalledFor" CssClass="form-control" runat="server" TabIndex="7"
                                    MaxLength="100"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Mobile No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="8" MaxLength="16"></asp:Label>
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
                                <asp:Label class="form-control" ID="txtEmailId" runat="server" TabIndex="9" MaxLength="50"> </asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Phone No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label class="form-control" ID="txtPhoneNo" runat="server" TabIndex="10" MaxLength="16"> </asp:Label>
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Tender Details</h4>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Estimated Cost</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtEstimatedCost" CssClass="form-control" runat="server" TabIndex="11"
                                    MaxLength="9" onchange="makeDecimal(this.id,2)"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                EMD</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtEMD" CssClass="form-control" runat="server" TabIndex="12" onchange="makeDecimal(this.id,2)"
                                    MaxLength="9"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Cost of BOQ</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtCostofBOQ" CssClass="form-control" onchange="makeDecimal(this.id,2)"
                                    runat="server" TabIndex="13" MaxLength="9"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Service Charge</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtServiceCharge" CssClass="form-control" onchange="makeDecimal(this.id,2)"
                                    runat="server" TabIndex="14" MaxLength="9"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                Region</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblRegion" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                COT</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblCOT" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Multiple Submission</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblMultipleSubmission" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                General Document upload required</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblGenDoc" runat="server" CssClass="form-control"></asp:Label>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Description of work</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label class="form-control" ID="txtDescWork" runat="server" TextMode="MultiLine"
                                    Height="100px" TabIndex="19"></asp:Label>
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <small>Maximum Characters
                                        <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Remarks If Any</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label class="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine"
                                    Height="100px" TabIndex="20"></asp:Label>
                                <div class="chrtr_lmt">
                                    <small>Maximum Characters
                                        <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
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
                                <asp:Label ID="txtTenderReq" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderReqTimeFr" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Request of Tender Document To</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderReqTo" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderReqTimeTo" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                BOQ Creation date and time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtBOQCreationDate" runat="server" CssClass="form-control"> </asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtBOQCreationTime" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Bid Clarification Date and Time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtBidDate" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtBidTime" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Tender Closing Date and Time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderClosingDate" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderClosingTime" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Cost Bid Open date and time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtCostBidDate" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtCostBidTime" runat="server" CssClass="form-control"></asp:Label>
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
    <script type="text/javascript" language="javascript">
       
    </script>
</asp:Content>
