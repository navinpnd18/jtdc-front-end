<%@ page language="C#" autoeventwireup="true" masterpagefile="~/DefaultMaster.Master" inherits="HotelManagement_BlockHotelRoomsView" CodeFile="BlockHotelRoomsView.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "View Block Hotel Rooms";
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
    <asp:UpdatePanel ID="udpRoomType" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Hotel Name</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddHotelName" runat="server" CssClass="form-control" TabIndex="5"
                                AutoPostBack="True" OnSelectedIndexChanged="ddHotelName_SelectedIndexChanged">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <label class="col-lg-2 col-sm-2">
                            Room Type</label>
                        <div class="col-md-3 col-sm-4">
                            <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control" TabIndex="5">
                                <%-- AutoPostBack="True" OnSelectedIndexChanged="ddlRoomType_SelectedIndexChanged"--%>
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Block From Date</label>
                        <div class="col-md-3 col-sm-4">
                            <div class="input-group">
                                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <label class="col-lg-2 col-sm-2">
                            Block To Date</label>
                        <div class="col-md-3 col-sm-4">
                            <div class="input-group">
                                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="col-sm-2">
                            <asp:Button ID="btnShow" class="btn btn-success btn-sm" runat="server" Text="Show"
                                OnClick="btnShow_Click" OnClientClick="return validate();" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="clearfix">
            </div>
            <div style="float: right" id="divPagingShow" runat="server">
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
            </div>
            <div id="viewTable">
                <asp:GridView ID="grdBlockDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" DataKeyNames="ReleaseID">
                    <RowStyle CssClass="gridrow" />
                    <Columns>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                            ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkSelectAll" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                            </ItemTemplate>
                            <HeaderStyle Width="35px" />
                            <ItemStyle Width="35px" />
                        </asp:TemplateField>
                        <%--    <asp:TemplateField HeaderText="Sl.#">
                            <ItemTemplate>
                                <span>
                                    <%#Container.DataItemIndex + 1%>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <%--<asp:BoundField HeaderText="Sl#" DataField="SlNo"></asp:BoundField>--%>
                        <asp:BoundField HeaderText="Hotel Name" DataField="PropertyName"></asp:BoundField>
                        <asp:BoundField HeaderText="Room Type" DataField="RoomTypeName"></asp:BoundField>
                        <asp:BoundField HeaderText="Block Rooms" DataField="BlockRooms"></asp:BoundField>
                        <asp:BoundField HeaderText="Block From" DataField="BlockFromDate"></asp:BoundField>
                        <asp:BoundField HeaderText="Block To" DataField="BlockToDate"></asp:BoundField>
                        <asp:BoundField HeaderText="Remarks" DataField="Remarks"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                            FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" HeaderText="Edit">
                            <ItemTemplate>
                                <%--  <a id="Edit" class="btn btn-xs bigger btn-primary" href="BlockHotelRooms.aspx?BId=<%# DataBinder.Eval(Container.DataItem,"ReleaseID") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>">
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>
                                <asp:LinkButton ID="Edit" runat="server" OnClick="Action_Click" ToolTip="Edit" CommandName='<%#Eval("ReleaseID") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></asp:LinkButton>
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
            </div>
            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
            </div>
            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger btn-sm"
                OnClick="btnDelete_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpRoomType"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">
        function validate() {
            debugger;
            if (!BlankTextBox('mainContent_txtFromDate', 'Block From Date')) {
                return false;
            };
            if (!BlankTextBox('mainContent_txtToDate', 'Block To Date')) {
                return false;
            };

            //                if (!CheckGreaterDate('mainContent_txtFromDate', 'From Date')) {
            //                    return false;
            //                };

            //                if (!CheckGreaterDate('mainContent_txtToDate', 'To Date')) {
            //                    return false;
            //                };

            if (!CompareDateRange('mainContent_txtFromDate', 'mainContent_txtToDate', 'From Date', 'To Date')) {
                return false;
            };
        }

        function pageLoad() {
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

            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });



            $("#mainContent_btnDelete").click(function (e) {
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Delete');
                    e.preventDefault();
                    return;
                }
                if (!confirm('Are you sure you want to Delete?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        }
        //                $(document).ready(function () {
        //                    var totChk = $('.RowCheck input[type="checkbox"]').length;
        //                    var totChecked;
        //                    $('[id$=chkSelectAll]').change(function () {

        //                        if ($(this).is(':checked')) {
        //                            $('.RowCheck input[type="checkbox"]').prop('checked', true);
        //                        } else {
        //                            $('.RowCheck input[type="checkbox"]').prop('checked', false);
        //                        }
        //                    });
        //                    $('.RowCheck input[type="checkbox"]').change(function () {
        //                        totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
        //                        if (totChecked == totChk) {
        //                            $('[id$=chkSelectAll]').prop('checked', true);
        //                        } else {
        //                            $('[id$=chkSelectAll]').prop('checked', false);
        //                        }
        //                    });

        //                    $("#mainContent_btnDelete").click(function (e) {
        //                        totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
        //                        if (totChecked == 0) {
        //                            alert('Select Record(s) Want To Delete');
        //                            e.preventDefault();
        //                            return;
        //                        }
        //                        if (!confirm('Are you sure you want to Delete?')) {
        //                            return false;
        //                        }
        //                        else {
        //                            return true;
        //                        }
        //                    });
        //                });
    </script>
</asp:Content>
