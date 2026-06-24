<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    EnableEventValidation="true" CodeFile="AddShopOwner.aspx.cs" Inherits="AddShopOwner" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Add Owner"
        function pageLoad() {
            $(function () {
                $('#<%=ddlState.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlDistrict.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlShoppingComplx.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 250, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 250, 'Span2');
            //Client side validation for Submit button click
            $('#<%=btnSubmit.ClientID%>').click(function (e) {
                var cntrlId = GetFocusElement();
                if (cntrlId != '<%=btnReset.ClientID%>') {
                    if (!BlankTextBox('<%=txtOwnerName.ClientID%>', 'Name')) {
                        return false;
                    }
                    if (!IsSpecialCharacter1stPalce('<%=txtOwnerName.ClientID%>')) {
                        return false;
                    }
                    var strName = $('#mainContent_txtOwnerName').val();
                    if (strName.indexOf('..') > -1) {
                        alert('Consecutive dots are not allowed !');
                        $('#mainContent_txtOwnerName').focus();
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
                    if (!ValidateDropdown('<%=ddlShoppingComplx.ClientID%>', 'Shopping Complex')) {
                        $('#mainContent_ddlShoppingComplx_chzn_anc').focus();
                        return false;
                    }
                    if ($("#mainContent_lstBoxFinalTagShop option").length <= 1) {
                        alert("No Shop is added !!");
                        $("#mainContent_lstBoxFinalTagShop").focus();
                        return false;
                    }
                    return ConfirmAction('<%=btnSubmit.ClientID%>')
                }
                else {
                    return false;
                }
            });
            $('#<%=btnAdd.ClientID%>').click(function (e) {
                if ($("#mainContent_lstBoxShop option").length <= 1) {
                    alert("No Entry Left For Add !!");
                    $("#mainContent_lstBoxShop").focus();
                    return false;
                }
                if ($('#mainContent_lstBoxShop option:selected').index() <= 0) {
                    alert("Please select a Shop No. to Add !!");
                    $("#mainContent_lstBoxShop").focus();
                    return false;
                }

            });
            $('#<%=btnReset.ClientID%>').click(function (e) {
                if (!confirm('Are you sure you want to Reset?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
            $('#<%=btnRemove.ClientID%>').click(function (e) {
                if ($("#mainContent_lstBoxFinalTagShop option").length <= 1) {
                    alert("No Entry Left For Remove !!");
                    $("#mainContent_lstBoxFinalTagShop").focus();
                    return false;
                }
                if ($('#mainContent_lstBoxFinalTagShop option:selected').index() <= 0) {
                    alert("Please select a Shop No. to Remove !!");
                    $("#mainContent_lstBoxFinalTagShop").focus();
                    return false;
                }

            });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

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

        function CapitaliseFirstLetter(elemId) {
            var TextVal = elemId.value.toLowerCase();
            elemId.value = (TextVal.replace(/^(.)|\s{1,}(.)/g, function ($1) {
                return $1.toUpperCase();
            }));
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <h4>
        Owner Information</h4>
    <div class="addTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Name</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtOwnerName" CssClass="form-control" runat="server" MaxLength="100"
                        onBlur="CapitaliseFirstLetter(this);"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtOwnerName_FltrTxtBoxExtndr" runat="server" Enabled="True"
                        TargetControlID="txtOwnerName" FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters"
                        ValidChars=". ">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Mobile No.</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtMobNo" CssClass="form-control" runat="server" MaxLength="10"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="txtMobNo_FltrTxtBoxExtndr" runat="server" Enabled="True"
                        TargetControlID="txtMobNo" FilterType="Custom,Numbers">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 col-md-offset-1 col-sm-offset-1 control-label no-padding-right"
                    for="ddlHeadOffice">
                    Email Id</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtEmailId" CssClass="form-control" runat="server" MaxLength="100"></asp:TextBox>
                    <span class="requireed">*</span>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                    State</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 col-md-offset-1 col-sm-offset-1 control-label no-padding-right"
                    for="ddlHeadOffice">
                    District</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                    Address</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="flt_Adrs" runat="server" Enabled="True" TargetControlID="txtAddress"
                        FilterMode="ValidChars" FilterType="Custom,LowercaseLetters,UppercaseLetters,Numbers"
                        ValidChars=". ()/&-,">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 250 characters are allowed.</span>
                    </div>
                </div>
                <div class="clearfix">
                </div>
            </div>
        </div>
    </div>
    <h4 class="margint-15">
        Tag Shop</h4>
    <div class="addTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Shopping Complex</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlShoppingComplx" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlShoppingComplx_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right">
                    Shop No.</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:ListBox ID="lstBoxShop" Rows="4" runat="server" CssClass="form-control" SelectionMode="Single">
                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                    </asp:ListBox>
                </div>
                <div class="col-lg-1">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="center">
                                <asp:Button ID="btnAdd" CssClass="btn btn-defult btn-sm" Width="80px" runat="server"
                                    Text="Add &raquo;" OnClick="btnAdd_Click" />
                                <br />
                                <br />
                                <asp:Button ID="btnRemove" CssClass="btn btn-defult btn-sm" runat="server" Width="80px"
                                    Text=" &laquo; Remove" OnClick="btnRemove_Click" />
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="col-sm-3">
                    <asp:ListBox ID="lstBoxFinalTagShop" runat="server" CssClass="form-control" SelectionMode="Single">
                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                    </asp:ListBox>
                    <asp:HiddenField ID="hidShopId" runat="server" />
                    <span class="requireed">*</span>
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div class="form-group">
                <div class="col-sm-10 col-lg-offset-2 col-sm-offset-2">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                        OnClick="btnReset_Click" />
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
</asp:Content>
