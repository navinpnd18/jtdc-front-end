<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addVcleRtCnfigOutStsn" CodeFile="addVcleRtCnfigOutStsn.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Add Out Station Rates";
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
                    <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                        Category Name</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" TabIndex="1">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                        Vehicle Type</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlVehicleType" runat="server" CssClass="form-control" TabIndex="2">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">AC</asp:ListItem>
                            <asp:ListItem Value="2">Non-AC</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                        Rate/Km Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtRateKmAmt" CssClass="form-control" runat="server" TabIndex="3" MaxLength="10" style="text-align: right"></asp:TextBox>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRateKmAmt"
                                                                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                                                                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                        Neight halt charges.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtNeighthalt" CssClass="form-control" runat="server" TabIndex="4" MaxLength="10" style="text-align: right"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtNeighthalt"
                                                                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                                                                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                        Descrption</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtDescp" CssClass="form-control" runat="server" TextMode="MultiLine"
                            Rows="3" MaxLength="500" Height="35px" TabIndex="5"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtDescp"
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
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="6" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="7" OnClick="btnReset_Click" />
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div>
        <br />
        <br />
        <br />
        <br />
    </div>
    NOTE :
    <table class="table table-striped table-bordered table-hover table-responsive">
        <thead>
            <tr>
                <th width="5px">
                    SL #
                </th>
                <th width="50px">
                    Category
                </th>
                <th width="60px">
                    Description
                </th>
            </tr>
        </thead>
        <tbody>
            <tr>
                <td>
                    <span style="font-size: x-small; font-style: italic">1</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Small Segment</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Indica Vista,Swift,Wagon R,<br />
                        Toyota Ettios Liva,Maruti Eco,Versa</span>
                </td>
            </tr>
        </tbody>
        <tbody>
            <tr>
                <td>
                    <span style="font-size: x-small; font-style: italic">2</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Mid Segment Category 1</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Maruti SX4,Nissan Sunny,Honda City,Tata
                        Manza,<br />
                        Hyundai Verna,Renault Scala,Skoda Rapid,VolKswagon vento<br />
                        & vehicle of similar size and cost</span>
                </td>
            </tr>
        </tbody>
        <tbody>
            <tr>
                <td>
                    <span style="font-size: x-small; font-style: italic">3</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Mid Segment Category 2</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Indigo CS,Maruti swift Dezire,Honda
                        Amaze,<br />
                        Toyota Ettios,& vehicle of similar size and cost</span>
                </td>
            </tr>
        </tbody>
        <tbody>
            <tr>
                <td>
                    <span style="font-size: x-small; font-style: italic">4</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Upper Segment</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Corlla Altis,Volkswagon Jetta,Chevrolate,<br />
                        Cruize,Honda Civic,& vehicle of similar size and cost</span>
                </td>
            </tr>
        </tbody>
        <tbody>
            <tr>
                <td>
                    <span style="font-size: x-small; font-style: italic">5</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">MUVs</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Maruti Ertiga,Mahindra Xylo,Nissan
                        Evalia,<br />
                        Chevrolet,Enjoy & Tavera,Bolero & Sumo,<br />
                        & vehicle of similar size and cost</span>
                </td>
            </tr>
        </tbody>
        <tbody>
            <tr>
                <td>
                    <span style="font-size: x-small; font-style: italic">6</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">SUVs</span>
                </td>
                <td>
                    <span style="font-size: x-small; font-style: italic">Toyota Innova,Tata Safari,Scorpio,&
                        vehicle of similar size and cost</span>
                </td>
            </tr>
        </tbody>
    </table>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#mainContent_txtDescp").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDescp'), 500, 'Span2');
            $("#mainContent_txtRateKmAmt").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtNeighthalt").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlCategory', 'Category Name')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlVehicleType', 'Vehicle Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtRateKmAmt', 'Rate/Km Amt')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtRateKmAmt')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtRateKmAmt', 1)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtNeighthalt', 'Neight halt charges')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtNeighthalt')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtNeighthalt', 1)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtDescp', 'Descrption')) {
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
       
    </script>
</asp:Content>
