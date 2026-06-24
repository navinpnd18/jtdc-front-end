<%@ page language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="NewCorrigendum" CodeFile="NewCorrigendum.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "New Corrigendum";
        $(document).ready(function () {
            var elem = $("#mainContent_lblDescription");
            $("#mainContent_txtDescWork").limiter(400, elem);
            var elem = $("#mainContent_lblRemarks");
            $("#mainContent_txtRemarks").limiter(400, elem);
        });
       
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <h4 class="sml_hdng">
                    Tender Header</h4>
                <h4 class="sml_hdng">
                    Tender Details</h4>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Estimated Cost</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtEstimatedCost" CssClass="form-control" runat="server" onchange="makeDecimal(this.id,2)"
                            TabIndex="11" MaxLength="9"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                            TargetControlID="txtEstimatedCost" FilterType="Numbers,Custom" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        EMD</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtEMD" CssClass="form-control" runat="server" TabIndex="12" onchange="makeDecimal(this.id,2)"
                            MaxLength="9"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                            TargetControlID="txtEMD" FilterType="Numbers,Custom" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Cost of BOQ</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtCostofBOQ" CssClass="form-control" runat="server" TabIndex="13"
                            onchange="makeDecimal(this.id,2)" MaxLength="9"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                            TargetControlID="txtCostofBOQ" FilterType="Numbers,Custom" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Service Charge</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtServiceCharge" CssClass="form-control" runat="server" TabIndex="14"
                            onchange="makeDecimal(this.id,2)" MaxLength="9"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                            TargetControlID="txtServiceCharge" FilterType="Numbers,Custom" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        General Document upload required</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:RadioButtonList ID="rbtnGenDoc" RepeatDirection="Horizontal" runat="server"
                            TabIndex="18">
                            <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                            <asp:ListItem Value="2">No</asp:ListItem>
                        </asp:RadioButtonList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        Description of work</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtDescWork" runat="server" TextMode="MultiLine"
                            Height="70px" TabIndex="19"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" Enabled="True"
                            TargetControlID="txtDescWork" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                            ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                            <small>Maximum Characters
                                <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
                        <asp:HiddenField ID="hdnRemainChar" runat="server" />
                    </div>
                </div>
                <h4 class="sml_hdng">
                    Tender Dates</h4>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Request of Tender Document From</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtTenderReq" runat="server" CssClass="form-control date-picker"
                                onkeypress="return false;" data-date-format="dd-M-yyyy" TabIndex="21"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtTenderReqTimeFr" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
                                TabIndex="22"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Request of Tender Document To</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtTenderReqTo" onkeypress="return false;" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" TabIndex="23"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtTenderReqTimeTo" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
                                TabIndex="24"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        BOQ Creation date and time</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtBOQCreationDate" runat="server" CssClass="form-control date-picker"
                                TabIndex="25" data-date-format="dd-M-yyyy" onkeypress="return false;"> </asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtBOQCreationTime" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
                                TabIndex="26"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Bid Clarification Date and Time</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtBidDate" runat="server" onkeypress="return false;" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" TabIndex="27"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtBidTime" runat="server" onkeypress="return false;" class="form-control input-small timepicker1"
                                TabIndex="28"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Tender Closing Date and Time</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtTenderClosingDate" runat="server" CssClass="form-control date-picker"
                                TabIndex="29" data-date-format="dd-M-yyyy" onkeypress="return false;"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtTenderClosingTime" onkeypress="return false;" runat="server"
                                class="form-control input-small timepicker1" TabIndex="30"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        General Bid Open date and time</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtGenBidDate" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" TabIndex="31"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtGenBidTime" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
                                TabIndex="32"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Technical Bid Open date and time</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtTechBidDate" onkeypress="return false;" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" TabIndex="33"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtTechBidTime" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
                                TabIndex="34"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Cost Bid Open date and time</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtCostBidDate" onkeypress="return false;" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" TabIndex="35"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtCostBidTime" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
                                TabIndex="36"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Reference No</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control" TabIndex="33"></asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div id="uploadDiv" runat="server">
                    <h4 class="sml_hdng">
                        Upload Document</h4>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                            Corrigedum File</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:FileUpload ID="fupFile" runat="server" class="form-control" TabIndex="1" />
                            <asp:Label ID="lblFluphoto" runat="server"></asp:Label>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Remarks</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtCorrRemarks" CssClass="form-control" runat="server" TabIndex="2"
                                MaxLength="500"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                TargetControlID="txtCorrRemarks" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom"
                                ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:UpdatePanel ID="u1" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnCreate" CssClass="btn btn-success btn-sm" runat="server" Text="Create"
                                    TabIndex="37" OnClick="btnCreate_Click" />
                                <%--<asp:Button ID="btnUpload" CssClass="btn btn-success btn-sm" runat="server" Text="Upload"
                                    OnClick="btnUpload_Click" TabIndex="38" />--%>
                                <asp:Button ID="btnTReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="39" OnClick="btnReset_Click" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnCreate" />
                                <asp:PostBackTrigger ControlID="btnUpload" />
                                <asp:PostBackTrigger ControlID="btnTReset" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                </div>
                <%-- </ContentTemplate>
                </asp:UpdatePanel>--%>
            </div>
        </div>
    </div>
    <script language="javascript" type="text/javascript">
        $("#mainContent_btnFinish").click(function (e) {
            if (Validate() == false)
                return false;
            else
                return true;
        });
        $("#mainContent_btnCreate").click(function (e) {
            if (Validate() == false)
                return false;
            else
                return true;
        });
        function Validate() {

            if (!BlankTextBox('mainContent_txtEstimatedCost', 'Estimated Cost')) {
                $("#mainContent_txtEstimatedCost").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtEstimatedCost', 'txtEstimatedCost')) {
                $("#mainContent_txtEstimatedCost").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtCostofBOQ', 'Cost of BOQ')) {
                $("#mainContent_txtCostofBOQ").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtCostofBOQ', 'Cost of BOQ')) {
                $("#mainContent_txtCostofBOQ").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtServiceCharge', 'Service Charge')) {
                $("#mainContent_txtServiceCharge").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtServiceCharge', 'Service Charge')) {
                $("#mainContent_txtServiceCharge").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtDescWork', 'Description of work')) {
                $("#mainContent_txtDescWork").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtDescWork')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtTenderReq', 'Request of Tender Document From')) {
                $("#mainContent_txtTenderReq").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTimeFr', 'Request of Tender Document Time From')) {
                $("#mainContent_txtTenderReqTimeFr").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTo', 'Request of Tender Document To')) {
                $("#mainContent_txtTenderReqTo").focus()
                return false;
            }
            if (!CompareDateRange('mainContent_txtTenderReq', 'mainContent_txtTenderReqTo', 'Request of Tender Document From', 'Request of Tender Document To')) {
                $("#mainContent_txtTenderReqTo").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTimeTo', 'Request of Tender Document Time To')) {
                $("#mainContent_txtTenderReqTimeTo").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtBOQCreationDate', 'BOQ Creation Date')) {
                $("#mainContent_txtBOQCreationDate").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtBOQCreationTime', 'BOQ Creation Time')) {
                $("#mainContent_txtBOQCreationTime").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtBidDate', 'Bid Clarification Date')) {
                $("#mainContent_txtBidDate").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtBidTime', 'Bid Clarification Time')) {
                $("#mainContent_txtBidTime").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderClosingDate', 'Tender Closing Date')) {
                $("#mainContent_txtTenderClosingDate").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderClosingTime', 'Tender Closing Time')) {
                $("#mainContent_txtTenderClosingTime").focus()
                return false;
            }
            //            if (!BlankTextBox('mainContent_txtGenBidDate', 'General Bid Open Date')) {
            //                $("#mainContent_txtGenBidDate").focus()
            //                return false;
            //            }
            //            if (!BlankTextBox('mainContent_txtGenBidTime', 'General Bid Open Time')) {
            //                $("#mainContent_txtGenBidTime").focus()
            //                return false;
            //            }
            //            if (!BlankTextBox('mainContent_txtTechBidDate', 'Technical Bid Open Date')) {
            //                $("#mainContent_txtTechBidDate").focus()
            //                return false;
            //            }
            //            if (!BlankTextBox('mainContent_txtTechBidTime', 'Technical Bid Open Time')) {
            //                $("#mainContent_txtTechBidTime").focus()
            //                return false;
            //            }
            if (!BlankTextBox('mainContent_txtCostBidDate', 'Cost Bid Open Date')) {
                $("#mainContent_txtCostBidDate").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtCostBidTime', 'Cost Bid Open Time')) {
                $("#mainContent_txtCostBidTime").focus()
                return false;
            }

            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        }
    </script>
</asp:Content>
