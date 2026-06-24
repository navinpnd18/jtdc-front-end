<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="SchemeMonitoring_ViewScheme" CodeFile="ViewScheme.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript" language="javascript">

        MasterTitle = "View Scheme";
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
        .tdWidth
        {
            width: 100px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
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
                        <asp:ListItem>-- All --</asp:ListItem>
                      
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
    <div style="text-align: right" id="divPagingShow" runat="server">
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
    <div id="viewTable" class="table-responsive" style="overflow-x: scroll; width=100%">
        <asp:GridView ID="gvSchemeDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
            ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
            DataKeyNames="SchmMastId" HeaderStyle-CssClass="GVHeader" 
            onrowdatabound="gvSchemeDetails_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                    ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                    </ItemTemplate>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="35px" />
                    <ItemStyle Width="35px" />
                </asp:TemplateField>
                <asp:BoundField HeaderText="Sl #">
                    <HeaderStyle Width="55px" />
                    <ItemStyle Width="55px" />
                    </asp:BoundField>
               
                 <asp:BoundField HeaderText="District" DataField="District" />
                <asp:BoundField HeaderText="Location" DataField="Location" />
                <asp:BoundField HeaderText="Address" DataField="Address" />
                <asp:BoundField HeaderText="Scheme No" DataField="SchmNo" />
                <asp:BoundField HeaderText="Scheme Name" DataField="SchmName" />
                <asp:BoundField HeaderText="Construction Area" DataField="ConsArea" />
                <asp:BoundField HeaderText="Sanction Amount" DataField="SanctionAmount" />
                <asp:BoundField HeaderText="Construction Period" DataField="ConsPeriod" ItemStyle-Width="60px"/>
                <asp:BoundField HeaderText="Start Date" DataField="StartDate" />
                <asp:BoundField HeaderText="End Date" DataField="EndDate" />
               <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                    <HeaderTemplate>
                       Extended End Date
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:LinkButton runat="server" ID="btnExtendEndDate" OnClick="btnExtendEndDate_Click"><div class="btn btn-xs bigger btn-primary viewDetail"><i
                                class="ace-icon fa fa-eye icon-only bigger-110" ></i></div></asp:LinkButton>
                      
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
                </asp:TemplateField>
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
                        <asp:HiddenField ID="hdnPanNo" runat="server" Value='<%#Eval("PanNo") %>' />
                        <asp:HiddenField ID="hdnServiceTaxNo" runat="server" Value='<%#Eval("ServiceTaxNo") %>' />
                        <asp:HiddenField ID="hdnTinNo" runat="server" Value='<%#Eval("TinNo") %>' />
                        <asp:HiddenField ID="hdnAgencyName" runat="server" Value='<%#Eval("AgencyName") %>' />
                        <asp:HiddenField ID="hdnSanctionOrderNo" runat="server" Value='<%#Eval("SanctionOrderNo") %>' />
                        <asp:HiddenField ID="hdnAccountNo" runat="server" Value='<%#Eval("AccountNo") %>' />
                        <asp:HiddenField ID="hdnBankName" runat="server" Value='<%#Eval("BankName") %>' />
                        <asp:HiddenField ID="hdnBranch" runat="server" Value='<%#Eval("Branch") %>' />
                        <asp:HiddenField ID="hdnIFSCCode" runat="server" Value='<%#Eval("IFSCCode") %>' />
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="100px" />
                    <ItemStyle Width="5%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderStyle-CssClass="noPrint" ControlStyle-CssClass="noPrint"
                    FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint" HeaderText="Edit">
                    <ItemTemplate>
                        <%--<a id="Edit" class="btn btn-xs bigger btn-primary" href="AddScheme.aspx?SId=<%# DataBinder.Eval(Container.DataItem,"SchmMastId") %>&linkm=<%# Request.QueryString["linkm"].ToString() %>&linkn=<%# Request.QueryString["linkn"].ToString() %>&btn=<%# Request.QueryString["btn"].ToString() %>&tab=<%# Request.QueryString["tab"].ToString() %>&PgIndx=<%=hdnCurrentIndex.Value%>&PgSize=<%=ddSize.SelectedValue%>" >
                            <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i></a>--%>

                             <asp:LinkButton ID="Edit" ToolTip="Edit" runat="server" Text="" OnClick="Edit_Click" CommandName='<%#Eval("SchmMastId") %>'><i class="btn btn-xs bigger btn-primary ace-icon fa fa-pencil-square-o icon-only bigger-110">
                                </i></asp:LinkButton>
                        
                    </ItemTemplate>
                    <ControlStyle CssClass="noPrint"></ControlStyle>
                    <FooterStyle CssClass="noPrint"></FooterStyle>
                    <HeaderStyle Width="75px" />
                    <ItemStyle Width="75px" />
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
    <div class="row">
        <div class="col-sm-1">
            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger btn-sm"
                OnClick="btnDelete_Click" />
        </div>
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
                                    <td width="30%">
                                        <asp:Label ID="lblConstructorName" runat="server" Text="Label"></asp:Label>
                                    </td>
                                    <td width="30%">
                                        <strong> Pan No</strong></td>
                                    <td width="2%">
                                        :
                                    </td>
                                    <td width="30%">
                                        <asp:Label ID="lblPanNo" runat="server" Text="Label"></asp:Label>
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
                                    <td width="30%">
                                        <strong> Service Tax No</strong></td>
                                    <td width="2%">
                                        :
                                    </td>
                                    <td width="68%">
                                        <asp:Label ID="lblServiceTaxNo" runat="server" Text="Label"></asp:Label>
                                    </td>
                                </tr>
                               <%-- <tr>
                                    <td >
                                        <strong> Mobile No</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
                                    </td>

                                </tr>--%>
                               
                                <tr>
                                    <td >
                                        <strong> Phone No</strong></td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPhoneNo" runat="server" Text="Label"></asp:Label>
                                    </td>
                                   <td >
                                        <strong> TIN/Vat No</strong></td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblTinNo" runat="server" Text="Label"></asp:Label>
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
                                      <td>
                                        <strong>Agency Name</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAgencyName" runat="server" Text="Label"></asp:Label>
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
                                   <td>
                                        <strong> Sanction Order No</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblSanctionOrderNo" runat="server" Text="Label"></asp:Label>
                                    </td>
                                   
                                </tr>

                                <tr>
                                    <td>
                                       <strong>  Account No</strong></td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblAccountNo" runat="server" Text="Label"></asp:Label>
                                    </td>
                                   <td>
                                        <strong> Bank Name</strong></td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBankName" runat="server" Text="Label"></asp:Label>
                                    </td>
                                   
                                </tr>
                                <tr>
                                    <td>
                                         <strong>Branch Name</strong></td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblBranchName" runat="server" Text="Label"></asp:Label>
                                    </td>
                                   <td>
                                        <strong> IFSC Code</strong>
                                    </td>
                                    <td>
                                        :
                                    </td>
                                    <td>
                                        <asp:Label ID="lblIfscCode" runat="server" Text="Label"></asp:Label>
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


     <div class="modal fade" id="modelExtendedDate" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="H1">
                        <asp:Label ID="Label3" runat="server" Text="Extended End Date"></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <div class="addTable">
                        <table >
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td>
                                                <div>
                                                    <h5>
                                                        <asp:Label ID="lblSchemeNo" runat="server" Style="float: left; vertical-align: top;
                                                            padding: 0 0 15px 0;"></asp:Label></h5>
                                                </div>
                                            </td>
                                            <td>
                                                <div style="float:right;width:100%">
                                                    <h5>
                                                        <asp:Label ID="lblEndDate" runat="server" Style="float: right; vertical-align: top;
                                                            padding: 0 0 15px 0;"></asp:Label></h5>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                <asp:GridView ID="gvExtendedEndDate" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                    HeaderStyle-CssClass="GVHeader">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl#">
                                            <HeaderStyle Width="55px" />
                                            <ItemStyle Width="55px" />
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                        <asp:BoundField HeaderText="Extended End Date" DataField="ExtendDate" />
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                                            No Records Found.
                                        </div>
                                    </EmptyDataTemplate>
                                    <HeaderStyle Font-Bold="True" />
                                    <PagerStyle CssClass="paging" />
                                </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="Button1" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>
     <script type="text/javascript" language="javascript">
         // $(document).ready
         function pageLoad() {
             var totChk = $('.RowCheck input[type="checkbox"]').length;
             var totChecked;
             $('[id$=chkSelectAll]').change(function () {

                 if ($(this).is(':checked')) {
                     $('.RowCheck input[type="checkbox"]').prop('checked', true);
                 } else {
                     $('.RowCheck input[type="checkbox"]').prop('checked', false);
                 }
             });
             $('.RowCheck input[type="checkbox"]').change(function () {
                 totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                 if (totChecked == totChk) {
                     $('[id$=chkSelectAll]').prop('checked', true);
                 } else {
                     $('[id$=chkSelectAll]').prop('checked', false);
                 }
             });



             $("#mainContent_btnDelete").click(function (e) {
                 totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                 if (totChecked == 0) {
                     alert('Select Record(s) Want To Delete');
                     e.preventDefault();
                     return;
                 }
                 if (!confirm('Are you sure you want to Delete?')) {
                     return false;
                 }
                 else {
                     return true;
                 }
             });
            
         }
         //);
    </script>
</asp:Content>
