<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="ShopMsgAlert.aspx.cs" Inherits="PropertyMgmt_ShopMsgAlert" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<style type="text/css">
 #mainContent_lblShowText
        {
            margin: 20px auto;
            text-align: center;
            display: block;
            color: #989898;
            font-family: Verdana;
            font-size: 20px;
        }
    </style>
    <script type="text/javascript">
        function OpenPopup(url) {
            window.open(url, 'ShopMsgAlert', 'left=200,top=100,width=600,height=350,menubar=0,resizable=1,scrollbars=1,addressbar=0');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
 <div>
        <asp:Label ID="lblShowText" runat="server" Text=""></asp:Label>
    </div>
    <div class="clearfix">
    </div>
    <div id="divViewSrvcDtls" runat="server">
 <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-lg-1 col-sm-2">
                    Send Mail</label>
                <div class="col-md-3 col-sm-4">
                    <span class="colon">:</span>
                   <asp:RadioButtonList ID="rdbSendingMode" runat="server" RepeatDirection="Horizontal"
                            RepeatLayout="Flow" 
                        onselectedindexchanged="rdbSendingMode_SelectedIndexChanged">
                            <asp:ListItem Value="1" Text="&nbsp;Manual" Selected="True"></asp:ListItem>
                            <asp:ListItem Value="2" Text="&nbsp;Automatic"></asp:ListItem>
                        </asp:RadioButtonList>
                </div>
            </div>
        </div>
    </div>
     <div id="viewTable" class="table-responsive">
        <asp:GridView ID="grdDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive" DataKeyNames="DefaulterStatus"
           HeaderStyle-CssClass="GVHeader">
            <Columns>
                <asp:TemplateField HeaderText="SL #" ControlStyle-Width="5%" HeaderStyle-Width="5%">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Due Month" NullDisplayText="-" DataField="PaymentDueMonth">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Property Name" NullDisplayText="-" DataField="LeasePropertyName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                 <asp:BoundField HeaderText="Shop No." NullDisplayText="-" DataField="LeaseShopName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Lessee Name" NullDisplayText="-" DataField="LesseeName">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Email Id" NullDisplayText="-" DataField="EmailId">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Mobile No." NullDisplayText="-" DataField="MobileNo">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
                <asp:BoundField HeaderText="Address" NullDisplayText="-" DataField="Address">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                </asp:BoundField>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <HeaderStyle Font-Bold="True" />
        </asp:GridView>
    </div>
    <asp:Button ID="btnSend" runat="server" Text="Send Email" 
            CssClass="btn btn-success btn-sm" onclick="btnSend_Click"/>
        </div>
</asp:Content>

