<%--#region Page Info
//**********************************************************************************************
// File Name             :  AddTrvlPckg.aspx
// Description           :  Add local sightseeing
// Created by            :  
// Created on            :  25/05/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//                              1                           23/05/2016          Subhashree Chinaray             Removed arrival,departure date,added snippet
//                                                                                                              did changes in service implementation for successful build the page                                                   
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LocalSightSeeing
// **********************************************************************************************'*****************
#endregion
--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" validaterequest="false" inherits="AddTrvlPckg, App_Web_addtrvlpckg.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../js/custom.js" type="text/javascript"></script>
    <%--<input type="text" class="form-control input-small timepicker1" readonly>--%><%--<input type="text" class="form-control input-small timepicker1" readonly>--%>
    <script type="text/javascript">
        MasterTitle = "Add Package";
        indicate = true;
    </script>
    <style type="text/css">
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
        .btn-primary
        {
            height: 26px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="table-responsive">
                <div class="addTable">
                    <div class="form-horizontal">
                        <h4 class="sml_hdng">
                            Package Information</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="ddlAgentName">
                                    Package Name</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox ID="txtpackagename" CssClass="form-control" runat="server" MaxLength="500"></asp:TextBox>
                                   <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtpackagename"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters, Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" -">
                                    </cc1:FilteredTextBoxExtender>--%>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="ddlAgentName">
                                    Package Iteration</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span> <span>
                                        <asp:CheckBox ID="CheckBox1" runat="server" ValidationGroup="chke" />Mon</span>
                                    <span>
                                        <asp:CheckBox ID="CheckBox2" runat="server" ValidationGroup="chke" />Tue</span>
                                    <span>
                                        <asp:CheckBox ID="CheckBox3" runat="server" ValidationGroup="chke" />Wed</span>
                                    <span>
                                        <asp:CheckBox ID="CheckBox4" runat="server" ValidationGroup="chke" />Thu</span>
                                    <span>
                                        <asp:CheckBox ID="CheckBox5" runat="server" ValidationGroup="chke" />Fri</span>
                                    <br />
                                    <span>
                                        <asp:CheckBox ID="CheckBox6" runat="server" ValidationGroup="chke" />Sat</span>
                                    <span>
                                        <asp:CheckBox ID="CheckBox7" runat="server" ValidationGroup="chke" />Sun</span>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                    Departure Time</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <div class="input-group timepicker">
                                        <%--<input type="text" class="form-control input-small timepicker1" readonly>--%>
                                        <asp:TextBox ID="txtdptime" runat="server" class="form-control input-small timePick"></asp:TextBox>
                                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                    </div>
                                </div>
                                <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                                    Return Arrival Time</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <div class="input-group timepicker">
                                        <%--<input type="text" class="form-control input-small timepicker1" readonly>--%>
                                        <asp:TextBox ID="txtartime" runat="server" class="form-control input-small timePick"></asp:TextBox>
                                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                                    </div>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                    Valid From</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <div class="input-group" style="width: 100%;">
                                        <asp:TextBox ID="txtvalidfrom" runat="server" Style="cursor: pointer;" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                    <span class="requireed">*</span>
                                </div>
                                <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                                    Valid To</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <div class="input-group" style="width: 100%;">
                                        <asp:TextBox ID="txtvalidto" runat="server" Style="cursor: pointer;" CssClass="form-control date-picker"
                                            data-date-format="dd-M-yyyy"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                    Snippet</label>
                                <div class="col-sm-3">
                                    <span class="colon">:</span>
                                    <asp:TextBox class="form-control" ID="txtContactDtls" Height="100px" runat="server"
                                        TextMode="MultiLine" Rows="1" TabIndex="2" MaxLength="500"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtContactDtls"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                        FilterMode="ValidChars" ValidChars=" -,./">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                    <div class="chrtr_lmt">
                                        <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                                </div>
                                <label class="col-sm-2 col-lg-offset-1 col-sm-offset-1 control-label no-padding-right"
                                    for="inputPIN">                                   
                                        Mobile No
                                </label>
                                <div class="col-sm-3">
                                    <span class="colon" id="span4" runat="server">:</span>
                                    <asp:TextBox ID="txtmob" MaxLength="10" runat="server" CssClass="form-control"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" TargetControlID="txtmob"
                                FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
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
                        </div>
                        <h4 class="sml_hdng">
                            Price As per Vehicle Category</h4>
                        <div class="table-responsive">
                            <table class="table table-striped table-bordered table-hover">
                                <thead>
                                    <tr>
                                        <th width="400">
                                            Vehicle category<span style="color: #FF0000">*</span>
                                        </th>
                                        <th width="400">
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
                                        <th width="200">
                                        </th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:DropDownList ID="ddlVehiclCat" runat="server" class="form-control" 
                                                TabIndex="14" AutoPostBack="true" 
                                                onselectedindexchanged="ddlVehiclCat_SelectedIndexChanged">
                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPrice" CssClass="form-control" runat="server" TabIndex="15" MaxLength="9"></asp:TextBox>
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
                                        <td colspan="11" align="right">
                                            <%--  <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="accAddMoreVehicle"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddMoreVehicle').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                            <asp:Button ID="btnAddMoreVehicle" CssClass="btn btn-xs bigger btn-primary" OnClick="btnAddMoreVehicle_Click"
                                                runat="server" Text="Add" TabIndex="16" />&nbsp;&nbsp;&nbsp;<asp:Button ID="btnVehicleAMcncle"
                                                    CssClass="btn btn-xs bigger btn-danger" runat="server" Text="Cancel" TabIndex="17"
                                                    OnClick="btnVehicleAMcncle_Click1" />
                                            &nbsp;
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <asp:GridView ID="grdVehicle" runat="server" class="table table-bordered table-condensed"
                                AutoGenerateColumns="false" OnRowUpdating="grdVehicle_RowUpdating" OnRowDeleting="grdVehicle_RowDeleting"
                                DataKeyNames="PriceId">
                                <%-- OnRowUpdating="grdVehicle_RowUpdating" OnRowDeleting="grdVehicle_RowDeleting"--%>
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CatS" HeaderText="Category Name" />
                                    <asp:BoundField DataField="dcmPrice" HeaderText="Price" />
                                    <asp:BoundField DataField="intNoofAdlt" HeaderText="Total Seat No" />
                                    <asp:BoundField DataField="intNoofChlid" HeaderText="Back Seat No" />
                                    <asp:BoundField DataField="vchChqueDDNo" HeaderText="Bus Name" />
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
                                            <asp:HiddenField ID="hdnV" runat="server" Value='<%#Eval("CatId") %>' />
                                            <asp:HiddenField ID="hdnPrice" runat="server" Value='<%#Eval("PriceId") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <h4 class="sml_hdng">
                            Destinations</h4>
                        <div class="table-responsive">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <table class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <th width="10%">
                                                    Location <span style="color: #FF0000">*</span>
                                                </th>
                                                <th width="25%">
                                                    Image<span style="color: #FF0000">*</span>
                                                </th>
                                                <th width="50%">
                                                    Destinations<span style="color: #FF0000">*</span>
                                                </th>
                                                <th width="15%" class="noPrint">
                                                    &nbsp;
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td valign="top">
                                                    <asp:TextBox ID="txtloc" runat="server" class="form-control" MaxLength="200" TabIndex="26"></asp:TextBox>
                                                   
                                                </td>
                                                <td valign="top">
                                                    <asp:FileUpload ID="fupDesti" runat="server" 
                                                        onChange="return previewFile(this);" />
                                                    <asp:HiddenField ID="hdnDestiImg" runat="server" />
                                                    <asp:HiddenField ID="hdnDestiImgPath" runat="server" />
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
                                                <td align="right">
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
                                DataKeyNames="intDestId" onrowdatabound="grdSite_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                                        <ItemTemplate>
                                            <%#Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="vchLocation" HeaderText="Location" />
                                    <asp:TemplateField HeaderText="Image">
                                        <ItemTemplate>
                                            <asp:Image ID="imDestiimg" runat="server" Height="40px" Width="40px" ImageUrl='<%#Eval("varDestiImagePath") %>' />
                                            <asp:HiddenField ID="hdnDestiImg" Value='<%#Eval("varDestiImageNM") %>' runat="server" />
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
                                            <asp:HiddenField ID="hdnDesti" runat="server" Value='<%#Eval("intDestId") %>' />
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
                        <h4 class="sml_hdng">
                            Itinerary</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <div class="col-sm-12">
                                    <CKEditor:CKEditorControl ID="CKEItinerary" BasePath="../ckeditor/" runat="server"
                                        Height="150px"></CKEditor:CKEditorControl>
                                    <asp:TextBox ID="TextBox2" TextMode="MultiLine" Style="display: none" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Inclusions</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <div class="col-sm-12">
                                   <CKEditor:CKEditorControl ID="txtInclusions" BasePath="../ckeditor/" runat="server"
                                        TabIndex="31" Height="100"></CKEditor:CKEditorControl>
                                    <asp:TextBox ID="TextBox3" TextMode="MultiLine" Style="display: none" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>

                        <h4 class="sml_hdng">
                            Exclusions</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <div class="col-sm-12">
                                    <CKEditor:CKEditorControl ID="txtExclusions" BasePath="../ckeditor/" runat="server"
                                        TabIndex="31" Height="100"></CKEditor:CKEditorControl>
                                    <asp:TextBox ID="TextBox4" TextMode="MultiLine" Style="display: none" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>

                        <h4 class="sml_hdng">
                            Terms and Condition</h4>
                        <div class="well well-sm custom_color">
                            <div class="form-group">
                                <div class="col-sm-12">
                                    <CKEditor:CKEditorControl ID="CKEditor1" BasePath="../ckeditor/" runat="server"></CKEditor:CKEditorControl>
                                    <asp:TextBox ID="TextBox1" TextMode="MultiLine" Style="display: none" runat="server"></asp:TextBox>
                                    <span class="requireed">*</span>
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                    TabIndex="16" OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                    TabIndex="17" OnClick="btnReset_Click" />
                                <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnPrice1" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnDesti1" runat="server" Value="0" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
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
    <!-- Modal 1-->
    <script type="text/javascript" language="javascript">
        function previewFile(e) {

            var FuControl = document.querySelector('#<%=fupDesti.ClientID %>');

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

        Sys.Application.add_load(function () {
            $('.timePick').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                $(this).prev().focus();
            });

            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy'
            });
            $('.dateAddon').click(function () {
                $(this).prev('.date-picker').focus();
                $(this).focusNextInputField();
            });

            $('.input-group-addon').click(function () {
                $(this).prev('.timePick').focus();
                $(this).focusNextInputField();
            });

        });
        function pageLoad() {
            $('.timePick').timepicker({
                minuteStep: 1,
                showSeconds: false,
                showMeridian: true
            }).next().on(ace.click_event, function () {
                $(this).prev().focus();
            });

            $('.date-picker').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy'
            });
            $('.dateAddon').click(function () {
                $(this).prev('.date-picker').focus();
                $(this).focusNextInputField();
            });

            $('.input-group-addon').click(function () {
                $(this).prev('.timePick').focus();
                $(this).focusNextInputField();
            });
            $("#mainContent_txtContactDtls").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtContactDtls'), 500, 'Span2');


            $("#mainContent_txtPrice").blur(function () {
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

            $("#mainContent_txtFoodDesc").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtFoodDesc'), 500, 'Span1');


            $("#mainContent_txtRecreDesc").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span3');
            });
            chkMaxLength(document.getElementById('mainContent_txtRecreDesc'), 500, 'Span3');


            //            function Count(num) {
            //                var intnum = num.value;
            //                if (intnum.lastIndexOf('.') < 0) {
            //                    if (parseInt(intnum.length) > 7) {
            //                        var txtFieldVal = intnum;
            //                        var txtMaxTextSize = txtFieldVal.substr(0, 7);
            //                        num.value = txtMaxTextSize;
            //                        formatCurrency(num);
            //                        return false;
            //                    }
            //                    else {
            //                        formatCurrency(num);
            //                        return true;
            //                    }
            //                }
            //                else {
            //                    var txtText = intnum.substring(0, intnum.lastIndexOf('.'))
            //                    if (parseInt(txtText.length) > 7) {
            //                        var txtTextSize = txtText.substr(0, 7);
            //                        num.value = txtTextSize;
            //                        formatCurrency(num);
            //                        return false;

            //                    }
            //                    else {
            //                        formatCurrency(num);
            //                        return true;
            //                    }

            //                }
            //            }



            $("#mainContent_btnReset").click(function (e) {

                return ResetConfirm();

            });
            $("#mainContent_btnSubmit").click(function (e) {


                if (!BlankTextBox('mainContent_txtpackagename', 'Package Name')) {

                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtpackagename')) {

                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtpackagename', 1)) {

                    return false;
                }

                if (!$('#mainContent_CheckBox1').is(':checked')) {
                    if (!$('#mainContent_CheckBox2').is(':checked')) {
                        if (!$('#mainContent_CheckBox3').is(':checked')) {
                            if (!$('#mainContent_CheckBox4').is(':checked')) {
                                if (!$('#mainContent_CheckBox5').is(':checked')) {
                                    if (!$('#mainContent_CheckBox6').is(':checked')) {
                                        if (!$('#mainContent_CheckBox7').is(':checked')) {
                                            alert('No Package Iteration is Selected');
                                            $('#mainContent_CheckBox1').focus();
                                            return false;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }



                if (!BlankTextBox('mainContent_txtdptime', 'Departure Time')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtartime', 'Return Arrival Time')) {
                    return false;
                };



                if ($('#mainContent_txtdptime').val() != '' && $('#mainContent_txtartime').val() != '') {

                    if ($('#mainContent_txtdptime').val() == $('#mainContent_txtartime').val()) {

                        alert('Departure Time  can not be same with Return Arrival Time !');
                        $('#mainContent_txtartime').focus();
                        return false;
                    }

                }

                if (!BlankTextBox('mainContent_txtvalidfrom', 'Valid From')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtvalidto', 'Valid To')) {
                    return false;
                };
                if (!CompareDateRange('mainContent_txtvalidfrom', 'mainContent_txtvalidto', 'Valid From', 'Valid To')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtContactDtls', 'Snippet')) {
                    return false;
                };

                if ($('#mainContent_grdVehicle').length == 0) {

                    alert('Please add Price As per Vehicle Category !');
                    $('#mainContent_ddlVehiclCat').focus();
                    return false;
                }

                if ($('#mainContent_grdSite').length == 0) {

                    alert('Please add Destinations !');
                    $('#mainContent_txtloc').focus();
                    return false;
                }

                var idname = $("#mainContent_CKEItinerary").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();                
                if (ckValue.length === 0) {
                    alert("Itinerary can not be left blank !");
                    ckValue.focus();
                    return false;
                }


                var idname = $("#mainContent_txtInclusions").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                if (ckValue.length === 0) {
                    alert("Inclusions can not be left blank !");
                    ckValue.focus();
                    return false;
                }

                var idname = $("#mainContent_txtExclusions").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                if (ckValue.length === 0) {
                    alert("Exclusions can not be left blank !");
                    ckValue.focus();
                    return false;
                }


                var idname = $("#mainContent_CKEditor1").attr('id');
                var editor = CKEDITOR.instances[idname];
                var ckValue = editor.getData().trim();
                if (ckValue.length === 0) {
                    alert('Description cannot be left blank');
                    editor.focus();
                    return false;
                }

                return Confirm();

            });


            $("#mainContent_btnAddMoreVehicle").click(function (e) {

                if (!ValidateDropdown('mainContent_ddlVehiclCat', 'Category')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtPrice', 'Price')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPrice')) {
                    return false;
                };
                var price = $('#mainContent_txtPrice').val();
                if (price == "0" || price == "0.00" || price == "0.0") {
                    alert('Price can not be ' + price + '');
                    $('#mainContent_txtPrice').focus();
                    return false;

                }

                if (!BlankTextBox('mainContent_txtTotSeat', 'Total Seat No')) {
                    return false;
                };
                var totalseat = $('#mainContent_txtTotSeat').val();
                if (totalseat == "0") {
                    alert('Total seat can not be ' + totalseat + '');
                    $('#mainContent_txtTotSeat').focus();
                    return false;

                }
                var vehicle = $('select#mainContent_ddlVehiclCat option:selected').val();

                if (vehicle == 38) {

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
                $("#mainContent_txtSeatNo").val("");
                $("#mainContent_txtTotSeat").val("");
                $("#mainContent_txtbusName").val("");


            });


        }
        $("#mainContent_btnAddmoreSite").click(function (e) {
            if (!BlankTextBox('mainContent_txtloc', 'Location')) {
                return false;
            };

            if (!IsSpecialCharacter1stPalce('mainContent_txtloc')) {
                return false;
            };

            if (document.getElementById('mainContent_hdnDestiImg').value == "") {

                if ($('#mainContent_fupDesti').get(0).files.length === 0) {
                    alert("Please Upload a File");
                    $('#mainContent_fupDesti').focus();
                    return false;
                }
            }



            var idname = $("#mainContent_txtPlace").attr('id');
            var editor = CKEDITOR.instances[idname];
            var ckValue = editor.getData().trim();
            if (ckValue.length === 0) {
                alert("Destinations can not be left blank !");
                ckValue.focus();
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
            $("#mainContent_hdnDestiImg").val("");
            $("#mainContent_hdnDestiImgPath").val("");
            var idname = $("#mainContent_txtPlace").attr('id');
            var editor = CKEDITOR.instances[idname];
            var ckValue = editor.getData().trim();
            ckValue.val("");
        });
        function Confirm() {

            if (document.getElementById('mainContent_btnSubmit').value == "Submit") {

                if (!confirm('Are you sure you want to Submit?')) {

                    return false;
                }
                else {

                    return true;
                }
            }
            else if (document.getElementById('mainContent_btnSubmit').value == "Update") {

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
