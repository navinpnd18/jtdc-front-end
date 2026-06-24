<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="ConfigureHotelRooms.aspx.cs" Inherits="ManageHotelRoom" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Configure Hotel Rooms"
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
    <h4 class="sml_hdng">
        Room Type Information</h4>
    <div class="addTable">
        <asp:UpdatePanel ID="udpRoomType" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtRoomType">
                            Room Type</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtRoomType" CssClass="form-control" runat="server" TabIndex="1"
                                MaxLength="100"></asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                                FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom" TargetControlID="txtRoomType"
                                ValidChars=" ().-">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtDescription">
                            Description</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox runat="server" CssClass="form-control" ID="txtDescription" MaxLength="400"
                                TextMode="Multiline" TabIndex="2" Rows="6">
                            </asp:TextBox>
                            <span class="requireed">*</span>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtDescription"
                                ValidChars=" .,-">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt" align="right">
                                <small style="color: red;">Maximum Characters
                                    <asp:Label ID="lblDesc" runat="server" Text="400" class="remaining"></asp:Label>
                                </small>
                            </div>
                            <asp:HiddenField ID="hdnRemainChar" runat="server" />
                        </div>
                    </div>
                    <div class="form-group">
                        <div class="col-sm-8 col-lg-offset-2 col-sm-offset-2" style="padding-top: 10px;">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                OnClientClick="return ValidationControl();" TabIndex="3" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                TabIndex="4" OnClick="btnReset_Click" OnClientClick="return Reset();" />
                            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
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

            var elem = $("#mainContent_lblDesc");
            $("#mainContent_txtDescription").limiter(400, elem);

        }
        (function ($) {
            $.fn.extend({
                limiter: function (limit, elem1) {
                    $(this).on("keyup focus", function () {
                        setCount(this, elem1);
                    });
                    function setCount(src, elem1) {
                        var chars = src.value.length;
                        if (chars > limit) {
                            src.value = src.value.substr(0, limit);
                            chars = limit;
                        }
                        elem1.html(limit - chars);
                    }
                    setCount($(this)[0], elem1);
                }
            });
        })(jQuery);

        $("#mainContent_btnSubmit").click(function (e) {


            if (!BlankTextBox('mainContent_txtRoomType', 'Room Type')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtRoomType')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtDescription', 'Description')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtDescription')) {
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
               

    </script>
    </small>
</asp:Content>
