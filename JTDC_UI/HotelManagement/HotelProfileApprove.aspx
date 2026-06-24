<%@ page language="C#" autoeventwireup="true" inherits="HotelProfileApprove" CodeFile="HotelProfileApprove.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <title></title>
    <script src="../js/custom.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server" defaultfocus="txtRemarks" defaultbutton="btnApprove">
    <asp:ScriptManager ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManager>
    <div class="table table-responsive">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Remarks</label>
                <div class="col-sm-4">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                        FilterType="LowercaseLetters,UppercaseLetters,Custom,Numbers" TargetControlID="txtRemarks"
                        ValidChars=" .-,\/()">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </div>
            </div>
            <div class="form-group">
                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                    <asp:Button ID="btnApprove" CssClass="btn btn-success btn-sm" runat="server" Text="Approve"
                        OnClientClick="return validate();" OnClick="btnApprove_Click" />
                    <asp:HiddenField ID="hdnlinkm" runat="server" />
                    <asp:HiddenField ID="hdnlinkn" runat="server" />
                    <asp:HiddenField ID="hdnbtn" runat="server" />
                    <asp:HiddenField ID="hdntab" runat="server" />
                    <asp:HiddenField ID="hdnranNum" runat="server" />
                </div>
            </div>
        </div>
    </div>
    </form>
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $("#txtRemarks").keyup(function () {
                chkMaxLength(this, 400, document.getElementById('Span2'));
            });
            chkMaxLength(document.getElementById('txtRemarks'), 400, document.getElementById('Span2'));
        }
        $(document).ready(function () {
            $("#txtRemarks").keyup(function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('txtRemarks'), 400, 'Span2');
        });
        function validate() {
            if (!BlankTextBox('txtRemarks', 'Remarks')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtRemarks')) {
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
</body>
</html>
