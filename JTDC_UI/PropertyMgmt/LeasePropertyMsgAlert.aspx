<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="LeasePropertyMsgAlert.aspx.cs" Inherits="PropertyMgmt_LeasePropertyMsgAlert" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        #mainContent_lblShowText
        {
            margin: 20px auto;
            text-align: center;
            display: block;
            color: #989898;
            font-family: Verdana;
            font-size: 20px;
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <div>
        <asp:Label ID="lblShowText" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div id="divViewSrvcDtls" runat="server">
                <div class="searchTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-lg-1 col-sm-2">
                                Send SMS/Mail</label>
                            <div class="col-md-3 col-sm-4">
                                <span class="colon">:</span>
                                <asp:RadioButtonList ID="rdbSendingMode" runat="server" RepeatDirection="Horizontal"
                                    RepeatLayout="Flow" AutoPostBack="true" OnSelectedIndexChanged="rdbSendingMode_SelectedIndexChanged">
                                    <asp:ListItem Value="1" Text="&nbsp;SMS" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="&nbsp;Mail"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="viewTable" class="table-responsive">
                    <asp:GridView ID="grdDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive" DataKeyNames="DefaulterStatus"
                        HeaderStyle-CssClass="GVHeader">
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
                            <%--   <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:TemplateField>--%>
                            <asp:BoundField HeaderText="Due Month" NullDisplayText="-" DataField="PaymentDueMonth">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Property Name" NullDisplayText="-" DataField="LeasePropertyName">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Lessee Name" NullDisplayText="-" DataField="LesseeName">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Email Id">
                                <ItemTemplate>
                                    <asp:Label ID="lblEmail" Text='<%#Eval("EmailId") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                
                            </asp:TemplateField>
                            <%--   <asp:BoundField HeaderText="Email Id" NullDisplayText="-" DataField="EmailId">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>--%>
                             <asp:TemplateField HeaderText="Mobile No.">
                                <ItemTemplate>
                                    <asp:Label ID="lblMob" Text='<%#Eval("MobileNo") %>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:TemplateField>
                           <%-- <asp:BoundField HeaderText="Mobile No." NullDisplayText="-" DataField="MobileNo">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>--%>
                            <asp:BoundField HeaderText="Address" NullDisplayText="-" DataField="Address">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                No Records Found.
                            </div>
                        </EmptyDataTemplate>
                        <HeaderStyle Font-Bold="True" />
                    </asp:GridView>
                </div>
                <div class="form-horizontal">
                    <div class="form-group" id="divSubject" runat="server">
                        <label class="col-lg-1 col-sm-2">
                            Subject of Alert</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtHeader" runat="server" MaxLength="100" Width="600px"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-1 col-sm-2">
                            SMS/Email Content</label>
                        <div class="col-md-3 col-sm-4">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtSmsContext" TextMode="MultiLine" Columns="30" Rows="4" runat="server"
                                Width="600px"></asp:TextBox>
                            <div class="chrtr_lmt">
                            </div>
                            <asp:HiddenField ID="hdnRemainChar" runat="server" />
                        </div>
                    </div>
                </div>
                <asp:Button ID="btnSend" runat="server" Text="Send Email" CssClass="btn btn-success btn-sm"
                    OnClick="btnSend_Click" />
            </div>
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
    <script type="text/javascript">

        function pageLoad() {
            debugger;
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



            $('#<%=btnSend.ClientID %>').click(function (e) {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Send SMS/Email ');
                    e.preventDefault();
                    return;
                }
                if ($("#<%=rdbSendingMode.ClientID %> input:checked").val() == '1') {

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
                if ($("#<%=rdbSendingMode.ClientID %> input:checked").val() == '2') {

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
               
                if (!confirm('Do you want to send?')) {
                    return false;
                }
                else {
                    return true;
                }
            });


        }
        

    </script>
</asp:Content>
