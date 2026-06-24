<%@ page title="" language="C#" autoeventwireup="true" inherits="Tender_ViewBOQCreate" CodeFile="ViewBOQCreate.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
<%@ Register Src="../includes/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<!DOCTYPE html>
<html lang="en">
<head id="Head" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>JTDC::Web Portal</title>
    <link href="../css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="../css/navigation.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../css/datepicker.min.css" />
    <link href="../css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="alternate stylesheet" type="text/css" media="screen" title="contrast-theme"
        href="../css/contrast.css" />
</head>
<body class="contentpage page-cont">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <ucheader:header ID="header1" runat="server" />
    <!--/header end-->
    <div id="main-slider-in">
        <img src="../images/inner-banner.jpg" alt="" width="100%" class="slider-img" />
    </div>
    <div class="clearfix">
    </div>
    <div class="inner-content pdnone">
        <ucnavigation:navigation ID="navigation1" runat="server" />
        <div class="bg-ltgary pd-35">
            <div class="container tourpkg-container alter-colm">
                <!--/Navigation end-->  
                
                <a href="javascript:void();" onclick="goBack();" class="knowmore-lnk morelnk-default screenReader"
                    title="Previous" tabindex="11"><i class="fa fa-angle-left"></i></a>
                    <div style="float:right">
                    
                   
                </div> 
              <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
               
                <div class="searchTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2">
                                Tender No.</label>
                            <div class="col-sm-3">
                                <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" AutoPostBack="true"
                                    TabIndex="4" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requirred">*</span>
                            </div>
                            <label class="col-sm-2 col-sm-offset-1">
                                Work No.</label>
                            <div class="col-sm-3">
                                <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="5">
                                    <asp:ListItem Value="0">-Select-</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requirred">*</span>
                            </div>
                            <div class="col-sm-1">
                                <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                                    OnClick="btnShow_Click" />
                            </div>
                        </div>
                    </div>
                      <a class="btn btn-xs bigger btn-primary" href="BOQCreate.aspx" title="Add">Add BOQ</a>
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
                    <%-- <uc1:pagingnation id="uclPager" runat="server" />--%>
                    <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                </div>
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click"
                    CssClass="btn btn-danger btn-sm" />
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('ViewBOQBidder', 'glOther', 'View BOQ Document', '', '');
        });
   
    </script>
</body>
</html>
