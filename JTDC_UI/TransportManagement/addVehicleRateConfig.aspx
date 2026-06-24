<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addVehicleRateConfig" CodeFile="addVehicleRateConfig.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Add Local Rates";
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
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" TabIndex="4">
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
                        <asp:DropDownList ID="ddlVehicleType" runat="server" CssClass="form-control" TabIndex="5">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                            <asp:ListItem Value="1">AC</asp:ListItem>
                            <asp:ListItem Value="2">Non-AC</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <table class="table table-bordered table-responsive">
                        <thead>
                            <tr>
                                <th>
                                    Upto Hrs
                                </th>
                                <th>
                                    Upto KM
                                </th>
                                <th>
                                    Amount(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                                </th>
                                <th>
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlHRS" runat="server" CssClass="form-control" TabIndex="6">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="1">1Hr</asp:ListItem>
                                        <asp:ListItem Value="2">2HR</asp:ListItem>
                                        <asp:ListItem Value="3">3HR</asp:ListItem>
                                        <asp:ListItem Value="4">4HR</asp:ListItem>
                                        <asp:ListItem Value="5">5HR</asp:ListItem>
                                        <asp:ListItem Value="6">6HR</asp:ListItem>
                                        <asp:ListItem Value="7">7HR</asp:ListItem>
                                        <asp:ListItem Value="8">8HR</asp:ListItem>
                                        <asp:ListItem Value="9">9HR</asp:ListItem>
                                        <asp:ListItem Value="10">10HR</asp:ListItem>
                                        <asp:ListItem Value="11">11HR</asp:ListItem>
                                        <asp:ListItem Value="12">12HR</asp:ListItem>
                                        <asp:ListItem Value="13">13HR</asp:ListItem>
                                        <asp:ListItem Value="14">14HR</asp:ListItem>
                                        <asp:ListItem Value="15">15HR</asp:ListItem>
                                        <asp:ListItem Value="16">16HR</asp:ListItem>
                                        <asp:ListItem Value="17">17HR</asp:ListItem>
                                        <asp:ListItem Value="18">18HR</asp:ListItem>
                                        <asp:ListItem Value="19">19HR</asp:ListItem>
                                        <asp:ListItem Value="20">20HR</asp:ListItem>
                                        <asp:ListItem Value="21">21HR</asp:ListItem>
                                        <asp:ListItem Value="22">22HR</asp:ListItem>
                                        <asp:ListItem Value="23">23HR</asp:ListItem>
                                        <asp:ListItem Value="24">24HR</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlKM" runat="server" CssClass="form-control" TabIndex="7">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="10">10Km</asp:ListItem>
                                        <asp:ListItem Value="20">20Km</asp:ListItem>
                                        <asp:ListItem Value="30">30Km</asp:ListItem>
                                        <asp:ListItem Value="40">40Km</asp:ListItem>
                                        <asp:ListItem Value="50">50Km</asp:ListItem>
                                        <asp:ListItem Value="60">60Km</asp:ListItem>
                                        <asp:ListItem Value="70">70Km</asp:ListItem>
                                        <asp:ListItem Value="80">80Km</asp:ListItem>
                                        <asp:ListItem Value="90">90Km</asp:ListItem>
                                        <asp:ListItem Value="100">100Km</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtAmount" CssClass="form-control" runat="server" TabIndex="8" MaxLength="10"
                                        Style="text-align: right"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" TargetControlID="txtAmount"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td colspan="11" align="right">
                                    <a class="btn btn-xs btn-primary" href="#" title="Add More" tabindex="9" id="ancAddMore"
                                        runat="server" onclick="document.getElementById('mainContent_btnAddmore').click();">
                                        <i class="glyphicon glyphicon-plus"></i></a>
                                    <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                        Style="display: none;" TabIndex="9" OnClick="btnAddmore_Click" />
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" OnRowUpdating="grvTarif_RowUpdating"
                        OnRowDeleting="grvTarif_RowDeleting" DataKeyNames="LocalTarifId">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Upto HRS" DataField="UptoHRS" />
                            <asp:BoundField HeaderText="Upto KM" DataField="UptoKMS" />
                            <asp:BoundField HeaderText="Amount" DataField="Amount" />
                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                        CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                    <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("LocalTarifId") %>' />
                                    <asp:HiddenField ID="hdnHR" runat="server" Value='<%#Eval("UptoHR") %>' />
                                    <asp:HiddenField ID="hdnKm" runat="server" Value='<%#Eval("UptoKM") %>' />
                                    <asp:HiddenField ID="hdnTLid" Value='<%#Eval("TLocalTarifId") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                        OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                        Extra Per KM Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtExtraKM" CssClass="form-control" runat="server" TabIndex="10"
                            MaxLength="10" Style="text-align: right"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtExtraKM"
                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                        Extra Per Hrs Amt.(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtExtraHRS" CssClass="form-control" runat="server" TabIndex="11"
                            MaxLength="10" Style="text-align: right"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtExtraHRS"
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
                            Rows="3" MaxLength="500" Height="35px" TabIndex="12"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtDescp"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" ./-">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="13" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="14" OnClick="btnReset_Click" />
                        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnTLID1" runat="server" Value="0" />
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
            $("#mainContent_txtExtraHRS").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtExtraKM").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtAmount").blur(function () {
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
                if ($('#mainContent_grvTarif').length == 0) {

                    alert('Please add Upto Hrs,KM and Amount detail !');
                    $('#mainContent_ddlHRS').focus();
                    return false;
                }

                if (!BlankTextBox('mainContent_txtExtraKM', 'Extra Per KM Amt')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtExtraKM')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtExtraKM', 1)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtExtraHRS', 'Extra Per HRS Amt')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtExtraHRS')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtExtraHRS', 1)) {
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
            $("#mainContent_btnAddmore").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlHRS', 'Upto Hrs')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlKM', 'Upto KM')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtAmount', 'Amount')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtAmount')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtAmount', 1)) {
                    return false;
                }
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
