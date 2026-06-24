<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="takeactionRTIPopup.aspx.cs"
    Inherits="JTDC_UI.CustomerCare.takeactionRTIPopup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <%--    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("../css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("../css/datepicker.min.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("../js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("../js/bootstrap.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("../js/bootstrap-datepicker.min.js")%>"></script>--%>

    <style type="text/css">
    .date-picker {z-index: 9999999 !important;}
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <h4 class="modal-title" id="H2">
        Request Detail
    </h4>
    <div class="table-responsive">
        <div class="well well-sm custom_color">
            <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                    <tr>
                        <td style="width: 15%;font-weight: bolder" >
                            Token No
                        </td>
                        <td style="width: 1%">
                            :
                        </td>
                        <td style="width: 30%;">
                            <asp:Label ID="lblTokenId" runat="server" Text="Label"></asp:Label>
                        </td>
                        <td style="width: 30%;font-weight: bolder">
                            Applicant Name
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td style="width: 40%">
                            <asp:Label ID="lblApplicantName" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 15%;font-weight: bolder">
                            Status
                        </td>
                        <td>
                            :
                        </td>
                        <td style="width: 30%">
                            <asp:Label ID="lblStatus" runat="server" Text="Label"></asp:Label>
                        </td>
                        <td style="width: 30%;font-weight: bolder">
                            Application Date
                        </td>
                        <td>
                            :
                        </td>
                        <td style="width: 40%">
                            <asp:Label ID="lblAppdt" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <h4 class="modal-title" id="H1">
            Take Action</h4>
        <div class="well well-sm custom_color">
            <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                    <tr>
                        <td style="width: 15%;font-weight: bolder">
                            Date
                        </td>
                        <td style="width: 1%">
                            :
                        </td>
                        <td style="width: 30%">
                            
                            

                         <div class="input-group" style="width:150px">
                                <asp:TextBox ID="txtActiondt" runat="server" 
                                    CssClass="form-control date-picker" ></asp:TextBox>
                                <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i></span>
                           
                            </div>
                        </td>
                        <td style="width: 30%;font-weight: bolder">
                            Email Id
                        </td>
                        <td style="width: 1%">
                            :
                        </td>
                        <td style="width: 50%">
                            <asp:Label ID="lblmailId" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 15%; vertical-align: top;font-weight: bolder">
                            Subject
                        </td>
                        <td style="width: 1%; vertical-align: top;">
                            :
                        </td>
                        <td style="width: 30%; vertical-align: top;">
                            <asp:Label ID="lblSub" runat="server" Text="Label"></asp:Label>
                        </td>
                        <td style="width: 30%; vertical-align: top;" style="width: 10%">
                            &nbsp;
                            </td>
                        <td style="vertical-align: top">
                            &nbsp;
                        </td>
                        <td style="width: 70%">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 15%; vertical-align: top;font-weight: bolder">
                            Status</td>
                        <td style="width: 1%; vertical-align: top;">
                            :</td>
                        <td style="width: 30%; vertical-align: top;">
                            <asp:DropDownList ID="ddlSts"  runat="server" Width="150px">
                               
                            </asp:DropDownList>
                        </td>
                        <td style="width: 30%; vertical-align: top;" style="width: 10%">
                            &nbsp;</td>
                        <td style="vertical-align: top">
                            &nbsp;</td>
                        <td style="width: 70%">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td style="width: 15%; vertical-align: top;">
                            <a href="#" class="escalate">Escalate</a>
                        </td>
                        <td id="tdescalatecolon" runat="server" style="width: 1%; vertical-align: top;">
                            :
                        </td>
                        <td id="tdescalate" style="vertical-align: top;" colspan="4" runat="server">

                        <%-------------------------------------------------------------------------------------------------------MailId Add--%>
                            <asp:DropDownList ID="ddlesca"  runat="server" Width="150px">
                                <asp:ListItem>General Manager </asp:ListItem>
                                <asp:ListItem>Depu. GM</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 15%; vertical-align: top;font-weight: bolder">
                            Information
                        </td>
                        <td style="width: 1%; vertical-align: top;">
                            :
                        </td>
                        <td style="vertical-align: top;" colspan="4">
                            <asp:TextBox class="form-control" ID="txtActionInfo" runat="server" TextMode="MultiLine"
                                TabIndex="12"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                            <asp:HiddenField ID="HiddenField6" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
                <table>
                    <tr>
                        <td>
                            <asp:Button ID="btnSub" CssClass="btn btn-success btn-sm" runat="server" 
                                Text="Submit" onclick="btnSub_Click" />
                                <asp:Button ID="btnEscalate" CssClass="btn btn-success btn-sm" runat="server" 
                                Text="Escalate" onclick="btnEscalate_Click"   />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
    </div>
    </form>
    <script type="text/javascript">


//        function pageLoad() {
//            alert('1');
//            $('.date-picker').datepicker();
//        }

        $('document').ready(function () {
            //        $('.date-picker').datepicker({
            //            changeMonth: true,
            //            changeYear: true,
            //            dateFormat: 'dd-M-yy'
            //        });
            // $('.date-picker').datepicker();
            $('.dateAddon').click(function () {
                $(this).prev('.date-picker').focus();
            });

            $('#tdescalate').hide();
            $('#tdescalatecolon').hide();
            $('#btnEscalate').hide();
            $('#btnSub').show();
        });
        $('.escalate').on('click', function () {

            $('#tdescalate').show();
            $('#tdescalatecolon').show();
            $('#btnEscalate').show();
            $('#btnSub').hide();
        });
        

        $('#btnSub').on('click', function () {

            if (!BlankTextBox('txtReplyInfo', 'Information')) {
                return false;
            };
            if (!ValidateDropdown('ddlSts', 'Status')) {
                return false;
            };

        });



        $('#btnEscalate').on('click', function () {

            if (!BlankTextBox('txtReplyInfo', 'Information')) {
                return false;
            };

            if (!ValidateDropdown('ddlesca', 'Escalate')) {
                return false;
            };

            if (!ValidateDropdown('ddlSts', 'Status')) {
                return false;
            };
        
        });


        


    </script>
</body>
</html>
