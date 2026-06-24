<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="UploadVirtualTour.aspx.cs" Inherits="UploadVirtualTour" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Upload Property Document" 
    </script>
    <style type="text/css">
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <asp:UpdatePanel ID="udpRoomType" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtBaseAdult">
                            </label>
                            <div class="col-sm-5">
                                <asp:RadioButtonList ID="rbtnUnitType" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnUnitType_SelectedIndexChanged"
                                    TabIndex="1">
                                    <asp:ListItem Value="1" Selected="True"><b>Hotel</b></asp:ListItem>
                                    <asp:ListItem Value="2"><b>Room</b></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtBaseAdult">
                                Type</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rbtnType" runat="server" RepeatDirection="Horizontal" AutoPostBack="true"
                                    OnSelectedIndexChanged="rbtnType_SelectedIndexChanged" TabIndex="2">
                                    <%--<asp:RadioButtonList ID="rbtnType" runat="server" RepeatDirection="Horizontal" onchange="return DocTypeVisible();">--%>
                                    <asp:ListItem Value="1" Selected="True">Photo</asp:ListItem>
                                    <asp:ListItem Value="2">Document</asp:ListItem>
                                    <asp:ListItem Value="3">Virtual Tour</asp:ListItem>
                                    <asp:ListItem Value="4">Video</asp:ListItem>
                                </asp:RadioButtonList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-2">
                                <%--Hotel Name</label>--%>
                                Unit Type</label>
                            <div class="col-sm-4">
                                <asp:DropDownList ID="ddlUnitType" runat="server" CssClass="form-control" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlUnitType_SelectedIndexChanged" TabIndex="3">
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-2">
                                Unit Name</label>
                            <div class="col-sm-4">
                                <asp:DropDownList ID="ddlHotelNm" runat="server" CssClass="form-control" AutoPostBack="True"
                                    OnSelectedIndexChanged="ddlHotelNm_SelectedIndexChanged" TabIndex="4">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group" id="divRoomType" runat="server">
                            <label class="col-lg-2 col-sm-2">
                                Room Type</label>
                            <div class="col-sm-4">
                                <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" TabIndex="5">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group DocType" id="dvDocType" runat="server">
                            <label class="col-lg-2 col-sm-2">
                                Document Type</label>
                            <div class="col-sm-4">
                                <asp:DropDownList ID="ddlDocumentType" runat="server" CssClass="form-control" TabIndex="6">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                    <asp:ListItem Value="1">Registration No.</asp:ListItem>
                                    <asp:ListItem Value="2">Pan No.</asp:ListItem>
                                    <asp:ListItem Value="3">Service Tax No.</asp:ListItem>
                                    <asp:ListItem Value="4">Labour License No.</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                              <label class="col-lg-2 col-sm-2">
                                Self/Other</label>
                             <asp:RadioButtonList ID="rbPlayVideoFrom" runat="server"  RepeatDirection="Horizontal" 
                                    OnSelectedIndexChanged="rbtnType_SelectedIndexChanged" TabIndex="2">
                                    <%--<asp:RadioButtonList ID="rbtnType" runat="server" RepeatDirection="Horizontal" onchange="return DocTypeVisible();">--%>
                                    <asp:ListItem Value="1" Selected="True">Self</asp:ListItem>
                                    <asp:ListItem Value="2">Youtube</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                          <div class="form-group">
                            <label class="col-lg-2 col-sm-2">
                                <span id="upload">Upload</span></label>
                            <div id="divVideoSection" style="display:none;">
                            </div>
                            <div class="col-sm-4">
                                <asp:TextBox runat="server" ID="txtURL" CssClass="form-control" style="display:none;"></asp:TextBox>
                                <asp:FileUpload ID="FleUpLdVertualTour" runat="server" onChange="return previewFile();"
                                    TabIndex="7" />
                                <asp:HiddenField ID="hdnImage" runat="server" />
                                <div id="dvPreview" runat="server">
                                    <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" />
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group ImgDefault" id="dvDefault" runat="server">
                            <label class="col-lg-2 col-sm-2">
                                Default</label>
                            <div class="col-sm-4">
                                <asp:CheckBox ID="chkDefault" runat="server" Text="Yes" TabIndex="8" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-lg-2 col-sm-2">
                                Description</label>
                            <div class="col-sm-4">
                                <asp:TextBox ID="txtDescp" CssClass="form-control" runat="server" TextMode="MultiLine"
                                    Rows="3" MaxLength="400" TabIndex="9"></asp:TextBox>
                                <span class="requireed">*</span>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                    FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtDescp"
                                    ValidChars=" .,-">
                                </cc1:FilteredTextBoxExtender>
                                <div class="chrtr_lmt">
                                    <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                            </div>
                        </div>
                        <div class="form-group">
                            <asp:UpdatePanel runat="server" ID="udpButton">
                                <ContentTemplate>
                                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                            TabIndex="10" OnClick="btnSubmit_Click" />
                                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                            TabIndex="11" OnClick="btnReset_Click" OnClientClick="return Reset();" />
                                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnSubmit" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpRoomType"
            runat="server">
            <ProgressTemplate>
                <div class="divWaiting">
                    <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                    <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#mainContent_txtDescp").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            $("input:radio[name*=rbPlayVideoFrom]").click(function () {
                $("#<%=txtURL.ClientID%>").val('');
                let rbPlayVideoFrom = $("input:radio[name*=rbPlayVideoFrom]:checked").val();
                if (rbPlayVideoFrom == 1) {
                    $("#<%=FleUpLdVertualTour.ClientID%>").show();
                    $("#<%=dvPreview.ClientID%>").show();
                    $("#upload").html('Upload Video');
                    $("#<%=txtURL.ClientID%>").hide();
                }
                else {
                    $("#<%=FleUpLdVertualTour.ClientID%>").hide();
                    $("#<%=dvPreview.ClientID%>").hide();
                    $("#upload").html('URL Path');
                    $("#<%=txtURL.ClientID%>").show();
                }
            });

            chkMaxLength(document.getElementById('mainContent_txtDescp'), 400, 'Span2');
            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlUnitType', 'Unit Type')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlHotelNm', 'Unit Name')) {
                    return false;
                };
                if ($("input:radio[name*=rbtnType]:checked").val() == '2') {
                    if (!ValidateDropdown('mainContent_ddlDocumentType', 'Document Type')) {
                        return false;
                    };
                }
                if (document.getElementById('mainContent_hdnId').value == "0") {
                    let rbPlayVideoFrom = $("input:radio[name*=rbPlayVideoFrom]:checked").val();
                    if (rbPlayVideoFrom == 1) {
                        if ($('#mainContent_FleUpLdVertualTour').get(0).files.length === 0) {
                            alert("Please Upload a File");
                            $('#mainContent_FleUpLdVertualTour').focus();
                            return false;
                        }
                    }
                }
                if (!BlankTextBox('mainContent_txtDescp', 'Description')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDescp')) {
                    return false;
                };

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
            });
        }
        function Reset() {
            if (document.getElementById('mainContent_hdnId').value == "0") {
                if (!confirm('Are you sure you want to Reset?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if (document.getElementById('mainContent_hdnId').value != "0") {
                if (!confirm('Are you sure you want to Cancel?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        }
        function DocTypeVisible() {
            var DocType = $("input:radio[name*=rbtnType]:checked").val();
            if (DocType == 2) {
                $(".DocType").show();
            }
            else {
                $(".DocType").hide();
            }
            if (DocType == 1) {
                $("#mainContent_dvPreview").show();
                $(".ImgDefault").show();
            }
            else {
                $("#mainContent_dvPreview").hide();
                $(".ImgDefault").hide();
            }
        }

        function checkForFileType(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['jpg', 'png', 'jpeg'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose jpg,png,jpeg file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }
        function checkForFileType1(ctrl) {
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
        function checkForFileType2(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['webm', 'mkv', 'flv', 'mp4'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose mkv,flv,mp4 file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }
        function previewFile() {
            var Type = $("input:radio[name*=rbtnType]:checked").val();
            var preview = document.querySelector('#<%=imgUpload.ClientID %>');
            var file = document.querySelector('#<%=FleUpLdVertualTour.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=FleUpLdVertualTour.ClientID %>');
            var reader = new FileReader();
            if (Type == '1') {
                if (checkForFileType(FuControl)) {
                    reader.onloadend = function () {
                        preview.src = reader.result;
                    }

                    if (file) {
                        $("#dvPreview").show();
                        reader.readAsDataURL(file);
                    } else {
                        $("#dvPreview").hide();
                        //preview.src = "";
                    }
                }
                else {
                    $("#dvPreview").hide();
                    //preview.src = "";
                }
            }
            else if (Type == '2') {
                $("#dvPreview").hide();
                //preview.src = "";
                return checkForFileType1(FuControl);
            }
            else if (Type == '4') {
                $("#dvPreview").hide();
                return checkForFileType2(FuControl);
                //preview.src = "";

            }
            else {
                $("#dvPreview").hide();
                //preview.src = "";
                return checkForFileType2(FuControl);
            }
        }

        $(document).ready(function () {
            DocTypeVisible();

        });

        //        $("#mainContent_btnSubmit").click(function (e) {

        //            if (!ValidateDropdown('mainContent_ddlUnitType', 'Unit Type')) {
        //                return false;
        //            };
        //            if (!ValidateDropdown('mainContent_ddlHotelNm', 'Unit Name')) {
        //                return false;
        //            };
        //            if ($("input:radio[name*=rbtnType]:checked").val() == '2') {
        //                if (!ValidateDropdown('mainContent_ddlDocumentType', 'Document Type')) {
        //                    return false;
        //                };
        //            }
        //            if (document.getElementById('mainContent_hdnId').value == "0") {
        //                if ($('#mainContent_FleUpLdVertualTour').get(0).files.length === 0) {
        //                    alert("Please Upload a File");
        //                    $('#mainContent_FleUpLdVertualTour').focus();
        //                    return false;
        //                }
        //            }
        //            if (!BlankTextBox('mainContent_txtDescp', 'Description')) {
        //                return false;
        //            };
        //            if (!IsSpecialCharacter1stPalce('mainContent_txtDescp')) {
        //                return false;
        //            };

        //            if (document.getElementById('mainContent_hdnId').value == "0") {
        //                if (!confirm('Are you sure you want to Submit?')) {
        //                    return false;
        //                }
        //                else {
        //                    return true;
        //                }
        //            }
        //            else if (document.getElementById('mainContent_hdnId').value != "0") {
        //                if (!confirm('Are you sure you want to Update?')) {
        //                    return false;
        //                }
        //                else {
        //                    return true;
        //                }
        //            }
        //        });
    </script>
</asp:Content>
