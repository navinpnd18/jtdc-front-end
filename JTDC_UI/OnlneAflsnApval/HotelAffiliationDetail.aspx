<%@ page language="C#" autoeventwireup="true" inherits="HotelAffiliationDetail" CodeFile="HotelAffiliationDetail.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>Hotel Affiliation Details</title>
     <script type="text/javascript">
         MasterTitle = "Hotel Affiliation Details";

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
        rel='stylesheet'/>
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
            <h4 class="modal-title" id="H2">
        Hotel Details
    </h4>
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Application No</td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%" 
                                >
                                <asp:Label ID="lblPkgNm" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblAppNo" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder" 
                               >
                                &nbsp;</td>
                            <td width="1%" 
                               >
                                &nbsp;</td>
                            <td width="20%" 
                              >
                                &nbsp;</td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Hotel Name</td>
                            <td valign="top">
                                :</td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblHotelNm" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Address</td>
                            <td width="20%" style="width: 0%">
                                :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblAdress" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Contact Person Name</td>
                            <td valign="top">
                               :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblDescp" runat="server" Text=" "></asp:Label>
                                <%--Ranchi the capital of Jharkhand, is rightly called the 
                        City of Waterfalls. Blessed with the best of nature, Ranchi captivates your soul 
                        with authority. It is so rich in mineral resources that it is also called as the 
                        ‘Manchester of the East--%>
                                <asp:Label ID="lblContactPerson" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Mobile No</td>
                            <td width="20%" style="width: 0%">
                                :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblMbl" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                    <td style="font-weight: bold">Location</td>
                    <td>:</td>
                    <td rowspan="1">   Located in the Pat region of Chota Nagpur Plateau</td>
                  </tr>--%>
                        <tr>
                            <td style="font-weight: bold">
                                Checkin Time</td>
                            <td>
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblcheckInTm" runat="server" Text=""></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Checkout Time</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblCheckoutTm" runat="server" Text=""></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Registration&nbsp; No</td>
                            <td>
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblRegdNo" runat="server" Text=""></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Service Tax No</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblSerTxNo" runat="server" Text=""></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                PAN Card No</td>
                            <td>
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblPanCardNo" runat="server" Text=""></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Labour License No</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblLLCNo" runat="server" Text=""></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Luxury Tax No</td>
                            <td>
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblLTaxNo" runat="server" Text=""></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                EPF No</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblEPFNo" runat="server" Text=""></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                ESIC No</td>
                            <td>
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblESICNo" runat="server" Text=""></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Other</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblOther" runat="server" Text=""></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Approved Date</td>
                            <td>
                                :
                            </td>
                            <td>
                                
                                <asp:Label ID="lblApprDt" runat="server" Text=""></asp:Label>
                                
                            </td>
                            <td style="font-weight: bolder">
                                
                                Approved Authority</td>
                            <td>
                                
                                :</td>
                            <td>
                                
                                <asp:Label ID="lblApprAuth" runat="server" Text=""></asp:Label>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Approval Status</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblApprSts" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Payment Status</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblPaysts" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold">
                                Contract From</td>
                            <td>
                                :
                            </td>
                            <td>
                                <asp:Label ID="lblFrom" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblContractFrm" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Contract To</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblContractTo" runat="server" Text=""></asp:Label>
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
                                Block/Unblock Status</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblBlkSts" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="font-weight: bolder">
                                Effective From</td>
                            <td>
                                :</td>
                            <td>
                                <asp:Label ID="lblEfftvdt" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        </table>
                </div>
            </div>

            <div class="well well-sm custom_color">
             <h4 class="modal-title" id="H1">
       Facility Details
    </h4>
           
   
            <asp:GridView ID="grdFacility" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" 
            PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="intFacilityID" HeaderStyle-CssClass="GVHeader" onrowdatabound="grdFacility_RowDataBound" 
           >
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
                                    <ItemStyle Width="5%"  />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Facility" DataField="vchFacilityTitle">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Description" DataField="vchfacilitydescription">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                               
                                </Columns>
                                
                                <EmptyDataTemplate>
                                    <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                        No Records Found.
                                    </div>
                                </EmptyDataTemplate>
                                <HeaderStyle Font-Bold="True" />
                                <PagerStyle CssClass="paging" />
                            </asp:GridView>
                   
                    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
                                        <uc1:pagingnation ID="uclPager" runat="server" />
                                        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                                    </div>           
            </div>


            <div class="well well-sm custom_color">
            <h4 class="modal-title" id="H3">
       Room Details
    </h4>
              
   
            <asp:GridView ID="grdRoom" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" 
            PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="intHotelRoomID" HeaderStyle-CssClass="GVHeader" onrowdatabound="grdRoom_RowDataBound" 
           >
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
                                    <ItemStyle Width="5%"  />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Room Type" DataField="vchRoomType">
                                    <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Rooms" DataField="vchNoOfRoomsAvailable">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                     <asp:BoundField HeaderText="Price per day" DataField="dcmPricePerDay">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    
                                    <asp:BoundField HeaderText="No of Person" DataField="vchNoOfPerson">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Extra Person" DataField="intExtraPerson">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Extra Bed" DataField="intExtraBed">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    <asp:BoundField HeaderText="Extra Person Rate" DataField="dcmExtraPersonRate">
                                    <ItemStyle Width="15%" />
                                    </asp:BoundField>
                                    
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

            <div class="well well-sm custom_color">
            <h4 class="modal-title" id="H4">
       Bank Details
    </h4>
                <div class="addTable">
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="15%" style="font-weight: bolder">
                                Bank Name</td>
                            <td width="1%">
                                :
                            </td>
                            <td width="20%" 
                                >
                                <asp:Label ID="Label1" runat="server" Text=" "></asp:Label>
                                <asp:Label ID="lblBnkNm" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="font-weight: bolder" 
                               >
                                Branch Name</td>
                            <td width="1%" 
                               >
                                :</td>
                            <td width="20%" 
                              >
                                <asp:Label ID="lblBrnchNm" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                Account Holder Name</td>
                            <td valign="top">
                                :</td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="lblHolderNm" runat="server"></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                Account No</td>
                            <td width="20%" style="width: 0%">
                                :</td>
                            <td width="20%" style="width: 5%">
                                <asp:Label ID="lblAccntNo" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                       
                        <tr>
                            <td valign="top" style="font-weight: bold">
                                IFSC Code</td>
                            <td valign="top">
                               :
                            </td>
                            <td width="20%" style="width: -40%">
                                <asp:Label ID="Label4" runat="server" Text=" "></asp:Label>
                               
                                <asp:Label ID="lblIFSCCode" runat="server" Text=""></asp:Label>
                            </td>
                            <td width="20%" style="width: -10%;font-weight: bolder" >
                                &nbsp;</td>
                            <td width="20%" style="width: 0%">
                                &nbsp;</td>
                            <td width="20%" style="width: 5%">
                                &nbsp;</td>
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
                                DataKeyNames="intPhotoTypeID" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdDocu_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                                    <asp:BoundField HeaderText="Document Name" DataField="vchDocumentType"></asp:BoundField>
                                   
                                  
                                    <asp:TemplateField>
                    <HeaderTemplate>
                        Download Document</HeaderTemplate>
                    <ItemTemplate>
                       <%-- <div id="divDoc" runat="server">
                            <a class="btn btn-xs bigger btn-info" id="anchView" runat="server"  target="_blank"
                                title="View Document"></a>
                        </div>
                        <asp:HiddenField ID="hdnFilePath" runat="server" Value='<%# Eval("Photo") %>' />--%>

                        <asp:LinkButton ID="DownloadLnk" OnClick="Download_Click" CommandName='<%#Eval("Photo")%>'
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
