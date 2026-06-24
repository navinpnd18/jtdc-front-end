<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="SmsAlert, App_Web_smsalert.aspx.e68e7b2d" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" language="javascript">
        MasterTitle = "Send Email & SMS";
        indicate = true;
    </script>
    <style type="text/css">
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
        .divWaiting
        {
            position: fixed;
            background-color: #FAFAFA;
            z-index: 2147483647 !important;
            opacity: 0.8;
            overflow: hidden;
            text-align: center;
            top: 0;
            left: 0;
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div id="midArea">
        <table width="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td>
                    <div class="contArea">
                        <div class="addTable">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <table border="0" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td>
                                                </strong> Send SMS/Email
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td>
                                                <asp:RadioButtonList ID="rbtnSMS" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                                                    AutoPostBack="True" OnSelectedIndexChanged="rbtnSMS_SelectedIndexChanged">
                                                    <asp:ListItem Value="1" Text="Send SMS"></asp:ListItem>
                                                    <asp:ListItem Value="0" Text="Send Email"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr id="trSub" runat="server">
                                            <td>
                                                Subject of Alert
                                                <asp:Label ID="lblreq" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                            </td>
                                            <td width="10">
                                                :
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtHeader" runat="server" MaxLength="250" Width="600px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="3" height="5">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="vertical-align: top">
                                                <asp:Label ID="lblContent" runat="server" Text="SMS/Email Content"></asp:Label>
                                                <asp:Label ID="Label1" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                            </td>
                                            <td width="10" valign="top">
                                                :
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSmsContext" TextMode="MultiLine" Columns="30" Rows="4" runat="server"
                                                    Width="600px"></asp:TextBox>
                                                <%-- <span class="requireed">*</span>--%>
                                                <div class="chrtr_lmt">
                                                    <%-- <span id="SpanSMS" runat="server" style="color: Red; float: left;">Maximum 162 characters are allowed.</span>--%>
                                                    <%--  <span id="SpanEmail" runat="server" style="color: Red; float: left;">Maximum 500 characters are allowed.</span>--%>
                                                </div>
                                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                                            </td>
                                        </tr>
                                        <%--  <tr style="visibility: hidden">
                                            <td>
                                                <asp:Label ID="lblTo" runat="server" Text="SMS/Email To"></asp:Label>
                                                </strong>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td>
                                                <asp:CheckBoxList ID="chklDesignation" runat="server" DataTextField="NVCH_DESIGNAME"
                                                    DataValueField="INT_DESIGNATIONID" RepeatColumns="4" RepeatDirection="Horizontal">
                                                </asp:CheckBoxList>
                                                <asp:LinkButton ID="btnShow" runat="server" OnClick="btnShow_Click">Show Email/Mobile</asp:LinkButton>
                                            </td>
                                        </tr>--%>
                                        <tr>
                                            <td>
                                                Select User Type
                                                <asp:Label ID="Label2" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td>
                                                <asp:RadioButtonList ID="rbtnUser" runat="server" AutoPostBack="True" RepeatDirection="Horizontal"
                                                    RepeatLayout="Flow" OnSelectedIndexChanged="rbtnUser_SelectedIndexChanged">
                                                    <asp:ListItem Text="Portal User" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Website User" Value="2"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                        <tr id="trTo" runat="server">
                                            <td valign="top">
                                                <asp:Label ID="lblTo0" runat="server" Text="SMS/Email To"></asp:Label><asp:Label
                                                    ID="Label3" runat="server" Text="*" ForeColor="Red"></asp:Label>
                                            </td>
                                            <td valign="top">
                                                :
                                            </td>
                                            <td>
                                                <asp:HiddenField ID="hdnMessage" runat="server" />
                                                <%--<div style="float: right" id="divPagingShow" runat="server" class="margin-10">
                                                    <span class="text-muted">
                                                        <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                                                        -
                                                        <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                                                        of
                                                        <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
                                                        <asp:DropDownList ID="ddlsize" runat="server" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged"
                                                            AutoPostBack="true">
                                                            <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                                                            <asp:ListItem Value="20">20</asp:ListItem>
                                                            <asp:ListItem Value="50">50</asp:ListItem>
                                                            <asp:ListItem Value="100">100</asp:ListItem>
                                                            <asp:ListItem Value="500">500</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </span>
                                                    <asp:HiddenField ID="hdnTotalCount" runat="server" />
                                                </div>--%>
                                               
                                                <asp:GridView ID="gvEmailMobile" runat="server" AutoGenerateColumns="False" 
                                                    Width="40%" >
                                                    <Columns>
                                                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                                            ItemStyle-CssClass="noPrint">
                                                            <HeaderTemplate>
                                                                <asp:CheckBox ID="chkSelectAll" runat="server" />
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                                            </ItemTemplate>
                                                            <FooterStyle CssClass="noPrint" />
                                                            <HeaderStyle CssClass="noPrint" />
                                                            <ItemStyle CssClass="noPrint" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Sl.No." HeaderStyle-Width="10%">
                                                            <ItemTemplate>
                                                                <asp:HiddenField ID="hdnUserId" runat="server" Value='<%#Eval("intUserId") %>'></asp:HiddenField>
                                                                <%#Container.DataItemIndex + 1%>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Name" DataField="FullName" ItemStyle-Width="30%">
                                                            <ItemStyle Width="30%" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="MobileNo." HeaderStyle-Width="10%" ItemStyle-Width="30%">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblMob" Text='<%#Eval("Mobile") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="10%" />
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="EmailId" HeaderStyle-Width="10%" ItemStyle-Width="30%">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblEmail" Text='<%#Eval("EmailId") %>' runat="server"></asp:Label>
                                                            </ItemTemplate>
                                                            <ControlStyle Width="10%" />
                                                            <HeaderStyle />
                                                            <ItemStyle Width="10%" />
                                                        </asp:TemplateField>
                                                        <%--<asp:BoundField HeaderText="MobileNo." DataField="Mobile" ItemStyle-Width="30%" />
                                                        <asp:BoundField HeaderText="EmailId" DataField="EmailId" ItemStyle-Width="30%" />--%>
                                                    </Columns>
                                                    <EmptyDataTemplate>
                                                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                                            No Records Found.
                                                        </div>
                                                    </EmptyDataTemplate>
                                                </asp:GridView>
                                                 <div class="clearfix">
                                                </div>
                                                <br />
                                               <%-- <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                                                    <uc1:Pagingnation ID="uclPager" runat="server" />
                                                    <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                                                </div>--%>
                                            </td>
                                            <%-- <asp:GridView ID="gvMobile" runat="server" AutoGenerateColumns="false" Width="60%"
                                                    EmptyDataText="No data Found!!">
                          <Columns>
                          <asp:TemplateField HeaderText="Sl.No." HeaderStyle-Width="10%">
                            <ItemTemplate> <%#Container.DataItemIndex + 1%> </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                          </asp:TemplateField>
                          <asp:BoundField HeaderText="MobileNo." DataField="vchMobileNo"  ItemStyle-Width="40%"/>
                          <asp:BoundField HeaderText="Name" DataField="FULLNAME"  ItemStyle-Width="40%"/>
                          </Columns>
                        </asp:GridView>
                        <asp:Label ID="lblError" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="Red"></asp:Label></td>--%>
                                            <%-- </tr>--%>
                                            <%--<tr>
                      <td>&nbsp;</td>
                      <td>&nbsp;</td>
                      <td ><div style="background-color:#ddd;padding:10px;float:left" class="pdlt0 form-inline " >
                          <div class="checkbox">
                            <label>
                              <input type="checkbox">
                              Officer 1<br />
                              <input type="checkbox">
                               Officer 2<br />
                              <input type="checkbox">
                              Officer 3 </label>
                          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</div>
                          <div class="checkbox"> &nbsp; &nbsp; &nbsp;</div>
                          <div class="checkbox">
                            <label>
                              <input type="checkbox">
                              Officer 4<br />
                              <input type="checkbox">
                               Officer 5<br />
                              <input type="checkbox">
                               Officer 6</label>
                          </div>
                          <div class="checkbox"> &nbsp; &nbsp; &nbsp;</div>
                          <div class="checkbox">
                            <label>
                              <input type="checkbox">
                               Officer 7<br />
                              <input type="checkbox">
                               Officer 8<br />
                              <input type="checkbox">
                              Officer 9</label>
                          </div>
                             <div class="checkbox">
                            <label>
                              <input type="checkbox">
                               Officer 10<br />
                              <input type="checkbox">
                               <br />
                              <input type="checkbox">
                             </label>
                          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</div>
                        </div></td>
                    </tr>
                    <tr>
                      <td height="5"></td>
                      <td>&nbsp;</td>
                      <td>&nbsp;</td>
                    </tr>
                    <tr>
                      <td>&nbsp;</td>
                      <td>&nbsp;</td>--%>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-success btn-sm" Text="Send"
                                                    OnClick="btnSave_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="UpdatePanel1"
                                runat="server">
                                <ProgressTemplate>
                                    <div class="divWaiting">
                                        <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                                        <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
                                    </div>
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </div>
                    </div>
                </td>
            </tr>
        </table>
    </div>
    <script type="text/javascript">


        $(document).ready(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;

            var totChecked;
        });
        function pageLoad() {



            //alert('Ok');

            $('#<%=btnSave.ClientID %>').click(function (e) {

                //alert('Ok');
                //alert($("#mainContent_txtSmsContext").val().length);
                if ($("#<%=rbtnSMS.ClientID %> input:checked").val() == '1') {

                    if (!BlankTextBox('mainContent_txtSmsContext', 'SMS/Email Content')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtSmsContext')) {
                        return false;
                    };

                    if ($("#mainContent_txtSmsContext").val().length > 162) {
                        alert('SMS Content should be with in 162 characters');
                        return false;

                    }
                }

                if ($("#<%=rbtnSMS.ClientID %> input:checked").val() == '0') {

                    if (!BlankTextBox('mainContent_txtHeader', 'Subject of Alert')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtHeader')) {
                        return false;
                    };

                    if (!BlankTextBox('mainContent_txtSmsContext', 'SMS/Email Content')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtSmsContext')) {
                        return false;
                    };

                    if ($("#mainContent_txtSmsContext").val().length > 500) {
                        alert('Email Content should be with in 500 characters');
                        return false;

                    }


                }

                if ($("#<%=rbtnUser.ClientID %> input:checked").length <= 0) {


                    $("#<%=rbtnUser.ClientID %> input:checked").focus();
                    alert("Select User Type ");
                    return false;

                }
               
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Send SMS/Email ');
                    e.preventDefault();
                    return;
                }
                //                    //=============================If mail selected check for Heading================
                //                    if (!BlankTextBox('mainContent_txtHeader', 'Header')) {
                //                        if (!confirm('Do you want to send mail without Heading?')) {
                //                            return false;
                //                        }
                //                        else {
                //                            return true;
                //                        }

                //                    }
                //                    else {
                //                        return true;
                //                    }


                if (!confirm('Do you want to send?')) {
                    return false;
                }
                else {
                    return true;
                }
            });

            //            $("#mainContent_txtSmsContext").bind('input propertychange', function () {
            //              
            //                    chkMaxLength(this, 162, 'SpanSMS');
            //                
            //               

            //            });

            //            if ($("#<%=rbtnSMS.ClientID %> input:checked").val() == '1') {
            //                chkMaxLength(document.getElementById('mainContent_txtSmsContext'), 162, 'SpanSMS');
            //            }


            //            
            //            if ($("#<%=rbtnSMS.ClientID %> input:checked").val() == '0') {              
            //              
            //                chkMaxLength(document.getElementById('mainContent_txtSmsContext'), 500, 'SpanEmail');
            //            }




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


        }



    </script>
</asp:Content>
