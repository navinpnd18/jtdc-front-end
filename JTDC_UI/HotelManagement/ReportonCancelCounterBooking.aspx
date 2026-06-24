<%--'******************************************************************************
//' File Name             :   ReportonCancelCounterBooking.aspx
//' Description           :   View Hotel Wise Monthly Booking Cancel through Counter
//' Created by            :   Sonasri Tripathy
//' Created On            :   07-Mar-2017 
//' Modification History  :
//'                           <CR no.>                      <Date>                <Modified by>                        <Modification Summary>'                                                         
//'
//' Register File Name    :   
//' Style sheet           :   
//' JavaScript            :    
//'**************************************************************************************/--%>
<%@ page language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" enableeventvalidation="false" inherits="HotelManagement_ReportonCancelCounterBooking" CodeFile="ReportonCancelCounterBooking.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        printMe = true;
        backMe = true;
        MasterTitle = "Hotel Wise Monthly Counter Booking Cancel";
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
        
        .form-group .input-group .input-group-addon span
        {
            line-height: 16px;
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="udpProperty" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-1 col-sm-1">
                            Hotel</label>
                        <div class="col-md-4 col-sm-4">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlHotel" runat="server" CssClass="form-control">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <label class="col-lg-1 col-sm-1">
                            Year</label>
                        <div class="col-md-2 col-sm-2">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlYr" runat="server" CssClass="form-control">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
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
            <div style="width: inherit; height: 40px;" align="right">
                <asp:ImageButton ID="img_export" runat="server" ToolTip="Expert to Excel" ImageUrl="~/img/Excel-icon.png"
                    Width="30px" Height="25px" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnClick="img_export_Click" />
    <%--            <asp:ImageButton ID="imgPdf" runat="server" ToolTip="Create PDF" ImageUrl="~/img/pdf_image.png"
                    Height="25" Width="30" Visible="false" Style="margin-right: 4px; margin-top: 10px;"
                    OnInit="imgPdf_Init" OnClick="imgPdf_Click" />--%>
            </div>
            <div class="clearfix">
            </div>            
            <div id="viewTable" class="table-responsive">
            <h5><asp:Label ID="lblmsg" runat="server"></asp:Label></h5>
                <div id="divReport" runat="server">
                    <asp:GridView ID="grdCatgoryDtls" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdCatgoryDtls_RowDataBound">
                        <Columns>
                            <asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="Month" NullDisplayText="-" DataField="MonthName">
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:BoundField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Total Booking Canceled By User</HeaderTemplate>
                                <ItemTemplate>
                                    <a id="Editt" href="ReportonCancelCounterBookingPart1.aspx?Action=BCU&CId=<%=ddlHotel.SelectedItem%>&MonthNm=<%# DataBinder.Eval(Container.DataItem,"MonthName") %>&Month=<%# DataBinder.Eval(Container.DataItem,"CityID") %>&HotelId=<%=ddlHotel.SelectedValue%>&Year=<%=ddlYr.SelectedValue%>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>">
                                        <asp:Label ID="Label1" runat="server" Text='<%#Eval("TotalRooms")  %>'></asp:Label></a>
                                    <asp:HiddenField ID="HdnPropertyID" runat="server" Value='<%#Eval("PropertyID") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderTemplate>
                                    Total Cancel Booking Approved</HeaderTemplate>
                                <ItemTemplate>
                                    <a id="Editt" href="ReportonCancelCounterBookingPart1.aspx?Action=BCA&CId=<%=ddlHotel.SelectedItem%>&MonthNm=<%# DataBinder.Eval(Container.DataItem,"MonthName") %>&Month=<%# DataBinder.Eval(Container.DataItem,"CityID") %>&HotelId=<%=ddlHotel.SelectedValue%>&Year=<%=ddlYr.SelectedValue%>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>">
                                        <asp:Label ID="Label2" runat="server" Text='<%#Eval("Rating")  %>'></asp:Label></a>
                                    <asp:HiddenField ID="HdnPropertyID1" runat="server" Value='<%#Eval("PropertyID") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                            </asp:TemplateField>
                            <%--  <asp:BoundField HeaderText="" NullDisplayText="-" DataField="TotalRooms">
                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                    <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                </asp:BoundField>
                            --%>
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
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpProperty"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>
