<%@ page title="" language="C#" autoeventwireup="true" inherits="Tender_DocumentLibrary" CodeFile="DocumentLibrary.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="../includes/tenderheader.ascx" TagName="header" TagPrefix="ucheader" %>
<%@ Register Src="../includes/footer.ascx" TagName="footer" TagPrefix="ucfooter" %>
<%@ Register Src="../includes/navigation.ascx" TagName="navigation" TagPrefix="ucnavigation" %>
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
    <script src="../js/custom.js" type="text/javascript"></script>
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
                <div class="clearfix">
                </div>
                <div class="text-center hdr-bg">
                    <h2>
                        <span id="pageTitleid"></span>
                    </h2>
                </div>
                <div class="table-responsive">
                    <asp:UpdatePanel ID="u1" runat="server">
                        <Triggers>
                            <asp:PostBackTrigger ControlID="lbtnAddMore" />
                        </Triggers>
                        <ContentTemplate>
                         <a class="btn btn-xs bigger btn-primary" href="ViewDocumentLibrary.aspx" title="View Library">View Document Library</a>
                            <table class="table table-striped table-bordered table-hover">
                                <thead>
                                    <tr>
                                        <th>
                                        </th>
                                        <th>
                                            Upload File
                                        </th>
                                        <th>
                                            Sequence No.
                                        </th>
                                        <th>
                                            Attachment Name
                                        </th>
                                        <th>
                                            File Group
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
                                            <asp:DropDownList ID="ddlFileGroup" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                                <asp:ListItem Value="1">Company Financial Certificate</asp:ListItem>
                                                <asp:ListItem Value="1">Company Profile</asp:ListItem>
                                                <asp:ListItem Value="1">Equipment Details</asp:ListItem>
                                                <asp:ListItem Value="1">Experience Certificate</asp:ListItem>
                                                <asp:ListItem Value="1">General Certificate</asp:ListItem>
                                                <asp:ListItem Value="1">General Document</asp:ListItem>
                                                <asp:ListItem Value="1">ISO/QMS/Partnership Documents</asp:ListItem>
                                                <asp:ListItem Value="1">Power of Attorney
                                                </asp:ListItem>
                                                <asp:ListItem Value="1">Purchase Orders
                                                </asp:ListItem>
                                                <asp:ListItem Value="1">VAT/TIN/Service Tax Registration Certificate
                                                </asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>
                                            <asp:TextBox class="form-control" ID="txtDesc" runat="server" TextMode="MultiLine"
                                                Height="30px" TabIndex="12"></asp:TextBox>
                                            <span class="requirred">*</span>
                                            <div class="chrtr_lmt">
                                                <small>Maximum Characters
                                                    <asp:Label ID="lblDescription" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
                                        </td>
                                        <td class="noPrint">
                                            <asp:LinkButton ID="lbtnAddMore" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                                OnClick="lbtnAddMore_Click"><i class="fa fa-plus"></i></asp:LinkButton>
                                        </td>
                                    </tr>
                                </tbody>
                                <%-- <tr>
                                <td colspan="7">
                                   
                                </td>
                                <td>
                                    1
                                </td>
                                <td>
                                    Pan card
                                </td>
                                <td>
                                    1
                                </td>
                                <td>
                                    <asp:LinkButton ID="LinkButton1" runat="server">PAN.pdf</asp:LinkButton>
                                </td>
                                <td>
                                    Group 1
                                </td>
                                <td>
                                    Ok
                                </td>
                                <td class="noPrint">
                                    <asp:Button ID="Button1" runat="server" Text="Detach" class="btn btn-xs bigger btn-primary" />
                                </td>
                            </tr>--%>
                            </table>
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
                                    <asp:BoundField DataField="GroupName" HeaderText="File Group" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                    <asp:TemplateField HeaderStyle-Width="70px" ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtnDetach" runat="server" CssClass="btn btn-xs bigger btn-primary"
                                                OnClientClick="return confirm('Are you sure want to Detach?');" OnClick="lbtnDetach_Click">Detach</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <div class="form-group" id="btnDiv" runat="server">
                                <div class="col-sm-12 text-center" style="padding-top: 10px;">
                                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                                        TabIndex="16" OnClick="btnSubmit_Click" />
                                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                                        TabIndex="17" OnClick="btnReset_Click" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <ucfooter:footer ID="footer" runat="server" />
    <!--/Footer end-->
    </form>
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('DocumentLibrary', 'glOther', 'Document Library', '', '');
            var elem = $("#lblDescription");
            $("#txtDesc").limiter(400, elem);
        });

        $("#lbtnAddMore").click(function (e) {
            if ($("#FupFile").val() == "") {
                alert('Please Upload File!');
                return false;
            }
            if (!BlankTextBox('txtSeqNo', 'Sequence No.')) {
                $("#txtSeqNo").focus()
                return false;
            }
            if (!BlankTextBox('txtAttachment', 'Attachment Name')) {
                $("#txtAttachment").focus()
                return false;
            }
            if (!ValidateDropdown('ddlFileGroup', 'File Group')) {
                $("#ddlFileGroup").focus()
                return false;
            }
            if (!BlankTextBox('txtDesc', 'Description')) {
                $("#txtDesc").focus()
                return false;
            }
            else
                return true;
        });
        //        $("#btnSubmit").click(function (e) {
        //            if (validate() == false)
        //                return false;
        //        });
        $("#btnSubmit").click(function (e) {
            debugger;
            var totalRows = $("#<%=grdDocs.ClientID %> td").length;
            if (totalRows <= 1) {
                alert("Please upload at least one record!");
                $("#grdDocs").focus()
                return false;
            }
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        });
        
    </script>
</body>
</html>
