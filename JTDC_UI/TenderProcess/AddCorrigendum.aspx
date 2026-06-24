<%--#region Page Info
//**********************************************************************************************
// File Name             : AddCorrigendum.aspxbtnUpload
// Description           : This page is for ModifyCorrigendum
// Created by            : Subhashree Chinaray
// Created on            : 23/Sep/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TEN_MANAGEUNAPPLIEDTENDER
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="TenderProcess_AddCorrigendum" CodeFile="AddCorrigendum.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet'>
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
   <%-- <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />--%>
    <script src="../js/bootstrap-datepicker.min.js" type="text/javascript"></script>
    <script src="../js/bootstrap-timepicker.min.js" type="text/javascript"></script>
    <link href="../css/datepicker.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/bootstrap-timepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <title></title>
    
    <script src="../js/custom.js" type="text/javascript"></script>
    <style type="text/css">
        body
        {
            font-family: Arial;
            font-size: 10pt;
            margin-top: 2;
        }
        .modalBackground
        {
            background-color: Black;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            width: 400px;
            height: 150px;
            border: 3px solid #ec4444;
            border-radius: 12px;
            padding: 0;
        }
        .modalPopup .header
        {
            background-color: #ec4444;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
            padding-top: 0px;
            margin-top: 0;
        }
        .modalPopup .body
        {
            padding: 10px;
            min-height: 50px;
            text-align: center;
            font-weight: bold;
        }
        .modalPopup .footer
        {
            padding: 0px;
        }
        .modalPopup .yes, .modalPopup .no
        {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }
        .modalPopup .yes
        {
            background-color: #ec4444;
            border: 1px solid #0DA9D0;
        }
        .modalPopup .no
        {
            background-color: #ec4444;
            border: 1px solid #5C5C5C;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" defaultfocus="txtTitle" defaultbutton="btnCreate">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="form-horizontal table table-responsive">
        <h4 class="sml_hdng">
            Tender Details</h4>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                Estimated Cost</label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:TextBox ID="txtEstimatedCost" CssClass="form-control" runat="server" onchange="makeDecimal(this.id,2)"
                    TabIndex="11" MaxLength="9"></asp:TextBox>
                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                                    TargetControlID="txtEstimatedCost" FilterType="Numbers,Custom" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>--%>
                <span class="requireed">*</span>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                EMD</label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:TextBox ID="txtEMD" CssClass="form-control" runat="server" TabIndex="12" onchange="makeDecimal(this.id,2)"
                    MaxLength="9"></asp:TextBox>
                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                                    TargetControlID="txtEMD" FilterType="Numbers,Custom" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>--%>
                <span class="requireed">*</span>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                Cost of BOQ</label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:TextBox ID="txtCostofBOQ" CssClass="form-control" runat="server" TabIndex="13"
                    onchange="makeDecimal(this.id,2)" MaxLength="9"></asp:TextBox>
                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                    TargetControlID="txtCostofBOQ" FilterType="Numbers,Custom" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>--%>
                <span class="requireed">*</span>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                Service Charge</label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:TextBox ID="txtServiceCharge" CssClass="form-control" runat="server" TabIndex="14"
                    onchange="makeDecimal(this.id,2)" MaxLength="9"></asp:TextBox>
                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                    TargetControlID="txtServiceCharge" FilterType="Numbers,Custom" ValidChars=".">
                                </cc1:FilteredTextBoxExtender>--%>
                <span class="requireed">*</span>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                General Document upload required</label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:RadioButtonList ID="rbtnGenDoc" RepeatDirection="Horizontal" runat="server"
                    TabIndex="18">
                    <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                    <asp:ListItem Value="2">No</asp:ListItem>
                </asp:RadioButtonList>
                <span class="requireed">*</span>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                Description of work</label>
            <div class="col-sm-4">
                <span class="colon">:</span>
                <asp:TextBox class="form-control" ID="txtDescWork" runat="server" TextMode="MultiLine"
                    Height="70px" TabIndex="19"></asp:TextBox>
                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" Enabled="True"
                                    TargetControlID="txtDescWork" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                    ValidChars=".">
                                </cc1:FilteredTextBoxExtender>--%>
                <span class="requireed">*</span>
                <div class="chrtr_lmt">

                 <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span>

                  </div>
                <asp:HiddenField ID="hdnRemainChar" runat="server" />
            </div>
        </div>
        <h4 class="sml_hdng">
            Tender Dates</h4>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                Request of Tender Document From</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                    <asp:TextBox ID="txtTenderReq" runat="server" style="cursor:pointer;" CssClass="form-control date-picker"
                        onkeypress="return false;" data-date-format="dd-M-yyyy" TabIndex="21"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="col-sm-2">
                <div class="input-group timepicker">
                    <asp:TextBox ID="txtTenderReqTimeFr" onkeypress="return false;" runat="server" style="cursor:pointer;" class="form-control input-small timepicker1"
                        TabIndex="22"></asp:TextBox>
                    <%--<input type="text" class="form-control input-small timepicker1" />--%>
                    <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                </div>
                <span class="requireed">*</span>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                Request of Tender Document To</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                    <asp:TextBox ID="txtTenderReqTo" onkeypress="return false;" style="cursor:pointer;" runat="server" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy" TabIndex="23"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="col-sm-2">
                <div class="input-group timepicker">
                    <asp:TextBox ID="txtTenderReqTimeTo" onkeypress="return false;" style="cursor:pointer;" runat="server" class="form-control input-small timepicker1"
                        TabIndex="24"></asp:TextBox>
                    <%--<input type="text" class="form-control input-small timepicker1" />--%>
                    <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                </div>
                <span class="requireed">*</span>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                BOQ Creation date and time</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                    <asp:TextBox ID="txtBOQCreationDate" runat="server" style="cursor:pointer;" CssClass="form-control date-picker"
                        TabIndex="25" data-date-format="dd-M-yyyy" onkeypress="return false;"> </asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="col-sm-2">
                <div class="input-group timepicker">
                    <asp:TextBox ID="txtBOQCreationTime" onkeypress="return false;" style="cursor:pointer;" runat="server" class="form-control input-small timepicker1"
                        TabIndex="26"></asp:TextBox>
                    <%--<input type="text" class="form-control input-small timepicker1" />--%>
                    <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                </div>
                <span class="requireed">*</span>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                Bid Clarification Date and Time</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                    <asp:TextBox ID="txtBidDate" runat="server" onkeypress="return false;" style="cursor:pointer;" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy" TabIndex="27"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="col-sm-2">
                <div class="input-group timepicker">
                    <asp:TextBox ID="txtBidTime" runat="server" onkeypress="return false;" style="cursor:pointer;" class="form-control input-small timepicker1"
                        TabIndex="28"></asp:TextBox>
                    <%--<input type="text" class="form-control input-small timepicker1" />--%>
                    <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                </div>
                <span class="requireed">*</span>
            </div>
        </div>
        <div class="form-group">
            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                Tender Closing Date and Time</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                    <asp:TextBox ID="txtTenderClosingDate" runat="server"  style="cursor:pointer;" CssClass="form-control date-picker"
                        TabIndex="29" data-date-format="dd-M-yyyy" onkeypress="return false;"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="col-sm-2">
                <div class="input-group timepicker">
                    <asp:TextBox ID="txtTenderClosingTime" style="cursor:pointer;" onkeypress="return false;" runat="server"
                        class="form-control input-small timepicker1" TabIndex="30"></asp:TextBox>
                    <%--<input type="text" class="form-control input-small timepicker1" />--%>
                    <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                </div>
                <span class="requireed">*</span>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                Cost Bid Open date and time</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <div class="input-group" style="width: 100%">
                    <asp:TextBox ID="txtCostBidDate" onkeypress="return false;" style="cursor:pointer;" runat="server" CssClass="form-control date-picker"
                        data-date-format="dd-M-yyyy" TabIndex="35"></asp:TextBox>
                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                </div>
            </div>
            <div class="col-sm-2">
                <div class="input-group timepicker">
                    <asp:TextBox ID="txtCostBidTime" onkeypress="return false;"  style="cursor:pointer;" runat="server" class="form-control input-small timepicker1"
                        TabIndex="36"></asp:TextBox>
                    <%--<input type="text" class="form-control input-small timepicker1" />--%>
                    <span class="input-group-addon"><i class="glyphicon glyphicon-time"></i></span>
                </div>
                <span class="requireed">*</span>
            </div>
        </div>
        <div id="uploadDiv" runat="server">
            <h4 class="sml_hdng">
                Upload Document</h4>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                    Reference No</label>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control" TabIndex="33"></asp:TextBox>
                    <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                    TargetControlID="txtRefNo" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom"
                                    ValidChars=".-/_">
                                </cc1:FilteredTextBoxExtender>--%>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Corrigedum File</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:FileUpload ID="fupFile" runat="server" class="form-control" onChange="return previewFile();" TabIndex="1" />
                    <asp:Label ID="lblFluphoto" runat="server"></asp:Label>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                    Remarks</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtCorrRemarks" CssClass="form-control" runat="server" TabIndex="2"
                        MaxLength="500"></asp:TextBox>
                    <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                        TargetControlID="txtCorrRemarks" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom"
                                        ValidChars=".">
                                    </cc1:FilteredTextBoxExtender>--%>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>  
        <div class="form-group">
            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                <asp:UpdatePanel ID="u1" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnCreate" CssClass="btn btn-success btn-sm" runat="server" Text="Update"
                            TabIndex="37" OnClick="btnCreate_Click" />
                          <asp:Button ID="btnUpload" CssClass="btn btn-success btn-sm" runat="server" Text="Upload"
                                            OnClick="btnUpload_Click" TabIndex="38" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" OnClientClick="return confirm('Are you sure you want cancel');"  runat="server" Text="Cancel"
                            TabIndex="39" OnClick="btnReset_Click"  />
                        <asp:HiddenField ID="hdnWrkno" runat="server" Value="0" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnCreate" />
                      <%--  <asp:PostBackTrigger ControlID="btnUpload" />--%>
                        <asp:PostBackTrigger ControlID="btnReset" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>

        </div>
    </form>
    <script type="text/javascript">
        function pageLoad() {

        $('.timepicker1').timepicker({
            minuteStep: 1,
            showSeconds: false,
            showMeridian: true
        });

            $('.input-group-addon').click(function () {
                $(this).prev('.timepicker1').focus();
//                $(this).focusNextInputField();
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

           
            $("#txtDescWork").bind('input propertychange', function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('txtDescWork'), 400, 'Span2');

            $("#btnCreate").click(function (e) {
                if (Validate() == false)
                    return false;
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            });


            $("#btnUpload").click(function (e) {
                if (!BlankTextBox('txtRefNo', 'Reference No')) {
                    $("#txtRefNo").focus()
                    return false;
                }
                if ($("#fupFile").val() == "") {
                    alert('Please Upload File!');
                    $("#fupFile").focus();
                    return false;
                }
                if (!BlankTextBox('txtCorrRemarks', 'Remarks')) {
                    $("#txtCorrRemarks").focus()
                    return false;
                }
                if (!confirm('Are you sure you want to upload?')) {
                    return false;
                }
                else {
                    return true;
                }
            });

        }

        function checkForFileType(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['doc', 'docx', 'xlsx', 'xls'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose doc,docx,xlsx,xls file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }

        function previewFile() {


            var FuControl = document.querySelector('#<%=fupFile.ClientID %>');
            return checkForFileType(FuControl);

            }
           
    
        function Validate() {
          
            if (!BlankTextBox('txtEstimatedCost', 'Estimated Cost')) {
                $("#txtEstimatedCost").focus()
                return false;
            }
            if (!DecimalNumber('txtEstimatedCost', 'txtEstimatedCost')) {
                $("#txtEstimatedCost").focus()
                return false;
            }
            if (!BlankTextBox('txtEMD', 'EMD')) {
                $("#txtEMD").focus()
                return false;
            }
            if (!DecimalNumber('txtEMD', 'EMD')) {
                $("#txtEMD").focus()
                return false;
            }
            if (!BlankTextBox('txtEMD', 'EMD')) {
                $("#txtEMD").focus()
                return false;
            }
            if (!DecimalNumber('txtEMD', 'EMD')) {
                $("#txtEMD").focus()
                return false;
            }
            if (!BlankTextBox('txtCostofBOQ', 'Cost of BOQ')) {
                $("#txtCostofBOQ").focus()
                return false;
            }
            if (!DecimalNumber('txtCostofBOQ', 'Cost of BOQ')) {
                $("#txtCostofBOQ").focus()
                return false;
            }
            if (!BlankTextBox('txtServiceCharge', 'Service Charge')) {
                $("#txtServiceCharge").focus()
                return false;
            }
            if (!DecimalNumber('txtServiceCharge', 'Service Charge')) {
                $("#txtServiceCharge").focus()
                return false;
            }
            if (!BlankTextBox('txtDescWork', 'Description of work')) {
                $("#txtDescWork").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('txtDescWork')) {
                return false;
            };

            if (!BlankTextBox('txtTenderReq', 'Request of Tender Document From')) {
                $("#txtTenderReq").focus()
                return false;
            }
            if (!BlankTextBox('txtTenderReqTimeFr', 'Request of Tender Document Time From')) {
                $("#txtTenderReqTimeFr").focus()
                return false;
            }
            if (!BlankTextBox('txtTenderReqTo', 'Request of Tender Document To')) {
                $("#txtTenderReqTo").focus()
                return false;
            }
            if (!CompareDateRange('txtTenderReq', 'txtTenderReqTo', 'Request of Tender Document From', 'Request of Tender Document To')) {
                $("#txtTenderReqTo").focus()
                return false;
            }
            if (!BlankTextBox('txtTenderReqTimeTo', 'Request of Tender Document Time To')) {
                $("#txtTenderReqTimeTo").focus()
                return false;
            }
            if (!BlankTextBox('txtBOQCreationDate', 'BOQ Creation Date')) {
                $("#txtBOQCreationDate").focus()
                return false;
            }
            if (!BlankTextBox('txtBOQCreationTime', 'BOQ Creation Time')) {
                $("#txtBOQCreationTime").focus()
                return false;
            }
            if (!BlankTextBox('txtBidDate', 'Bid Clarification Date')) {
                $("#txtBidDate").focus()
                return false;
            }
            if (!BlankTextBox('txtBidTime', 'Bid Clarification Time')) {
                $("#txtBidTime").focus()
                return false;
            }
            if (!BlankTextBox('txtTenderClosingDate', 'Tender Closing Date')) {
                $("#txtTenderClosingDate").focus()
                return false;
            }
            if (!BlankTextBox('txtTenderClosingTime', 'Tender Closing Time')) {
                $("#txtTenderClosingTime").focus()
                return false;
            }
            if (!BlankTextBox('txtCostBidDate', 'Cost Bid Open Date')) {
                $("#txtCostBidDate").focus()
                return false;
            }
            if (!BlankTextBox('txtCostBidTime', 'Cost Bid Open Time')) {
                $("#txtCostBidTime").focus()
                return false;
            }
        }



    </script>
</body>

</html>
