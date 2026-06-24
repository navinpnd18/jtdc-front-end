<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" validaterequest="false" maintainscrollpositiononpostback="true" inherits="AgentProfile, App_Web_agentmaster.aspx.d9beddf6" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script language="javascript" type="text/javascript">
        indicate = "true";
        MasterTitle = "Register Profile"
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="form-horizontal">
                        <h4 class="sml_hdng">
                            Agent Information</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                                    Agent Name</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtAgentName" TabIndex="1" runat="server" MaxLength="30"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtAgentName"
                                        ValidChars=" -">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                    Address</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" TabIndex="2" ID="txtAddress" runat="server" TextMode="MultiLine"
                                        Height="30px" MaxLength="400"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" TargetControlID="txtAddress"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" -,./">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                    Contact Person</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtContactPerson" TabIndex="3" CssClass="form-control" runat="server"
                                        MaxLength="25"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                        FilterType="Custom,LowercaseLetters,UppercaseLetters" TargetControlID="txtContactPerson"
                                        ValidChars="-">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                    Mobile No</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtMobileNo" TabIndex="4" CssClass="form-control" runat="server"
                                        MaxLength="10"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtMobileNo">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                                    Landline Number</label>
                                <div class="col-sm-1">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtLandlineSTDCode" TabIndex="5" runat="server" CssClass="form-control"
                                        Placeholder="STD Code" MaxLength="6">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtLandlineSTDCode">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" TabIndex="6" ID="txtContactNo" runat="server" Placeholder="Number"
                                        MaxLength="7">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtContactNo">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="txtFaxNo">
                                    Fax</label>
                                <div class="col-sm-1">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtFaxSTDCode" TabIndex="7" runat="server" CssClass="form-control"
                                        Placeholder="STD Code" MaxLength="6">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtFaxSTDCode">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtFaxNo" TabIndex="8" CssClass="form-control" runat="server" Placeholder="Number"
                                        MaxLength="10"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtFaxNo">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                    Email Id</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtEmailId" TabIndex="9" CssClass="form-control" runat="server"
                                        MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" TargetControlID="txtEmailId"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars="@_.-">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                    Registration No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtRegistrationNo" TabIndex="10" CssClass="form-control" runat="server"
                                        MaxLength="20"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" TargetControlID="txtRegistrationNo"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Identity No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtIdentiFicationNo" TabIndex="11" runat="server" CssClass="form-control"
                                        MaxLength="20"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtIdentiFicationNo"
                                        ValidChars="-">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Upload Document</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:FileUpload ID="FluIdentityUpld" TabIndex="12" runat="server" onChange="return previewIdentityFile();"
                                        CssClass="form-control" />
                                    <span class="requireed">*</span>
                                    <asp:HiddenField ID="hdnflUplIdentity" runat="server" />
                                    <asp:Label ID="Label1" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%-- <a id="anchIdentity" runat="server" visible="false" class="btn btn-xs bigger btn-info"
                                        target="_blank" title="View Document"></a>--%>
                                    <asp:LinkButton ID="DownloadLnk_Identity" OnClick="DownloadLnk_Identity_Click" Visible="false"
                                        class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                                    <%-- <asp:Label ID="lblIdentityUpld"  runat="server" ForeColor="Blue"></asp:Label>--%>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Service Tax No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtserviceTaxNo" TabIndex="13" runat="server" CssClass="form-control"
                                        MaxLength="20"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" Enabled="True"
                                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtserviceTaxNo"
                                        ValidChars="-">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Upload ServiceTax Document</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:FileUpload ID="fileUpService" TabIndex="14" runat="server" onChange="return previewFile();"
                                        CssClass="form-control" />
                                    <span class="requireed">*</span>
                                    <asp:Label ID="Label2" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%-- <a id="anchServiceTax" runat="server" visible="false" class="btn btn-xs bigger btn-info"
                                        target="_blank" title="View Document"></a>--%>
                                    <asp:LinkButton ID="DownloadLnk_ServiceTax" OnClick="DownloadLnk_ServiceTax_Click"
                                        Visible="false" class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server"
                                        ToolTip="Download Document">Download Link</asp:LinkButton>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Pan Card No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtPanNo" TabIndex="15" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" Enabled="True"
                                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtPanNo"
                                        ValidChars="-">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Upload Pan Card Document</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:FileUpload ID="fileupPanCard" TabIndex="16" runat="server" CssClass="form-control"
                                        onChange="return previewPanFile();" />
                                    <span class="requireed">*</span>
                                    <asp:Label ID="Label3" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%--   <a id="anchPanCard" runat="server" visible="false" class="btn btn-xs bigger btn-info"
                                        target="_blank" title="View Document"></a>--%>
                                    <asp:LinkButton ID="DownloadLnk_PanCard" OnClick="DownloadLnk_PanCard_Click" Visible="false"
                                        class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Labour License No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtLabour" TabIndex="17" runat="server" CssClass="form-control"
                                        MaxLength="20"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" runat="server" Enabled="True"
                                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtLabour"
                                        ValidChars="-">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Upload Labour License Document</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:FileUpload ID="fileLabour" TabIndex="18" runat="server" CssClass="form-control"
                                        onChange="return previewlabourFile();" />
                                    <span class="requireed">*</span>
                                    <asp:Label ID="Label4" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%--<a id="anchLabour" visible="false" runat="server" class="btn btn-xs bigger btn-info"
                                        target="_blank" title="View Document"></a>--%>
                                    <asp:LinkButton ID="DownloadLnk_Labour" OnClick="DownloadLnk_Labour_Click" Visible="false"
                                        class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Other No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtOther" runat="server" TabIndex="19" CssClass="form-control" MaxLength="20"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" runat="server" Enabled="True"
                                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtOther"
                                        ValidChars="-">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Upload Other Document</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:FileUpload ID="fileOther" TabIndex="20" runat="server" CssClass="form-control"
                                        onChange="return previewOtherFile();" />
                                    <asp:Label ID="Label5" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%--  <a id="anchOther" runat="server" visible="false" class="btn btn-xs bigger btn-info"
                                        target="_blank" title="View Document"></a>--%>
                                    <asp:LinkButton ID="DownloadLnk_Other" OnClick="DownloadLnk_Other_Click" Visible="false"
                                        class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                                </div>
                            </div>
                            <div class="form-group">
                                <%--<label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            Location</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control" TabIndex="14">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>--%>
                                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                    Details of Vehicle Fleet</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtVehicleFleetDetails" TabIndex="21" runat="server"
                                        TextMode="MultiLine" Height="30px" MaxLength="400"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span1" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                    <asp:HiddenField ID="hdnRemanCharFleet" runat="server" />
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                    PIN</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtPIN" runat="server" TabIndex="22" MaxLength="6">
                                    </asp:TextBox>
                                    <span class="requireed">*</span>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtPIN">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                            </div>
                        </div>
                        <div id="divContract">
                            <h4 class="sml_hdng">
                                Agreement Information</h4>
                            <div class="well well-sm custom_color">
                                <div class="form-group">
                                    <label class="col-sm-2 control-label no-padding-right">
                                        Contract From</label>
                                    <div class="col-sm-4">
                                        <span class="colon">:</span>
                                        <div class="input-group" style="width: 100%">
                                            <asp:TextBox ID="txtContratcFrom" runat="server" TabIndex="23" Style="cursor: pointer"
                                                CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>
                                        <span class="requireed">*</span>
                                    </div>
                                    <label class="col-sm-2 control-label no-padding-right">
                                        Contract Upto</label>
                                    <div class="col-sm-4">
                                        <span class="colon">:</span>
                                        <div class="input-group" style="width: 100%">
                                            <asp:TextBox ID="txtContractTo" runat="server" TabIndex="24" Style="cursor: pointer"
                                                CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>
                                        <span class="requireed">*</span>
                                    </div>
                                </div>
                                <div class="form-group" id="divAgreement">
                                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                        Contract Agreement No.</label>
                                    <div class="col-sm-4">
                                        <span class="colon">:</span>
                                        <asp:TextBox ID="txtContractAgreementNo" TabIndex="25" CssClass="form-control" runat="server"
                                            MaxLength="10"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" TargetControlID="txtContractAgreementNo"
                                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                            FilterMode="ValidChars" ValidChars="">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Bank Information</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="txtAccountNo">
                                    Account No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtAccountNo" MaxLength="20" runat="server"
                                        TabIndex="26">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtAccountNo">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="ddlBankName">
                                    Bank Name</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:DropDownList ID="ddlBankName" runat="server" CssClass="form-control" TabIndex="27">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="txtLocation">
                                    Branch Name</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtBranch" MaxLength="20" runat="server" TabIndex="28">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" TargetControlID="txtBranch"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" -,./">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                                    IFSC Code</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtIFSCCode" MaxLength="20" runat="server"
                                        TabIndex="29">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" TargetControlID="txtIFSCCode"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Detail of Facilities provided to Tourists</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <div class="col-sm-12">
                                    <CKEditor:CKEditorControl ID="CKEditor1" TabIndex="30" BasePath="../ckeditor/" runat="server"></CKEditor:CKEditorControl>
                                    <asp:TextBox ID="TextBox1" TextMode="MultiLine" Style="display: none" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    TabIndex="31" OnClick="btnSubmit_Click" OnClientClick="return validate();" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="32" OnClick="btnReset_Click" />
                                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnSerImg" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnPanImg" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnLicImg" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnOtherImg" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnidentity" runat="server" Value="0" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <%-- <asp:AsyncPostBackTrigger ControlID = "FluIdentityUpld"
          EventName = "Click" />--%>
                    <asp:PostBackTrigger ControlID="btnSubmit" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </div>
    <!-- Modal 1-->
    <%--<div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H1">
                        Agent Registration</h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
                        <table>
                            <tr>
                                <td colspan="2">
                                    Agent Registered Successfully
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    Your Registration No. is TAK2203002
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    &nbsp;
                                </td>
                                <td colspan="2">
                                    &nbsp;
                                </td>
                                <td colspan="2">
                                    <a href="AgentMasterView.aspx?linkm=G2&linkn=6&btn=1&tab=1" class="btn btn-success btn-sm">
                                        Ok</a>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>--%>
    <script type="text/javascript" language="javascript">

        function pageLoad() {

            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 400, 'Span2');

            $("#mainContent_txtVehicleFleetDetails").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtVehicleFleetDetails'), 400, 'Span1');
        }


        function chkFileSize(id, sizeInKb, sizeInMb, type) {
            var message = '';
            if (type == 1) {
                message = 'File size exceeds ' + sizeInKb + 'KB.';

                var fileSize_inKB = Math.round(($("#" + id)[0].files[0].size / 1024));

                if (fileSize_inKB > sizeInKb) {


                    alert(message);
                    $("#" + id).val('');
                    $("#" + id).focus();
                    //scrollToPosition(id);
                    return false;
                }

                else {
                    return true;
                }




            }
            else {


                message = 'File size exceeds ' + sizeInMb + 'MB.';

                var fileSize_inMB = Math.round(($("#" + id)[0].files[0].size / (1024 * 1024)));



                if (fileSize_inMB > sizeInMb) {


                    alert(message);
                    $("#" + id).val('');
                    $("#" + id).focus();
                    //scrollToPosition(id);
                    return false;

                }
                else {
                    return true;
                }


            }




        }
        function checkForFileType(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['pdf', 'doc', 'docx'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose pdf,doc,docx file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }
        function previewIdentityFile() {



            var file = document.querySelector('#<%=FluIdentityUpld.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=FluIdentityUpld.ClientID %>');


            if (checkForFileType(FuControl)) {

                if (!chkFileSize('mainContent_FluIdentityUpld', 1, 5, 2)) {

                    return false;

                }

                else {
                    return true;

                }

            }

            else {

                return false;
            }

        }


        function previewFile() {



            var file = document.querySelector('#<%=fileUpService.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=fileUpService.ClientID %>');


            if (checkForFileType(FuControl)) {

                if (!chkFileSize('mainContent_fileUpService', 1, 5, 2)) {

                    return false;

                }

                else {
                    return true;

                }

            }

            else {

                return false;
            }

        }

        function previewPanFile() {



            var file = document.querySelector('#<%=fileupPanCard.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=fileupPanCard.ClientID %>');


            if (checkForFileType(FuControl)) {

                if (!chkFileSize('mainContent_fileupPanCard', 1, 5, 2)) {

                    return false;

                }

                else {
                    return true;

                }

            }

            else {

                return false;
            }

        }
        function previewlabourFile() {



            var file = document.querySelector('#<%=fileLabour.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=fileLabour.ClientID %>');


            if (checkForFileType(FuControl)) {

                if (!chkFileSize('mainContent_fileLabour', 1, 5, 2)) {

                    return false;

                }

                else {
                    return true;

                }

            }

            else {

                return false;
            }

        }

        function previewOtherFile() {



            var file = document.querySelector('#<%=fileOther.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=fileOther.ClientID %>');


            if (checkForFileType(FuControl)) {

                if (!chkFileSize('mainContent_fileOther', 1, 5, 2)) {

                    return false;

                }

                else {
                    return true;

                }

            }

            else {

                return false;
            }

        }
        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        });

        function validate() {
            if (!BlankTextBox('mainContent_txtAgentName', 'Agent Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAgentName')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtContactPerson', 'Contact Person')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContactPerson')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtMobileNo', 'Mobile Number')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtMobileNo')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtEmailId', 'Email Id')) {
                return false;
            };
            if (!ValidateEmail('mainContent_txtEmailId')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtRegistrationNo', 'Registration No.')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtRegistrationNo')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtIdentiFicationNo', 'Identity Number')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtIdentiFicationNo')) {
                return false;
            };
            if (document.getElementById('mainContent_hdnidentity').value == "0") {
                if ($('#mainContent_FluIdentityUpld').get(0).files.length == 0) {
                    alert("Please Upload Document");
                    $('#mainContent_FluIdentityUpld').focus();
                    return false;
                };
            }
            if (!BlankTextBox('mainContent_txtserviceTaxNo', 'Service Tax No.')) {
                return false;
            };

            if (!IsSpecialCharacter1stPalce('mainContent_txtserviceTaxNo')) {
                return false;
            };
            if (document.getElementById('mainContent_hdnSerImg').value == "0") {
                if ($('#mainContent_fileUpService').get(0).files.length == 0) {
                    alert("Please Upload ServiceTax Document");
                    $('#mainContent_fileUpService').focus();
                    return false;
                };
            }


            if (!BlankTextBox('mainContent_txtPanNo', 'Pan Card No.')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPanNo')) {
                return false;
            };
            if (document.getElementById('mainContent_hdnPanImg').value == "0") {
                if ($('#mainContent_fileupPanCard').get(0).files.length == 0) {
                    alert("Please Upload Pan Card Document");
                    $('#mainContent_fileupPanCard').focus();
                    return false;
                };

            }
            if (!BlankTextBox('mainContent_txtLabour', 'Labour License No.')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtLabour')) {
                return false;
            };
            if (document.getElementById('mainContent_hdnLicImg').value == "0") {
                if ($('#mainContent_fileLabour').get(0).files.length == 0) {
                    alert("Please Upload Labour License Document");
                    $('#mainContent_fileLabour').focus();
                    return false;
                };
            }

            if (!IsSpecialCharacter1stPalce('mainContent_txtOther')) {
                return false;
            };
            //            if (!ValidateDropdown('mainContent_ddlState', 'State')) {
            //                return false;
            //            };
            //            if (!ValidateDropdown('mainContent_ddlDistrict', 'District')) {
            //                return false;
            //            };
            //            if (!ValidateDropdown('mainContent_ddlLocation', 'Location')) {
            //                return false;
            //            };
            if (!BlankTextBox('mainContent_txtPIN', 'Pin')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPIN')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtVehicleFleetDetails', 'Details of Vehicle Fleet')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtVehicleFleetDetails')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtContratcFrom', 'Contract From')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContratcFrom')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtContractTo', 'Contract Upto')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContractTo')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtContractAgreementNo', 'Contract Agreement No.')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContractAgreementNo')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtAccountNo', 'Account No.')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAccountNo')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlBankName', 'Bank Name')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtBranch', 'Branch Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtBranch')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtIFSCCode', 'IFSC Code')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtIFSCCode')) {
                return false;
            };
            var idname = $("#mainContent_CKEditor1").attr('id');
            var editor = CKEDITOR.instances[idname];
            var ckValue = editor.getData().trim();
            if (ckValue.length === 0) {
                alert('Please enter Detail of Facilities provided to Tourists');
                editor.focus();
                return false;
            }
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
            if (document.getElementById('mainContent_hdnId').value == "0") {
                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if (document.getElementById('mainContent_hdnId').value != "0") {
                if (!confirm('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        }
    </script>
</asp:Content>
