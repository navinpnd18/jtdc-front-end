<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" validaterequest="false" inherits="ManageAgentProfile, App_Web_manageagentprofile.aspx.d9beddf6" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script language="javascript" type="text/javascript">
        indicate = "true";
        MasterTitle = "Manage Profile"
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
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
                                    <asp:DropDownList ID="ddlAgentName" runat="server" class="form-control" AutoPostBack="True"
                                        TabIndex="1" OnSelectedIndexChanged="ddlAgentName_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                                        <%--<asp:ListItem Value="1" Selected="True">Mahavir Agent Pvt. Ltd.</asp:ListItem>--%>
                                    </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                    Address</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtAddress" TabIndex="2" runat="server" TextMode="MultiLine"
                                        MaxLength="400"></asp:TextBox>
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
                                        Placeholder="STD Code">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtLandlineSTDCode">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtContactNo" TabIndex="6" runat="server" Placeholder="Number"
                                        MaxLength="20">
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
                                        Placeholder="STD Code" MaxLength="7">
                                    </asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                                        FilterType="Numbers" TargetControlID="txtFaxSTDCode">
                                    </cc1:FilteredTextBoxExtender>
                                </div>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtFaxNo" CssClass="form-control" TabIndex="8" runat="server" Placeholder="Number"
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
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                    Registration No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtRegistrationNo" TabIndex="10" CssClass="form-control" runat="server"
                                        MaxLength="20"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Identity No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtIdentiFicationNo" runat="server" TabIndex="11" CssClass="form-control"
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
                                    <asp:FileUpload ID="FluIdentityUpld" runat="server" TabIndex="12" onChange="return previewIdentityFile();"
                                        CssClass="form-control" />
                                    <span class="requireed">*</span>
                                    <asp:HiddenField ID="hdnflUplIdentity" runat="server" />
                                    <asp:Label ID="Label1" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%--  <a id="anchIdentity" runat="server" visible="false" class="btn btn-xs bigger btn-info"
                                        target="_blank" title="View Document"></a>--%>
                                    <asp:LinkButton ID="DownloadLnk_Identity" OnClick="DownloadLnk_Identity_Click" Visible="false"
                                        class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                    Service Tax No.</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtserviceTaxNo" runat="server" TabIndex="13" CssClass="form-control"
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
                                    <asp:FileUpload ID="fileUpService" runat="server" TabIndex="14" onChange="return previewFile();"
                                        CssClass="form-control" />
                                    <span class="requireed">*</span>
                                    <asp:Label ID="Label2" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%--  <a id="anchServiceTax" runat="server" visible="false" class="btn btn-xs bigger btn-info"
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
                                    <asp:TextBox ID="txtPanNo" runat="server" TabIndex="15" CssClass="form-control" MaxLength="20"></asp:TextBox>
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
                                    <asp:FileUpload ID="fileupPanCard" runat="server" TabIndex="16" CssClass="form-control"
                                        onChange="return previewPanFile();" />
                                    <span class="requireed">*</span>
                                    <asp:Label ID="Label3" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%--  <a id="anchPanCard" runat="server" visible="false" class="btn btn-xs bigger btn-info"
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
                                    <asp:TextBox ID="txtLabour" runat="server" TabIndex="17" CssClass="form-control"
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
                                    <%-- <a id="anchLabour" visible="false" runat="server" class="btn btn-xs bigger btn-info"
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
                                    <asp:FileUpload ID="fileOther" runat="server" TabIndex="20" CssClass="form-control"
                                        onChange="return previewOtherFile();" />
                                    <asp:Label ID="Label5" runat="server" Text="( Upload Only doc, docx or pdf files & file size must be within 5 MB )"
                                        ForeColor="Red"></asp:Label>
                                    <%--     <a id="anchOther" runat="server" visible="false" class="btn btn-xs bigger btn-info"
                                        target="_blank" title="View Document"></a>--%>
                                    <asp:LinkButton ID="DownloadLnk_Other" OnClick="DownloadLnk_Other_Click" Visible="false"
                                        class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                                </div>
                            </div>
                            <%--<div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            State</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="13">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="1">Jharkhand</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            District</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control" TabIndex="14"
                            AutoPostBack="True" onselectedindexchanged="ddlDistrict_SelectedIndexChanged">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>--%>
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
                                    <asp:TextBox class="form-control" ID="txtVehicleFleetDetails" runat="server" TextMode="MultiLine"
                                        Height="30px" TabIndex="21" MaxLength="400"></asp:TextBox>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span1" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                    <asp:HiddenField ID="hdnRemanCharFleet" runat="server" />
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                    PIN</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" TabIndex="22" ID="txtPIN" runat="server" MaxLength="6">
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
                                            <asp:TextBox ID="txtContratcFrom" TabIndex="23" Style="cursor: pointer" runat="server"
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
                                            <asp:TextBox ID="txtContractTo" TabIndex="24" runat="server" Style="cursor: pointer"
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
                                    <asp:TextBox class="form-control" ID="txtAccountNo" TabIndex="26" MaxLength="20"
                                        runat="server">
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
                                    <asp:DropDownList ID="ddlBankName" TabIndex="27" runat="server" CssClass="form-control">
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
                                    <asp:TextBox class="form-control" TabIndex="28" ID="txtBranch" MaxLength="20" runat="server">
                                    </asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 control-label no-padding-right" for="txtIFSCCode">
                                    IFSC Code</label>
                                <div class="col-sm-4">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" TabIndex="29" ID="txtIFSCCode" MaxLength="20" runat="server">
                                    </asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Detail of Facilities provided to Tourists</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <div class="col-sm-12">
                                    <CKEditor:CKEditorControl ID="CKEditor1" TabIndex="30" BasePath="../ckeditor/" runat="server">
                                    </CKEditor:CKEditorControl>
                                    <asp:TextBox ID="TextBox1" TextMode="MultiLine" Style="display: none" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" TabIndex="31" CssClass="btn btn-success btn-sm" runat="server"
                                    Text="Update" OnClick="btnSubmit_Click" OnClientClick="return validate();" />
                                <asp:Button ID="btnReset" TabIndex="32" CssClass="btn btn-danger btn-sm" runat="server"
                                    Text="Reset" OnClick="btnReset_Click" />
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
        Sys.Application.add_load(function () {

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        });


    </script>
</asp:Content>
