<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addRootMap" CodeFile="addRootMap.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Add Route Map";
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
                    Bus Route </h4>
                <div class="well well-sm custom_color">
                <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                           Route Name</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <asp:DropDownList ID="ddlRouteNm" runat="server" CssClass="form-control" 
                                TabIndex="1" onselectedindexchanged="ddlRouteNm_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                </label>
                <div class="col-sm-4">
                           <%-- <span class="colon">:</span>--%>
                    <asp:RadioButton ID="rbtnUp" runat="server" GroupName="abc" Checked="true" oncheckedchanged="rbtnUp_CheckedChanged" AutoPostBack="true"/> UpStream
                    <asp:RadioButton ID="rbtnDown" runat="server" GroupName="abc" 
                               oncheckedchanged="rbtnDown_CheckedChanged" AutoPostBack="true"/>DownStream
                            <span class="requireed">*</span>
                        </div>
                </div>
                <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                           Source</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:Label ID="lblSource" runat="server"  CssClass="form-control"></asp:Label> 
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Destination</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                              <asp:Label ID="lblDestination" runat="server" CssClass="form-control"></asp:Label>
                            
                        </div>
                    </div>
                    <div class="form-group">
                        
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Bus No</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlBusNo" runat="server" CssClass="form-control" TabIndex="2">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                            
                        </div>
                    </div>
                    
                    <div class="form-group">
                    <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Starting Departure Time</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                           <div class="input-group timepicker">
                               <asp:TextBox ID="txtStrtTime" Style="cursor: pointer" runat="server" class="form-control input-small timepicker1" TabIndex="3"></asp:TextBox>
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div>                            <span class="requireed">*</span>
                            
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                           Ending Arrival Time</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                          <div class="input-group timepicker">
                               <asp:TextBox ID="txtEndTime" Style="cursor: pointer" runat="server" class="form-control input-small timepicker1" TabIndex="4"></asp:TextBox>
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div>                            <span class="requireed">*</span>
                        </div>
                        
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                           Upload Route Map</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:FileUpload ID="FleUpLdVertualTour" runat="server" onChange="return previewFile();" TabIndex="5" CssClass="form-control"/>
                        <asp:HiddenField ID="hdnImage" runat="server" Value=""/>
                        <div id="dvPreview" runat="server">
                            <asp:Image ID="imgUpload" runat="server" Height="50px" Width="100px" />
                        </div>
                        <span class="requireed">*</span>
                            <asp:Label ID="Label3" runat="server" Text="( Upload Only jpg, jpeg or png files & file size must be within 15 MB )"
                                ForeColor="Red"></asp:Label> 
                        </div>
                        <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                            Description</label>
                        <div class="col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtDescp" runat="server" TextMode="MultiLine" Rows="3" Height="35px" TabIndex="6"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtDescp"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" .,/-">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">
                                                                        Maximum 500 characters are allowed.</span></div>
                            
                        </div>
                    </div>
                    
                    <div class="form-group">
                    <h4 class="sml_hdng">
                    Station wise Timing </h4>
                            <table class="table table-bordered table-responsive">
                        <thead>
                          <tr>
                            <th width="20%">STATION</th>
                            <th width="20%">ARRIVAL</th>
                            <th width="20%">DEPARTURE</th>
                             <th width="20%">DISTANCE</th>
                             <th width="20%">TIME DURATION</th>
                           <th width="15%"></th>
                          </tr>
                        </thead>
                        <tbody>
                          <tr>
                                <td width="20%">
                          <asp:TextBox ID="txtStation" CssClass="form-control" runat="server" MaxLength="50" TabIndex="7"></asp:TextBox>
                           <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtStation"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" ">
                            </cc1:FilteredTextBoxExtender>
                          <table>
                          <td width="12%"><asp:TextBox ID="txtLat" runat="server" CssClass="form-control" Placeholder="Lat." TabIndex="8" style="text-align: right">    
                        </asp:TextBox>
                        
                        
                        
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtLat"
                                FilterType="Custom, Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=".-">
                            </cc1:FilteredTextBoxExtender></td>
                        <td width="12%"><asp:TextBox ID="txtLong" runat="server" CssClass="form-control" Placeholder="Long." TabIndex="9" style="text-align: right">    
                        </asp:TextBox><cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtLong"
                                FilterType="Custom, Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=".-">
                            </cc1:FilteredTextBoxExtender></td>
                          </table>
                                </td>
                                <td >
                                       <%--<div class="input-group timepicker">
                               <asp:TextBox ID="txtArrival" runat="server" class="form-control input-small timepicker1" TabIndex="10"></asp:TextBox>
            <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div>            --%>
       <div class="input-group timepicker">
                               <asp:TextBox ID="txtArrival" Style="cursor: pointer" runat="server" class="form-control input-small timepicker1" TabIndex="10"></asp:TextBox>
           <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div>              
                                </td>
                                 <td >
                                        <div class="input-group timepicker">
                               <asp:TextBox ID="txtDeparture" Style="cursor: pointer" runat="server" class="form-control input-small timepicker1" TabIndex="11"></asp:TextBox>
           <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
        </div>            
                                </td>
                                <td width="20%">
                                         <asp:TextBox ID="txtDistance" CssClass="form-control" runat="server" TabIndex="12" style="text-align: right"></asp:TextBox>
                                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtDistance"
                                FilterType="Custom, Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                                </td>
                                <td width="20%">
                                         <asp:TextBox ID="txtDuration" CssClass="form-control" runat="server" TabIndex="13" style="text-align: right"></asp:TextBox>
                                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtDuration"
                                FilterType="Custom, Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=".">
                            </cc1:FilteredTextBoxExtender>
                                </td>
                                
                                <td colspan="11" align="right" width="15%">
                                <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server" 
                                                            onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                                            </i></a>        
                                <asp:Button ID="btnAddmore"  OnClick="btnAddmore_Click" cssClass="btn btn-primary btn-sm" runat="server" Text="Add More" Style="display: none;" TabIndex="14"/></td>
                            </tr>
                          </tbody>
                      </table>
                      <asp:GridView ID="grvBus" runat="server" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" OnRowUpdating="grvBus_RowUpdating"
                    OnRowDeleting="grvBus_RowDeleting" DataKeyNames="RouteMapId">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="STATION">
                          
                            <ItemTemplate>
                            <asp:Label ID="lblStation" runat="server" Text='<%#Eval("Station") %>'></asp:Label>
                                <asp:Label ID="lblLat" runat="server" Text='<%#Eval("FromLat") %>'></asp:Label>
                                <asp:Label ID="lblLong" runat="server" Text='<%#Eval("FromLong") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Arrival" DataField="Arrival"/>
                        <asp:BoundField HeaderText="Departure" DataField="Departure"/>
                         <asp:BoundField HeaderText="Distance" DataField="Distance"/>
                         <asp:BoundField HeaderText="Time Duration" DataField="TimeDuration"/>
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                                 <asp:HiddenField ID="hdnAcc" runat="server" Value='<%#Eval("RouteMapId") %>' />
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
                      <div class="form-group">
                    <asp:UpdatePanel runat="server" ID="udpButton">
                <ContentTemplate>                      
                    <div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" TabIndex="15" onclick="btnSubmit_Click"/>
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" onclick="btnReset_Click"
                            TabIndex="16" />
                            <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                             <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
                    </div>
                     </ContentTemplate>
                    <Triggers>
                     <asp:PostBackTrigger ControlID="btnSubmit" />
                     <asp:PostBackTrigger ControlID="btnAddmore" />
                    </Triggers>
                    </asp:UpdatePanel>
                </div>
           
        </div>
            </div>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(function () {
            $('.timepicker1').timepicker();
//            $("#mainContent_dvPreview").hide();
            
        });
        
        function previewFile() {

            var Type = 1;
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
                        $("#mainContent_dvPreview").show();
                        reader.readAsDataURL(file);
                    } else {
                        $("#mainContent_dvPreview").hide();
                        //preview.src = "";
                    }
                }
                else {
                    $("#mainContent_dvPreview").hide();
                    //preview.src = "";
                }
            }
//            else if (Type == '2') {
//                $("#mainContent_dvPreview").hide();
//                //preview.src = "";
//                return checkForFileType1(FuControl);
//            }
//            else {
//                $("#mainContent_dvPreview").hide();
//                //preview.src = "";
//                return checkForFileType1(FuControl);
            //            }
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
            var fileExtension = ['webm', 'mkv', 'flv', 'gif', 'mp4'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose mkv,flv,gif,mp4 file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }
        function pageLoad() {
            
            $("#mainContent_txtDescp").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtDescp'), 100, 'Span2');
            $("#mainContent_txtDistance").blur(function () {
                makeDecimal(this);
            });
            $("#mainContent_txtDuration").blur(function () {
                makeDecimal(this);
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
        $("#mainContent_btnSubmit").click(function (e) {
            if (!ValidateDropdown('mainContent_ddlRouteNm', 'Route Name')) {
                return false;
            };
            if (!ValidateDropdown('mainContent_ddlBusNo', 'Bus No')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtStrtTime', 'Starting Departure Time')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtStrtTime')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtEndTime', 'Ending Arrival Time')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtEndTime')) {
                return false;
            };
            debugger;
            if (document.getElementById('mainContent_hdnImage').value == "") {
                if (document.getElementById('mainContent_hdnId').value == "0") {
                    if ($('#mainContent_FleUpLdVertualTour').get(0).files.length === 0) {
                        alert("Please Upload a File");
                        $('#mainContent_FleUpLdVertualTour').focus();
                        return false;
                    }
                }
                else {
                    if ($('#mainContent_FleUpLdVertualTour').get(0).files.length === 0) {
                        alert("Please Upload a File");
                        $('#mainContent_FleUpLdVertualTour').focus();
                        return false;
                    }
                }
            }
            return Confirm();
        });
        $("#mainContent_btnAddmore").click(function (e) {
            if (!BlankTextBox('mainContent_txtStation', 'Station')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtStation')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtArrival', 'Arrival')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtArrival')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtDeparture', 'Departure')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtDeparture')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtDistance', 'Distance')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtDistance')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtDuration', 'Duration')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtDuration')) {
                return false;
            };
          });
      </script>
</asp:Content>
