<%@ page language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="CustomerCare_UploadRTIFile" CodeFile="UploadRTIFile.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        MasterTitle = "Upload Guide Line Document";
        printMe = true;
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
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
    <asp:UpdatePanel ID="udpRoomType" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="addTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Upload Guideline Document</label>
                        <div class="col-sm-3">
                            <div class="input-group" style="width: 100%">
                                <asp:FileUpload ID="FleUpLdGuideline" runat="server" onChange="return previewFile();" />
                                <asp:HiddenField ID="hdnImage" runat="server" />
                            </div>
                        </div>
                        <div class="col-lg-1 col-sm-1">
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <div style="float: right" id="divPagingShow" runat="server" class="margin-10">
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
            <br />
            <br />
            <div id="viewTable" class="table-responsive">
                <asp:GridView ID="grdGuideLine" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    DataKeyNames="RTIId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdGuideLine_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="5%" />
                            <ItemStyle Width="5%" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="File Name" DataField="UploadedGuideLine">
                            <HeaderStyle Width="100px" />
                        </asp:BoundField>
                         <asp:TemplateField>
                            <HeaderTemplate>
                                Download Document</HeaderTemplate>
                            <ItemTemplate>
                                <div id="divDoc" runat="server">
                                    <a class="btn btn-xs bigger btn-info" id="anchView" runat="server" target="_blank"
                                        title="View Document"></a>
                                </div>
                                <asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("DOCUFileName") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                   
                    <HeaderStyle Font-Bold="True" />
                    <PagerStyle CssClass="paging" />
                </asp:GridView>
            </div>
            <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
            </div>
        </ContentTemplate>
        <Triggers>
        <asp:PostBackTrigger ControlID="btnSubmit" />
        </Triggers>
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
        Sys.Application.add_load(function () {

            $('#mainContent_btnSubmit').on('click', function () {
                if ($('#mainContent_FleUpLdGuideline').get(0).files.length === 0) {
                    alert("Please Upload a File");
                    $('#mainContent_FleUpLdGuideline').focus();
                    return false;
                }
                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        });
        function checkForFileType(ctrl) {
            var id = ctrl.id;
            var fileExtension = ['pdf', 'doc', 'docx'];
            if ($.inArray($("#" + id).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Invalid format. Please choose pdf,doc,docx file format!!!");
                $("#" + id).val('');
                $("#" + id).focus();
                return false;
            }
            else {
                return true;
            }
        }
        function previewFile() {
            var file = document.querySelector('#<%=FleUpLdGuideline.ClientID %>').files[0];
            var FuControl = document.querySelector('#<%=FleUpLdGuideline.ClientID %>');
            if (file != ' ') {
                checkForFileType(FuControl);

            }
        }

    </script>
</asp:Content>
