<%@ page language="C#" autoeventwireup="true" inherits="PaymentHistory" CodeFile="PaymentHistory.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Payment History</title>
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
    <script type="text/javascript" language="javascript">
        PrintMe = "yes";
        </script>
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
    <h6 class="sml_hdng">Visitor Details</h6>
    <div class="form-group">
   <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
               Name</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
              <asp:Label ID="lblVisitorName" runat="server" ></asp:Label>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Ticket No</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
               <asp:Label ID="lbltkt" runat="server" ></asp:Label>
            </div>
    </div>
    <div class="form-group">
   <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Mobile No.</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
              <asp:Label ID="lblMob" runat="server"></asp:Label>
            </div>
            <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                Total Amount</label>
            <div class="col-sm-3">
                <span class="colon">:</span>
               <asp:Label ID="lblAmt" runat="server" ></asp:Label> 
            </div>
    </div>
    
    </div>
    <asp:GridView ID="grdTransport" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" 
            PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive margint-35"
                                DataKeyNames="BookingId" 
            HeaderStyle-CssClass="GVHeader" ShowFooter="true"
            OnRowDataBound="grdTransport_RowDataBound">
            <FooterStyle ForeColor="#8C4510" BackColor="#F7DFB5"></FooterStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    <asp:BoundField HeaderText="Receipt No/Acknowledgement No" DataField="ReceiptNo"></asp:BoundField>
                                    <asp:BoundField HeaderText="Bill Date" DataField="BillDate"></asp:BoundField>
                                    <asp:TemplateField HeaderText="Paid Amount">
                                    <ItemTemplate>
                                        <asp:Label ID="lblamt" runat="server" Text='<%# DataBinder.Eval(Container.DataItem,"PayAmt") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:Label ID="lbltotAmt" runat="server"></asp:Label>
                                    </FooterTemplate>
                                    <HeaderStyle VerticalAlign="Middle" />
                                    <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />
                                    <FooterStyle HorizontalAlign="right" VerticalAlign="Middle" />
                                </asp:TemplateField>
                                 <asp:BoundField HeaderText="Remark" DataField="PayRemarks"></asp:BoundField>
                                </Columns>
                                
                                <EmptyDataTemplate>
                                    <div class="norecords-found">
                                        No Records Found.
                                    </div>
                                </EmptyDataTemplate>
                                <HeaderStyle Font-Bold="True" />
                                <PagerStyle CssClass="paging" />
                            </asp:GridView>
    </div>
    </form>
</body>
</html>
