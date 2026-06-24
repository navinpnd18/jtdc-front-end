<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="BOQCreate, App_Web_boqcreate.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%--<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Upload BOQ"
        $(document).ready(function () {
            var elem = $("#mainContent_lblDescription");
            $("#mainContent_txtDesc").limiter(400, elem);

            $("#mainContent_lbtnAddMore").click(function (e) {
                if ($("#mainContent_FupFile").val() == "") {
                    alert('Please Upload BOQ File');
                    return false;
                }
                if (!BlankTextBox('mainContent_txtSeqNo', 'Sequence No.')) {
                    $("#mainContent_txtSeqNo").focus()
                    return false;
                }
                if (!BlankTextBox('mainContent_txtAttachment', 'Attachment Name')) {
                    $("#mainContent_txtAttachment").focus()
                    return false;
                }
                if (!BlankTextBox('mainContent_txtDesc', 'Description')) {
                    $("#mainContent_txtDesc").focus()
                    return false;
                }
                else
                    return true;
            });
            $("#mainContent_btnSubmit").click(function (e) {
                if (validate() == false)
                    return false;
            });
            function validate() {
                //                debugger;
                if (!ValidateDropdown('mainContent_ddlTenderNo', 'Tender No.')) {
                    $("#mainContent_ddlTenderNo").focus()
                    return false;
                }
                if (!ValidateDropdown('mainContent_ddlWorkNo', 'Work No.')) {
                    $("#mainContent_ddlWorkNo").focus()
                    return false;
                }
                var totalRows = $("#<%=grdDocs.ClientID %> td").length;
                if (totalRows <= 1) {
                    alert("Please Upload BOQ File!");
                    $("#mainContent_grdDocs").focus()
                    return false;
                }
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }
            }
        });
        function pageLoad() {
            var elem = $("#mainContent_lblDescription");
            $("#mainContent_txtDesc").limiter(400, elem);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2">
                    Tender No.</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:UpdatePanel ID="udp" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" AutoPostBack="true"
                                TabIndex="5" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
                <label class="col-sm-2">
                    Work No.</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="5"
                        AutoPostBack="true" OnSelectedIndexChanged="ddlWorkNo_SelectedIndexChanged">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
    </div>
    <div class="table-responsive">
        <div class="addTable">
            <table class="table table-striped table-bordered table-hover">
                <thead>
                    <tr>
                        <th>
                        </th>
                        <th>
                            Upload BOQ File
                        </th>
                        <th>
                            Sequence No.
                        </th>
                        <th>
                            Attachment Name
                        </th>
                        <th>
                            Description
                        </th>
                        <th width="80" class="noPrint">
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:FileUpload ID="FupFile" runat="server" CssClass="form-control" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtSeqNo" runat="server" CssClass="form-control"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="txtAttachment" runat="server" CssClass="form-control"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox class="form-control" ID="txtDesc" runat="server" TextMode="MultiLine"
                                Height="30px" TabIndex="12"></asp:TextBox>
                            <span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
                        </td>
                        <td class="noPrint">
                            <asp:UpdatePanel ID="Up1" runat="server">
                                <ContentTemplate>
                                    <asp:LinkButton ID="lbtnAddMore" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                        OnClick="lbtnAddMore_Click"><i class="fa fa-plus"></i></asp:LinkButton>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="lbtnAddMore" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <%--<asp:Button ID="btnAddMore" runat="server" Text="Add More" CssClass="btn btn-xs bigger btn-primary" ToolTip="Add More Document"/>--%>
                            <%--<a class="btn btn-xs bigger btn-primary" title="Add More"><i class="fa fa-plus"></i>
                            </a>--%>
                        </td>
                    </tr>
                </tbody>
                <tr>
                    <td colspan="7">
                        <asp:GridView ID="grdDocs" class="table table-bordered table-responsive" runat="server"
                            AutoGenerateColumns="false" EmptyDataText="No Record Found!" DataKeyNames="UploadDocId">
                            <Columns>
                                <asp:TemplateField HeaderText="Sl #" HeaderStyle-Width="40px" ItemStyle-Width="40px">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="UploadFile" HeaderText="BOQ File" ControlStyle-CssClass="form-control" />
                                <asp:BoundField DataField="SeqNo" HeaderText="Seq No." />
                                <asp:BoundField DataField="AttachMntNm" HeaderText="AttachMentName" />
                                <asp:BoundField DataField="Description" HeaderText="Description" />
                                <asp:TemplateField HeaderStyle-Width="70px" ItemStyle-Width="70px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtnDetach" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                            OnClick="lbtnDetach_Click">Detach</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
            <div class="form-group" id="btnDiv" runat="server">
                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                    <asp:UpdatePanel ID="udp1" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                TabIndex="16" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                TabIndex="17" OnClick="btnReset_Click" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnSubmit" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <script language="javascript" type="text/javascript">

       

    </script>
</asp:Content>
