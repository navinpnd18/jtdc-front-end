<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="Scheme_ViewSchemeAllotment" CodeFile="ViewSchemeAllotment.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
    <%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "View Scheme Allotment";
        indicate = true;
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-1 control-label no-padding-right" for="ddSchemeName ">
                    Scheme Name</label><div class="col-sm-4">
                        <span class="colon ">:</span>
                        <asp:DropDownList ID="ddSchemeName" runat="server" CssClass="form-control" TabIndex="2">
                            <asp:ListItem Value="0">-- All --</asp:ListItem>
                       
                        </asp:DropDownList>
                    
                    </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" CssClass="btn btn-info btn-sm" runat="server" 
                        Text="Show" onclick="btnShow_Click" />
                </div>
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
            <asp:DropDownList ID="ddSize" runat="server" OnSelectedIndexChanged="ddsize_SelectedIndexChanged"
                AutoPostBack="true" TabIndex="4">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
        </span>
        <asp:HiddenField ID="hdnTotalCount" runat="server" />
    </div>
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="gvSchmAllot" runat="server" class="table table-bordered table-condensed table-striped"
                AutoGenerateColumns="false"
                DataKeyNames="AllotmentId" onrowdatabound="gvSchmAllot_RowDataBound">
                <RowStyle CssClass="gridrow" />
                <Columns>
                    <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="SchmName" HeaderText="Scheme Name" />
                    <asp:BoundField DataField="AllotmentOrderNo" HeaderText="Allotment Order No" />
                    <asp:BoundField DataField="AllotmentDate" HeaderText="Allotment Date" />
                    <asp:BoundField DataField="AllotmentAmount" HeaderText="Allotment Amount" />
                    <asp:BoundField DataField="CentralGov" HeaderText="Funds from Centrral Gov" />
                    <asp:BoundField DataField="StateGov" HeaderText="Funds from State Gov" />
                    <asp:BoundField DataField="AllotmentOfficer" HeaderText="Allotment Officer" />
                    <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                   
                   
                </Columns>
            </asp:GridView>
    </div>
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:pagingnation id="uclPager" runat="server" visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
  
    
</asp:Content>
