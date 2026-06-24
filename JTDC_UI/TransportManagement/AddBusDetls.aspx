<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AddBusDetls, App_Web_addbusdetls.aspx.77f6ee84" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">  
    <script type="text/javascript" language="javascript">
        MasterTitle = "Add Bus Details";
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <h4 class="sml_hdng">
                    Bus Details</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Route Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlRouteName" runat="server" CssClass="form-control" TabIndex="1">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                            Bus Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtBusName" CssClass="form-control" runat="server" TabIndex="2"
                                MaxLength="50"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtBusName"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" ">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Bus No.</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtBusNo" CssClass="form-control" runat="server" MaxLength="10"
                                TabIndex="3"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtBusNo"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars="-">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Contact Person</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtContactPerson" CssClass="form-control" runat="server" TabIndex="4"
                                MaxLength="50"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtContactPerson"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" .">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                            Mobile No.</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="5"
                                MaxLength="10"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtMobileNo"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                            Address</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtAddress" runat="server" TextMode="MultiLine"
                                Height="30px" TabIndex="6" MaxLength="100"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtAddress"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" -/">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 100 characters are allowed.</span></div>
                                 <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Bus Category</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlBusCat" runat="server" CssClass="form-control" TabIndex="7">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="2">DELUXE</asp:ListItem>
                                <asp:ListItem Value="1">EXPRESS</asp:ListItem>
                                <asp:ListItem Value="3">ORDINARY</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                            No. of Seats</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtNoSeats" CssClass="form-control" runat="server" TabIndex="8"
                                MaxLength="2" style="text-align: right"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtNoSeats"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                     <div class="form-group">
                     <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Seat Arrangemnt</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlSeat" runat="server" CssClass="form-control" TabIndex="9">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="2">LR</asp:ListItem>
                                <asp:ListItem Value="1">RL</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Back Seat No.</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlBackSeat" runat="server" CssClass="form-control" TabIndex="10">
                                <asp:ListItem Value="-1">--Select--</asp:ListItem>
                                 <asp:ListItem Value="0">0</asp:ListItem>
                                <asp:ListItem Value="5">5</asp:ListItem>
                                <asp:ListItem Value="6">6</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                     </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                            Price(<i class="ace-icon fa fa-inr icon-only bigger-110"></i>) Per KM</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtPrice" CssClass="form-control" runat="server" TabIndex="11" MaxLength="10" style="text-align: right"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtPrice"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                            Block Seats</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:CheckBox ID="chkBox1"  runat="server" TabIndex="12" />1
                            <asp:CheckBox ID="chkBox2" runat="server" TabIndex="13" />2
                            <asp:CheckBox ID="chkBox3" runat="server" TabIndex="14" />3
                            <asp:CheckBox ID="chkBox4" runat="server" TabIndex="15" />4
                            <asp:CheckBox ID="chkBox5" runat="server" TabIndex="16" />5
                            <asp:CheckBox ID="chkBox6" runat="server" TabIndex="17" />6
                            <asp:CheckBox ID="chkBox7" runat="server" TabIndex="18" />7
                            <asp:CheckBox ID="chkBox8" runat="server" TabIndex="19" />8
                            <asp:CheckBox ID="chkBox9" runat="server" TabIndex="19" />9
                            <asp:CheckBox ID="chkBox10" runat="server" TabIndex="20" />10 <span class="requireed">
                                *</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Description</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtDescp" runat="server" TextMode="MultiLine"
                                Height="80px" TabIndex="21" MaxLength="500"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtDescp"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" -/,.()\">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <span id="Span1" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Boarding Point</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <table class="table-bordered" width="340">
                                <thead height="40px">
                                    <tr>
                                        <th width="40%" height="1%">
                                            Boarding Place <span class="requireed">*</span>
                                        </th>
                                        <th width="5%" height="1%">
                                            Distance from Source(KM) <span class="requireed">*</span>
                                        </th>
                                        <th width="1%" height="5%">
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td width="20%">
                                            <asp:TextBox ID="txtBoardingPlace" CssClass="form-control" runat="server" TabIndex="22"
                                                MaxLength="50"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtBoardingPlace"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True"
                                                FilterMode="ValidChars" ValidChars=" ">
                                            </cc1:FilteredTextBoxExtender>
                                            <span class="requireed">*</span>
                                        </td>
                                        <td width="20%">
                                            <asp:TextBox ID="txtDistance" CssClass="form-control" runat="server" TabIndex="23"
                                                MaxLength="10" style="text-align: right"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtDistance"
                                                FilterType="Custom,Numbers" Enabled="True"
                                                FilterMode="ValidChars" ValidChars=".">
                                            </cc1:FilteredTextBoxExtender>
                                            <span class="requireed">*</span>
                                        </td>
                                        <td colspan="11" align="right" width="15%">
                                            <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" TabIndex="24" runat="server"
                                                onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                                </i></a>
                                            <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                                Style="display: none;" TabIndex="24" OnClick="btnAddmore_Click"/>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <asp:GridView ID="grvBus" runat="server" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" OnRowUpdating="grvBus_RowUpdating"
                    OnRowDeleting="grvBus_RowDeleting" DataKeyNames="BusDtailsId">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Boarding Place" DataField="BoardingPlace"/>
                        <asp:BoundField HeaderText="Distance" DataField="DistanceFromSource"/>
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                                 <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("BusDtailsId") %>' />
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
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="25" onclick="btnSubmit_Click"/>
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="26" onclick="btnReset_Click"/>
                            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                             <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
                             <asp:HiddenField ID="hdnAcc2" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
    </div>
     <script type="text/javascript" language="javascript">
         function pageLoad() {
             $("#mainContent_txtAddress").bind('input propertychange', function () {
                 chkMaxLength(this, 100, 'Span2');
             });
             chkMaxLength(document.getElementById('mainContent_txtAddress'), 100, 'Span2');
             $("#mainContent_txtDescp").bind('input propertychange', function () {
                 chkMaxLength(this, 500, 'Span1');
             });
             chkMaxLength(document.getElementById('mainContent_txtDescp'), 500, 'Span1');
             $("#mainContent_txtDistance").blur(function () {
                 makeDecimal(this);
             });
             $("#mainContent_txtPrice").blur(function () {
                 makeDecimal(this);
             });

             $("#mainContent_btnSubmit").click(function (e) {
                 if (!ValidateDropdown('mainContent_ddlRouteName', 'Route Name')) {
                     return false;
                 };
                 if (!BlankTextBox('mainContent_txtBusName', 'Bus Name')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtBusName')) {
                     return false;
                 };
                 if (!BlankTextBox('mainContent_txtBusNo', 'Bus No.')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtBusNo')) {
                     return false;
                 };
                 if (!BlankTextBox('mainContent_txtContactPerson', 'Contact Person')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtContactPerson')) {
                     return false;
                 };
                 if (!BlankTextBox('mainContent_txtMobileNo', 'Mobile No.')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtMobileNo')) {
                     return false;
                 };
                 var chkMbl = /^[789]\d{9}$/;
                 if ($('#mainContent_txtMobileNo').val().trim() != '') {
                     if (!chkMbl.test($('#mainContent_txtMobileNo').val().trim())) {
                         alert("Please enter valid Mobile Number !");
                         $("#mainContent_txtMobileNo").focus();
                         return false;
                     }
                 }
                 if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                     return false;
                 };
                 if (!ValidateDropdown('mainContent_ddlBusCat', 'Bus Category')) {
                     return false;
                 };
                 if (!BlankTextBox('mainContent_txtNoSeats', 'No. of Seats')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtNoSeats')) {
                     return false;
                 };
                 if (!ValidateDropdown('mainContent_ddlSeat', 'Seat Arrangemnt')) {
                     return false;
                 };
                 //                 if (!ValidateDropdown('mainContent_ddlBackSeat', 'Back Seat No.')) {
                 //                     return false;
                 //                 };
                 var selectedText = $('#mainContent_ddlBackSeat option:selected').val();
                 if (selectedText == '-1') {

                     alert('Please select Block Seats');
                     $('#mainContent_ddlBackSeat').focus();
                     return false;
                 }
                 if (!BlankTextBox('mainContent_txtPrice', 'Price (Per KM)')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtPrice')) {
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
             $("#mainContent_btnAddmore").click(function (e) {
                 if (!BlankTextBox('mainContent_txtBoardingPlace', 'Boarding Place')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtBoardingPlace')) {
                     return false;
                 };
                 if (!BlankTextBox('mainContent_txtDistance', 'Distance from Source (in KM)')) {
                     return false;
                 };
                 if (!IsSpecialCharacter1stPalce('mainContent_txtDistance')) {
                     return false;
                 };
                 if (!MinimumLengthValidation('mainContent_txtDistance', 1)) {
                     return false;
                 };
                 if (!MinimumLengthValidation('mainContent_txtDistance', 1)) {
                     return false;
                 };
             });
             $("#mainContent_btnReset").click(function (e) {

                 return ResetConfirm();

             });
         }
         function Confirm() {
             debugger;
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
