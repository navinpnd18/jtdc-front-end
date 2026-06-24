<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" enableeventvalidation="true" inherits="DeptviewTenderDocument" CodeFile="DeptviewTenderDocument.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <%--  <script src="../js/custom.js" type="text/javascript"></script>--%>
    <script type="text/javascript">
        MasterTitle = "Tender Document";
        //        $(function () {
        //            $('#<%=btnAddendum.ClientID%>').click(function () {
        //                $('#divEdit').show();
        //                $('#divDocument').hide();
        //                $('#divModify').hide();
        //                $('#<%=btnAddendum.ClientID%>').hide();
        //                $('#btnAddDocument').show();
        //                return false;
        //            });
        //            $('#<%=btnCorrigendum.ClientID%>').click(function () {
        //                $('#divModify').show();
        //                $('#divDocument').hide();
        //                $('#divEdit').hide();
        //                $('#<%=btnCorrigendum.ClientID%>').hide();
        //                $('#btnAddDocument').show();
        //                $('#<%=btnAddendum.ClientID%>').show();
        //                return false;
        //            });
        //            $('#<%=btnReset.ClientID%>').click(function () {
        //                $('#divDocument').show();
        //                $('#divEdit').hide();
        //                $('#divModify').hide();
        //                $('#<%=btnAddendum.ClientID%>').show();
        //                $('#<%=btnCorrigendum.ClientID%>').show();
        //                $('#btnAddDocument').hide();
        //                return false;
        //            });
        //        });
        //        function pageLoad() {
        //            var elem = $("#mainContent_lblDescription");
        //            $("#mainContent_txtDescription").limiter(400, elem);

        //        }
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-1">
                    Tender No.</label>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" TabIndex="5"
                        Enabled="true" AutoPostBack="true" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-1">
                    Work No.</label>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="5"
                        Enabled="true">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2">
                    Document Type</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlDocumentType" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">--All--</asp:ListItem>
                        <asp:ListItem Value="1">Bid Document</asp:ListItem>
                        <asp:ListItem Value="2">Mandatory Document</asp:ListItem>
                        <asp:ListItem Value="3">Tender Document</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-1">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                OnClick="btnShow_Click" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnShow" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <div class="form-horizontal" id="divDocument" runat="server">
        <div class="text-right">
            <div style="float: right" id="divPagingShow" runat="server" class="noPrint">
                <span class="text-muted">Result
                    <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                    -
                    <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                    of
                    <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal></span>
                <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                    <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                    <asp:ListItem Value="20">20</asp:ListItem>
                    <asp:ListItem Value="50">50</asp:ListItem>
                    <asp:ListItem Value="100">100</asp:ListItem>
                    <asp:ListItem Value="500">500</asp:ListItem>
                </asp:DropDownList>
                <asp:HiddenField ID="hdnTotalCount" runat="server" />
            </div>
        </div>
        <div id="viewTable">
            <asp:GridView ID="grvTenderDocs" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered table-hover table-responsive"
                DataKeyNames="UploadDocId" EmptyDataText="No Record Found!" OnRowDataBound="grvTenderDocs_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="AttachMntNm" HeaderText="Document Name" HeaderStyle-Width="25%" />
                    <asp:BoundField DataField="FilesName" HeaderText="File" HeaderStyle-Width="10%" />
                    <asp:BoundField DataField="SeqNo" HeaderText="Sequence No." HeaderStyle-Width="10%" />
                    <asp:BoundField DataField="Description" HeaderText="Description" HeaderStyle-Width="15%" />
                    <asp:BoundField DataField="FileType" HeaderText="Status" HeaderStyle-Width="15%" />
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:UpdatePanel ID="U1" runat="server">
                                <ContentTemplate>
                                    <asp:UpdatePanel ID="u2" runat="server">
                                        <ContentTemplate>
                                            <asp:LinkButton ID="lbtnDownLoad" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                                OnClick="lbtnDownLoad_Click">Download</asp:LinkButton>
                                            <asp:LinkButton ID="lbtnModify" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                                OnClick="lbtnModify_Click">Modify</asp:LinkButton>
                                            <asp:LinkButton ID="lbtnReplace" CssClass="btn btn-xs bigger btn-primary viewDetail1"
                                                runat="server" data-UploadDocId='<%#String.Format("{0}",Eval("UploadDocId"))%>'>Replace</asp:LinkButton>
                                            <%--   OnClick="lbtnReplace_Click"<asp:LinkButton ID="lbtnAddDoc" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                                OnClick="lbtnAddDoc_Click">Add Document</asp:LinkButton>--%>
                                        </ContentTemplate>
                                        <Triggers>
                                            <%--<asp:PostBackTrigger ControlID="lbtnReplace" />--%>
                                            <asp:PostBackTrigger ControlID="lbtnDownLoad" />
                                            <asp:PostBackTrigger ControlID="lbtnModify" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="lbtnDownLoad" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
            <cc1:ModalPopupExtender ID="AddPopUp" runat="server" DropShadow="false" PopupControlID="Panel1"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
            <cc1:ModalPopupExtender ID="ReplacePopup" runat="server" DropShadow="false" PopupControlID="Panel3"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
            <cc1:ModalPopupExtender ID="ModifyPopup" runat="server" DropShadow="false" PopupControlID="Panel2"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
            <cc1:ModalPopupExtender ID="msgPopup" runat="server" DropShadow="false" PopupControlID="Panel5"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
            <div class="pull-right noPrint" id="divPaging" runat="server">
                <ul class="pagination">
                    <uc1:Pagingnation ID="uclPager" runat="server" />
                    <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                    <%-- <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
                            </li>
                            <li class="active"><a href="#">1</a> </li>
                            <li><a href="#">2</a> </li>
                            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>--%>
                </ul>
            </div>
        </div>
        <div id="divEdit" style="display: none;">
            <div id="div1">
                <div id="Div2">
                    <table class="table table-striped table-bordered table-hover table-responsive">
                        <thead>
                            <tr>
                                <th width="50">
                                    SL #
                                </th>
                                <th>
                                    Tender No.
                                </th>
                                <th>
                                    Work No
                                </th>
                                <th>
                                    Estimated Cost
                                </th>
                                <th>
                                    EMD
                                </th>
                                <th>
                                    Cost of BOQ
                                </th>
                                <th>
                                    Document Type
                                </th>
                                <th>
                                    File Name
                                </th>
                                <th>
                                    Action
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    1
                                </td>
                                <td>
                                    JTDC0251111101
                                </td>
                                <td>
                                    0251111101/1
                                </td>
                                <td>
                                    23000
                                </td>
                                <td>
                                    2300
                                </td>
                                <td>
                                    3000
                                </td>
                                <td>
                                    Tender Document
                                </td>
                                <td>
                                    NIT.pdf
                                </td>
                                <td class="noPrint">
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                                    <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit"
                                        data-target="#myModal1">Replace</a>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    2
                                </td>
                                <td>
                                    JTDC0251111102
                                </td>
                                <td>
                                    0251111101/2
                                </td>
                                <td>
                                    17000
                                </td>
                                <td>
                                    3000
                                </td>
                                <td>
                                    3050
                                </td>
                                <td>
                                    Tender Notification
                                </td>
                                <td>
                                    RFP.pdf
                                </td>
                                <td class="noPrint">
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                                    <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit"
                                        data-target="#myModal1">Replace</a>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    3
                                </td>
                                <td>
                                    JTDC0251111104
                                </td>
                                <td>
                                    0251111101/4
                                </td>
                                <td>
                                    23000
                                </td>
                                <td>
                                    1500
                                </td>
                                <td>
                                    3500
                                </td>
                                <td>
                                    Tender Document
                                </td>
                                <td>
                                    Other.pdf
                                </td>
                                <td class="noPrint">
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                                    <a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Edit"
                                        data-target="#myModal1">Replace</a>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <div class="pull-right">
                        <ul class="pagination">
                            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
                            </li>
                            <li class="active"><a href="#">1</a> </li>
                            <li><a href="#">2</a> </li>
                            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
        <div id="divModify" style="display: none;">
            <div id="div5">
                <div id="Div5">
                    <table class="table table-striped table-bordered table-hover table-responsive">
                        <thead>
                            <tr>
                                <th width="50">
                                    SL #
                                </th>
                                <th>
                                    Tender No.
                                </th>
                                <th>
                                    Work No
                                </th>
                                <th>
                                    Estimated Cost
                                </th>
                                <th>
                                    EMD
                                </th>
                                <th>
                                    Cost of BOQ
                                </th>
                                <th>
                                    Document Type
                                </th>
                                <th>
                                    File Name
                                </th>
                                <th>
                                    Action
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    1
                                </td>
                                <td>
                                    JTDC0251111101
                                </td>
                                <td>
                                    0251111101/1
                                </td>
                                <td>
                                    23000
                                </td>
                                <td>
                                    2300
                                </td>
                                <td>
                                    3000
                                </td>
                                <td>
                                    Tender Document
                                </td>
                                <td>
                                    NIT.pdf
                                </td>
                                <td class="noPrint">
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">Modify</a>| <a class="btn btn-xs bigger btn-primary"
                                        data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    2
                                </td>
                                <td>
                                    JTDC0251111102
                                </td>
                                <td>
                                    0251111101/2
                                </td>
                                <td>
                                    17000
                                </td>
                                <td>
                                    3000
                                </td>
                                <td>
                                    3050
                                </td>
                                <td>
                                    Tender Notification
                                </td>
                                <td>
                                    RFP.pdf
                                </td>
                                <td class="noPrint">
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">Modify</a>| <a class="btn btn-xs bigger btn-primary"
                                        data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    3
                                </td>
                                <td>
                                    JTDC0251111104
                                </td>
                                <td>
                                    0251111101/4
                                </td>
                                <td>
                                    23000
                                </td>
                                <td>
                                    1500
                                </td>
                                <td>
                                    3500
                                </td>
                                <td>
                                    Tender Document
                                </td>
                                <td>
                                    Other.pdf
                                </td>
                                <td class="noPrint">
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a>|
                                    <a class="btn btn-xs bigger btn-primary" href="#" title="Edit">Modify</a>| <a class="btn btn-xs bigger btn-primary"
                                        data-toggle="modal" href="#" title="Edit" data-target="#myModal1">Replace</a>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <div class="pull-right">
                        <ul class="pagination">
                            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
                            </li>
                            <li class="active"><a href="#">1</a> </li>
                            <li><a href="#">2</a> </li>
                            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
        <div class="form-group">
            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                <%--  <a id="btnApprove" class="btn btn-success btn-sm" data-toggle="modal" href="#" title="Approve"
                            style="display: none;" data-target="#myModal3">Approve</a>--%><%-- <a id="btnAddDocument"
                                class="btn btn-success btn-sm" data-toggle="modal" href="#" title="Add document"
                                style="display: none;" data-target="#myModal2">Add Document</a>--%>
                <%--<asp:Button ID="btnApprove" CssClass="btn btn-success btn-sm" runat="server" Text="Approve"
                    TabIndex="16" />--%>
                <asp:UpdatePanel ID="UpAdd" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnAddDocument" CssClass="btn btn-success btn-sm viewDetail" runat="server"
                            Text="Add Document" TabIndex="16" />
                        <asp:Button ID="btnAddendum" CssClass="btn btn-success btn-sm" runat="server" Text="New Addendum"
                            TabIndex="16" OnClick="btnAddendum_Click" />
                        <asp:Button ID="btnCorrigendum" CssClass="btn btn-success btn-sm" runat="server"
                            Text="New Corrigendum" TabIndex="17" OnClick="btnCorrigendum_Click" />
                        <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                            TabIndex="17" OnClick="btnReset_Click" />
                    </ContentTemplate>
                    <Triggers>
                        <%-- <asp:PostBackTrigger ControlID="btnAddDocument" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <!-- Modal 1-->
    <asp:Panel ID="Panel3" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton1" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H1">
                    Replace Document</h4>
            </div>
            <div class="modal-body">
                <div class="addTable">
                    <table>
                        <tr>
                            <td>
                                Reference No.
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td width="300">
                                <asp:TextBox ID="txtRepRefNo" CssClass="form-control" runat="server"></asp:TextBox>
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
                                <asp:FileUpload ID="FupRepFile" CssClass="form-control" runat="server" />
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
                                <asp:TextBox ID="txtRemarks" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                                <div class="chrtr_lmt">
                                    <small>Maximum Characters
                                        <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td width="10" align="center">
                            </td>
                            <td>
                                <asp:Button ID="btnRepApprove" CssClass="btn btn-success btn-sm" runat="server" Text="Approve" />
                                <asp:Button ID="btnRepDiscard" CssClass="btn btn-danger btn-sm" runat="server" Text="Discard" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button2" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <!-- Modal 2-->
    <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px" ScrollBars="Vertical" Height="500">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton2" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H2">
                    Add Document</h4>
            </div>
            <div class="modal-body">
                <div class="addTable">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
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
                                            <small>Maximum Characters
                                                <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                                    </td>
                                </tr>
                            </table>
                            <table id="AddUploadTbl" runat="server">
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
                                            <small>Maximum Characters
                                                <asp:Label ID="Label1" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label>
                                            </small>
                                        </div>
                                    </td>
                                </tr>
                                <%--<tr>
                            <td>
                            </td>
                            <td width="10" align="center">
                            </td>
                            <td>
                                <asp:Button ID="Button1" CssClass="btn btn-success btn-sm" runat="server" Text="Approve" />
                                <asp:Button ID="Button3" CssClass="btn btn-danger btn-sm" runat="server" Text="Discard" />
                            </td>
                        </tr>--%>
                            </table>
                            <table>
                                <tr>
                                    <td>
                                    </td>
                                    <td width="10" align="center">
                                    </td>
                                    <td>
                                        <asp:Button ID="btnApprove" CssClass="btn btn-success btn-sm" runat="server" Text="Add Document"
                                            OnClick="btnApprove_Click" />
                                        <asp:Button ID="btnAddUploadDoc" CssClass="btn btn-danger btn-sm" runat="server"
                                            Text="Upload" OnClick="btnAddUploadDoc_Click" />
                                        <asp:Button ID="btnDiscard" CssClass="btn btn-danger btn-sm" runat="server" Text="Discard"
                                            OnClick="btnDiscard_Click" />
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <%--  <Triggers>
                                        <asp:PostBackTrigger ControlID="btnApprove" />
                                        <asp:PostBackTrigger ControlID="btnDiscard" />
                                    </Triggers>--%>
                    </asp:UpdatePanel>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnclose" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <!-- Modal 3-->
    <asp:Panel ID="Panel4" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton4" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H3">
                    Approve</h4>
            </div>
            <div class="modal-body">
                <div class="addTable">
                    <table>
                        <tr>
                            <td>
                                Remarks
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td width="300">
                                <asp:TextBox ID="TextBox6" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                                <div class="chrtr_lmt">
                                    <small>Maximum Characters
                                        <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td width="10" align="center">
                            </td>
                            <td>
                                <asp:Button ID="Button6" CssClass="btn btn-success btn-sm" runat="server" Text="Approve" />
                                <asp:Button ID="Button7" CssClass="btn btn-danger btn-sm" runat="server" Text="Discard" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button10" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="Panel2" runat="server" CssClass="modalPopup" Style="display: none;
        overflow-y: scroll" Width="850px" Height="600">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton3" runat="server" class="close" OnClientClick="Javascript:this.hide();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H4">
                    Modify Tender</h4>
            </div>
            <div class="modal-body">
                <div class="addTable">
                    <div class="form-horizontal">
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
                                    <small>Maximum Characters
                                        <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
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
                                    <asp:TextBox ID="txtTenderReq" runat="server" CssClass="form-control date-picker"
                                        onkeypress="return false;" data-date-format="dd-M-yyyy" TabIndex="21"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="input-group timepicker">
                                    <asp:TextBox ID="txtTenderReqTimeFr" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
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
                                    <asp:TextBox ID="txtTenderReqTo" onkeypress="return false;" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy" TabIndex="23"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="input-group timepicker">
                                    <asp:TextBox ID="txtTenderReqTimeTo" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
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
                                    <asp:TextBox ID="txtBOQCreationDate" runat="server" CssClass="form-control date-picker"
                                        TabIndex="25" data-date-format="dd-M-yyyy" onkeypress="return false;"> </asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="input-group timepicker">
                                    <asp:TextBox ID="txtBOQCreationTime" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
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
                                    <asp:TextBox ID="txtBidDate" runat="server" onkeypress="return false;" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy" TabIndex="27"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="input-group timepicker">
                                    <asp:TextBox ID="txtBidTime" runat="server" onkeypress="return false;" class="form-control input-small timepicker1"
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
                                    <asp:TextBox ID="txtTenderClosingDate" runat="server" CssClass="form-control date-picker"
                                        TabIndex="29" data-date-format="dd-M-yyyy" onkeypress="return false;"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="input-group timepicker">
                                    <asp:TextBox ID="txtTenderClosingTime" onkeypress="return false;" runat="server"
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
                                    <asp:TextBox ID="txtCostBidDate" onkeypress="return false;" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy" TabIndex="35"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="input-group timepicker">
                                    <asp:TextBox ID="txtCostBidTime" onkeypress="return false;" runat="server" class="form-control input-small timepicker1"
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
                                    <asp:FileUpload ID="fupFile" runat="server" class="form-control" TabIndex="1" />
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
                                        <asp:Button ID="btnTReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                                            TabIndex="39" OnClick="btnTReset_Click" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnCreate" />
                                        <asp:PostBackTrigger ControlID="btnUpload" />
                                        <asp:PostBackTrigger ControlID="btnTReset" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <</div>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button9" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:this.hide();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="Panel5" runat="server" CssClass="modalPopup" Style="display: none"
        Width="350px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton5" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H5">
                    Message</h4>
            </div>
            <div class="modal-body">
                <div width="100%" height="70px">
                    <asp:Label ID="lblMessage" runat="server" Font-Size="12px"></asp:Label></div>
                <br />
                <div align="center">
                    <asp:Button ID="btnOk" runat="server" Text="Ok" class="btn btn-xs bigger btn-primary"
                        OnClick="btnOk_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>
    <%--<style>
        body
        {
            margin: 0px;
        }
        #modalPage
        {
            display: none;
            position: absolute;
            width: 100%;
            height: 100%;
            top: 0px;
            left: 0px;
        }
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
        .modalContainer
        {
            position: absolute;
            width: 300px;
            left: 50%;
            top: 50%;
            z-index: 750;
        }
        .modal
        {
            background-color: white;
            border: solid 4px black;
            position: relative;
            top: -150px;
            left: -150px;
            z-index: 1000;
            width: 300px;
            height: 300px;
            padding: 0px;
        }
        .modalTop
        {
            width: 292px;
            background-color: #000099;
            padding: 4px;
            color: #ffffff;
            text-align: right;
        }
        .modalTop a, .modalTop a:visited
        {
            color: #ffffff;
        }
        .modalBody
        {
            padding: 10px;
        }
    </style>--%>
    <script type="text/javascript">
        function pageLoad() {
            $('.viewDetail').click(function () {
                var location_detl_hdr = 'Add Document';
                var location_detl_body_cnt = 'AddNewAddedumDocument.aspx';
                var frm_hit = 450;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?TId=' + $('[name$="ddlTenderNo"]').val() + '&WId=' + $('[name$="ddlWorkNo"]').val(), location_detl_ftr, frm_hit);
            });
            $('.viewDetail1').click(function () {
                var location_detl_hdr = 'Replace Document';
                var location_detl_body_cnt = 'AddedumModifyDocument.aspx';
                var frm_hit = 450;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                var thisId = $(this).attr('data-UploadDocId');
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?TId=' + $('[name$="ddlTenderNo"]').val() + '&WId=' + $('[name$="ddlWorkNo"]').val() + "&UID=" + thisId, location_detl_ftr, frm_hit);
            });
        }
        $(document).ready(function () {
            $('.viewDetail').click(function () {
                var location_detl_hdr = 'Add Document';
                var location_detl_body_cnt = 'AddNewAddedumDocument.aspx';
                var frm_hit = 450;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?TId=' + $('[name$="ddlTenderNo"]').val() + '&WId=' + ('[name$="ddlWorkNo"]').val() , location_detl_ftr, frm_hit);
            });
            $('.viewDetail1').click(function () {
                var location_detl_hdr = 'Replace Document';
                var location_detl_body_cnt = 'AddedumModifyDocument.aspx';
                var frm_hit = 450;
                var location_detl_ftr = '<button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">Close</button>';
                var thisId = $(this).attr('data-UploadDocId');
                openPageModal(location_detl_hdr, location_detl_body_cnt + '?TId=' + $('[name$="ddlTenderNo"]').val() + '&WId=' + $('[name$="ddlWorkNo"]').val() + "&UID=" + thisId, location_detl_ftr, frm_hit);
            });
        });
        $("#mainContent_btnShow").click(function (e) {
            //            debugger;
            if (!ValidateDropdown('mainContent_ddlTenderNo', 'Tender No')) {
                $("#mainContent_ddlTenderNo").focus()
                return false;
            }
            if (!ValidateDropdown('mainContent_ddlWorkNo', 'Work No')) {
                $("#mainContent_ddlWorkNo").focus()
                return false;
            }
            //            if (!ValidateDropdown('mainContent_ddlDocumentType', 'Document Type')) {
            //                $("#mainContent_ddlDocumentType").focus()
            //                return false;
            //            }
            else
                return true;
        });
        $("#mainContent_btnCreate").click(function (e) {
            if (Validate() == false)
                return false;
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        });
        $("#mainContent_btnUpload").click(function (e) {
            if (!BlankTextBox('mainContent_txtRefNo', 'Reference No')) {
                $("#mainContent_txtRefNo").focus()
                return false;
            }
            if ($("#mainContent_fupFile").val() == "") {
                alert('Please enter File!');
                return false;
            }
            if (!BlankTextBox('mainContent_txtCorrRemarks', 'Remarks')) {
                $("#mainContent_txtCorrRemarks").focus()
                return false;
            }
            if (!confirm('Are you sure you want to upload?')) {
                return false;
            }
            else {
                return true;
            }
        });
        function Validate() {
            debugger;
            if (!BlankTextBox('mainContent_txtEstimatedCost', 'Estimated Cost')) {
                $("#mainContent_txtEstimatedCost").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtEstimatedCost', 'txtEstimatedCost')) {
                $("#mainContent_txtEstimatedCost").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtEMD', 'EMD')) {
                $("#mainContent_txtEMD").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtCostofBOQ', 'Cost of BOQ')) {
                $("#mainContent_txtCostofBOQ").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtCostofBOQ', 'Cost of BOQ')) {
                $("#mainContent_txtCostofBOQ").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtServiceCharge', 'Service Charge')) {
                $("#mainContent_txtServiceCharge").focus()
                return false;
            }
            if (!DecimalNumber('mainContent_txtServiceCharge', 'Service Charge')) {
                $("#mainContent_txtServiceCharge").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtDescWork', 'Description of work')) {
                $("#mainContent_txtDescWork").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtDescWork')) {
                return false;
            };

            if (!BlankTextBox('mainContent_txtTenderReq', 'Request of Tender Document From')) {
                $("#mainContent_txtTenderReq").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTimeFr', 'Request of Tender Document Time From')) {
                $("#mainContent_txtTenderReqTimeFr").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTo', 'Request of Tender Document To')) {
                $("#mainContent_txtTenderReqTo").focus()
                return false;
            }
            if (!CompareDateRange('mainContent_txtTenderReq', 'mainContent_txtTenderReqTo', 'Request of Tender Document From', 'Request of Tender Document To')) {
                $("#mainContent_txtTenderReqTo").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderReqTimeTo', 'Request of Tender Document Time To')) {
                $("#mainContent_txtTenderReqTimeTo").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtBOQCreationDate', 'BOQ Creation Date')) {
                $("#mainContent_txtBOQCreationDate").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtBOQCreationTime', 'BOQ Creation Time')) {
                $("#mainContent_txtBOQCreationTime").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtBidDate', 'Bid Clarification Date')) {
                $("#mainContent_txtBidDate").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtBidTime', 'Bid Clarification Time')) {
                $("#mainContent_txtBidTime").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderClosingDate', 'Tender Closing Date')) {
                $("#mainContent_txtTenderClosingDate").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtTenderClosingTime', 'Tender Closing Time')) {
                $("#mainContent_txtTenderClosingTime").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtCostBidDate', 'Cost Bid Open Date')) {
                $("#mainContent_txtCostBidDate").focus()
                return false;
            }
            if (!BlankTextBox('mainContent_txtCostBidTime', 'Cost Bid Open Time')) {
                $("#mainContent_txtCostBidTime").focus()
                return false;
            }
        }
    </script>
</asp:Content>
