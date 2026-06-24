<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addRootName" CodeFile="addRootName.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Add Route Name";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                        Route Name</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtRouteName" runat="server" CssClass="form-control" TabIndex="1" MaxLength="50">    
                        </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtRouteName"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" -">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                        Route Path</label>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtRouteFrom" runat="server" CssClass="form-control" Placeholder="From" TabIndex="2" MaxLength="15">    
                        </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtRouteFrom"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtRouteTo" runat="server" Placeholder="To" TabIndex="3" MaxLength="15">   
                        </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRouteTo"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                        Latitude & Longitude</label>
                    <div class="col-sm-1">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtFromLat" runat="server" CssClass="form-control" Placeholder="Lat." TabIndex="4" MaxLength="10" style="text-align: right">    
                        </asp:TextBox> 
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtFromLat"
                            FilterType="Custom, Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=".-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <div class="col-sm-1">
                        <asp:TextBox ID="txtFromLong" runat="server" CssClass="form-control" Placeholder="Long." TabIndex="5" MaxLength="10" style="text-align: right">    
                        </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtFromLong"
                            FilterType="Custom, Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=".-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                     <div class="col-sm-1">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtToLat" runat="server" CssClass="form-control" Placeholder="Lat." TabIndex="6" MaxLength="10" style="text-align: right">    
                        </asp:TextBox> 
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtToLat"
                            FilterType="Custom, Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=".-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <div class="col-sm-1">
                        <asp:TextBox ID="txtToLong" runat="server" CssClass="form-control" Placeholder="Long." TabIndex="7" MaxLength="10" style="text-align: right">    
                        </asp:TextBox>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtToLong"
                            FilterType="Custom, Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=".-">
                        </cc1:FilteredTextBoxExtender>

                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                        Distance(in KM)</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtDistance" runat="server" CssClass="form-control" TabIndex="8" MaxLength="10" style="text-align: right">    
                        </asp:TextBox>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtDistance"
                            FilterType="Custom, Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    
                </div>
                
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                    Description</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox class="form-control" ID="txtDescp" runat="server" TextMode="MultiLine" MaxLength="500"
                        Height="30px" TabIndex="9"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtDescp"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" .,/-">
                        </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                </div>
            </div>
            <div class="form-group">
                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" 
                        Text="Submit" TabIndex="10" onclick="btnSubmit_Click"/>
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" 
                        Text="Reset" TabIndex="11" onclick="btnReset_Click"/>
                    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                </div>
            </div>
        </div>
    </div>
    </div>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#mainContent_txtDescp").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDescp'), 500, 'Span2');
            $("#mainContent_txtDistance").blur(function () {
                makeDecimal(this);
            });
            $("#mainContent_txtFromLat").blur(function () {
                makeDecimal(this);
            });
            $("#mainContent_txtFromLong").blur(function () {
                makeDecimal(this);
            });
            $("#mainContent_txtToLat").blur(function () {
                makeDecimal(this);
            });
            $("#mainContent_txtToLong").blur(function () {
                makeDecimal(this);
            });
            $("#mainContent_btnSubmit").click(function (e) {
                if (!BlankTextBox('mainContent_txtRouteName', 'Route Name')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRouteName')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtRouteFrom', 'Route Path From')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRouteFrom')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtRouteTo', 'Route Path To')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRouteTo')) {
                    return false;
                };

                if ($('#mainContent_txtRouteFrom').val() == $('#mainContent_txtRouteTo').val()) {
                    alert('Route Path From cannot be same with Route Path To  !');
                    $('#mainContent_txtRouteTo').focus();
                    return false;
                }

                if (!BlankTextBox('mainContent_txtDistance', 'Distance(in KM)')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDistance')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtDescp', 'Description')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDescp')) {
                    return false;
                };
                return Confirm();
            });
            $("#mainContent_btnReset").click(function (e) {

                return ResetConfirm();

            });

        }
        function Confirm() {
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
        function ResetConfirm() {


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
</asp:Content>
