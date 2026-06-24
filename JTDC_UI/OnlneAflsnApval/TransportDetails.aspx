<%@ page language="C#" autoeventwireup="true" inherits="TransportDetails" CodeFile="TransportDetails.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>Transport Details</title>
    <script type="text/javascript">
        MasterTitle = "Transport Details";

        printMe = true;
    </script>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta content="utf-8" />
    <meta name="description" content="overview &amp; stats" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0" />
    <style type="text/css">
        body
        {
            font-family: Arial;
            font-size: 10pt;
            margin-top: 2;
        }
        .modalBackground
        {
            background-color: Black;
        }
        .modalPopup
        {
            background-color: #FFFFFF;
            width: 400px;
            height: 150px;
            border: 3px solid #ec4444;
            border-radius: 12px;
            padding: 0;
        }
        .modalPopup .header
        {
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
        .modalPopup .body
        {
            padding: 10px;
            min-height: 50px;
            text-align: center;
            font-weight: bold;
        }
        .modalPopup .footer
        {
            padding: 0px;
        }
        .modalPopup .yes, .modalPopup .no
        {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }
        .modalPopup .yes
        {
            background-color: #ec4444;
            border: 1px solid #0DA9D0;
        }
        .modalPopup .no
        {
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
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/bootstrap.min.js")%>"></script>
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/bootstrap.min.css")%>" />
    <link type="text/css" rel="stylesheet" href="<%=Page.ResolveUrl("~/css/custom.css")%>" />
    <script type="text/javascript" src="<%=Page.ResolveUrl("~/js/jquery-1.10.2.min.js")%>"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div class="table-responsive">
        <div class="form-horizontal">
            <div class="well well-sm custom_color">
                <h4 class="modal-title" id="H2">
                    Transport Details
                </h4>
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Application No
                            </td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%">
                                <asp:Label ID="lblPkgNm" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblAppNo" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder">
                                &nbsp;
                            </td>
                            <td width="1%">
                                &nbsp;
                            </td>
                            <td width="20%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Transporter Name
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblTransporterNm" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                Contact Person Name
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblContactPerson" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Address
                            </td>
                            <td valign="top">
                                :
                            </td>
                            <td width="20%" style="width: -40%">
                                <%--Ranchi the capital of Jharkhand, is rightly called the 
                        City of Waterfalls. Blessed with the best of nature, Ranchi captivates your soul 
                        with authority. It is so rich in mineral resources that it is also called as the 
                        ‘Manchester of the East--%>
                                <asp:Label ID="lblAdress" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%; font-weight: bolder">
                                PIN
                            </td>
                            <td width="20%" style="width: 0%">
                                :
                            </td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblPin" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                    <td style="font-weight: bold">Location</td>
                    <td>:</td>
                    <td rowspan="1">   Located in the Pat region of Chota Nagpur Plateau</td>
                  </tr>--%>
                        <tr>
                            <td style="font-weight: bold">
                                Mobile No
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblMbl" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Email ID
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblEmail" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Phone No
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblPhn" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Fax
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblFax" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                State
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblState" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                City
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblCity" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Agreement No
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblAgree" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Operation Status
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblOperationSts" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                    <td valign="top" class="style1" style="font-weight: bold">Room Type</td>
                    <td valign="top" class="style1">:</td>
                    <td class="style1">
                        Double AC </td>
                  </tr>--%><%-- <tr>
                    <td valign="top" class="style1" style="font-weight: bold">Vehicle Type with Price</td>
                    <td valign="top" class="style1">:</td>
                    <td class="style1">
                        Small Segment-1000/-,Medium Segment-2000/-,MUVs-2500/-,SUVs-15000/-</td>
                  </tr>--%>
                        <tr>
                            <td style="font-weight: bold">
                                Contract From
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblContractFrm" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Contract Up to
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblContractTo" runat="server" Text="Label"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Description
                            </td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblDescrip" runat="server" Text="Label"></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <asp:GridView Visible="false" ID="grdVehicle" runat="server" AutoGenerateColumns="False"
                CellPadding="0" ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10"
                class="table table-bordered table-responsive" DataKeyNames="intVehicleDtlId"
                HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdVehicle_RowDataBound">
                <Columns>
                    <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>

<FooterStyle CssClass="noPrint"></FooterStyle>

                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="2%"  />
                                    </asp:TemplateField>--%>
                    <asp:BoundField HeaderText="Sl #">
                        <HeaderStyle Width="55px" />
                        <ItemStyle Width="5%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Category" DataField="vchCategory">
                        <ItemStyle Width="10%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="SubCategory" DataField="vchSubCategory">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Model" DataField="vchModel">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Vehicle Type" DataField="vchVehicleType">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Vehicle No" DataField="vchVehicleNo">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Accomodation Type" DataField="vchNoOfSeats">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Fuel Type" DataField="vchFuleType">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Description" DataField="vchDescp">
                        <ItemStyle Width="15%" />
                    </asp:BoundField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Download Image</HeaderTemplate>
                        <ItemTemplate>
                            <div id="divDoc" runat="server">
                                <a class="btn btn-xs bigger btn-info" id="anchView" runat="server" target="_blank"
                                    title="View Document"></a>
                            </div>
                            <asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("vchPhoto") %>' />
                        </ItemTemplate>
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
        <div class="well well-sm custom_color">
            <h4 class="modal-title" id="H4">
                Bank Details
            </h4>
            <div class="addTable">
                <table border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="15%" style="font-weight: bolder">
                            Bank Name
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td width="20%">
                            <asp:Label ID="Label1" runat="server" Text=" "></asp:Label>
                            <asp:Label ID="lblBnkNm" runat="server" Text="Label"></asp:Label>
                        </td>
                        <td width="20%" style="font-weight: bolder">
                            Branch Name
                        </td>
                        <td width="1%">
                            :
                        </td>
                        <td width="20%">
                            <asp:Label ID="lblBrnchNm" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" style="font-weight: bold">
                            IFSC Code
                        </td>
                        <td valign="top">
                            :
                        </td>
                        <td width="20%" style="width: -40%">
                            <asp:Label ID="Label4" runat="server" Text=" "></asp:Label>
                            <asp:Label ID="lblIFSCCode" runat="server" Text="Label"></asp:Label>
                        </td>
                        <td width="20%" style="width: -10%; font-weight: bolder">
                            Account No
                        </td>
                        <td width="20%" style="width: 0%">
                            :
                        </td>
                        <td width="20%" style="width: 5%">
                            <asp:Label ID="lblAccntNo" runat="server" Text="Label"></asp:Label>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="well well-sm custom_color">
            <h4 class="modal-title" id="H5">
                Document Details
            </h4>
            <div class="addTable">
                <asp:GridView ID="grdDocu" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    DataKeyNames="PropertyID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdDocu_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Document Name" DataField="vchDocumentType"></asp:BoundField>
                        <asp:BoundField HeaderText="Document No" DataField="vchDocumentNo"></asp:BoundField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                Download Document</HeaderTemplate>
                            <ItemTemplate>
                                <%--  <div id="divDoc" runat="server">
                            <a class="btn btn-xs bigger btn-info" id="anchView" runat="server"  target="_blank"
                                title="View Document"></a>
                        </div>
                        <asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("vchDocNm") %>' />--%>
                                <asp:LinkButton ID="DownloadLnk" OnClick="Download_Click" CommandName='<%#Eval("vchDocNm")%>'
                                    class="btn  btn-xs bigger btn-info" Font-Underline="false" runat="server" ToolTip="Download Document">Download Link</asp:LinkButton>
                            </ItemTemplate>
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
        </div>
    </div>
    </div>
    </form>
</body>
</html>
