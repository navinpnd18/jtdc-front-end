<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="AddLicensee.aspx.cs" Inherits="AddLicensee" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Add License"
        window.onload = function () {
            $('#mainContent_ddlHotel_chzn_anc').focus();
        }
//        $(document).ready(function () {
//            $('#mainContent_ddlHotel_chzn_anc').focus();
//        });
        function pageLoad() {
            $(function () {
                //$('#<%=ddlHotel.ClientID%>').chosen({ no_results_text: 'No Facilities found for ' });
                $('#<%=ddlHotel.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlState.ClientID%>').chosen({ allow_single_deselect: true });
                $('#<%=ddlDistrict.ClientID%>').chosen({ allow_single_deselect: true });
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
                    if (!ValidateDropdown('<%=ddlHotel.ClientID%>', 'Hotel')) {
                        $('#mainContent_ddlHotel_chzn_anc').focus();
                        return false;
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
                    return ConfirmAction('<%=btnSubmit.ClientID%>')
                }
                else {
                    return false;
                }
            });

        }
        function CapitaliseFirstLetter(elemId) {
            //            if (elemId.value != elemId.value.toUpperCase())
            //        {
            var TextVal = elemId.value.toLowerCase();
            elemId.value = (TextVal.replace(/^(.)|\s{1,}(.)/g, function ($1) {
                return $1.toUpperCase();
            }));
            //                        }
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server" >

    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="form-horizontal" id="ChkDiv">
        <div class="addTable">
            
                <div class="form-group">
                    <label class="col-sm-2 col-lg-1 control-label no-padding-right">
                        Select Hotel</label>
                    <div class="col-sm-4 col-lg-3">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlHotel" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                           <%-- <asp:ListItem Value="1">Hotel Basuki Vihar, Dumka</asp:ListItem>
                            <asp:ListItem Value="2">Ratan Vihar Hotel</asp:ListItem>--%>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
            </div>
        <h4>License Holder Information</h4>
            <div class="addTable">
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
                                    onselectedindexchanged="ddlState_SelectedIndexChanged">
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
                    
                
                <div class="form-group">
                    <div class="col-sm-10 col-sm-offset-2 col-lg-offset-1" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" onkeydown="return CheckKeyPress(event.keyCode);"
                            OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" 
                            Text="Reset" onclick="btnReset_Click" />
                        <%--<asp:HiddenField ID="hdnId" runat="server" Value="0" />--%>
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
