<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" validaterequest="false" inherits="entryTourPackage, App_Web_entrytourpackage.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../css/bootstrap-timepicker.css" rel="stylesheet" type="text/css" />
    <script src="../js/bootstrap-timepicker.js" type="text/javascript"></script>
    <script src="../js/custom.js" type="text/javascript"></script>
    <%-- <span class="requireed">*</span>--%>
    <script type="text/javascript">
        MasterTitle = "Add Tour Package";
        indicate = true;
    </script>
    <style type="text/css">
        .mrgBtm
        {
            margin-bottom: 10px;
        }
        .form-group .input-group .input-group-addon span
        {
            line-height: 16px;
        }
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
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="form-horizontal">
                <h4 class="margint-35">
                    Package Details</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Package Name</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtPackageNm" CssClass="form-control" runat="server" TabIndex="1"
                                MaxLength="200"></asp:TextBox>
                            <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtPackageNm"
                                FilterType="Custom,UppercaseLetters, LowercaseLetters, Numbers" Enabled="True"
                               >
                            </cc1:FilteredTextBoxExtender>--%>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                            Contact Details</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtContactDtls" runat="server" TextMode="MultiLine"
                                Rows="1" TabIndex="2" MaxLength="500" Height="100px"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtContactDtls"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" -,./">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Valid From</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtValidFrom" Style="cursor: pointer;" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy" TabIndex="3"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1 control-label no-padding-right" for="txtAddress">
                            Valid To</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group" style="width: 100%">
                                <asp:TextBox ID="txtValidTO" runat="server" Style="cursor: pointer;" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy" TabIndex="4"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            Show In Website</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rbtnShowInWebsite" runat="server" RepeatDirection="Horizontal"
                                TabIndex="2" AutoPostBack="True" OnSelectedIndexChanged="rbtnShowInWebsite_SelectedIndexChanged">
                                <asp:ListItem Value="0" Selected="True">Yes</asp:ListItem>
                                <asp:ListItem Value="1">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                            for="inputPIN">
                            <div id="divBookingAvailable" runat="server">
                                Booking Available</div>
                        </label>
                        <div class="col-sm-3">
                            <span class="colon" id="spanBookingAvailable" runat="server">:</span>
                            <asp:RadioButtonList ID="rbtnBookingAvailable" runat="server" RepeatDirection="Horizontal"
                                TabIndex="2">
                                <asp:ListItem Value="0" Selected="True">Yes</asp:ListItem>
                                <asp:ListItem Value="1">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            Mobile No</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtmob" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" TargetControlID="txtmob"
                                FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                            Description</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtPkgdesc" runat="server" TextMode="MultiLine"
                                Rows="1" TabIndex="2" MaxLength="1000" Height="100px"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender22" runat="server" TargetControlID="txtPkgdesc"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" -,./">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                                <span id="Span4" style="color: Red; float: right;">Maximum 1000 characters are allowed.</span></div>
                        </div>
                    </div>
                </div>
                <h4 class="margint-35">
                    Accommodation</h4>
                <div class="table-responsive">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <table class="table table-striped table-bordered table-hover">
                                <thead>
                                    <tr>
                                        <th>
                                            Sequence no<span style="color: #FF0000">*</span>
                                        </th>
                                        <th width="200">
                                            Hotel Name <span style="color: #FF0000">*</span>
                                        </th>
                                        <th width="15%">
                                            Room Type<span style="color: #FF0000">*</span>
                                        </th>
                                        <th>
                                            No. of Night<span style="color: #FF0000">*</span>
                                        </th>
                                        <th>
                                            No. of Days<span style="color: #FF0000">*</span>
                                        </th>
                                        <th width="8%">
                                            Room Price<span style="color: #FF0000">*</span>
                                        </th>
                                        <th>
                                            Ext Pax Price<span style="color: #FF0000">*</span>
                                        </th>
                                        <th width="12%">
                                            Image<span style="color: #FF0000">*</span>
                                        </th>
                                        <th width="200">
                                            Descripton<span style="color: #FF0000">*</span>
                                        </th>
                                        <th width="12%">
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtsqno" MaxLength="2" class="form-control" TabIndex="6" runat="server"
                                                Width="50px"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" TargetControlID="txtsqno"
                                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td style="margin-left: 80px">
                                            <asp:DropDownList ID="ddlHotelName" runat="server" class="form-control" TabIndex="7"
                                                AutoPostBack="True" OnSelectedIndexChanged="ddlHotelName_SelectedIndexChanged">
                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlRoomType" runat="server" class="form-control" TabIndex="8">
                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtNoNights" CssClass="form-control" runat="server" TabIndex="9"
                                                MaxLength="1" OnTextChanged="txtNoNights_TextChanged"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtNoNights"
                                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td style="margin-left: 40px">
                                            <asp:TextBox ID="txtNoDays" CssClass="form-control" runat="server" TabIndex="10"
                                                MaxLength="1"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtNoDays"
                                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td style="margin-left: 40px">
                                            <asp:TextBox ID="txtroomPrice" runat="server" CssClass="form-control" TabIndex="10"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="txtroomPrice_FilteredTextBoxExtender" runat="server"
                                                Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtroomPrice"
                                                ValidChars=".">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td style="margin-left: 40px">
                                            <asp:TextBox ID="txtExtPaxPrice" runat="server" CssClass="form-control" TabIndex="10"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="txtExtPaxPrice_FilteredTextBoxExtender" runat="server"
                                                Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtExtPaxPrice"
                                                ValidChars=".">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td style="margin-left: 40px">
                                            <asp:FileUpload ID="fupAccom" runat="server" onChange="return previewFile(this);"
                                                Width="200px" />
                                            <asp:HiddenField ID="hdnAccImgNm" runat="server" />
                                            <asp:HiddenField ID="hdnAccImgNmPath" runat="server" />
                                        </td>
                                        <td style="margin-left: 40px">
                                            <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control" MaxLength="500"
                                                TabIndex="10" TextMode="MultiLine" Width="200px"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" runat="server" TargetControlID="txtDesc"
                                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                                FilterMode="ValidChars" ValidChars=" -,./">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <%-- <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="ancAddMore"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddmore').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                            <asp:Button ID="btnAddmore" OnClick="btnAddmore_Click" CssClass="btn btn-xs bigger btn-primary"
                                                runat="server" Text="Add" TabIndex="11" />
                                            <div class="clearfix">
                                            </div>
                                            &nbsp;&nbsp;&nbsp;<asp:Button ID="btnAccomoAddmoreCncle" CssClass="btn btn-xs bigger btn-danger"
                                                runat="server" Text="Cancel" TabIndex="12" OnClick="btnAccomoAddmoreCncle_Click" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnAddmore" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <asp:GridView ID="grvAccomm" runat="server" class="table table-bordered table-condensed"
                        AutoGenerateColumns="false" OnRowUpdating="grvAccomm_RowUpdating" OnRowDeleting="grvAccomm_RowDeleting"
                        DataKeyNames="intAccomodationId">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="intSqNo" HeaderText="Sq No" />
                            <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
                            <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
                            <asp:BoundField DataField="intNoOfNight" HeaderText="No. of Night" />
                            <asp:BoundField DataField="intNoOfDays" HeaderText="No. of Days" />
                            <asp:BoundField DataField="dcmRoomPrice" HeaderText="Room Price" />
                            <asp:BoundField DataField="dcmExtPaxPrice" HeaderText="Ext Pax Price" />
                            <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    <asp:Image ID="ImAccomimg" runat="server" Height="40px" Width="40px" ImageUrl='<%#Eval("varAccImagePath") %>' />
                                    <asp:HiddenField ID="hdcAccImg" Value='<%#Eval("varAccImageNm") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="vardescrip" HeaderText="Descripton" />
                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                        CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                        OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                    <asp:HiddenField ID="hdnH" runat="server" Value='<%#Eval("intHotelName") %>' />
                                    <asp:HiddenField ID="hdnR" runat="server" Value='<%#Eval("intRoomType") %>' />
                                    <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("intAccomodationId") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <h4 class="margint-35">
                    Fooding and Recreation Charges</h4>
                <div class="well well-sm custom_color table-responsive">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" style="vertical-align: top">
                            Fooding Charge(per head)</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtfoodprice" CssClass="form-control" runat="server" TabIndex="1"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" TargetControlID="txtfoodprice"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                            <%-- <span class="requireed">*</span>--%>
                        </div>
                        <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                            Description</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtFoodDesc" runat="server" TextMode="MultiLine"
                                Rows="1" TabIndex="2" MaxLength="500" Height="100px"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" TargetControlID="txtFoodDesc"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" -,./">
                            </cc1:FilteredTextBoxExtender>
                            <%--    <span class="requireed">*</span>--%>
                            <div class="chrtr_lmt">
                                <span id="Span1" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" style="vertical-align: top">
                            Recreation Charge(per head)</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtRecreprice" CssClass="form-control" runat="server" TabIndex="1"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" TargetControlID="txtRecreprice"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                            <%--  <span class="requireed">*</span>--%>
                        </div>
                        <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                            Description</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtRecreDesc" runat="server" TextMode="MultiLine"
                                Rows="1" TabIndex="2" MaxLength="500" Height="100px"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" runat="server" TargetControlID="txtRecreDesc"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" -,./">
                            </cc1:FilteredTextBoxExtender>
                            <%--  <span class="requireed">*</span>--%>
                            <div class="chrtr_lmt">
                                <span id="Span3" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                        </div>
                    </div>
                </div>
            </div>
            <h4 class="margint-35">
                Price As per Vehicle Category</h4>
            <div class="table-responsive">
                <table class="table table-striped table-bordered table-hover">
                    <thead>
                        <tr>
                            <th width="20%">
                                Vehicle category<span style="color: #FF0000">*</span>
                            </th>
                            <th width="20%">
                                Price<span style="color: #FF0000">*</span>
                            </th>
                            <th width="10%">
                                Total Seat No<span style="color: #FF0000">*</span>
                            </th>
                            <th width="10%" id="thSeatNo" runat="server" visible="False">
                                Back Seat No
                            </th>
                            <th width="10%" id="thbus" runat="server" visible="False">
                                Bus Name
                            </th>
                            <th width="10%">
                            </th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>
                                <asp:DropDownList ID="ddlVehiclCat" runat="server" class="form-control" AutoPostBack="true"
                                    TabIndex="14" OnSelectedIndexChanged="ddlVehiclCat_SelectedIndexChanged">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPrice" CssClass="form-control" runat="server" TabIndex="15" MaxLength="10"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtPrice"
                                    FilterType="Custom, Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>
                                <asp:HiddenField ID="hdnPriceId" runat="server" Value="0" />
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtTotSeat" runat="server" CssClass="form-control" MaxLength="2"
                                    TabIndex="15"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" Enabled="True"
                                    FilterMode="ValidChars" FilterType="Numbers" TargetControlID="txtTotSeat" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td valign="top" id="trSeatNo" runat="server" visible="False">
                                <asp:TextBox ID="txtSeatNo" runat="server" CssClass="form-control" MaxLength="1"
                                    TabIndex="15"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="txtSeatNo_FilteredTextBoxExtender" runat="server"
                                    Enabled="True" FilterMode="ValidChars" FilterType="Numbers" TargetControlID="txtSeatNo"
                                    ValidChars=".">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td valign="top" id="Tdbusname" runat="server" visible="False">
                                <asp:TextBox ID="txtbusName" runat="server" CssClass="form-control" MaxLength="100"
                                    TabIndex="15"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" TargetControlID="txtbusName"
                                    FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                    FilterMode="ValidChars" ValidChars=" .,@#$^&*()_">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td style="margin-bottom: 10px">
                                <%--  <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="accAddMoreVehicle"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddMoreVehicle').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                <asp:Button ID="btnAddMoreVehicle" CssClass="btn btn-xs bigger btn-primary" OnClick="btnAddMoreVehicle_Click"
                                    runat="server" Text="Add" TabIndex="16" />&nbsp;&nbsp;&nbsp;<asp:Button ID="btnVehicleAMcncle"
                                        CssClass="btn btn-xs bigger btn-danger" runat="server" Text="Cancel" TabIndex="17"
                                        OnClick="btnVehicleAMcncle_Click1" />
                            </td>
                        </tr>
                    </tbody>
                </table>
                <asp:GridView ID="grdVehicle" runat="server" class="table table-bordered table-condensed"
                    AutoGenerateColumns="false" OnRowUpdating="grdVehicle_RowUpdating" OnRowDeleting="grdVehicle_RowDeleting"
                    DataKeyNames="intPriceId">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="vchCategoryName" HeaderText="Category Name" />
                        <asp:BoundField DataField="vchPrice" HeaderText="Price" />
                        <asp:BoundField DataField="intSeatNo" HeaderText="Total Seat No" />
                        <asp:BoundField DataField="intBackSeatNo" HeaderText="Back Seat No" />
                        <asp:BoundField DataField="vchBusName" HeaderText="Bus Name" />
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                    OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                                <asp:HiddenField ID="hdnV" runat="server" Value='<%#Eval("intCategory") %>' />
                                <asp:HiddenField ID="hdnPrice" runat="server" Value='<%#Eval("intPriceId") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <h4 class="margint-35">
                Itinerary</h4>
            <div class="table-responsive">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <table class="table table-striped table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th width="5%">
                                        Day<span style="color: #FF0000">*</span>
                                    </th>
                                    <th width="15%" style="display: none">
                                        Origin <span style="color: #FF0000">*</span>
                                    </th>
                                    <th style="display: none">
                                        Departure Time
                                    </th>
                                    <th style="display: none">
                                        Destination<span style="color: #FF0000">*</span>
                                    </th>
                                    <th width="15%" style="display: none">
                                        Arrival Time
                                    </th>
                                    <th width="15%">
                                        Image<span style="color: #FF0000">*</span>
                                    </th>
                                    <th width="35%">
                                        Itinerary Detail <span style="color: #FF0000">*</span>
                                    </th>
                                    <th width="15%" class="noPrint">
                                        &nbsp;
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td valign="top">
                                        <asp:TextBox ID="txtDay" CssClass="form-control" runat="server" TabIndex="18" MaxLength="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtDay"
                                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td style="display: none">
                                        <asp:TextBox ID="txtOrigin" CssClass="form-control" runat="server" TabIndex="19"
                                            MaxLength="100" Style="display: none"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtOrigin"
                                            FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                            ValidChars=" .,@#$^&*()_">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td style="display: none">
                                        <%-- <div class="input-group">
                                                    <asp:TextBox CssClass="form-control timePick" style="cursor:pointer;" ID="txtDepTime" runat="server" TabIndex="20"></asp:TextBox>
                                                    <div class="input-group-addon">
                                                        <span class="glyphicon glyphicon-time"></span>
                                                    </div>
                                                </div>--%>
                                        <div class="input-group">
                                            <asp:TextBox CssClass="form-control" ID="txtDepTime" runat="server" TabIndex="20"></asp:TextBox>
                                            <div class="input-group-addon">
                                                <asp:LinkButton ID="btnDep" Style="line-height: 15px" CssClass="btn btn-xs bigger btn-danger"
                                                    runat="server"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <cc1:MaskedEditExtender ID="MondayOpenMaskedEditExtender" runat="server" TargetControlID="txtDepTime"
                                            AcceptAMPM="true" MaskType="Time" Mask="99:99" AutoComplete="true" ClearTextOnInvalid="true" />
                                    </td>
                                    <td style="display: none">
                                        <asp:TextBox ID="txtDestination" CssClass="form-control" runat="server" TabIndex="21"
                                            MaxLength="100"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtDestination"
                                            FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                            ValidChars=" .,@#$^&*()_">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td style="display: none">
                                        <%--<div class="input-group">
                                    <asp:TextBox CssClass="form-control timePick" Style="cursor: pointer;" ID="txtArvTime"
                                        runat="server" TabIndex="22"></asp:TextBox>
                                    <div class="input-group-addon">
                                        <span class="glyphicon glyphicon-time"></span>
                                    </div>
                                </div>--%>
                                        <div class="input-group">
                                            <asp:TextBox CssClass="form-control" ID="txtArvTime" runat="server" TabIndex="22"></asp:TextBox>
                                            <div class="input-group-addon">
                                                <asp:LinkButton ID="btnArrTime" Style="line-height: 15px" CssClass="btn btn-xs bigger btn-danger"
                                                    runat="server"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" TargetControlID="txtArvTime"
                                            AcceptAMPM="true" MaskType="Time" Mask="99:99" AutoComplete="true" ClearTextOnInvalid="true" />
                                    </td>
                                    <td valign="top">
                                        <asp:FileUpload ID="fupItinerary" runat="server" onChange="return previewFile(this);" />
                                        <asp:HiddenField ID="hdnItineImg" runat="server" />
                                        <asp:HiddenField ID="hdnItineImgPath" runat="server" />
                                    </td>
                                    <td valign="top">
                                        <%--  <asp:TextBox ID="txtParticulars" CssClass="form-control" runat="server" TabIndex="23"
                                    MaxLength="500"></asp:TextBox>--%>
                                        <CKEditor:CKEditorControl ID="txtParticulars" BasePath="../ckeditor/" runat="server"
                                            TabIndex="31" Height="100"></CKEditor:CKEditorControl>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" TargetControlID="txtParticulars"
                                            FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                            ValidChars=" .,@#$^&*()_">
                                        </cc1:FilteredTextBoxExtender>
                                        <asp:HiddenField ID="hdnIterationId" runat="server" Value="0" />
                                    </td>
                                    <td style="margin-bottom: 10px">
                                        <%-- <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="ancAddMoreIT"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddmoreIT').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                        <asp:Button ID="btnAddmoreIT" OnClick="btnAddmoreIT_Click" CssClass="btn btn-xs bigger btn-primary"
                                            runat="server" Text="Add" TabIndex="24" />&nbsp;&nbsp;&nbsp;<asp:Button ID="btnITAMcncle"
                                                CssClass="btn btn-xs bigger btn-danger" runat="server" Text="Cancel" TabIndex="25"
                                                OnClick="btnITAMcncle_Click" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnAddmoreIT" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:GridView ID="grvItinerary" runat="server" class="table table-bordered table-condensed"
                    AutoGenerateColumns="false" OnRowUpdating="grvItinerary_RowUpdating" OnRowDeleting="grvItinerary_RowDeleting"
                    DataKeyNames="intItineraryId" OnRowDataBound="grvItinerary_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="intDay" HeaderText="Day" />
                        <%-- <asp:BoundField DataField="vchOrigin" HeaderText="Origin" />
                        <asp:BoundField DataField="vchDeparture" HeaderText="Departure Time" />
                        <asp:BoundField DataField="vchDestination" HeaderText="Destination" />
                        <asp:BoundField DataField="vchArrival" HeaderText="Arrival Time" />--%>
                        <asp:TemplateField HeaderText="Image">
                            <ItemTemplate>
                                <asp:Image ID="ImItineimg" runat="server" Height="40px" Width="40px" ImageUrl='<%#Eval("varItiImagePath") %>' />
                                <asp:HiddenField ID="hdnItineImg" Value='<%#Eval("varItineImageNm") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Itinerary Detail">
                            <ItemTemplate>
                                <%--<asp:Label ID="lblparticular" runat="server" Text='<%#Eval("vchParticulars") %>'></asp:Label>--%>
                                <asp:Literal ID="Litparticular" Visible="false" Text='<%# Eval("vchParticulars") %>'
                                    runat="server" Mode="PassThrough"></asp:Literal>
                                <div id="dvparticular" runat="server">
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--   <asp:BoundField DataField="vchParticulars" HeaderText="Particulars" />--%>
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                    OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                                <asp:HiddenField ID="hdnItr" runat="server" Value='<%#Eval("intItineraryId") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <h4 class="margint-35">
                Destinations</h4>
            <div class="table-responsive">
                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                    <ContentTemplate>
                        <table class="table table-striped table-bordered table-hover">
                            <thead>
                                <tr>
                                    <th width="10%">
                                        Day <span style="color: #FF0000">*</span>
                                    </th>
                                    <th width="25%">
                                        Image<span style="color: #FF0000">*</span>
                                    </th>
                                    <th width="50%">
                                        Destinations <span style="color: #FF0000">*</span>
                                    </th>
                                    <th width="15%" class="noPrint">
                                        &nbsp;
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td valign="top">
                                        <asp:TextBox ID="txtloc" runat="server" class="form-control" MaxLength="2" TabIndex="26"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtenderLoc" runat="server" TargetControlID="txtloc"
                                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td valign="top">
                                        <asp:FileUpload ID="fupSiteSeen" runat="server" onChange="return previewFile(this);" />
                                        <asp:HiddenField ID="hdnSiteImg" runat="server" />
                                        <asp:HiddenField ID="hdnSiteImgPath" runat="server" />
                                    </td>
                                    <td valign="top">
                                        <%--<asp:TextBox ID="txtPlace" MaxLength="500" runat="server" class="form-control" TabIndex="27"></asp:TextBox>--%>
                                        <CKEditor:CKEditorControl ID="txtPlace" BasePath="../ckeditor/" runat="server" TabIndex="31"
                                            Height="100"></CKEditor:CKEditorControl>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" TargetControlID="txtPlace"
                                            FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                            ValidChars=",- ">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td style="margin-bottom: 10px">
                                        <%-- <a class="btn btn-xs bigger btn-primary"   title="Add More" id="accAddmoreSite"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddmoreSite').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                        <asp:Button ID="btnAddmoreSite" OnClick="btnAddmoreSite_Click" CssClass="btn btn-xs bigger btn-primary"
                                            runat="server" Text="Add More" TabIndex="28" />&nbsp;&nbsp;&nbsp;<asp:Button ID="btnSiteAddMoreCncl"
                                                CssClass="btn btn-xs bigger btn-danger" runat="server" TabIndex="29" Text="Cancel"
                                                OnClick="btnSiteAddMoreCncl_Click" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnAddmoreSite" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:GridView ID="grdSite" runat="server" class="table table-bordered table-condensed"
                    AutoGenerateColumns="false" OnRowUpdating="grdSite_RowUpdating" OnRowDeleting="grdSite_RowDeleting"
                    DataKeyNames="intSiteId" OnRowDataBound="grdSite_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="vchLocation" HeaderText="Day" />
                        <asp:TemplateField HeaderText="Image">
                            <ItemTemplate>
                                <asp:Image ID="imSiteimg" runat="server" Height="40px" Width="40px" ImageUrl='<%#Eval("varSiteImagePath") %>' />
                                <asp:HiddenField ID="hdnSiteImg" Value='<%#Eval("varSiteImageNM") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Destinations">
                            <ItemTemplate>
                                <asp:Literal ID="litPlace" Text='<%#Eval("vchPlace") %>' runat="server"></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%-- <asp:BoundField DataField="vchPlace" HeaderText="Place" />--%>
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                    OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                                <%-- <asp:HiddenField ID="hdnL" runat="server" Value='<%#Eval("LocationId") %>' />--%>
                                <asp:HiddenField ID="hdnSite" runat="server" Value='<%#Eval("intSiteId") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <div class="form-horizontal addTable">
                <div class="form-group">
                    <label class="col-sm-1 control-label no-padding-right">
                        Inclusions</label>
                    <div class="col-sm-10 ">
                        <span class="colon">:</span>
                        <%--<asp:TextBox class="form-control" ID="txtInclusions" Rows="3" runat="server" TextMode="MultiLine"
                                TabIndex="12" MaxLength="500"></asp:TextBox>--%>
                        <CKEditor:CKEditorControl ID="txtInclusions" BasePath="../ckeditor/" runat="server"
                            TabIndex="31" Height="100"></CKEditor:CKEditorControl>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtInclusions"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" -,./">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed ">*</span>
                        <%--<div class="chrtr_lmt">
                                <span id="Span1" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>--%>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-1 control-label  no-padding-right" for="txtAddress">
                        Exclusions</label>
                    <div class="col-sm-10">
                        <span class="colon">:</span>
                        <%--<asp:TextBox class="form-control" ID="txtExclusions" runat="server" Rows="3" TextMode="MultiLine"
                                TabIndex="13" MaxLength="400"></asp:TextBox>--%>
                        <CKEditor:CKEditorControl ID="txtExclusions" BasePath="../ckeditor/" runat="server"
                            TabIndex="31" Height="100"></CKEditor:CKEditorControl>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtExclusions"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" -,./">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed ">*</span>
                        <%--<div class="chrtr_lmt">
                                <span id="Span3" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>--%>
                    </div>
                </div>
            </div>
            <h4 class="margint-35">
                Terms and Condition</h4>
            <CKEditor:CKEditorControl ID="CKEditorDescription" BasePath="../ckeditor/" runat="server"
                TabIndex="31"></CKEditor:CKEditorControl>
            <asp:TextBox ID="TextBox1" TextMode="MultiLine" Style="display: none" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                TabIndex="32" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                TabIndex="33" OnClick="btnReset_Click" />
            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
            <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
            <asp:HiddenField ID="hdnFile1" runat="server" Value="0" />
            <asp:HiddenField ID="hdnItr1" runat="server" Value="0" />
            <asp:HiddenField ID="hdnPrice1" runat="server" Value="0" />
            <asp:HiddenField ID="hdnSite1" runat="server" Value="0" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="UpdatePanel1"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
       
        function previewFile(e) {

            var FuControl = document.querySelector('#<%=fupAccom.ClientID %>');

            //preview.src = "";
            return checkForFileType(e);

        }
        function checkForFileType(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['jpg', 'jpeg', 'gif', 'png'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose jpg,jpeg,gif,png file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }
        function MyDelay() {

            setTimeout("FocusFunction()", 1000);
        }



        function FocusFunction() {

            document.getElementById("mainContent_ancAddMore").focus();
        }

        function pageLoad() {

           
            //MyDelay();
            //try { MaintainScroll(); } catch (e) { }

            $('.timePick').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                $(this).prev().focus();
            });

            $('.input-group-addon').click(function () {
                $(this).prev('.timePick').focus();
                $(this).focusNextInputField();
            });


            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                autoclose: true,
                dateFormat: 'dd-M-yy'


            });
            $('.dateAddon').click(function () {
                $(this).prev('.date-picker').focus();
                $(this).focusNextInputField();
            });
            $("#mainContent_txtPrice").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtextraPrice").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtfoodprice").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtRecreprice").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtroomPrice").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtExtPaxPrice").blur(function () {
                CheckDecimal(this);
                makeDecimal(this);
            });
            $("#mainContent_txtContactDtls").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtContactDtls'), 500, 'Span2');

            // Fooding Description
            $("#mainContent_txtFoodDesc").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtFoodDesc'), 500, 'Span1');

            // Recreation  Description
            $("#mainContent_txtRecreDesc").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span3');
            });
            chkMaxLength(document.getElementById('mainContent_txtRecreDesc'), 500, 'Span3');

            // Recreation  Description
            $("#mainContent_txtPkgdesc").bind('input propertychange', function () {
                chkMaxLength(this, 1000, 'Span4');
            });
            chkMaxLength(document.getElementById('mainContent_txtPkgdesc'), 1000, 'Span4');


            //            $("#mainContent_txtInclusions").bind('input propertychange', function () {
            //                chkMaxLength(this, 500, 'Span1');
            //            });
            //            chkMaxLength(document.getElementById('mainContent_txtInclusions'), 500, 'Span1');

            //            $("#mainContent_txtExclusions").bind('input propertychange', function () {
            //                chkMaxLength(this, 500, 'Span3');
            //            });
            //            chkMaxLength(document.getElementById('mainContent_txtExclusions'), 500, 'Span3');




            $("#mainContent_btnAddmoreIT").click(function (e) {

                if (!BlankTextBox('mainContent_txtDay', 'Day')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDay')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtDay', 1)) {
                    return false;
                };
                //                if (!BlankTextBox('mainContent_txtOrigin', 'Origin')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtOrigin')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtDepTime', 'Departure Time')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtDepTime')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtDestination', 'Destination')) {
                //                    return false;
                //                };

                //                if ($("#mainContent_txtOrigin").val() != '' && $("#mainContent_txtDestination").val() != '') {



                //                    if ($('#mainContent_txtOrigin').val() == $('#mainContent_txtDestination').val()) {

                //                        alert('Origin  can not be same with Destination !');
                //                        $('#mainContent_txtDestination').focus();

                //                        return false;
                //                    }


                //                }



                //                if (!IsSpecialCharacter1stPalce('mainContent_txtDestination')) {
                //                    return false;
                //                };
                //                if (!BlankTextBox('mainContent_txtArvTime', 'Arrival Time')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtArvTime')) {
                //                    return false;
                //                };

                //                if ($('#mainContent_txtDepTime').val() != '' && $('#mainContent_txtArvTime').val() != '') {


                //                    if ($('#mainContent_txtDepTime').val() == $('#mainContent_txtArvTime').val()) {

                //                        alert('Departure Time  can not be same with Arrival Time !');
                //                        $('#mainContent_txtArvTime').focus();

                //                        return false;
                //                    }

                //                }


                //        if (!CheckTime('txtDate', 'txtFromTime', 'txtToTime')) {
                //            return false;
                //        };
                if (document.getElementById('mainContent_hdnItineImg').value == "") {

                    if ($('#mainContent_fupItinerary').get(0).files.length === 0) {
                        alert("Please Upload a File");
                        $('#mainContent_fupItinerary').focus();
                        return false;
                    }
                }

                var idname = $("#mainContent_txtParticulars").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                if (ckValue.length === 0) {
                    alert("Itinerary Detail  can not be left blank !");
                    editor.focus();
                    return false;
                }
                //                if (!BlankTextBox('mainContent_txtParticulars', 'Particulars')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtParticulars')) {
                //                    return false;
                //                };

                return ConfirmAction('<%=btnAddmoreIT.ClientID%>')
            });



            $("#mainContent_btnITAMcncle").click(function (e) {



                $("#mainContent_txtDay").val("");
                //                $("#mainContent_txtOrigin").val("");
                //                $("#mainContent_txtDepTime").val("");
                //                $("#mainContent_txtDestination").val("");
                //                $("#mainContent_txtArvTime").val("");
                // $("#mainContent_txtParticulars").val("");

                var idname = $("#mainContent_txtParticulars").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                ckValue.val("");
                $("#mainContent_hdnItineImg").val("");
                $("#mainContent_hdnItineImgPath").val("");

            });
            $("#mainContent_btnDep").click(function (e) {
                $("#mainContent_txtDepTime").val("");
            });
            $("#mainContent_btnArrTime").click(function (e) {
                $("#mainContent_txtArvTime").val("");
            });

            $("#mainContent_btnAddmore").click(function (e) {
                //MyDelay();

                if (!BlankTextBox('mainContent_txtsqno', 'Sequence No')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlHotelName', 'Hotel Name')) {
                    return false;
                };
                if (!ValidateDropdown('mainContent_ddlRoomType', 'Room Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtNoNights', 'No. of Night')) {
                    return false;
                };

                if ($('mainContent_txtNoNights').val() == '0') {

                    alert('No.Of Night shouldnot be 0 !');
                    $('mainContent_txtNoNights').focus();
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtNoNights')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtNoNights', 1)) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtNoDays', 'No. of Days')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtNoDays')) {
                    return false;
                };

                if (!MinimumLengthValidation('mainContent_txtNoDays', 1)) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtroomPrice', 'Room Price')) {
                    return false;
                };

                var roomPrc = $('#mainContent_txtroomPrice').val();

                if (roomPrc == "0" || roomPrc == "0.00" || roomPrc == "0.0") {
                    alert('Room Price can not be ' + roomPrc + '');
                    $('#mainContent_txtroomPrice').focus();
                    return false;

                }


                if (!IsSpecialCharacter1stPalce('mainContent_txtroomPrice')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtExtPaxPrice', 'Ext Pax Price')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtExtPaxPrice')) {
                    return false;
                };

                if (document.getElementById('mainContent_hdnAccImgNm').value == "") {

                    if ($('#mainContent_fupAccom').get(0).files.length === 0) {
                        alert("Please Upload a File");
                        $('#mainContent_fupAccom').focus();
                        return false;
                    }
                }

                if (!BlankTextBox('mainContent_txtDesc', 'Descripton')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtDesc')) {
                    return false;
                };
                //                document.getElementById("mainContent_ancAddMore").focus();

                return ConfirmAction('<%=btnAddmore.ClientID%>')


            });

            $("#mainContent_btnAccomoAddmoreCncle").click(function (e) {



                $("#mainContent_txtsqno").val("");
                $("#mainContent_ddlHotelName").prop("selectedIndex", 0);
                $("#mainContent_ddlRoomType").prop("selectedIndex", 0);
                $("#mainContent_txtNoNights").val("");
                $("#mainContent_txtNoDays").val("");


                $("#mainContent_txtroomPrice").val("");
                $("#mainContent_txtExtPaxPrice").val("");
                $("#mainContent_txtDesc").val("");
                $("#mainContent_hdnAccImgNm").val("");
                $("#mainContent_hdnAccImgNmPath").val("");

            });




            $("#mainContent_btnAddmoreSite").click(function (e) {
                if (!BlankTextBox('mainContent_txtloc', 'Location')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtloc')) {
                    return false;
                };

                if (document.getElementById('mainContent_hdnSiteImg').value == "") {

                    if ($('#mainContent_fupSiteSeen').get(0).files.length === 0) {
                        alert("Please Upload a File");
                        $('#mainContent_fupSiteSeen').focus();
                        return false;
                    }
                }



                var idname = $("#mainContent_txtPlace").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                if (ckValue.length === 0) {
                    alert("Destinations can not be left blank !");
                    editor.focus();
                    return false;
                }
                //                if (!BlankTextBox('mainContent_txtPlace', 'Place')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtPlace')) {
                //                    return false;
                //                };
                return ConfirmAction('<%=btnAddmoreSite.ClientID%>')
            });
            $("#mainContent_btnSiteAddMoreCncl").click(function (e) {
                $("#mainContent_txtloc").val("");
                $("#mainContent_hdnSiteImg").val("");
                $("#mainContent_hdnSiteImgPath").val("");
                var idname = $("#mainContent_txtPlace").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                ckValue.val("");
            });


            $("#mainContent_btnAddMoreVehicle").click(function (e) {
                debugger;
                if (!ValidateDropdown('mainContent_ddlVehiclCat', 'Category')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPrice', 'Price')) {
                    return false;
                };

                var price = $('#mainContent_txtPrice').val();
                if (price == "0" || price == "0.00" || price == "0.0") {
                    alert('Price can not be ' + price + '');
                    $('#mainContent_txtPrice').focus();
                    return false;

                }
                if (!IsSpecialCharacter1stPalce('mainContent_txtPrice')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtTotSeat', 'Total Seat No')) {
                    return false;
                };

                var totalseat = $('#mainContent_txtTotSeat').val();
                if (totalseat == "0") {
                    alert('Total seat can not be ' + totalseat + '');
                    $('#mainContent_txtTotSeat').focus();
                    return false;

                }


                if (!IsSpecialCharacter1stPalce('mainContent_txtTotSeat')) {
                    return false;
                };
                if ($("#mainContent_txtSeatNo").length != 0) {
                    if (!BlankTextBox('mainContent_txtSeatNo', 'Back Seat No')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtSeatNo')) {
                        return false;
                    };


                    if (parseInt($('#mainContent_txtSeatNo').val()) > parseInt($('#mainContent_txtTotSeat').val())) {

                        alert('Back seat can not be greater than total seat. ');
                        $('#mainContent_txtSeatNo').focus();
                        return false;


                    }
                    if (!BlankTextBox('mainContent_txtbusName', 'Bus Name')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtbusName')) {
                        return false;
                    };

                }
                return ConfirmAction('<%=btnAddMoreVehicle.ClientID%>')

            });


            $("#mainContent_btnVehicleAMcncle").click(function (e) {

                $("#mainContent_ddlVehiclCat").prop("selectedIndex", 0);
                $("#mainContent_txtPrice").val("");
                $("#mainContent_txtTotSeat").val("");
                $("#mainContent_txtSeatNo").val("");
                $("#mainContent_txtbusName").val("");



            });

            $("#mainContent_btnSubmit").click(function (e) {


                if (!BlankTextBox('mainContent_txtPackageNm', 'Package Name')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtPackageNm')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtPackageNm', 4)) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtContactDtls', 'Contact Details')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtContactDtls')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtContactDtls', 4)) {
                    return false;
                }


                if (!BlankTextBox('mainContent_txtValidFrom', 'Valid From')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtValidFrom')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtValidTO', 'Valid To')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtValidTO')) {
                    return false;
                };
                if (!CompareDateRange('mainContent_txtValidFrom', 'mainContent_txtValidTO', 'Valid From', 'Valid To')) {
                    return false;
                };


                //                if ((document.getElementById('mainContent_rbtnYes').checked == false) && (document.getElementById('mainContent_rbtnNo').checked == false)) {
                //                    alert('Please choose Couple Package');
                //                    $("#mainContent_rbtnYes").focus();
                //                    return false;
                //                };

                //                if ($('#mainContent_txtnoOfpeople').length >= 1) {

                if ($('#mainContent_txtnoOfpeople').val() == '') {

                    if (!BlankTextBox('mainContent_txtnoOfpeople', 'No of Adult/Child')) {
                        return false;
                    };

                }

                if ($('#mainContent_txtnoofchild').val() == '') {

                    if (!BlankTextBox('mainContent_txtnoofchild', 'No of Adult/Child')) {
                        return false;
                    };

                }

                if ($('#mainContent_txtnoOfpeople').val() > 2) {

                    alert('Mora than 2 Adult can not be added');
                    $("#mainContent_txtnoOfpeople").focus();
                    return false;


                }
                if ($('#mainContent_txtnoofchild').val() > 2) {

                    alert('Mora than 2 Child can not be added');
                    $("#mainContent_txtnoofchild").focus();
                    return false;


                }

                //                };

                if (!BlankTextBox('mainContent_txtmob', 'Mobile No')) {
                    return false;
                };

                if ($('#mainContent_grvAccomm').length == 0) {

                    alert('Please add Accommodation !');
                    $('#mainContent_txtsqno').focus();
                    return false;
                }



                //--------------------------------------------Fooding Charge--------------------------------------------

                //                if (!BlankTextBox('mainContent_txtfoodprice', 'Fooding Charge(per head)')) {
                //                    return false;
                //                };

                //                if (!IsSpecialCharacter1stPalce('mainContent_txtfoodprice')) {
                //                    return false;
                //                };

                //                if (!BlankTextBox('mainContent_txtFoodDesc', 'Fooding Description')) {
                //                    return false;
                //                };

                //                if (!IsSpecialCharacter1stPalce('mainContent_txtFoodDesc')) {
                //                    return false;
                //                };


                //                if (!BlankTextBox('mainContent_txtRecreprice', 'Recreation Charge(per head)')) {
                //                    return false;
                //                };

                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecreprice')) {
                //                    return false;
                //                };

                //                if (!BlankTextBox('mainContent_txtRecreDesc', 'Recreation Description')) {
                //                    return false;
                //                };

                //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecreDesc')) {
                //                    return false;
                //                };





                //                if (!BlankTextBox('mainContent_txtInclusions', 'Inclusions')) {
                //                    return false;
                //                };
                //                if (!IsSpecialCharacter1stPalce('mainContent_txtInclusions')) {
                //                    return false;
                //                };

                //                if (!BlankTextBox('mainContent_txtExclusions', 'Exclusions')) {
                //                    return false;
                //                };

                //                if (!IsSpecialCharacter1stPalce('mainContent_txtExclusions')) {
                //                    return false;
                //                };


                //                if ($('#mainContent_grdVehicle').length == 0) {

                //                    alert('Please add Vehicle Price !');
                //                    $('#mainContent_ddlVehiclCat').focus();
                //                    return false;
                //                }

                if ($('#mainContent_grvItinerary').length == 0) {

                    alert('Please add Itinerary !');
                    $('#mainContent_txtDay').focus();
                    return false;
                }



                if ($('#mainContent_grdSite').length == 0) {

                    alert('Please add Site Seen !');
                    $('#mainContent_txtloc').focus();
                    return false;
                }


                var idname = $("#mainContent_txtInclusions").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                if (ckValue.length === 0) {
                    alert("Inclusions can not be left blank !");
                    editor.focus();
                    return false;
                }

                var idname = $("#mainContent_txtExclusions").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                if (ckValue.length === 0) {
                    alert("Exclusions can not be left blank !");
                    editor.focus();
                    return false;
                }

                return Confirm();

            });


            $("#mainContent_btnReset").click(function (e) {

                return ResetConfirm();

            });





        }

        function UpLoadStarted(sender) {

            if (sender.value.trim() != "") {
                var checkfileupload = sender.value.trim();
                if (checkfileupload != '') {
                    var path1_length1 = checkfileupload.length;
                    var path1_length2 = checkfileupload.lastIndexOf('.');
                    var path1_extension = checkfileupload.substr(path1_length2 + 1, path1_length1);
                    if ((path1_extension.toUpperCase() != "JPG") && (path1_extension.toUpperCase() != "JPEG") && (path1_extension.toUpperCase() != "BMP") && (path1_extension.toUpperCase() != "GIF") && (path1_extension.toUpperCase() != "PDF") && (path1_extension.toUpperCase() != "DOCX") && (path1_extension.toUpperCase() != "DOC")) {
                        alert(" Invalid File! \n Please Upload JPG,JPEG,BMP,GIF,PDF,DOC,DOCX files only.");
                        sender.value = "";
                        return false;
                    }
                    //                else {
                    //                    $('#filesave').click();
                    //                    return true;
                    //                }
                }
            }

        }



        function AddMoreCancel() {

            if (!confirm('Are you sure you want to Cancel?')) {

                return false;
            }

            else {

                return true;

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

        function Confirm() {


            if ($('#mainContent_hdnId').val() == "0") {

                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else if ($('#mainContent_hdnId').val() != "0") {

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
