<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="createThreeBidOpenTender" CodeFile="createThreeBidOpenTender.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Three Bid Open Tender";
    </script>
    <script type="text/javascript">

        indicate = true;
        MasterTitle = "Three Bid Open Tender";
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
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Tender Creation Date</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtTenderDate" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                runat="server" TabIndex="1" onkeypress="return false"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtCreationTime" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
                                TabIndex="22"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Tender Number</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtTenderNo" CssClass="form-control" runat="server" TabIndex="2"
                            MaxLength="100"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                            TargetControlID="txtTenderNo" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                            ValidChars=".-/">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Work No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtWorkNo" CssClass="form-control" runat="server" TabIndex="3" MaxLength="50"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                            TargetControlID="txtWorkNo" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                            ValidChars=".-/">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Tender Type</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtTenderType" runat="server" CssClass="form-control" TabIndex="4"></asp:TextBox>
                        <%--<asp:DropDownList ID="ddlProcurementId" runat="server" CssClass="form-control" TabIndex="4">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">A</asp:ListItem>
                            <asp:ListItem Value="2">B</asp:ListItem>
                        </asp:DropDownList>--%>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                        No of stages</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtNoofStages" CssClass="form-control" runat="server" TabIndex="5"
                            ReadOnly="true" MaxLength="2"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                            TargetControlID="txtNoofStages" FilterType="Numbers">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <%-- <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Document Category</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlDocCatId" runat="server" CssClass="form-control" TabIndex="6">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">Common For Tender</asp:ListItem>
                            <asp:ListItem Value="2">Award Template</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>--%>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Tender Category</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtTenderCalledFor" CssClass="form-control" runat="server" TabIndex="7"
                            MaxLength="100"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                            TargetControlID="txtTenderCalledFor" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                            ValidChars=". ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Mobile No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="8"
                            MaxLength="10"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                            TargetControlID="txtMobileNo" FilterType="Numbers">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        Email ID</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtEmailId" runat="server" TabIndex="9" MaxLength="100"> </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True"
                            TargetControlID="txtEmailId" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                            ValidChars=".-_@">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        Phone No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtPhoneNo" runat="server" TabIndex="10" MaxLength="14"> </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                            TargetControlID="txtPhoneNo" FilterType="Numbers,Custom" ValidChars="+-">
                        </cc1:FilteredTextBoxExtender>
                        <%--<span class="requireed">*</span>--%>
                    </div>
                </div>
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
                    <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                        Region</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-control" TabIndex="15">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">HQ,Ranchi</asp:ListItem>
                            <asp:ListItem Value="2">Netrahat</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        COT</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlCOT" runat="server" CssClass="form-control" TabIndex="16">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">Civil</asp:ListItem>
                            <asp:ListItem Value="2">Electrical</asp:ListItem>
                            <asp:ListItem Value="3">IT</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Multiple Submission</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:RadioButtonList ID="rbtnMultipleSubmission" RepeatDirection="Horizontal" runat="server"
                            TabIndex="17">
                            <asp:ListItem Value="1">Yes</asp:ListItem>
                            <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                        </asp:RadioButtonList>
                        <span class="requireed">*</span>
                    </div>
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
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        Description of work</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtDescWork" runat="server" TextMode="MultiLine"
                            Height="70px" TabIndex="19"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" Enabled="True"
                            TargetControlID="txtDescWork" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                            ValidChars=" .">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                            <small>Maximum Characters
                                <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
                        <asp:HiddenField ID="hdnRemainChar" runat="server" />
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        Remarks If Any</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine"
                            Height="70px" TabIndex="20"></asp:TextBox>
                        <%--<span class="requireed">*</span>--%>
                        <div class="chrtr_lmt">
                            <small>Maximum Characters
                                <asp:Label ID="lblRemarks" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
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
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnCreate" CssClass="btn btn-success btn-sm" runat="server" Text="Create and Show new"
                            TabIndex="37" OnClick="btnCreate_Click" />
                        <asp:Button ID="btnFinish" CssClass="btn btn-success btn-sm" runat="server" Text="Finish With Tender"
                            TabIndex="38" OnClick="btnFinish_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="39" OnClick="btnReset_Click" />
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
            var currentTime = new Date()
            var hours = currentTime.getHours()
            var minutes = currentTime.getMinutes()

            if (minutes < 10)
                minutes = "0" + minutes;

            var suffix = "AM";
            if (hours >= 12) {
                suffix = "PM";
                hours = hours - 12;
            }
            if (hours == 0) {
                hours = 12;
            }
            var current_time = hours + ":" + minutes + " " + suffix;
            var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
            var current_date = currentTime.getDate() + "-" + months[currentTime.getMonth()] + "-" + currentTime.getFullYear();
            if (!BlankTextBox('mainContent_txtTenderDate', 'Tender Creation Date')) {
                $("#mainContent_txtTenderDate").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtCreationTime', 'Tender Creation Time')) {
                $("#mainContent_txtCreationTime").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderNo', 'Tender Number')) {
                $("#mainContent_txtTenderNo").focus();
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtTenderNo')) {
                return false;
            }
            if (!BlankTextBox('mainContent_txtWorkNo', 'Work No.')) {
                $("#mainContent_txtWorkNo").focus();
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtWorkNo')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtTenderType', 'Tender Type')) {
                $("#mainContent_txtTenderType").focus();
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtTenderType')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtNoofStages', 'No of stages')) {
                $("#mainContent_txtNoofStages").focus();
                return false;
            }
            if (!ValidateDropdown('mainContent_ddlDocCatId', 'Document Category')) {
                $("#mainContent_ddlDocCatId").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderCalledFor', 'Tender Category')) {
                $("#mainContent_txtTenderCalledFor").focus();
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtTenderCalledFor')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtMobileNo', 'Mobile No.')) {
                $("#mainContent_txtMobileNo").focus();
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtMobileNo')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtEmailId', 'Email ID')) {
                $("#mainContent_txtEmailId").focus();
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtEmailId')) {
                return false;
            };
            if (!ValidateEmail('mainContent_txtEmailId')) {
                $("#mainContent_txtEmailId").focus();
                return false;
            }
            if ($('#mainContent_txtPhoneNo').val() != '' && $('#mainContent_txtPhoneNo').len < 10) {
                alert("Please Enter Valid Phone No.!");
                $("#mainContent_txtPhoneNo").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtEstimatedCost', 'Estimated Cost')) {
                $("#mainContent_txtEstimatedCost").focus();
                return false;
            }
            if (!DecimalNumber('mainContent_txtEstimatedCost', 'txtEstimatedCost')) {
                $("#mainContent_txtEstimatedCost").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus();
                return false;
            }
            if (!DecimalNumber('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus();
                return false;
            }
            if (!DecimalNumber('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtCostofBOQ', 'Cost of BOQ')) {
                $("#mainContent_txtCostofBOQ").focus();
                return false;
            }
            if (!DecimalNumber('mainContent_txtCostofBOQ', 'Cost of BOQ')) {
                $("#mainContent_txtCostofBOQ").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtServiceCharge', 'Service Charge')) {
                $("#mainContent_txtServiceCharge").focus();
                return false;
            }
            if (!DecimalNumber('mainContent_txtServiceCharge', 'Service Charge')) {
                $("#mainContent_txtServiceCharge").focus();
                return false;
            }
            if (!ValidateDropdown('mainContent_ddlRegion', 'Region')) {
                $("#mainContent_ddlRegion").focus();
                return false;
            }
            if (!ValidateDropdown('mainContent_ddlCOT', 'COT')) {
                $("#mainContent_ddlCOT").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtDescWork', 'Description of work')) {
                $("#mainContent_txtDescWork").focus();
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtDescWork')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtTenderReq', 'Request of Tender Document From')) {
                $("#mainContent_txtTenderReq").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTimeFr', 'Request of Tender Document Time From')) {
                $("#mainContent_txtTenderReqTimeFr").focus();
                return false;
            }
            if ($('#mainContent_txtTenderReq').val() == current_date && $('#mainContent_txtTenderReqTimeFr').val() < current_time) {
                alert('Request of Tender Document Time From should not be less than current Time!');
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTo', 'Request of Tender Document To')) {
                $("#mainContent_txtTenderReqTo").focus();
                return false;
            }
            if (!CompareDateRange('mainContent_txtTenderReq', 'mainContent_txtTenderReqTo', 'Request of Tender Document From', 'Request of Tender Document To')) {
                $("#mainContent_txtTenderReqTo").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTimeTo', 'Request of Tender Document Time To')) {
                $("#mainContent_txtTenderReqTimeTo").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtBOQCreationDate', 'BOQ Creation Date')) {
                $("#mainContent_txtBOQCreationDate").focus();
                return false;
            }
            if (!CompareDateRange('mainContent_txtTenderReq', 'mainContent_txtBOQCreationDate', 'Request of Tender Document From', 'BOQ Creation Date')) {
                $("#mainContent_txtBOQCreationDate").focus();
                return false;
            }
            if (!CompareDateRange('mainContent_txtBOQCreationDate', 'mainContent_txtTenderReqTo', 'BOQ Creation Date', 'Request of Tender Document To')) {
                $("#mainContent_txtBOQCreationDate").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtBOQCreationTime', 'BOQ Creation Time')) {
                $("#mainContent_txtBOQCreationTime").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtBidDate', 'Bid Clarification Date')) {
                $("#mainContent_txtBidDate").focus();
                return false;
            }
            if (!CompareDateRange('mainContent_txtTenderReq', 'mainContent_txtBidDate', 'Request of Tender Document From', 'Bid Clarification Date')) {
                $("#mainContent_txtBidDate").focus();
                return false;
            }
            if (!CompareDateRange('mainContent_txtBidDate', 'mainContent_txtTenderReqTo', 'Bid Clarification Date', 'Request of Tender Document To')) {
                $("#mainContent_txtBidDate").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtBidTime', 'Bid Clarification Time')) {
                $("#mainContent_txtBidTime").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderClosingDate', 'Tender Closing Date')) {
                $("#mainContent_txtTenderClosingDate").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderClosingTime', 'Tender Closing Time')) {
                $("#mainContent_txtTenderClosingTime").focus()
                return false;
            }
            if (!CompareDateRange('mainContent_txtTenderReqTo', 'mainContent_txtTenderClosingDate', 'Request of Tender Document To', 'Tender Closing Date')) {
                $("#mainContent_txtTenderClosingDate").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtGenBidDate', 'General Bid Open Date')) {
                $("#mainContent_txtGenBidDate").focus();
                return false;
            }
            if (!CompareDateRange('mainContent_txtTenderClosingDate', 'mainContent_txtGenBidDate', 'Tender Closing Date', 'General Bid Open Date')) {
                $("#mainContent_txtTenderClosingDate").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtGenBidTime', 'General Bid Open Time')) {
                $("#mainContent_txtGenBidTime").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtTechBidDate', 'Technical Bid Open Date')) {
                $("#mainContent_txtTechBidDate").focus();
                return false;
            }
            if (!CompareDateRange('mainContent_txtGenBidDate', 'mainContent_txtTechBidDate', 'General Bid Open Date', 'Technical Bid Open Date')) {
                $("#mainContent_txtTenderClosingDate").focus();
                return false;
            }
            if (!BlankTextBox('mainContent_txtTechBidTime', 'Technical Bid Open Time')) {
                $("#mainContent_txtTechBidTime").focus();
                return false;
            }
            //            if (!BlankTextBox('mainContent_txtCostBidDate', 'Cost Bid Open Date')) {
            //                $("#mainContent_txtCostBidDate").focus();
            //                return false;
            //            }
            //            if (!BlankTextBox('mainContent_txtCostBidTime', 'Cost Bid Open Time')) {
            //                $("#mainContent_txtCostBidTime").focus();
            //                return false;
            //            }
            if (!CompareDateRange('mainContent_txtTechBidDate', 'mainContent_txtCostBidDate', 'Technical Bid Open Date', 'Cost Bid Open Date')) {
                $("#mainContent_txtTenderClosingDate").focus()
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
