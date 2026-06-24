<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="TransferLicense.aspx.cs" Inherits="TransferLicense" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Transfer License"
        window.onload = function () {
            $('#mainContent_ddlHotel_chzn_anc').focus();
        }

        function pageLoad() {
            $(function () {
                $('#<%=ddlHotel.ClientID%>').chosen({ allow_single_deselect: true });
                if ($('#<%=ddlLessee.ClientID%>')) {
                    $('#<%=ddlLessee.ClientID%>').chosen({ allow_single_deselect: true });
                }
                $('#<%=ddlState.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlDistrict.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 250, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 250, 'Span2');
            //Client side validation for Submit button click
            $('#<%=btnTransfer.ClientID%>').click(function (e) {
                var cntrlId = GetFocusElement();
                if (cntrlId != '<%=btnCancel.ClientID%>') {
                    if (!ValidateDropdown('<%=ddlHotel.ClientID%>', 'Hotel')) {
                        $('#mainContent_ddlHotel_chzn_anc').focus();
                        return false;
                    }
                    if ($("#<%=rdblesseeTyp.ClientID%>").find(":checked").val() == "2") {
                        if (!ValidateDropdown('<%=ddlLessee.ClientID%>', 'License Holder')) {
                            $('#mainContent_ddlLessee_chzn_anc').focus();
                            return false;
                        }
                    }
                    if (!BlankTextBox('<%=txtLeaseeName.ClientID%>', 'Name')) {
                        return false;
                    }
                    if (!IsSpecialCharacter1stPalce('<%=txtLeaseeName.ClientID%>')) {
                        return false;
                    }
                    var strName = $('#mainContent_txtLeaseeName').val();
                    if (strName.indexOf('..') > -1) {
                        alert('Consecutive dots are not allowed !');
                        $('#mainContent_txtLeaseeName').focus();
                        return false;
                    }
                    if (!BlankTextBox('<%=txtMobNo.ClientID%>', 'Mobile No.')) {
                        return false;
                    }
                    if ($("#mainContent_txtMobNo").val() != "") {
                        if ($.trim($("#mainContent_txtMobNo").val()).length != 10) {
                            alert('Please enter 10 digit Mobile No.');
                            $('#mainContent_txtMobNo').focus();
                            return false;
                        }
                        if (($.trim($("#mainContent_txtMobNo").val()).length) == (($("#mainContent_txtMobNo").val()).split(/0/g).length - 1)) {
                            alert('Please enter valid Mobile No.');
                            $('#mainContent_txtMobNo').focus();
                            return false;
                        }
                    }
                    if (!BlankTextBox('<%=txtEmailId.ClientID%>', 'Email Id')) {
                        return false;
                    }
                    if (!IsSpecialCharacter1stPalce('<%=txtEmailId.ClientID%>')) {
                        return false;
                    }
                    if (!ValidateEmail('<%=txtEmailId.ClientID%>')) {
                        return false;
                    };
                    var strEmailId = $('#mainContent_txtEmailId').val();
                    if (strEmailId.indexOf('..') > -1) {
                        alert('Invalid Email ID');
                        $('#mainContent_txtEmailId').focus();
                        return false;
                    }
                    if (strEmailId.indexOf('__') > -1) {
                        alert('Invalid Email ID');
                        $('#mainContent_txtEmailId').focus();
                        return false;
                    }
                    if (!ValidateDropdown('<%=ddlState.ClientID%>', 'State')) {
                        $('#mainContent_ddlState_chzn_anc').focus();
                        return false;
                    }
                    if (!ValidateDropdown('<%=ddlDistrict.ClientID%>', 'District')) {
                        $('#mainContent_ddlDistrict_chzn_anc').focus();
                        return false;
                    }
                    if (!BlankTextBox('<%=txtAddress.ClientID%>', 'Address')) {
                        return false;
                    }
                    if (!IsSpecialCharacter1stPalce('<%=txtAddress.ClientID%>')) {
                        return false;
                    }
                    if (!BlankTextBox('<%=txtTransferDate.ClientID%>', 'Transfer Date')) {
                        return false;
                    }
                    if (!CheckGreaterDate('<%=txtTransferDate.ClientID%>', 'Transfer Date')) {
                        return false;
                    }
                    return ConfirmAction('<%=btnTransfer.ClientID%>')
                }
                else {
                    return false;
                }
            });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        }
        function CapitaliseFirstLetter(elemId) {
            var TextVal = elemId.value.toLowerCase();
            elemId.value = (TextVal.replace(/^(.)|\s{1,}(.)/g, function ($1) {
                return $1.toUpperCase();
            }));
        }
        //Function GetFocusElement ID
        function GetFocusElement() {
            var focused = document.activeElement;
            if (!focused || focused == document.body)
                focused = null;
            else if (document.querySelector)
                focused = document.querySelector(":focus");
            if (focused)
                return focused.id;
            else
                return null;
        }
    </script>
    <style type="text/css">
        #mainContent_lblShowText
        {
            margin: 20px auto;
            text-align: center;
            display: block;
            color: #989898;
            font-family: Verdana;
            font-size: 20px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="searchTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-lg-1 col-sm-2">
                        Select Hotel</label>
                    <div class="col-md-3 col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlHotel" runat="server" CssClass="form-control" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlHotel_SelectedIndexChanged">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
        </div>
        <div>
            <asp:Label ID="lblShowText" runat="server" Text=""></asp:Label>
        </div>
        <div class="clearfix">
        </div>
        <div id="divCurntLesseeInfo" runat="server">
            <h5 class="text-danger">
                * After Transfer the property, Please configure the Payment Schedule of the Property
                against the Transer To License Holder.
            </h5>
            <br />
            <%--<div id="divCurntLesseeInfo" runat="server">--%>
            <h4>
                Current License Holder Information</h4>
            <div class="table-responsive">
                <table border="0" cellspacing="0" cellpadding="5" class="table table-bordered table-hover"
                    style="background-color: #fff;">
                    <tr>
                        <td width="100px">
                            Name
                        </td>
                        <td width="10px">
                            :
                        </td>
                        <td width="200px">
                            <asp:Label ID="lblCurntLeseeName" runat="server" Text=""></asp:Label>
                        </td>
                        <td width="100px">
                            Mobile No.
                        </td>
                        <td width="10px">
                            :
                        </td>
                        <td>
                            <asp:Label ID="lblCurntLeseeMobile" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Email Id
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:Label ID="lblCurntLeseeEmail" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            Address
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            <asp:Label ID="lblCurntLeseeAdrs" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
            <%--<div class="clearfix">
                </div>--%>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-1 col-sm-2 control-label no-padding-right">
                            License Holder Type</label>
                        <div class="col-sm-4  col-lg-3">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rdblesseeTyp" runat="server" RepeatDirection="Horizontal"
                                AutoPostBack="true" RepeatLayout="Flow" 
                                onselectedindexchanged="rdblesseeTyp_SelectedIndexChanged">
                                <asp:ListItem Value="1" Text="&nbsp;New" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="2" Text="&nbsp;Existing"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="form-group" id="divExistLessee" runat="server">
                        <label class="col-lg-1 col-sm-2 control-label no-padding-right">
                            License Holder Name</label>
                        <div class="col-sm-4  col-lg-3">
                            <span class="colon">:</span>
                             <asp:DropDownList ID="ddlLessee" runat="server" CssClass="form-control" AutoPostBack="true" 
                                onselectedindexchanged="ddlLessee_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                 <span class="requireed">*</span>
                        </div>
                    </div>
                </div>
            </div>
            <div id="divTrnsfrLesseeInfo" runat="server">
                <h4>
                    Transer To License Holder Information</h4>
                <%--<div class="table-responsive">--%>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 col-lg-1 control-label no-padding-right">
                                Name</label>
                            <div class="col-sm-4 col-lg-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtLeaseeName" CssClass="form-control" runat="server" MaxLength="100"
                                    onBlur="CapitaliseFirstLetter(this);"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="txtLeaseeName_FltrTxtBoxExtndr" runat="server" Enabled="True"
                                    TargetControlID="txtLeaseeName" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters"
                                    ValidChars=". ">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 col-lg-1 control-label no-padding-right">
                                Mobile No.</label>
                            <div class="col-sm-4 col-lg-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtMobNo" CssClass="form-control" runat="server" MaxLength="10"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="txtMobNo_FltrTxtBoxExtndr" runat="server" Enabled="True"
                                    TargetControlID="txtMobNo" FilterType="Custom,Numbers">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 col-lg-1 control-label no-padding-right">
                                Email Id</label>
                            <div class="col-sm-4 col-lg-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtEmailId" CssClass="form-control" runat="server" MaxLength="100"></asp:TextBox>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 col-lg-1 control-label no-padding-right">
                                State</label>
                            <div class="col-sm-4 col-lg-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 col-lg-1 control-label no-padding-right">
                                District</label>
                            <div class="col-sm-4 col-lg-3">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 col-lg-1 control-label no-padding-right">
                                Address</label>
                            <div class="col-sm-4 col-lg-3">
                                <span class="colon">:</span>
                                <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine">
                                </asp:TextBox>
                                 <cc1:FilteredTextBoxExtender ID="flt_Adrs" runat="server" Enabled="True" TargetControlID="txtAddress"
                                    FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers"
                                    ValidChars=". ()/&-,">
                                </cc1:FilteredTextBoxExtender>
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <span id="Span2" style="color: Red; float: right;">Maximum 250 characters are allowed.</span>
                                </div>
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                            </div>
                        </div>
                        <h5 class="text-danger">
                            * Transfer Date will affect the pending due amount of the existing License Holder.
                        </h5>
                        <div class="form-group">
                            <label class="col-sm-2 col-lg-1 control-label no-padding-right">
                                Transfer Date</label>
                            <div class="col-sm-4 col-lg-3">
                                <span class="colon">:</span>
                                <div class="input-group">
                                    <asp:TextBox ID="txtTransferDate" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12  col-lg-offset-1 col-sm-offset-2" style="padding-top: 10px;">
                                <asp:Button ID="btnTransfer" CssClass="btn btn-success btn-sm" runat="server" Text="Transfer"
                                    OnClick="btnTransfer_Click" />
                                <asp:Button ID="btnCancel" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                                    OnClick="btnCancel_Click" />
                            </div>
                        </div>
                        <asp:UpdateProgress ID="updateProgress" runat="server">
                <ProgressTemplate>
                    <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0;
                        right: 0; left: 0; z-index: 9999999; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';
                        filter: alpha(opacity=50); -moz-opacity: 0.5; opacity: 0.5; background-color: #000;">
                        <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/img/LoadingNew.gif"
                            AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed;
                            top: 10%; left: 40%;" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
