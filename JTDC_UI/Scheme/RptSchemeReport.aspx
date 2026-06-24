<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="Scheme_RptSchemeReport" CodeFile="RptSchemeReport.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Scheme Report";
    printMe = true;
    backMe = true;  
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
        .tdWidth
        {
            width: 100px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">
 <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <div class="col-sm-1">
                    District
                </div>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddDistrict" runat="server" CssClass="form-control" 
                        TabIndex="1" AutoPostBack="True" 
                        onselectedindexchanged="ddDistrict_SelectedIndexChanged">
                        <asp:ListItem Value="0">-- All --</asp:ListItem>
                      
                    </asp:DropDownList>
              
                </div>
                <label class="col-sm-1 control-label no-padding-right" for="ddLocation">
                    Location</label><div class="col-sm-2">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddLocation" runat="server" CssClass="form-control" 
                            TabIndex="2" AutoPostBack="True" 
                            onselectedindexchanged="ddLocation_SelectedIndexChanged">
                            <asp:ListItem Value="0">-- All --</asp:ListItem>
                          
                        </asp:DropDownList>
                   
                    </div>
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
    <div id="viewTable" class="table-responsive">
        <asp:GridView ID="gvSchemeDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="SchmMastId" HeaderStyle-CssClass="GVHeader">
            <Columns>
               
                <asp:TemplateField HeaderText="Sl#">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    <ItemTemplate>
                        <%#Container.DataItemIndex+1 %>
                    </ItemTemplate>
                </asp:TemplateField>
               
                 <asp:BoundField HeaderText="District" DataField="District" />
                <asp:BoundField HeaderText="Location" DataField="Location" />
                <asp:BoundField HeaderText="Address" DataField="Address" />
                <asp:BoundField HeaderText="Scheme Name" DataField="SchmName" />
                <asp:BoundField HeaderText="Construction Area" DataField="ConsArea" />
                <asp:BoundField HeaderText="Sanction Amount" DataField="SanctionAmount" />
                <asp:BoundField HeaderText="Construction Period" DataField="ConsPeriod" />
                <asp:BoundField HeaderText="Start Date" DataField="StartDate" />
                <asp:BoundField HeaderText="End Date" DataField="EndDate" />
              
               <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                       Contractor Details
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:LinkButton runat="server" ID="btnViewDetails" OnClick="btnViewDetails_Click"><div class="btn btn-xs bigger btn-primary viewDetail"><i
                                class="ace-icon fa fa-eye icon-only bigger-110" ></i></div></asp:LinkButton>
                        <asp:HiddenField ID="hdnContractorName" runat="server" Value='<%#Eval("ContractorName") %>' />
                        <asp:HiddenField ID="hdnMobileNo" runat="server" Value='<%#Eval("MobileNo") %>' />
                        <asp:HiddenField ID="hdnPhoneNo" runat="server" Value='<%#Eval("PhoneNo") %>' />
                        <asp:HiddenField ID="hdnConstructorAddress" runat="server" Value='<%#Eval("ConstructorAddress") %>' />
                        <asp:HiddenField ID="hdnLicenseNo" runat="server" Value='<%#Eval("LicenseNo") %>' />
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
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
    <div style="float: right;" class="noPrint" id="divPaging" runat="server">
        <uc1:Pagingnation ID="uclPager" runat="server" Visible="true" />
        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
    </div>
    
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H4">
                        <asp:Label ID="lblHeader" runat="server" Text="Constructor Details"></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
                        
                        <div class="addTable">
                            <table border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td width="30%">
                                        <strong> Name</strong></td>
                                    <td width="2%">
                                        :
                                    </td>
                                    <td width="68%">
                                        <asp:Label ID="lblConstructorName" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td >
                                        <strong> Mobile No</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblMobileNo" runat="server" Text="Label"></asp:Label>
                                    </td>
                                    
                                </tr>
                               
                                <tr>
                                    <td >
                                        <strong> Phone No</strong></td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPhoneNo" runat="server" Text="Label"></asp:Label>
                                    </td>
                                   
                                </tr>
                                <tr>
                                    <td>
                                        <strong> Address</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAddress" runat="server" Text="Label"></asp:Label>
                                    </td>
                                    
                                </tr>
                                <tr>
                                    <td>
                                        <strong> License No</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblLicense" runat="server" Text="Label"></asp:Label>
                                    </td>
                                   
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnClose" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
    
</asp:Content>

