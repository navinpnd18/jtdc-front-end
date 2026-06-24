<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="HotelEdit" CodeFile="HotelEdit.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
 <script type="text/javascript">
     indicate = true;
     MasterTitle = "Properties"
    </script>


    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="table-responsive">
        <div class="addTable">
            <div class="form-horizontal">
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Unit Name</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtUnitName" CssClass="form-control" runat="server" TabIndex="1"
                            MaxLength="100"></asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                       </label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                       
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                        Contact Person</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtContactPerson" CssClass="form-control" runat="server" TabIndex="2"
                            MaxLength="100"></asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                        Mobile No</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="6"
                            MaxLength="10"></asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtMobileNo" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                        Landline Number</label>
                    <div class="col-sm-1">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtLandlineSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                            TabIndex="7" MaxLength="6"> </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtLandlineSTDCode" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtContactNo" runat="server" Placeholder="Number"
                            TabIndex="8" MaxLength="10"> </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtContactNo" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtFaxNo">
                        Fax</label>
                    <div class="col-sm-1">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtFaxSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                            TabIndex="9" MaxLength="6"> </asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtFaxSTDCode" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtFaxNo" CssClass="form-control" runat="server" Placeholder="Number"
                            TabIndex="10" MaxLength="10"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtFaxNo" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                        Email Id</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtEmailId" CssClass="form-control" runat="server" TabIndex="11"
                            MaxLength="50"></asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                        Address</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtAddress" runat="server" TextMode="MultiLine"
                            Height="30px" TabIndex="12"></asp:TextBox>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                        <asp:HiddenField ID="hdnRemainChar" runat="server" />
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        State</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="13">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        District</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-control" TabIndex="14"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Location</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control" TabIndex="14">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        PIN</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtPIN" runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                        <span class="requireed">*</span>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True"
                            FilterType="Custom, Numbers" TargetControlID="txtPIN">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Registration No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtResistrationNo" runat="server" TabIndex="15"
                            MaxLength="6"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        Pan No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtPanNo" runat="server" TabIndex="15" MaxLength="6"> </asp:TextBox>
                        <span class="requireed">*</span> <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Service Tax No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtServiceTaxNo" runat="server" TabIndex="15"
                            MaxLength="6"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                        Labour License No.</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtLabourLicenseNo" runat="server" TabIndex="15"
                            MaxLength="6"> </asp:TextBox>
                        <span class="requireed">*</span> <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Snippet</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtSnippet" runat="server" TabIndex="15" MaxLength="200"
                            TextMode="MultiLine"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Latitude</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtLatitude" runat="server" TabIndex="15" MaxLength="200"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Longitude</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtLongitude" runat="server" TabIndex="15"
                            MaxLength="200"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <h4 class="sml_hdng">
                    Check In/Out Policy</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            Type</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rbtnType" runat="server" RepeatDirection="Horizontal" 
                                AutoPostBack="true" onselectedindexchanged="rbtnType_SelectedIndexChanged">
                                <asp:ListItem Value="1" Selected="True">Hourly</asp:ListItem>
                                <asp:ListItem Value="2">Timely</asp:ListItem>
                            </asp:RadioButtonList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                            Time</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlTime" runat="server" CssClass="form-control" TabIndex="14">
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                </div>

                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Bank Name</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlBank" CssClass="form-control" runat="server">
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Branch Name</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtBranchName" runat="server" TabIndex="15" MaxLength="200"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        Account No</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtAccnt" runat="server" TabIndex="15" MaxLength="200"
                            TextMode="MultiLine"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                        IFSC Code</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:TextBox class="form-control" ID="txtIFSC" runat="server" TabIndex="15" MaxLength="200"> </asp:TextBox>
                        <span class="requireed">*</span>
                    </div>
                </div>
                <h4 class="sml_hdng">
                    Property Information Details</h4>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                        <div class="col-sm-12">
                            <CKEditor:CKEditorControl ID="CKEditor1" BasePath="../ckeditor/" runat="server"></CKEditor:CKEditorControl>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                </div>
                <div class="well well-sm custom_color">
                    <div class="form-group">
                       
        <asp:GridView ID="grdFacility" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="intFacilityID" HeaderStyle-CssClass="GVHeader" 
                            OnRowDataBound="grdTag_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                        <asp:HiddenField ID="hdnTagID" runat="server" Value='<%# Eval("FacilityDetailID") %>' />
                        <asp:HiddenField ID="hdnFacilityID" runat="server" Value='<%# Eval("intFacilityID") %>' />
                        <asp:HiddenField ID="hdnStatus" runat="server" Value='<%# Eval("Status") %>' />
                    </ItemTemplate>
                    <HeaderStyle Width="35px" />
                    <ItemStyle Width="35px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Facility Title" DataField="vchFacilityTitle"></asp:BoundField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
        </asp:GridView>
                       
                    </div>
                </div>
                <div class="form-group">&nbsp;<table class="table table-bordered table-responsive">
                        <thead>
                          <tr>
                            <th>Room Type</th>
                            <th>No of room</th>
                            <th>Price per day</th>
                             <th>No of person</th>
                             <th>Extra Person</th>
                             <th>Extra Bed</th>
                             <th>Extra Person Rate</th>
                           <th width="5%"></th>
                          </tr>
                        </thead>
                        <tbody>
                          <tr>
                                <td width="10%">
                                    <asp:DropDownList ID="ddlRoom" class="form-control" runat="server">
                                    </asp:DropDownList>
                                </td>
                                <td >
                                       <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%>
       <div class="input-group timepicker">
                               <asp:TextBox ID="txtNoofRoom" runat="server" 
                                   class="form-control" TabIndex="10"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtNoofRoom"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
           
        </div>              
                                </td>
                                 <td >
                                        <div class="input-group timepicker">
                               <asp:TextBox ID="txtPrcPerday" runat="server" class="form-control " 
                                                TabIndex="11" style="margin-top: 0px"></asp:TextBox>

           <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtPrcPerday"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
        </div>            
                                </td>
                                <td>
                                         <asp:TextBox ID="txtNoofPersn" CssClass="form-control" runat="server" 
                                             TabIndex="12" style="text-align: right"></asp:TextBox>
                                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtNoofPersn"
                                FilterType="Custom, Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                                </td>
                                <td>
                                         <asp:TextBox ID="txtExtrapersn" CssClass="form-control" runat="server" 
                                             TabIndex="13" style="text-align: right"></asp:TextBox>
                                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" TargetControlID="txtExtrapersn"
                                FilterType="Custom, Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                                </td>
                                
                                <td>
                                         <asp:TextBox ID="txtExtrabed" CssClass="form-control" runat="server" 
                                             TabIndex="13" style="text-align: right"></asp:TextBox>
                                         <cc1:FilteredTextBoxExtender ID="txtExtrabed_FilteredTextBoxExtender" 
                                             runat="server" TargetControlID="txtExtrabed"
                                FilterType="Custom, Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                                </td>
                                
                                <td>
                                         <asp:TextBox ID="txtExtrapersnRate" CssClass="form-control" runat="server" 
                                             TabIndex="13" style="text-align: right"></asp:TextBox>
                                         <cc1:FilteredTextBoxExtender ID="txtExtrapersnRate_FilteredTextBoxExtender" 
                                             runat="server" TargetControlID="txtExtrapersnRate"
                                FilterType="Custom, Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                                </td>
                                
                                <td align="right" width="5%">
                                <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server" 
                                                            onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                                            </i></a>        
                                <asp:Button ID="btnAddmore"  OnClick="btnAddmore_Click" cssClass="btn btn-primary btn-sm" runat="server" Text="Add More" Style="display: none;" TabIndex="14"/>
                                </td>
                            </tr>
                          </tbody>
                      </table>
                
                
                
                
                    <br />
                    <br />
              
   
            <asp:GridView ID="grdRoom" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" 
            PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="intHotelRoomID" HeaderStyle-CssClass="GVHeader" 
                        onrowdeleting="grdRoom_RowDeleting" onrowupdating="grdRoom_RowUpdating" 
           >
                                <Columns>
                                   <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                                    <asp:BoundField HeaderText="Room Type" DataField="vchRoomType">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Rooms" DataField="vchNoOfRoomsAvailable">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                     <asp:BoundField HeaderText="Price per day" DataField="dcmPricePerDay">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    
                                    <asp:BoundField HeaderText="No of Person" DataField="vchNoOfPerson">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Extra Person" DataField="intExtraPerson">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Extra Bed" DataField="intExtraBed">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Extra Person Rate" DataField="dcmExtraPersonRate">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                       <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                                 <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("intTariffConfigID") %>' />
                                 <asp:HiddenField ID="hdnID" runat="server" Value='<%#Eval("intID") %>' />
                                 <asp:HiddenField ID="hdnHotelRoomId" runat="server" Value='<%#Eval("intHotelRoomID") %>' />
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
                                
                                <EmptyDataTemplate>
                                    <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                        No Records Found.
                                    </div>
                                </EmptyDataTemplate>
                                <HeaderStyle Font-Bold="True" />
                                <PagerStyle CssClass="paging" />
                            </asp:GridView>
                              
                
                
                
                </div>




                <div class="form-group">
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                            TabIndex="16" OnClick="btnSubmit_Click" OnClientClick="return validate();" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" />
                         <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                             <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
                    </div>
                </div>
            </div>
        </div>
    </div>




    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 400, 'Span2');

            $("#mainContent_txtPrcPerday").blur(function () {
                makeDecimal(this);
            });



            $("#mainContent_txtExtrapersnRate").blur(function () {
                makeDecimal(this);
            });

        }

        function validate() {

            if (!BlankTextBox('mainContent_txtUnitName', 'Unit Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtUnitName')) {
                return false;
            };

            if (!ValidateDropdown('mainContent_ddlPropertyType', 'Property Type')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtContactPerson', 'Contact Person')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtContactPerson')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtMobileNo', 'Mobile Number')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtMobileNo')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtEmailId', 'Email_Id')) {
                return false;
            };
            if (!ValidateEmail('mainContent_txtEmailId')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtAddress')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlDistrict', 'District')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlLocation', 'Location')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtPIN', 'Pin')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPIN')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtResistrationNo', 'Registration No.')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtPanNo', 'PAN No.')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtServiceTaxNo', 'Service Tax No.')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtLabourLicenseNo', 'Labour License No.')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtSnippet', 'Snippet')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtLatitude', 'Latitude')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtLongitude', 'Longitude')) {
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
        }

        Sys.Application.add_load(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            $("#mainContent_grdTag_chkSelectAll").change(function () {
                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }

            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                debugger;
                var totChecked;
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });
            $("#mainContent_btnSubmit").click(function (e) {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Submit');
                    e.preventDefault();
                    return;
                }
                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        });



       
    </script>
</asp:Content>
