<%@ page language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ViewCoverTender" CodeFile="ViewCoverTender.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../js/custom.js" type="text/javascript"></script>
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Single Bid Open Tender";
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
           
                <h4 class="sml_hdng">
                    Tender Header</h4>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Tender Creation Date</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtTenderDate" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                runat="server" TabIndex="1" onkeypress="return false"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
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
                        <asp:TextBox ID="txtWorkNo" CssClass="form-control" runat="server" TabIndex="3" MaxLength="100"></asp:TextBox>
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
                        <asp:DropDownList ID="ddlProcurementId" runat="server" CssClass="form-control" TabIndex="4">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">A</asp:ListItem>
                            <asp:ListItem Value="2">B</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                        No of stages</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtNoofStages" CssClass="form-control" runat="server" TabIndex="5"
                            MaxLength="2"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                            TargetControlID="txtNoofStages" FilterType="Numbers">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Document Category</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlDocCatId" runat="server" CssClass="form-control" TabIndex="6">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">A</asp:ListItem>
                            <asp:ListItem Value="2">B</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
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
                            MaxLength="16"></asp:TextBox>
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
                        <asp:TextBox class="form-control" ID="txtEmailId" runat="server" TabIndex="9" MaxLength="50"> </asp:TextBox>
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
                        <asp:TextBox class="form-control" ID="txtPhoneNo" runat="server" TabIndex="10" MaxLength="16"> </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                            TargetControlID="txtPhoneNo" FilterType="Numbers,Custom" ValidChars="+-">
                        </cc1:FilteredTextBoxExtender>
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
                        <asp:TextBox ID="txtEstimatedCost" CssClass="form-control" runat="server" TabIndex="11"
                            MaxLength="9" onchange="makeDecimal(this.id,2)" ></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                            TargetControlID="txtEstimatedCost" FilterType="Numbers,Custom" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        EMD</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtEMD" CssClass="form-control" runat="server" TabIndex="12" onchange="makeDecimal(this.id,2)" MaxLength="9"></asp:TextBox>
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
                        <asp:TextBox ID="txtCostofBOQ" CssClass="form-control" onchange="makeDecimal(this.id,2)" runat="server" TabIndex="13"
                            MaxLength="9"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                            TargetControlID="txtCostofBOQ" FilterType="Numbers,Custom" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Service Charge</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtServiceCharge" CssClass="form-control" onchange="makeDecimal(this.id,2)" runat="server" TabIndex="14"
                            MaxLength="9"></asp:TextBox>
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
                            Height="100px" TabIndex="19"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" Enabled="True"
                            TargetControlID="txtDescWork" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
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
                        <asp:TextBox class="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine"
                            Height="100px" TabIndex="20"></asp:TextBox>
                        <%--<span class="requireed">*</span>--%>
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
                        Cost Bid Open date and time</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <div class="input-group" style="width: 100%">
                            <asp:TextBox ID="txtCostBidDate" onkeypress="return false;" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" TabIndex="31"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                    </div>
                    <div class="col-sm-2">
                        <div class="input-group timepicker">
                            <asp:TextBox ID="txtCostBidTime" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
                                TabIndex="32"></asp:TextBox>
                            <%--<input type="text" class="form-control input-small timepicker1" />--%>
                            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
               
                
                  <div id="error-messages" style="display:none;"></div>
            </div>
        </div>
    </div>
</asp:Content>
