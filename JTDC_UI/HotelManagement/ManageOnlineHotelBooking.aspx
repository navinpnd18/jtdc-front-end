<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ManageOnlineHotelBooking" CodeFile="ManageOnlineHotelBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Room Booking"    
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-2 col-sm-2">
                    Reference No.</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRefNo"
                            FilterType="Numbers,LowercaseLetters,UppercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                    <div id="divMsg" runat="server" style="height: 20px; padding: 5px; font-weight: bold;
                        font-size: medium; color: silver">
                        <p>
                            No Records Found.</p>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="addTable table-responsive" id="divBookingDetails" runat="server">
        <table border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td>
                    Hotel Name
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:DropDownList ID="ddlHotelName" runat="server" CssClass="form-control" TabIndex="5">
                    </asp:DropDownList>
                    <asp:HiddenField ID="hdnBookingID" runat="server" />
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td>
                    Customer Name
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtCustomerNm" runat="server" CssClass="form-control"></asp:TextBox>
                    <span class="requireed">*</span> <span class="requireed">*</span><cc1:FilteredTextBoxExtender
                        ID="FilteredTextBoxExtender6" runat="server" Enabled="True" FilterType="Custom,LowercaseLetters,UppercaseLetters"
                        TargetControlID="txtCustomerNm" ValidChars=" ">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td width="70">
                </td>
                <td rowspan="2">
                    Address
                </td>
                <td rowspan="2">
                    :
                </td>
                <td colspan="2" rowspan="2">
                    <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                        Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                    <span class="requireed">*</span>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    Mob No
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtMobNo" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                        FilterType="Custom, Numbers" TargetControlID="txtMobNo" ValidChars="-">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td>
                    Email Id
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtEmailId" runat="server" CssClass="form-control"></asp:TextBox>
                  <%--  <span class="requireed">*</span>--%>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtMobNo"
                        ValidChars=".@">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td>
                </td>
                <td>
                    Identity Type
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:DropDownList ID="ddlIdentityType" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                        <asp:ListItem Value="1">Pan Card</asp:ListItem>
                        <asp:ListItem Value="2">Adhar Card</asp:ListItem>
                        <asp:ListItem Value="3">Driving License</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td>
                    Identity No.
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtIdentiFicationNo" runat="server" CssClass="form-control"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                        FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtIdentiFicationNo">
                    </cc1:FilteredTextBoxExtender>
                </td>
                <td>
                </td>
                <td>
                    <%-- Identity Upload--%>
                    Nationallity
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                    <%--<asp:FileUpload ID="FluIdentityUpld" runat="server" CssClass="form-control" onChange="return checkForFileType1(this);" />--%>
                    <asp:DropDownList ID="ddlNationality" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0" Text="-Select-"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Indian"></asp:ListItem>
                        <asp:ListItem Value="2" Text="Others"></asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <%--<tr>
                <td>
                    Nationallity
                </td>
                <td>
                    :
                </td>
                <td colspan="2">
                  
                </td>
                <td>
                </td>
            </tr>--%>
            <tr>
                <td>
                    Check In Date/Time
                </td>
                <td>
                    :
                </td>
                <td width="150">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtChkInDt" runat="server"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td width="140">
                    <div class="input-group timepicker">
                        <asp:TextBox ID="txtCheckinTime" runat="server" class="form-control input-small timepicker1"></asp:TextBox>
                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                    </div>
                    <span class="requireed">*</span>
                </td>
                <td>
                </td>
                <td>
                    Check Out Date/Time
                </td>
                <td>
                    :
                </td>
                <td width="150">
                    <div class="input-group" style="width: 100%">
                        <asp:TextBox ID="txtChkOutDt" runat="server"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
                <td width="140">
                    <%--                    <div class="input-group timepicker">
                        <input type="text" class="form-control input-small timepicker1" />
                        <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                    </div>--%>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <%-- <tr>
                <td>
                </td>
                <td>
                    <asp:Button ID="btnCheckAvialability" CssClass="btn btn-success btn-sm" runat="server"
                        Text="Check Availability" TabIndex="16" OnClick="btnCheckAvialability_Click" />
                </td>
                <td colspan="7">
                    <p>
                        Check Availability of Room Type</p>
                </td>
            </tr>--%>
        </table>
        <h4 class="sml_hdng">
            Booking Information</h4>
        <div id="viewTable">
            <asp:GridView ID="grdBookingDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdBookingDetails_RowDataBound">
                <RowStyle CssClass="gridrow" />
                <Columns>
                    <asp:TemplateField HeaderText="Sl.#">
                        <ItemTemplate>
                            <span>
                                <%#Container.DataItemIndex + 1%>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                    <asp:BoundField HeaderText="Adult" DataField="NoOfAdult"></asp:BoundField>
                    <asp:BoundField HeaderText="Child" DataField="NoOfChild"></asp:BoundField>
                    <asp:BoundField HeaderText="Extra Person Allowed" DataField="AllowedExtraPerson">
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Room No.">
                        <ItemTemplate>
                            <asp:RadioButtonList ID="rbnRooms" CssClass="radioList" runat="server" RepeatDirection="Horizontal"
                                RepeatLayout="Flow" RepeatColumns="5">
                            </asp:RadioButtonList>
                            <asp:HiddenField ID="hdnRoomBookingID" runat="server" Value='<%# Eval("RoomBookingID") %>' />
                            <asp:HiddenField ID="hdnRoomTypeid" runat="server" Value='<%# Eval("RoomType") %>' />
                            <asp:HiddenField ID="hdnAdult" runat="server" Value='<%# Eval("NoOfAdult") %>' />
                            <asp:HiddenField ID="hdnchild" runat="server" Value='<%# Eval("NoOfChild") %>' />
                            <asp:HiddenField ID="hdnChildAge1" runat="server" Value='<%# Eval("ChildAge1") %>' />
                            <asp:HiddenField ID="hdnChildAge2" runat="server" Value='<%# Eval("ChildAge2") %>' />
                            <asp:HiddenField ID="hdnExtraPersonAllowed" runat="server" Value='<%# Eval("ExtraPersonAllowed") %>' />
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
        <h4 class="sml_hdng">
            Extra Person Information</h4>
        <div class="well well-sm custom_color">
            <div class="table-responsive">
                <table class="table table-striped table-bordered table-hover">
                    <thead>
                        <tr>
                            <th>
                                Name
                            </th>
                            <th>
                                Age
                            </th>
                            <th>
                                Relation
                            </th>
                            <th width="80" class="noPrint">
                            </th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtName" CssClass="form-control" runat="server"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txtAge" CssClass="form-control" runat="server"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txtRelation" CssClass="form-control" runat="server"></asp:TextBox>
                            </td>
                            <td class="noPrint">
                                <a class="btn btn-xs bigger btn-primary" title="Add More" id="a1" runat="server"
                                    onclick="document.getElementById('mainContent_btnAddmore1').click();"><i class="fa fa-plus">
                                    </i>Add Extra Person Details </a>
                                <asp:Button ID="btnAddmore1" OnClick="btnAddmore1_Click" CssClass="btn btn-xs bigger btn-primary"
                                    runat="server" Text="Add More" Style="display: none;" TabIndex="11" />
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>
        <div id="viewTable1">
            <asp:GridView ID="grdExtraPersonDetails" runat="server" AutoGenerateColumns="False"
                CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader"
                OnRowDeleting="grdExtraPersonDetails_RowDeleting" OnRowUpdating="grdExtraPersonDetails_RowUpdating">
                <Columns>
                    <asp:TemplateField HeaderText="Sl.#">
                        <ItemTemplate>
                            <span>
                                <%#Container.DataItemIndex + 1%>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Name" DataField="ExtraPersonName"></asp:BoundField>
                    <asp:BoundField HeaderText="Age" DataField="Age"></asp:BoundField>
                    <asp:BoundField HeaderText="Relation" DataField="Relation"></asp:BoundField>
                    <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                CommandName="Update">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delete">
                        <ItemTemplate>
                            <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete ?')">
                                                 <i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                            <asp:HiddenField ID="hdnExtraPersonName" runat="server" Value='<%# Eval("ExtraPersonName") %>' />
                            <asp:HiddenField ID="hdnAge" runat="server" Value='<%# Eval("Age") %>' />
                            <asp:HiddenField ID="hdnRelation" runat="server" Value='<%# Eval("Relation") %>' />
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
        <table align="center">
            <tr>
                <td align="center">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Update"
                        TabIndex="16" OnClick="btnSubmit_Click" OnClientClick="return validate();" />
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                        TabIndex="17" />
                </td>
            </tr>
        </table>
    </div>
    <script type="text/javascript" language="javascript">
        function pageLoad() {
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 400, 'Span2');
        }
        Sys.Application.add_load(function () {

            $('.timepicker1').timepicker();
        });

        $(document).ready(function () {
        });
        function validate() {
            if (!BlankTextBox('mainContent_txtCheckinTime', 'Check In Time')) {
                return false;
            };
            var CheckStatus = true;
            $("#mainContent_grdBookingDetails tr").each(function () {
                $(this).find('.radioList').each(function () {
                    //var cnt = $(this).find("[id*=mainContent_grdBookingDetails_rbnRooms]:input:checked").val();
                    if ($(this).find("[id*=mainContent_grdBookingDetails_rbnRooms]:input:checked").val() == undefined) {
                        alert("Please choose room!");
                        CheckStatus = false;
                        return false;
                    }
                });
            });

            if (CheckStatus == true) {
                if (!confirm('Are you sure you want to Update?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                return false;
            }
        }

    </script>
</asp:Content>
