<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TourPackageDiscounts, App_Web_tourpackagediscounts.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../css/bootstrap-timepicker.css" rel="stylesheet" type="text/css" />
    <script src="../js/bootstrap-timepicker.js" type="text/javascript"></script>
    <style type="text/css">
        .form-control
        {
        }
        .tdWidth
        {
            width: 100%;
        }
    </style>
    <script type="text/javascript">
        MasterTitle = "Add Discounts";
        indicate = true;
        
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="addTable table-responsive">
        <table>
            <tr>
                <td>
                    <div class="form-group">
                        <table>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblSelect" Text=" Booking Type" Width="100px">
                                    </asp:Label>
                                </td>
                                <td width="10px">
                                    :
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlBookingType" CssClass="form-control" runat="server" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddlBookingType_SelectedIndexChanged" Width="300px">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
                <td>
                </td>
                <td>
                </td>
                <td>
                </td>
                <td>
                    <div class="form-group" runat="server" id="divPkgName" visible="false">
                        <table>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblPkgNm">
                        Location</asp:Label>
                                </td>
                                <td width="10px">
                                    :
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlPkgNm" CssClass="form-control" runat="server" AutoPostBack="True"
                                        Width="400px" OnSelectedIndexChanged="ddlPkgNm_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <span class="requireed">*</span>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
        </table>
    </div>
    <div class="table-responsive">
        <%--<h4 class="sml_hdng">
            &nbsp;</h4>--%>
        <div class="well well-sm custom_color">
            <div class="table-responsive">
                <table class="table table-striped table-bordered table-hover">
                    <thead>
                        <tr>
                            <th width="300">
                                From Date
                            </th>
                            <th width="300">
                                To Date
                            </th>
                            <th width="150" style="display: none">
                                Discount in
                            </th>
                            <th width="250">
                                Discount (in %)
                            </th>
                            <th>
                            </th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>
                                <div class="input-group" style="width: 100%">
                                    <asp:TextBox ID="txtValidFrom" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy" TabIndex="2"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    <span class="requireed">*</span>
                                </div>
                            </td>
                            <td>
                                <div class="input-group" style="width: 100%">
                                    <asp:TextBox ID="txtValidTO" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                        TabIndex="3"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    <span class="requireed">*</span>
                                </div>
                            </td>
                            <td style="display: none">
                                <asp:RadioButton ID="rbtnPer" GroupName="Discount" CssClass="radio-inline" runat="server"
                                    Text="%" TabIndex="4" Checked="True" />
                                <asp:RadioButton ID="rbtnPrice" GroupName="Discount" CssClass="radio-inline" runat="server"
                                    Text="Price" TabIndex="5" />
                            </td>
                            <td>
                                <div class="input-group" style="width: 100%">
                                    <asp:TextBox ID="txtPrice" CssClass="form-control" runat="server" TabIndex="6" MaxLength="10"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtPrice"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="requireed">*</span>
                                </div>
                            </td>
                            <td colspan="11" align="right">
                                <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="ancAddMore"
                                    runat="server" onclick="document.getElementById('mainContent_btnAddmore').click();">
                                    <i class="fa fa-plus"></i></a>
                                <asp:Button ID="btnAddmore" OnClick="btnAddmore_Click" CssClass="btn btn-xs bigger btn-primary"
                                    runat="server" Text="Add More" Style="display: none;" TabIndex="7" />
                            </td>
                        </tr>
                    </tbody>
                </table>
                <asp:GridView ID="grvSeason" runat="server" class="table table-bordered table-condensed"
                    AutoGenerateColumns="false" DataKeyNames="TDiscountId" OnRowUpdating="grvSeason_RowUpdating"
                    OnRowDeleting="grvSeason_RowDeleting">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="FromDate" HeaderText="From Date" />
                        <asp:BoundField DataField="ToDate" HeaderText="To Date" />
                        <asp:BoundField DataField="TypeS" HeaderText="Discount In" />
                        <asp:BoundField DataField="DiscountSeasonAmt" HeaderText="Amount" />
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
                                <%--  <asp:HiddenField ID="hdnH" runat="server" Value='<%#Eval("HotelName") %>' />--%>
                                <asp:HiddenField ID="hdnR" runat="server" Value='<%#Eval("DiscountSeasonIn") %>' />
                                <asp:HiddenField ID="hdnSeason" runat="server" Value='<%#Eval("TDiscountId") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <%--          </div>
        <h4 class="sml_hdng">
                Normal Discount</h4>
            <div class="well well-sm custom_color">
        <div class="table-responsive">
                <table class="table table-striped table-bordered table-hover">
                 <thead>
                  <tr>
                    <th width="400">Discount For</th>                 
                    <th width="400">Discount in</th>
                     <th width="400">Amount</th>
                       <th width="200">  </th>
                  </tr>
                </thead>
                <tbody>
                    <tr>
                    <td>
                    <asp:DropDownList ID="ddlFor" runat="server" class="form-control" TabIndex="8">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                   <asp:ListItem Value="1">Student</asp:ListItem>
                                   <asp:ListItem Value="2">Agent</asp:ListItem>
                                </asp:DropDownList> 
                                </td>                
                  
                    <td>
                              <asp:RadioButton ID="rbtn1" GroupName="vehicleRequire" CssClass="radio-inline"
                                Checked="true" runat="server" Text="%" TabIndex="9"/>
                            <asp:RadioButton ID="rbtn2" GroupName="vehicleRequire" CssClass="radio-inline" runat="server"
                                Text="Price" TabIndex="10"/>
                            </td>     
                            <td><asp:TextBox ID="txtAmt" CssClass="form-control" runat="server" TabIndex="11" MaxLength="10"></asp:TextBox>
                                 <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtAmt"
                                                                            FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars=".">
                                                                        </cc1:FilteredTextBoxExtender></td>                            
                 
                            <td colspan="11" align="right">
                                <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="accAddMoreN"
                                    runat="server" onclick="document.getElementById('mainContent_btnAddMoreN').click();">
                                    <i class="fa fa-plus"></i></a>
                                <asp:Button ID="btnAddMoreN" OnClick="btnAddMoreN_Click" CssClass="btn btn-xs bigger btn-primary" 
                                    runat="server" Text="Add More" Style="display: none;" TabIndex="12"/>
                            </td>
                        </tr>
                </tbody>
                    
                </table>
                <asp:GridView ID="grdFor" runat="server" class="table table-bordered table-condensed"
                     AutoGenerateColumns="false" OnRowUpdating="grdFor_RowUpdating"
                    OnRowDeleting="grdFor_RowDeleting" DataKeyNames="TDiscountId">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Origin" HeaderText="Discount For"/>
                        <asp:BoundField DataField="Particulars" HeaderText="Discount In" />
                        <asp:BoundField DataField="DiscountNormalAmt" HeaderText="Amount" />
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
                                <asp:HiddenField ID="hdnN" runat="server" Value='<%#Eval("TDiscountId") %>' />
                                <asp:HiddenField ID="hdnFor" runat="server" Value='<%#Eval("DiscountNormalFor") %>' />
                                <asp:HiddenField ID="hdnRR" runat="server" Value='<%#Eval("DiscountNormalIn") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>--%>
        </div>
        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
            TabIndex="13" OnClick="btnSubmit_Click" />
        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
            TabIndex="14" OnClick="btnReset_Click" />
        <asp:HiddenField ID="hdnId" runat="server" Value="0" />
        <asp:HiddenField ID="hdnSeason1" runat="server" Value="0" />
        <%--   <asp:HiddenField ID="hdnN1" runat="server" Value="0" />--%>
        <asp:UpdateProgress ID="updateProgress" runat="server">
            <ProgressTemplate>
                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0;
                    right: 0; left: 0; z-index: 9999999; -ms-filter: 'progid:DXImageTransform.Microsoft.Alpha(Opacity=50)';
                    filter: alpha(opacity=50); -moz-opacity: 0.5; opacity: 0.5; background-color: #000;">
                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/img/LoadingNew.gif"
                        AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed;
                        top: 10%; left: 40%;" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            //        function Disable() {
            //            $(":input").attr("disabled", true);
            //        }

            //        $.fn.scrollView = function () {
            //            return this.each(function () {
            //                $('html, body').animate({
            //                    scrollTop: $(this).offset().top - 20
            //                }, 100);
            //            });
            //        }

        });

        function pageLoad() {
            //        try { MaintainScroll(); } catch (e) { }
            //            $('.timePick').timepicker({
            //                minuteStep: 1,
            //                showSeconds: false,
            //                showMeridian: true
            //            }).next().on(ace.click_event, function () {
            //                $(this).prev().focus();
            //            });

            //            $('.date-picker').datepicker({
            //                changeMonth: true,
            //                changeYear: true,
            //                dateFormat: 'dd-M-yy'
            //            });
            //            $('.dateAddon').click(function () {
            //                $(this).prev('.date-picker').focus();
            //                $(this).focusNextInputField();
            //            });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $("#mainContent_txtPrice").blur(function () {
                makeDecimal(this);
            });
            //    $("#mainContent_txtAmt").blur(function () {
            //        makeDecimal(this);
            //    });




            $("#mainContent_btnSubmit").click(function (e) {

                if (!ValidateDropdown('mainContent_ddlBookingType', 'Booking Type')) {
                    return false;
                };
                if ($('#<%=ddlBookingType.ClientID %>').val() != '3' && $('#<%=ddlBookingType.ClientID %>').val() != '0') {



                    if (!ValidateDropdown('mainContent_ddlPkgNm', $('#<%=lblPkgNm.ClientID %>').text())) {
                        return false;
                    };
                };
                return Confirm();
            });


            $("#mainContent_btnAddmore").click(function (e) {

                if (!BlankTextBox('mainContent_txtValidFrom', 'From Date')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtValidFrom')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtValidFrom', 'From Date')) {
                    return false;
                }
                if (!BlankTextBox('mainContent_txtValidTO', 'To Date')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtValidTO')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtValidTO', 'From Date')) {
                    return false;
                }
                if (!CompareDateRange('mainContent_txtValidFrom', 'mainContent_txtValidTO', 'From Date', 'To Date')) {
                    return false;
                };
                if ((document.getElementById('mainContent_rbtnPer').checked == false) && (document.getElementById('mainContent_rbtnPrice').checked == false)) {
                    alert('Please choose Discount In');
                    $("#mainContent_rbtnPer").focus();
                    return false;
                }
                if (!BlankTextBox('mainContent_txtPrice', 'Amount')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtPrice')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtPrice', 1)) {
                    return false;
                }
            });

            //    $("#mainContent_btnAddMoreN").click(function (e) {
            //        if (!ValidateDropdown('mainContent_ddlFor', 'Discount For')) {
            //            return false;
            //        };
            //        if ((document.getElementById('mainContent_rbtn1').checked == false) && (document.getElementById('mainContent_rbtn2').checked == false)) {
            //            alert('Please choose Discount In');
            //            $("#mainContent_rbtn1").focus();
            //            return false;
            //        }
            //        if (!BlankTextBox('mainContent_txtAmt', 'Amount')) {
            //            return false;
            //        };
            //        if (!IsSpecialCharacter1stPalce('mainContent_txtAmt')) {
            //            return false;
            //        };
            //        if (!MinimumLengthValidation('mainContent_txtAmt', 1)) {
            //            return false;
            //        }
            //     });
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
