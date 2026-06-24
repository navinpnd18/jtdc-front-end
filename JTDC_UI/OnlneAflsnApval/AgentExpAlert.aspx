<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AgentExpAlert" CodeFile="AgentExpAlert.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Src="~/UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Expiry Alert";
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

<asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server">
    </asp:ScriptManagerProxy>
            <div class="searchTable col-lg-12 col-md-12 col-sm-12 col-xs-12">
                            <div class="form-group">
                                <label class="col-sm-2 control-label no-padding-right" for="ddlDistrict">
                                  Agent Name</label>
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                     <asp:DropDownList ID="ddlAgent" runat="server" CssClass="form-control"  
                                        TabIndex="1"> 
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                                    <span class="requireed">*</span>
                                </div>
                                 <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                                    From</label>
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                     <div class="input-group" style="width: 100%;">
                                <asp:TextBox ID="txtFrom" style="cursor:pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                    ></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                                </div>

                                 <label class="col-sm-1 control-label no-padding-right" for="ddlDistrict">
                                    To</label>
                                <div class="col-sm-2">
                                    <span class="colon">:</span>
                                     <div class="input-group" style="width: 100%;">
                                <asp:TextBox ID="txtTo" style="cursor:pointer" runat="server" CssClass="form-control date-picker" data-date-format="dd-M-yyyy"
                                    ></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                                </div>
                                <div class="col-sm-1">
                                    <asp:Button ID="btnShow" CssClass="btn btn-success btn-sm" runat="server" 
                                        Text="Show" onclick="btnShow_Click"
                                         />
                                </div>
                            </div>
                        </div>
            <div style="color:Red; font-weight:bold;">* Highlighted indicates that Agent contract is expired or will expire with in 15 days </div>
            <div class="clearfix">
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
          
			<div id="viewTable" class="table-responsive">   
              <asp:GridView ID="grdBus" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="intAgentID,User" HeaderStyle-CssClass="GVHeader" 
                    OnRowDataBound="grdBus_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkSelectAll" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="35px"  />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                                    <asp:BoundField HeaderText="Agent Name" DataField="vchAgentName"></asp:BoundField>
                                    <asp:BoundField HeaderText="Contact Person" DataField="vchContactPerson"></asp:BoundField>
                                    <asp:BoundField HeaderText="Mobile" DataField="vchMobileNo"></asp:BoundField>
                                    <asp:BoundField HeaderText="Email Id" DataField="vchEmailID"></asp:BoundField>
                                   
                                    <asp:BoundField HeaderText="Expiry Date" DataField="vchContractTo"></asp:BoundField>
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
                                        <uc1:Pagingnation ID="uclPager" runat="server" />
                                        <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                                    </div>
			<asp:Button CssClass="btn btn-danger btn-sm" runat="server" Text="Send Alert" 
                ID="btnSend" onclick="btnSend_Click"/>
                            
                            <script type="text/javascript" language="javascript">
                                $(document).ready(function () {


                                    $('.dateAddon').click(function () {
                                        $(this).prev('.date-picker').focus();
                                    });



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

                                    $("#mainContent_btnSend").click(function (e) {
                                        totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                                        if (totChecked == 0) {
                                            alert('Select Agent Want To Send Alert');
                                            e.preventDefault();
                                            return;
                                        }
                                        if (!confirm('Are you sure you want to Send Alert?')) {
                                            return false;
                                        }
                                        else {
                                            return true;
                                        }
                                    });
                                    $("#mainContent_btnShow").click(function (e) {
                                        if (!ValidateDropdown('mainContent_ddlAgent', 'Agent Name')) {
                                            return false;
                                        };
                                    });
                                });



                                Sys.Application.add_load(function () {

                                    $('.date-picker').datepicker({
                                        autoclose: true,
                                        todayHighlight: true
                                    });
                                });
       </script>
</asp:Content>
