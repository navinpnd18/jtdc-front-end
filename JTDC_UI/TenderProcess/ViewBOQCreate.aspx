<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="ViewBOQCreate, App_Web_viewboqcreate.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        printMe = true;
        MasterTitle = "Upload BOQ" 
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
                    <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" AutoPostBack="true"
                        TabIndex="4" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2">
                    Work No.</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="5">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                </div>
            </div>
        </div>
    </div>
    <div id="UpdateDoc" runat="server" class="addTable">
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
                        <asp:Label ID="lblFileName" runat="server"></asp:Label>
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
                    <td class="noPrint" width="150px">
                        <asp:UpdatePanel ID="Up1" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lbtnUpdate" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                    OnClick="lbtnUpdate_Click">Update</asp:LinkButton>
                                <asp:LinkButton ID="lbtnCancel" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                    OnClick="lbtnCancel_Click">Cancel</asp:LinkButton>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="lbtnUpdate" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
    <div class="text-right">
        <div style="float: right" id="divPagingShow" runat="server" class="noPrint">
            <span class="text-muted">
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
        <asp:GridView ID="grdDocs" class="table table-bordered table-responsive" runat="server"
            AutoGenerateColumns="false" EmptyDataText="No Record Found!" DataKeyNames="UploadDocId">
            <Columns>
                <asp:TemplateField HeaderStyle-Width="70px" ItemStyle-Width="70px">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelect" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectSingle" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="40px" ItemStyle-Width="40px">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="AttachMntNm" HeaderText="Attachment Name" />
                <asp:BoundField DataField="SeqNo" HeaderText="Sequence No." />
                <asp:BoundField DataField="UploadFile" HeaderText="BOQ File" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:TemplateField HeaderText="Edit" HeaderStyle-Width="40px" ItemStyle-Width="40px">
                    <ItemTemplate>
                        <%--<asp:UpdatePanel ID="Up1" runat="server">
                                <ContentTemplate>--%>
                        <asp:LinkButton ID="lbtnEdit" runat="server" OnClick="lbtnEdit_Click"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                        </i></asp:LinkButton>
                        <%--</ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="lbtnEdit" />
                                </Triggers>
                            </asp:UpdatePanel>--%>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <%-- <table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th width="3%" class="noPrint">
                        <span title="Check All">
                            <input id="CheckBox1" type="checkbox" name="CheckBox1"></span>
                    </th>
                    <th>
                        Sl#
                    </th>
                    <th>
                        BOQ File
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
                        Action
                    </th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <th class="noPrint">
                        <input id="ctl00" type="checkbox">
                    </th>
                    <td>
                        1
                    </td>
                    <td>
                        BOQ Document
                    </td>
                    <td>
                        1
                    </td>
                    <td>
                        <asp:LinkButton ID="LinkButton1" runat="server">BOQ1.jpg</asp:LinkButton>
                    </td>
                    <td>
                        BOQ document details...
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="#" title="Edit"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                        </i></a>
                    </td>
                </tr>
                <tr>
                    <th class="noPrint">
                        <input id="Checkbox2" type="checkbox">
                    </th>
                    <td>
                        2
                    </td>
                    <td>
                        BOQ Document
                    </td>
                    <td>
                        2
                    </td>
                    <td>
                        <asp:LinkButton ID="LinkButton2" runat="server">BOQ2.jpg</asp:LinkButton>
                    </td>
                    <td>
                        BOQ document details...
                    </td>
                    <td class="noPrint">
                        <a class="btn btn-xs bigger btn-primary" href="#" title="Edit"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110">
                        </i></a>
                    </td>
                </tr>
            </tbody>
        </table>--%>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click"
        CssClass="btn btn-danger btn-sm" />
    <%--<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
            </li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>--%>
</asp:Content>
