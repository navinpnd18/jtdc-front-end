<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="LoginCredentialSend" CodeFile="LoginCredentialSend.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="<%=Page.ResolveUrl("~/Console/jscript48/Validator.js")%>" type="text/javascript"></script>
    <script src="<%=Page.ResolveUrl("~/Console/scripts/md5.js")%>" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        MasterTitle = "Send Login Credential";
        indicate = true;
    </script>
    <style type="text/css">
        .modalBackground
        {
            filter: Alpha(Opacity=40);
            -moz-opacity: 0.4;
            opacity: 0.4;
            width: 100%;
            height: 100%;
            background-color: #999999;
            position: absolute;
            z-index: 500;
            top: 0px;
            left: 0px;
        }
        
        
        
        
        .page-numbers
        {
            border: 1px solid #d4dfe3;
            color: #2283c5;
            display: block;
            float: left;
            font-size: 9pt;
            margin-right: 3px;
            padding: 4px;
            text-decoration: none;
            background-color: #fafafa;
        }
        
        .page-numbers.current
        {
            background-color: #2283c5;
            border: 1px solid #d4dfe3;
            color: white;
            font-weight: bold;
        }
        
        .page-numbers.next, .page-numbers.prev
        {
            border: 1px solid #d4dfe3;
            font-size: 10pt;
        }
        .tdWidth
        {
            width: 100px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <table border="0" cellspacing="0" cellpadding="0">
            <tbody>
                <tr>
                    <td colspan="2">
                    </td>
                    <td>
                        <asp:RadioButton ID="rbtSms" runat="server" Checked="true" GroupName="a" Text="SMS"
                            OnCheckedChanged="rbtSms_CheckedChanged" AutoPostBack="True" />&nbsp;
                            <asp:RadioButton ID="rbtEmail" runat="server" GroupName="a" Text="Email" OnCheckedChanged="rbtEmail_CheckedChanged"
                                AutoPostBack="True" />
                        &nbsp;<asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
                        </asp:ScriptManagerProxy>
                    </td>
                </tr>
                <tr>
                    <td width="150">
                        To
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddTo" Width="300px" runat="server" CssClass="form-control"
                            AutoPostBack="True" OnSelectedIndexChanged="ddTo_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td width="150">
                        User
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlUser" Width="300px" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr id="trSub" runat="server">
                    <td>
                        Subject
                    </td>
                    <td width="10">
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtHeader" Width="300px" runat="server" Enabled="False"></asp:TextBox>
                        <span class="requireed">*</span>
                    </td>
                </tr>
                <%--<tr>
                    <td>
                        SMS Text/Email Text
                    </td>
                    <td width="10" align="center">
                        :
                    </td>
                    <td>
                        <asp:TextBox ID="txtText" CssClass="form-control" Width="300px" runat="server" TextMode="MultiLine"
                            Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                        <span class="requireed"> *</span>
                        <div class="chrtr_lmt">
                            <span id="Span2" style="color: Red; float: left;">Maximum 166 characters are allowed.</span></div>
                        <asp:HiddenField ID="hdnRemainChar" runat="server" />
                    </td>
                </tr>--%>
            </tbody>
        </table>
        <div class="col-sm-12 col-lg-offset-2 col-sm-offset-2" style="padding-top: 10px;">
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" 
                Text="Submit" TabIndex="4" onclick="btnSubmit_Click"/>
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                TabIndex="5" />         
        </div>
    </div>
<%--    <div style="float: right" id="divPagingShow" runat="server">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddSize" runat="server" OnSelectedIndexChanged="ddsize_SelectedIndexChanged"
                AutoPostBack="true">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
  <div id="viewTable" class="table-responsive">
        <asp:GridView ID="gvUserDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            HeaderStyle-CssClass="GVHeader">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:BoundField  HeaderText="Ticket No." />--%>
              <%--  <asp:BoundField DataField="FullName" HeaderText="Details" />
                <asp:BoundField DataField="vchUnitName" HeaderText="TIC/Agent/Transport/Hotel" />
                <asp:BoundField HeaderText="Agent Name" DataField="vchAgentName" />
                <asp:BoundField HeaderText="Mobile No" DataField="MobTel" />
                <asp:BoundField HeaderText="Email Id" DataField="Email" />--%>
                <%--  <asp:BoundField HeaderText="No. of Items" DataField="NoOfItems" />--%>
                <%-- <asp:BoundField HeaderText="Status" DataField="ApprovalSts" />--%>
                <%--<asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" HeaderText="Send">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbSend" CssClass="btn-danger btn-sm" runat="server" OnClick="lnkSend_Click">
                         <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i> 
                        </asp:LinkButton>
                        <asp:HiddenField runat="server" ID="hdnFullName" Value='<%#Eval("FullName") %>' />
                        <asp:HiddenField runat="server" ID="hdnMobTel" Value='<%#Eval("MobTel") %>' />
                        <asp:HiddenField runat="server" ID="hdnUserId" Value='<%#Eval("UserId") %>' />
                        <asp:HiddenField runat="server" ID="hdnUserName" Value='<%#Eval("vchUserName") %>' />
                        <asp:HiddenField runat="server" ID="hdnEmail" Value='<%#Eval("Email") %>' />
                        <asp:HiddenField runat="server" ID="hdnintPropertyID" Value='<%#Eval("intPropertyID") %>' />
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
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
    </div>--%>
   <%-- <asp:HiddenField ID="hidSlt" runat="server" />
    <asp:HiddenField ID="hdnPassword" runat="server" />
    <asp:HiddenField ID="hdnLPassword" runat="server" />
    <asp:HiddenField ID="hdnSms" runat="server" />
    <asp:HiddenField ID="hidmsg" runat="server" />
    <asp:HiddenField ID="hdnUserId" runat="server" />
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>--%>
   <%-- <asp:Button ID="btnTarget" runat="server" Style="display: none" />
    <%--  <asp:BoundField HeaderText="No. of Items" DataField="NoOfItems" />--%>
    <%--<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel"
        data-backdrop="false">
        <div class="modal-dialog modal-lg" role="document">
            <%--  <asp:BoundField HeaderText="No. of Items" DataField="NoOfItems" />--%>
            <%--<div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <%-- <asp:UpdatePanel runat="server"><ContentTemplate>--%>
    
                    <%--<asp:HiddenField ID="hdnEMail" runat="server" Value="0" />
                    <h4 class="modal-title" id="myModalLabel">
                        Send</h4>
                </div>
                <div class="modal-body">
                    <%--<asp:Panel ID="pnlPopup" runat="server">--%>
                    <%--<div class="table-responsive">
                        <div class="addTable">
                            <table border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="150">
                                        Hotel/Transport Details
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td width="250">
                                        <asp:Label ID="lblDetails" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Login Password
                                    </td>
                                    <td width="10" align="center">
                                        :
                                    </td>
                                    <td>
                                        <%--<asp:LinkButton ID="lnkClose" runat="server" class="close" OnClientClick=" return HideModalPopup();"><span aria-hidden="true">&times;</span></asp:LinkButton>--%><%-- <a href="#" id="hrefPrint" class="btn btn-warning btn-sm pull-right"><span class="glyphicon glyphicon-print"></span></a>--%>
                                  <%--      <asp:TextBox ID="txtLoginPassword" runat="server" CssClass="form-control" TextMode="Password"
                                            MaxLength="50"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        User Id
                                    </td>
                                    <td width="10" align="center">
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblUserId" runat="server" Text=""></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Password
                                    </td>
                                    <td width="10" align="center">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"
                                            MaxLength="50"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Remarks
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRemarks" CssClass="form-control" runat="server" TextMode="MultiLine"
                                            Rows="3" onkeyup="return textedit(txtAddress);" MaxLength="500"></asp:TextBox>
                                        <span class="requireed">*</span>
                                        <div class="chrtr_lmt">
                                            <span id="Span1" style="color: Red; float: left;">Maximum 166 characters are allowed.</span></div>
                                        <asp:HiddenField ID="hdnRemainChar1" runat="server" />
                                        <%-- <asp:TextBox ID="txtLoginPassword"  runat="server"></asp:TextBox>--%>
                               <%--     </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:Button ID="btnSend" CssClass="btn btn-success btn-sm" runat="server" Text="Send"
                                            OnClick="btnSend_Click" OnClientClick="return validation();" UseSubmitBehavior="true" />
                                        <asp:Button ID="btnCancel" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                                            data-dismiss="modal" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <%--<input type="text" id="txtLoginPassword" />--%>
                    <%--</div>--%>
                <%--</div>--%>
            <%--</div>
            <%--  <div class="chrtr_lmt">
                                        <span id="Span1" style="color: Red; float: left;">Maximum 500 characters are allowed.</span></div>
                                    <asp:HiddenField ID="HiddenField1" runat="server" />--%>
       <%-- </div>
    </div>
    <%-- <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>--%><%-- </asp:Panel>  --%><%--</ContentTemplate>
    </asp:UpdatePanel>--%>
    <script type="text/javascript">


        function validation() {
            debugger;


            var str2, str1;
            var slt;

            slt = randomtext();

            document.getElementById("mainContent_hidSlt").value = slt;
            str1 = hex_md5(document.getElementById("mainContent_txtPassword").value).toUpperCase();
            str2 = hex_md5(document.getElementById("mainContent_txtLoginPassword").value).toUpperCase() + slt;

            if (!BlankTextBox('mainContent_txtLoginPassword', 'Login Password')) {

                return false;
            };

            if (!chkSingleQuote('mainContent_txtLoginPassword')) {
                return false;
            }

            if (!BlankTextBox('mainContent_txtPassword', 'Password')) {

                return false;
            };

            //            if (!blankFieldValidation('mainContent_txtPassword', 'Password')) {
            //                document.getElementById("mainContent_txtPassword").focus();
            //                
            //                return false;
            //            }
            if (!chkSingleQuote('mainContent_txtPassword')) {
                return false;
            }

            if (document.getElementById("mainContent_txtPassword").value != "" && document.getElementById("mainContent_txtLoginPassword").value != "") {

                document.getElementById("mainContent_hdnPassword").value = str1;
                document.getElementById("mainContent_hdnLPassword").value = hex_md5(str2).toUpperCase();

                document.getElementById("mainContent_txtPassword").value = document.getElementById("mainContent_hdnPassword").value;
                document.getElementById("mainContent_txtLoginPassword").value = document.getElementById("mainContent_hdnLPassword").value;
            }

            if (!BlankTextBox('mainContent_txtSmsContext', 'Sms Context')) {
                return false;
            }
            if (!BlankTextBox('mainContent_txtRemarks', 'Rremarks')) {
                return false;
            }
            if (!confirm('Do you want to send?')) {
                return false;
            }

            else {

                return true;
            }
            // alert(document.getElementById("hdnPassword").value);
        }


        function pageLoad() {

            $("#mainContent_txtText").bind('input propertychange', function () {
                chkMaxLength(this, 166, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtText'), 166, 'Span2');

            $("#mainContent_txtRemarks").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span1');
            });
            chkMaxLength(document.getElementById('mainContent_txtRemarks'), 500, 'Span1');



            //            $("#mainContent_btnSend").click(function () {

            //                alert('Ok');
            //                if (!BlankTextBox('mainContent_txtSmsContext', 'Sms Context')) {
            //                    return false;
            //                };

            //                if (!confirm('Do you want to send?')) {
            //                    return false;
            //                }
            //                else {
            //                    return true;
            //                }
            //            });



        }


        function validate() {
            if (!BlankTextBox('mainContent_txtPassword', 'Password')) {
                return false;
            };
            if (!IsSpecialCharacter1stPalce('mainContent_txtPassword')) {
                return false;
            };
        }





        function randomtext() {

            var the_number = Math.floor(Math.random() * 500);
            return (the_number)
        }
    </script>
</asp:Content>
