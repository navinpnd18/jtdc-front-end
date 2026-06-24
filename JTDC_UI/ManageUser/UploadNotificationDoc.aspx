<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ManageUser_UploadNotificationDoc" CodeFile="UploadNotificationDoc.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Upload Document"
        function pageLoad() {
            $(function () {
                $('#<%=ddlCatgory.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            $("#mainContent_txtDescrp").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            $('#<%=btnSubmit.ClientID%>').click(function (e) {
                if (!ValidateDropdown('<%=ddlCatgory.ClientID%>', 'Category Name')) {
                    $('#mainContent_ddlCatgory_chzn_anc').focus();
                    return false;
                }
//                if ($("#mainContent_rdbAplCblFor :radio:checked").length == 0) {
//                    alert('Please select Applicable For');
//                    return false;
//                }
                var res = $('#mainContent_hdnMaxFileSize').val().split('~');
                if (($("#mainContent_flUpld").val() == '') && ($.trim($('#<%=btnSubmit.ClientID%>').val()) == "Submit")) {
                    alert('Please Upload Document');
                    $("#mainContent_flUpld").focus();
                    return false;
                }
                if ($("#mainContent_flUpld").val() != '') {

                    if (!Checkfiles($("#mainContent_flUpld").val())) {
                        alert($("#mainContent_lblUpldFileMsg").text());
                        $("#mainContent_flUpld").focus();
                        return false;
                    }
                    var Upload_File = document.getElementById('<%= flUpld.ClientID %>');
                    if (Upload_File.files[0].size > res[0]) {
                        alert('Upload file size can not be greater than' + " " + res[1]);
                        $("#mainContent_flUpld").focus();
                        return false;
                    }
                }
                if (!BlankTextBox('<%=txtIssueDate.ClientID%>', 'Issue Date')) {
                    return false;
                }
                if (!BlankTextBox('<%=txtLetterNo.ClientID%>', 'Letter No.')) {
                    return false;
                }
                if (!IsSpecialCharacter1stPalce('<%=txtLetterNo.ClientID%>')) {
                    return false;
                }
                if (!BlankTextBox('<%=txtDescrp.ClientID%>', 'Description')) {
                    return false;
                }
                if ($("#mainContent_txtDescrp").val() != "") {
                    if (!IsSpecialCharacter1stPalce('<%=txtDescrp.ClientID%>')) {
                        return false;
                    }
                }
                return ConfirmAction('<%=btnSubmit.ClientID%>')
            });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        }
        // *************************Function for check file extension *************************************************
        function Checkfiles(fileName) {
            var ext = fileName.substring(fileName.lastIndexOf('.') + 1).toUpperCase();
            if (ext == "PDF" || ext == "JPG" || ext == "JPEG" || ext == "DOC" || ext == "DOCX" || ext == "XLS" || ext == "XLSX") {
                return true;
            }
            else {
                return false;
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:Panel ID="Pnl" runat="server" DefaultButton="btnSubmit">
        <div class="form-horizontal">
            <div class="addTable">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Category Name</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlCatgory" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
               <%-- <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Applicable For</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:RadioButtonList ID="rdbAplCblFor" runat="server" RepeatColumns="3" RepeatDirection="Horizontal"
                            RepeatLayout="Flow">
                            <asp:ListItem Value="1" Text="&nbsp;Citizen&nbsp"></asp:ListItem>
                            <asp:ListItem Value="2" Text="&nbsp;Officers&nbsp"></asp:ListItem>
                            <asp:ListItem Value="3" Text="&nbsp;Both&nbsp" Selected="True"></asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>--%>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Upload Document</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:FileUpload ID="flUpld" runat="server" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnSubmit" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <span style="color: Red;">
                            <asp:Label runat="server" ID="lblUpldFileMsg" Text=""></asp:Label>
                        </span>
                        <asp:HiddenField ID="hdnPrevUpldFile" runat="server" />
                       <%--<asp:HyperLink ID="hrpUpldFile" runat="server" Font-Bold="True" ForeColor="#6666FF" Target="_blank"
                                            ToolTip="Replace this file with browing anthor file."></asp:HyperLink>--%>
                                         <asp:LinkButton ID="DownloadLnk"  OnClick="Download_Click"  class="btn  btn-xs bigger btn-info"
                            Font-Underline="false" runat="server" Visible="false" ToolTip="Download Link">Download Link
                          </asp:LinkButton>     
                                            <br />
                        <span class="requireed">*</span>
                        <asp:HiddenField ID="hdnMaxFileSize" runat="server" />
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Issue Date</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <div class="input-group">
                            <asp:TextBox ID="txtIssueDate" style="cursor:pointer" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy"></asp:TextBox>
                            <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Letter No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtLetterNo" runat="server" MaxLength="50" CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="txtLetterNo_FltrTxtBoxExtndr" runat="server" Enabled="True"
                            TargetControlID="txtLetterNo" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers"
                            ValidChars="&.-()/ ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right">
                        Description</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtDescrp" CssClass="form-control" runat="server" TextMode="MultiLine">
                        </asp:TextBox>
                        <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-10 col-sm-offset-2 col-lg-offset-1" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            OnClick="btnReset_Click" />
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
