<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BoatOperatorDetails.aspx.cs"
    Inherits="BoatOperatorDetails" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>Boat Operator Details</title>
    <script type="text/javascript">
        MasterTitle = "Boat Operator Details";

        printMe = true;
    </script>


    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <style type="text/css">
        body {
            font-family: Arial;
            font-size: 10pt;
            margin-top: 2;
        }

        .modalBackground {
            background-color: Black;
        }

        .modalPopup {
            background-color: #FFFFFF;
            width: 400px;
            height: 150px;
            border: 3px solid #ec4444;
            border-radius: 12px;
            padding: 0;
        }

            .modalPopup .header {
                background-color: #ec4444;
                height: 30px;
                color: White;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
                border-top-left-radius: 6px;
                border-top-right-radius: 6px;
                padding-top: 0px;
                margin-top: 0;
            }

            .modalPopup .body {
                padding: 10px;
                min-height: 50px;
                text-align: center;
                font-weight: bold;
            }

            .modalPopup .footer {
                padding: 0px;
            }

            .modalPopup .yes, .modalPopup .no {
                height: 23px;
                color: White;
                line-height: 23px;
                text-align: center;
                font-weight: bold;
                cursor: pointer;
                border-radius: 4px;
            }

            .modalPopup .yes {
                background-color: #ec4444;
                border: 1px solid #0DA9D0;
            }

            .modalPopup .no {
                background-color: #ec4444;
                border: 1px solid #5C5C5C;
            }
    </style>
    <!--HEADER BEGINS-->
    <!--[if lte IE 8]>
    <script src="../js/html5shiv.js"></script>
    <script src="../js/respond.min.js"></script>
<![endif]-->
    <!-- bootstrap & fontawesome -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/font-awesome.min.css")%>" />
    <!-- text fonts -->
    <link type='text/css' href='http://fonts.googleapis.com/css?family=Open+Sans:300,400,400italic,600'
        rel='stylesheet' />
    <!-- ace styles -->
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
</head>

<body>
    <form id="form1" runat="server">
        <div class="table-responsive">
            <div class="form-horizontal">
                <div class="well well-sm custom_color">
                    <h4 class="modal-title" id="H2">Boat Operator Details
                    </h4>
                    <div class="addTable">
                        <table border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td width="15%" style="font-weight: bolder">Application No</td>
                                <td>:
                                </td>
                                <td width="20%">
                                    <asp:Label ID="lblAppNo" Style="font-weight: bold;" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">App Date</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblAppDate" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" style="font-weight: bold">Boat Operator Name</td>
                                <td valign="top">:</td>
                                <td width="20%">
                                    <asp:Label ID="lblName" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">Mobile No</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblMobNo" runat="server" Text=""></asp:Label>
                                </td>

                            </tr>
                            <tr>
                                <td valign="top" style="font-weight: bold">Aadhar Card No</td>
                                <td valign="top">:</td>
                                <td width="20%">
                                    <asp:Label ID="lblAdharCardNo" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">Pan Card No</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblPanCard" runat="server" Text=""></asp:Label>
                                </td>

                            </tr>
                            <tr>
                                <td valign="top" style="font-weight: bold">Current Address</td>
                                <td valign="top">:</td>
                                <td width="20%">
                                    <asp:Label ID="lblCurrentAdd" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">Permanent Address</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblPerAdd" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" style="font-weight: bold">Email</td>
                                <td valign="top">:</td>
                                <td width="20%">
                                    <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">DOB</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblDOB" runat="server" Text=""></asp:Label>
                                </td>

                            </tr>
                            <tr>
                                <td valign="top" style="font-weight: bold">Area for Applied</td>
                                <td valign="top">:</td>
                                <td width="20%">
                                    <asp:Label ID="lblAreaApplied" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">Rented</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblRented" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" style="font-weight: bold">Hindi Write</td>
                                <td valign="top">:</td>
                                <td width="20%">
                                    <asp:Label ID="lblHinWrite" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">Hindi Read</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblHinRead" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="20%" style="font-weight: bolder">English Speak</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblEngSpeak" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">English Write</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblEngWrite" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="20%" style="font-weight: bolder">English Read</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblEngRead" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">Hindi Speak</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblHinSpeak" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" style="font-weight: bold">Payment Status</td>
                                <td valign="top">:</td>
                                <td width="20%" style="font-weight: bolder">
                                    <asp:Label ID="lblPaymentStatus" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="20%" style="font-weight: bolder">App Fee</td>
                                <td>:</td>
                                <td width="20%">
                                    <asp:Label ID="lblAppFee" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" style="font-weight: bold">Status</td>
                                <td valign="top">:</td>
                                <td width="20%" style="font-weight: bolder">
                                    <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>

                <div class="well well-sm custom_color">
                    <h4 class="modal-title" id="H3">Document Details
                    </h4>
                    <asp:GridView ID="grdDocuments" runat="server" Style="border-collapse: collapse; width: 100%;"
                        AutoGenerateColumns="false" OnRowCommand="gvUploadView_RowCommand">
                        <RowStyle CssClass="gridrow" />
                        <Columns>
                            <asp:TemplateField HeaderText="Select">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelect" runat="server" />
                                    <asp:Label ID="lblFilePath" runat="server" Text='<%# Eval("stDocPath") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="stDocof" HeaderText="Document Name" />
                            <asp:BoundField DataField="dtCreatedDate" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Document Date" />
                            <asp:TemplateField HeaderText="Files">
                                <ItemTemplate>
                                    <%--<asp:LinkButton ID="Download" runat="server" CausesValidation="False" CommandArgument='<%# Eval("stDocPath") %>'
                                                                        CommandName="Download" Target="_blank"  Style="margin-left: 15px"><i class="btn btn-xs bigger btn-warning ace-icon fa fa-download"></i></asp:LinkButton>--%>
                                    &nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lnkDownload" runat="server" val='<%# Eval("stDocPath") %>' CausesValidation="False" CommandArgument='<%# Eval("stDocPath") %>'
                                        CommandName="Download"><i title="Download" class="btn btn-xs bigger btn-warning ace-icon fa fa-download"></i></asp:LinkButton>

                                    &nbsp;&nbsp;&nbsp;&nbsp;<a href="#" title="Preview" val='<%# Eval("stDocPath") %>' class="embed-link" runat="server"><i class="btn btn-xs bigger btn-primary ace-icon fa fa-eye"></i></a>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Preview Here">
                                                                <ItemTemplate>
                                                                    <a href="#" val='<%# Eval("stDocPath") %>' class="embed-link" runat="server">Preview</a>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>--%>
                        </Columns>
                    </asp:GridView>
                    <div style="padding: 10px 2px 2px 2px;">
                        <asp:Button ID="btnDownload" FolderName="Boat Oeprator Documents" CssClass="btn btn-success btn-sm" runat="server" Text="Download" OnClick="btnDownload_Click" />
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
<script>
    $(".embed-link").click(function (e) {
        popUpCal($(this).attr('val'));
        e.preventDefault();
    });

    function popUpCal(path) {
        var url = "../Registration/PopupWindow.aspx?path=" + path;
        var width = 700;
        var height = 600;
        var left = parseInt((screen.availtWidth / 2) - (width / 2));
        var top = parseInt((screen.availHeight / 2) - (height / 2));
        var windowFeatures = "width=" + width + ",height=" + height + ",status,resizable,left=" + left + ",top=" + top + "screenX=" + left + ",screenY=" + top;
        window.open(url, "subWind", windowFeatures, "POS", "toolbar=no", "scrollbars=1");
    }
</script>
</html>
