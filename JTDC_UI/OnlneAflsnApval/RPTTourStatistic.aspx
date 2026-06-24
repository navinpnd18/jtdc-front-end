<%--
#region Page Info
//**********************************************************************************************
// File Name             : RPTTourStatistic.aspx.cs
// Description           : This page is to view Tourist Statistic
// Created by            :  Subhashree Chinaray
// Created on            :  23/01/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Tour_Statistic
// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_RPTTourStatistic" CodeFile="RPTTourStatistic.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
 <script type="text/javascript">
     MasterTitle = "Report Of Tourism Statistic";
     printMe = true;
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
  <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
        <div class="form-group">
            <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                Month</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlMnth" runat="server" CssClass="form-control" TabIndex="1">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
            </div>
            <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                Year</label>
            <div class="col-sm-2">
                <span class="colon">:</span>
                <asp:DropDownList ID="ddlYr" runat="server" CssClass="form-control" TabIndex="2">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-sm-1">
                <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" TabIndex="3"
                    Text="Show" OnClick="btnShow_Click" />
            </div>
        </div>
    </div>
    <div style="float: right" id="divPagingShow" runat="server">
        <span class="text-muted">
            <asp:Literal ID="litStart" runat="server">1</asp:Literal>
            -
            <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
            of
            <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal>
            <asp:DropDownList ID="ddlsize" runat="server" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged"
                AutoPostBack="true">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
    <div id="viewTable">
        <asp:GridView ID="grdPackage" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="intStatisticId" ShowFooter ="true" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPackage_RowDataBound">
            <Columns>
                <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="35px"  />
                                    </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                    <HeaderStyle Width="5px" />
                    <ItemStyle Width="5px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Agency Name" DataField="vchAgencyName"></asp:BoundField>
                <asp:BoundField HeaderText="Month" DataField="BankName"></asp:BoundField>
               <%-- <asp:BoundField HeaderText="Year" DataField="intYear"></asp:BoundField>--%>
                 <asp:TemplateField HeaderText="Year">
                    <ItemTemplate>
                        <asp:Label ID="lblyear" runat="server" Text='<%#Eval("intYear") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                       Total
                    </FooterTemplate>
                </asp:TemplateField>
                <%--<asp:BoundField HeaderText="Domestic Visitor" DataField="intDomesticVisitor"></asp:BoundField>--%>
                 <asp:TemplateField HeaderText="Domestic Visitor">
                    <ItemTemplate>
                        <asp:Label ID="lbldomest" runat="server" Text='<%#Eval("intDomesticVisitor") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lbldomesttotal" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
               <%-- <asp:BoundField HeaderText="International Visitor" DataField="intInterVisitor"></asp:BoundField>--%>
               <asp:TemplateField HeaderText="International Visitor">
                    <ItemTemplate>
                        <asp:Label ID="lblIntern" runat="server" Text='<%#Eval("intInterVisitor") %>'></asp:Label>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:Label ID="lblInterntotal" runat="server"></asp:Label>
                    </FooterTemplate>
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            Action</HeaderTemplate>
                                        <ItemTemplate>
                                            <a id="Edit" class="btn btn-xs bigger btn-primary" href="AddTrvlPckg.aspx?CId=<%# DataBinder.Eval(Container.DataItem,"LocalSitePackageId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddlsize.SelectedValue%>&PkgNm=<%=ddlpackagename.SelectedValue%>">
                                                <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>
                                        </ItemTemplate>

                                        <HeaderStyle Width="75px" />
                                    <ItemStyle Width="75px"  />
                                    </asp:TemplateField>--%>
            </Columns>
            <EmptyDataTemplate>
                <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                    No Records Found.
                </div>
            </EmptyDataTemplate>
            <FooterStyle Font-Bold="true" />
            <HeaderStyle Font-Bold="True" />
            <PagerStyle CssClass="paging" />
        </asp:GridView>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
</asp:Content>

