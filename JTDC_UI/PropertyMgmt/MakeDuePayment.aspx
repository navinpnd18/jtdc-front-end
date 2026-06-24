<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MakeDuePayment.aspx.cs" Inherits="JTDC_UI.PropertyMgmt.MakeDuePayment" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
   <div>
        <table border="0" cellspacing="0" cellpadding="5">
            <tr>
                <td>
                    Mode of Payment
                </td>
                <td>
                :
                </td>
                <td>
                    <asp:RadioButtonList ID="rdbModPymnt" runat="server" RepeatDirection="Horizontal" AutoPostBack="true"
                        RepeatLayout="Flow" 
                        onselectedindexchanged="rdbModPymnt_SelectedIndexChanged">
                        <asp:ListItem Value="1" Text="&nbsp;Cash&nbsp" Selected="True"></asp:ListItem>
                        <asp:ListItem Value="2" Text="&nbsp;Cheque&nbsp"></asp:ListItem>
                        <asp:ListItem Value="3" Text="&nbsp;DD&nbsp"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
             <tr runat="server" id="trIssueDt">
                <td>
                    Issue Date
                </td>
                <td>
                :
                </td>
                <td>
                    <div class="input-group" style="width: 50%;">
                        <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                </td>
            </tr>
            <tr id="trChqDDNo" runat="server">
                <td>
                    Cheque/DD No.
                </td>
                <td>
                :
                </td>
                <td>
                    <asp:TextBox ID="txtChqDDNo" runat="server" CssClass="form-control"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Payment Date
                </td>
                <td>
                    :
                </td>
                <td>
                    <div class="input-group" style="width: 50%;">
                        <asp:TextBox ID="txtPymntDate" runat="server" CssClass="form-control date-picker"
                            data-date-format="dd-M-yyyy"></asp:TextBox>
                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                    </div>
                    
                </td>
            </tr>
            <tr>
                <td>
                    Type of Payment
                </td>
                <td>
                :
                </td>
                <td>
                    <asp:RadioButtonList ID="rdbTypeOfPymnt" runat="server" RepeatDirection="Horizontal"
                        RepeatLayout="Flow">
                        <asp:ListItem Value="1" Text="&nbsp;Full Payment&nbsp" Selected="True"></asp:ListItem>
                        <asp:ListItem Value="2" Text="&nbsp;Part Payment&nbsp"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td width="20%">
                    Amount
                </td>
                <td width="1%">
                    :
                </td>
                <td width="30%">
                    <asp:TextBox ID="txtAmount" Width="208px" runat="server" MaxLength="10" CssClass="form-control"
                        Style="text-align: right" onfocus="if (this.value == '0.00') {this.value = '';}"
                        value="0.00"></asp:TextBox>
                    <cc1:FilteredTextBoxExtender ID="Flt_txtAmount" runat="server" TargetControlID="txtAmount"
                        ValidChars="." FilterMode="ValidChars" FilterType="Custom, Numbers">
                    </cc1:FilteredTextBoxExtender>
                    <span class="requireed">*</span>
                </td>
            </tr>
            <tr>
                <td width="20%">
                  
                </td>
                <td width="1%">
                </td>
                <td width="30%">
                     <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                </td>
            </tr>
        </table>
        <%--<div class="col-sm-12 text-center" style="padding-top: 10px;">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
                    </div>--%>
    </div>
    </form>
</body>
</html>
