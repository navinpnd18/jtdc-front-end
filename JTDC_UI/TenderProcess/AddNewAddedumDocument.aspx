<%@ page language="C#" autoeventwireup="true" inherits="TenderProcess_AddNewAddedumDocument" CodeFile="AddNewAddedumDocument.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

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
    <form id="form1" runat="server" defaultfocus="ddlAddAttachCat" defaultbutton="btnApprove">
    <asp:ScriptManager ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManager>
    <div class="table table-responsive">
        <table id="tblAddDoc" runat="server">
            <tr>
                <td>
                    Attachment Category
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:DropDownList ID="ddlAddAttachCat" runat="server" CssClass="form-control" TabIndex="14">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <%-- <asp:ListItem Value="1">Tender Notification</asp:ListItem>
                                    <asp:ListItem Value="1">Tender Document</asp:ListItem>
                                    <asp:ListItem Value="1">Private Tender Document</asp:ListItem>--%>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    File
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:FileUpload ID="fupAddDoc" CssClass="form-control" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    Sequence No.
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:TextBox ID="txtAddSeqNo" CssClass="form-control" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Attach Name
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:TextBox ID="txtAddAttachName" CssClass="form-control" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Description
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:TextBox ID="txtAddDesc" CssClass="form-control" runat="server" TextMode="MultiLine"
                        Rows="4"></asp:TextBox>
                    <div class="chrtr_lmt">
                        <span id="Span2" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </td>
            </tr>
              <tr>
                <td>
                    Reference No.
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:HiddenField ID="hdnAddUpFileId" runat="server" />
                    <asp:TextBox ID="txtAddUpRefNo" CssClass="form-control" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Upload Document
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:FileUpload ID="fupAddUpFile" CssClass="form-control" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    Remarks
                </td>
                <td width="10" align="center">
                    :
                </td>
                <td width="300">
                    <asp:TextBox ID="txtAddUpRemarks" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                    <div class="chrtr_lmt">
                        <span id="Span1" style="color: Red; float: right;">Maximum 400 characters are allowed.</span></div>
                    <asp:HiddenField ID="HiddenField1" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td width="10" align="center">
                </td>
                <td>
                    <asp:Button ID="btnApprove" CssClass="btn btn-success btn-sm" runat="server" Text="Add Document"
                        OnClientClick="return validate();" OnClick="btnApprove_Click" />
                    <asp:Button ID="btnDiscard" CssClass="btn btn-danger btn-sm" runat="server" Text="Discard" />
                </td>
            </tr>
        </table>
    </div>
    </form>
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $("#txtAddDesc").keyup(function () {
                chkMaxLength(this, 400, document.getElementById('Span2'));
            });
            chkMaxLength(document.getElementById('txtAddDesc'), 400, document.getElementById('Span2'));
            $("#txtAddUpRemarks").keyup(function () {
                chkMaxLength(this, 400, document.getElementById('Span1'));
            });
            chkMaxLength(document.getElementById('txtAddUpRemarks'), 400, document.getElementById('Span1'));
        }
        $(document).ready(function () {
            $("#txtAddDesc").keyup(function () {
                chkMaxLength(this, 400, 'Span2');
            });
            chkMaxLength(document.getElementById('txtRemarks'), 400, 'Span2');
            $("#txtAddUpRemarks").keyup(function () {
                chkMaxLength(this, 400, document.getElementById('Span1'));
            });
            chkMaxLength(document.getElementById('txtAddUpRemarks'), 400, document.getElementById('Span1'));
        });
        function validate() {
            if (!ValidateDropdown('ddlAddAttachCat', 'Attachment Category')) {
                return false;
            };
            if ($('#fupAddDoc').get(0).files.length === 0) {
                alert("Please Upload a File");
                $('#fupAddDoc').focus();
                return false;
            }
            if (!BlankTextBox('txtAddSeqNo', 'Sequence No.')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtAddSeqNo')) {
                return false;
            };
            if (!BlankTextBox('txtAddAttachName', 'Attach Name')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtAddAttachName')) {
                return false;
            };
            if (!BlankTextBox('txtAddDesc', 'Description')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtAddDesc')) {
                return false;
            };
            if (!BlankTextBox('txtAddUpRefNo', 'Reference No.')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtAddUpRefNo')) {
                return false;
            };
            if ($('#fupAddUpFile').get(0).files.length === 0) {
                alert("Please Upload a Document");
                $('#fupAddUpFile').focus();
                return false;
            }
            if (!BlankTextBox('txtAddUpRemarks', 'Remarks')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('txtAddUpRemarks')) {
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
