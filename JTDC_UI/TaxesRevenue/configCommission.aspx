<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="configCommission.aspx.cs" Inherits="configCommission" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Configure Commission";
        indicate = true;
    </script>
    <style type="text/css">
        
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Property</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control" AutoPostBack="true"  OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged"
                       >
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2">
                    Finacial Year</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlFinacialYr" runat="server" CssClass="form-control" AutoPostBack="true"  OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                          <asp:ListItem Value="1">2020</asp:ListItem>
                          <asp:ListItem Value="2">2021</asp:ListItem>
                          <asp:ListItem Value="3">2022</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
    </div>
    <div>
        <asp:Label ID="lblShowText" CssClass="lblShow-text" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divViewSrvcDtls" runat="server">
        <div id="viewTable" class="table-responsive">
            <asp:GridView ID="grdConfigComison" runat="server" AutoGenerateColumns="False" CellPadding="0"
                ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive table-striped" HeaderStyle-CssClass="GVHeader"
                DataKeyNames="CommissionConfigId" >
                <Columns>
                    <asp:TemplateField InsertVisible="False">
                        <ItemTemplate>
                            <asp:Label ID="lblServiceId" runat="server" Text='<%#Eval("BookingServiceTypeId") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                           Month <span style="color: Red">*</span>
                        </HeaderTemplate>
                        <ItemTemplate>'
                            <asp:Label ID="lblSrvcTyp" runat="server" Text='<%#Eval("BookingServiceTypeName") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="250px" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Width="250px" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Commission/Sharing (in %) <span style="color: Red">*</span>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtComison" Width="100px" runat="server" MaxLength="5" onBlur="Count(this);"
                                CssClass="form-control Total" Style="text-align: right" Text='<%#Eval("SharingPercentage") %>'></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="Flt_txtComison" runat="server" TargetControlID="txtComison"
                                ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                            </cc1:FilteredTextBoxExtender>
                        </ItemTemplate>
                        <HeaderStyle CssClass="noPrint" />
                        <ItemStyle CssClass="noPrint" VerticalAlign="Middle" HorizontalAlign="left" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Effective From <span style="color: Red">*</span>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="input-group" style="width: 50%;">
                                <asp:TextBox ID="txtEffectiveFrom" runat="server" CssClass="form-control DateEnblVal date-picker"
                                    data-date-format="dd-M-yyyy" Text='<%#Eval("EffectOn") %>'></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </ItemTemplate>
                        <HeaderStyle CssClass="noPrint" />
                        <ItemStyle CssClass="noPrint" VerticalAlign="Middle" HorizontalAlign="left" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Effective Till <span style="color: Red">*</span>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="input-group" style="width: 50%;">
                                <asp:TextBox ID="txtEffectTo" runat="server" CssClass="form-control DateEnblVal date-picker"
                                    data-date-format="dd-M-yyyy" Text='<%#Eval("EffectTo") %>'></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </ItemTemplate>
                        <HeaderStyle CssClass="noPrint" />
                        <ItemStyle CssClass="noPrint" VerticalAlign="Middle" HorizontalAlign="left" />
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="norecords-found">
                        No Records Found.
                    </div>
                </EmptyDataTemplate>
                <HeaderStyle Font-Bold="True" />
            </asp:GridView>
        </div>
        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
            OnClick="btnSubmit_Click" />
        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
            OnClick="btnReset_Click" />
    </div>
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
    <script type="text/javascript">
        window.onload = function () {
            $('#mainContent_ddAuthorityType_chzn_anc').focus();
        }
        function pageLoad() {
            $(function () {
                $('#<%=ddlProperty.ClientID%>').chosen({ allow_single_deselect: true });
                $(".chzn-select-deselect").chosen({ allow_single_deselect: true });
            });
            //$('#mainContent_grdConfigComison tr:gt(0)').each(function () {
            //    if ($(this).find("input[id*=chkSelectSingle]").is(':checked')) {
            //        $(this).closest("tr").find('.Total').attr('readonly', false);
            //    }
            //    else {
            //        $(this).closest("tr").find('.Total').attr('readonly', true);
            //    }
            //});
            //$("table[id*=grdConfigComison] input[id*=chkSelectSingle]").click(function () {
            //    if (!$(this).is(':checked')) {
            //        $(this).closest("tr").find('.Total').val("");
            //        $(this).closest("tr").find('.DateEnblVal').val("");
            //        $(this).closest("tr").find('.Total').attr('readonly', true);
            //    }
            //    else {
            //        $(this).closest("tr").find('.Total').attr('readonly', false);
            //    }
            //});
            CheckUncheckConfigGrid();
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            $('[id$=chkSelectAll]').change(function () {

                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });
            $("#mainContent_btnSubmit").click(function (e) {
                //totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                //if (totChecked == 0) {
                //    var strValue = $("#mainContent_btnSubmit").val();
                //    alert('Select record(s) you want to ' + strValue);
                //    e.preventDefault();
                //    return;
                //}
                //if (checkCommission() != "2") {
                //    return false;
                //}
                return ConfirmAction('<%=btnSubmit.ClientID%>')
            });
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
        }
        function Count(num) {
            var intnum = num.value;
            if (intnum.lastIndexOf('.') < 0) {
                if (parseInt(intnum.length) > 2) {
                    var txtFieldVal = intnum;
                    var txtMaxTextSize = txtFieldVal.substr(0, 2);
                    num.value = txtMaxTextSize;
                    formatCurrency(num);
                    return false;
                }
                else {
                    formatCurrency(num);
                    return true;
                }
            }
            else {
                var txtText = intnum.substring(0, intnum.lastIndexOf('.'))
                if (parseInt(txtText.length) > 2) {
                    var txtTextSize = txtText.substr(0, 2);
                    num.value = txtTextSize;
                    formatCurrency(num);
                    return false;

                }
                else {
                    formatCurrency(num);
                    return true;
                }

            }
        }
        function formatCurrency(num) {
            var intnum = num.value;
            intnum = isNaN(intnum) || intnum === '' || intnum === null ? 0.00 : intnum;
            num.value = parseFloat(intnum).toFixed(2);
        }
        function CheckUncheckConfigGrid() {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            var totChecked;
            $('[id$=chkSelectAll]').change(function () {
                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                    $('#mainContent_grdConfigComison tr:gt(0)').each(function () {
                        $(this).find('.Total').attr('readonly', false);
                    });

                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                    $('#mainContent_grdConfigComison tr:gt(0)').each(function () {
                        $(this).find('.Total').val("");
                        $(this).find('.DateEnblVal').val("");
                        $(this).find('.Total').attr('readonly', true);
                    });
                }
            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });
        }
        function checkCommission() {
            var isValidVal;
            var totalChkVal = 1;
            var totalValidVal = 1;
            var totalDateVal = 1;
            //var totalCurntDtVal = 1;
            // var tdate = new Date();
            // var dd = tdate.getDate(); //yields day
            // var MMM = month[tdate.getMonth()]; //yields month
            //var yyyy = tdate.getFullYear(); //yields year
            // var curDate = dd + "-" + MMM + "-" + yyyy;
            $('#mainContent_grdConfigComison tr:gt(0)').each(function () {
                if ($(this).find("input[id*=chkSelectSingle]").is(':checked')) {
                    totalChkVal = parseInt(totalChkVal, 10) + 1;
                    totalValidVal = parseInt(totalValidVal, 10) + 1;
                    totalDateVal = parseInt(totalDateVal, 10) + 1;
                    // totalCurntDtVal = parseInt(totalCurntDtVal, 10) + 1;
                    if ($(this).find('.Total').val() == 0 || $(this).find('.Total').val() == 0.00 || $(this).find('.Total').val() == "") {
                        if ($(this).find('.Total').val() == "") {
                            alert('Commission/Sharing (in %) can not be left blank');
                        }
                        else {
                            alert('Please enter valid value for Commission/Sharing (in %)');
                        }
                        $(this).find('.Total').focus();
                        totalValidVal = parseInt(totalValidVal, 10) - 1;
                        return false;
                    }
                    if ($.trim($(this).find('.DateEnblVal').val()) == '') {
                        alert('Please enter Effective From');
                        $(this).find('.DateEnblVal').focus();
                        totalDateVal = parseInt(totalDateVal, 10) - 1;
                        return false;
                    }
                    //                    if (($.trim($("#mainContent_btnSubmit").val()).toLowerCase() == 'update') && ($.trim($(this).find('.DateEnblVal').val()) != '')) {


                    //                        var myDate = $.trim($(this).find('.DateEnblVal').val());
                    //                        var dateParts = myDate.split("-");
                    //                        var newDateStr = dateParts[1] + " " + dateParts[0] + ", " + dateParts[2];
                    //                        var cDate = new Date(newDateStr);
                    //                        //alert(cDate);
                    //                        var dateParts1 = curDate.split("-");
                    //                        var newDateStr1 = dateParts1[1] + " " + dateParts1[0] + ", " + dateParts1[2];
                    //                        var tdate = new Date(newDateStr1);

                    //                        if (cDate <= tdate) {
                    //                            alert('Effective from date should not be less than or equal to the Current Date !');
                    //                            $(this).find('.DateEnblVal').focus();
                    //                            totalCurntDtVal = parseInt(totalCurntDtVal, 10) - 1;
                    //                            return false;
                    //                        }


                    //                    }
                }
            });
            //            if ((totalChkVal != totalValidVal) || (totalChkVal != totalDateVal) || (($.trim($("#mainContent_btnSubmit").val()).toLowerCase() == 'update') && (totalChkVal != totalCurntDtVal)) ) {
            if ((totalChkVal != totalValidVal) || (totalChkVal != totalDateVal)) {
                isValidVal = "1";
            }
            else {
                isValidVal = "2";
            }
            return isValidVal;
        }

    </script>
</asp:Content>



