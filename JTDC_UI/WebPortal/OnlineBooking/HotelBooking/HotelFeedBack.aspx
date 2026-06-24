<%--#region Page Info
//***************************************************************************************************************
// File Name             :  HotelFeedBack.aspx.cs
// Description           :  Hotel Feed Back
// Created by            :  Subhashree Chinaray
// Created on            :  16/06/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_CC_ManageFeedback
// **********************************************************************************************'*****************
#endregion--%>

<%@ page language="C#" autoeventwireup="true" inherits="WebPortal_OnlineBooking_HotelBooking_HotelFeedBack" CodeFile="HotelFeedBack.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
    <title>Feed Back</title>
    <script src="../../js/custom.js" type="text/javascript"></script>
    <style>
        .marginb-25
        {
            margin-bottom: 25px;
        }
        .bg-info
        {
            background-color: #4caf50;
        }
        .pd-20
        {
            padding: 20px;
        }
        .marginb-10
        {
            margin-bottom: 10px;
        }
     .margntop0
        {
            margin-top: 0 !important;
        }
       h3
        {
            margin: 20px 0;
            font-size: 22px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" defaultfocus="txtFname" defaultbutton="btnSubmit">
    <asp:ScriptManager ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManager>
    <div class="bg-info pd-20 marginb-25">
        <h3 class="margntop0 marginb-10">
            Make Us Better
        </h3>
        <p>
            We would love to hear your thoughts, concerns or problems with anything so we can
            improve!</p>
    </div>
    <br />
    <br />
    <div class="table table-responsive">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Name</label>
                <div class="col-lg-7 col-sm-7">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtFname" CssClass="form-control" runat="server"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtFname"
                        FilterType="Custom, UppercaseLetters, LowercaseLetters " Enabled="True" FilterMode="ValidChars"
                        ValidChars=" .-/">
                    </cc1:FilteredTextBoxExtender>
                    <%--<span class="requireed">*</span>--%>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Email</label>
                <div class="col-lg-2 col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox><%--<span
                        class="requireed">*</span>--%>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtEmail"
                        FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                        FilterMode="ValidChars" ValidChars="@_.">
                    </cc1:FilteredTextBoxExtender>
                </div>
                <label class="col-sm-1 control-label no-padding-right" for="txtMobileNo">
                    Mobile</label>
                <div class="col-lg-2 col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtMbl" MaxLength="10" CssClass="form-control" runat="server"></asp:TextBox>
                   <%-- <span class="requireed">*</span>--%>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMbl"
                        FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                    </cc1:FilteredTextBoxExtender>
                </div>
            </div>
            <%--            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Mobile</label>
                <div class="col-lg-2 col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtMbl"  CssClass="form-control" runat="server"></asp:TextBox> <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMbl"
                        FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                    </cc1:FilteredTextBoxExtender>
                   
                </div>
            </div>--%>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Subject</label>
                <div class="col-lg-7 col-sm-7">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtSubject" CssClass="form-control" runat="server"></asp:TextBox>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    FeedBack</label>
                <div class="col-lg-7 col-sm-7">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtFeedBack" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                    <span class="requireed">*</span>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                        FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtFeedBack"
                        ValidChars=" .-,\/()">
                    </cc1:FilteredTextBoxExtender>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </div>
            </div>
            <div class="form-group">
                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        OnClientClick="return validate();" OnClick="btnSubmit_Click" />
                    <asp:HiddenField ID="hdnlinkm" runat="server" />
                    <asp:HiddenField ID="hdnlinkn" runat="server" />
                    <asp:HiddenField ID="hdnbtn" runat="server" />
                    <asp:HiddenField ID="hdntab" runat="server" />
                    <asp:HiddenField ID="hdnranNum" runat="server" />
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $("#txtFeedBack").keyup(function () {
                chkMaxLength(this, 400, document.getElementById('Span2'));
            });
            chkMaxLength(document.getElementById('txtFeedBack'), 400, document.getElementById('Span2'));
        }
        $(document).ready(function () {
            $("#txtFeedBack").keyup(function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('txtFeedBack'), 400, 'Span2');
        });
        function validate() {


            if (!BlankTextBox('txtFname', 'First Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtFname')) {
                return false;
            };



            if (!BlankTextBox('txtEmail', 'Email')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtEmail')) {
                return false;
            };
            var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
            var res = $("#txtEmail").val();
            if ($.trim(res).length != 0) {
                if (!emailReg.test(res)) {
                    $('#txtEmail').focus();
                    alert('Enter a valid email address.');
                    return false;
                }

            }

            if (!BlankTextBox('txtMbl', 'Mobile')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtMbl')) {
                return false;
            };
            if (!MinimumLengthValidation('txtMbl', 10)) {
                return false;
            };


            if (!BlankTextBox('txtSubject', 'Subject')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtSubject')) {
                return false;
            };
            if (!BlankTextBox('txtFeedBack', 'FeedBack')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtFeedBack')) {
                return false;
            };
            if (!confirm('Are you sure you want to Submit?')) {
                return false;
            }
            else {
                return true;
            }
        }
    </script>
    </form>
</body>
</html>
