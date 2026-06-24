<%--#region Page Info
//**********************************************************************************************
// File Name             : AwardTender.aspx.cs
// Description           : Display Tenders to be Awarded.
// Created by            : Bindeswari Sahoo
// Created on            : 15-Feb-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  SelectOne()

// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AwardTender, App_Web_awardtender.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../js/custom.js" type="text/javascript"></script>
    <script type="text/javascript">
        MasterTitle = "Award Tender";
        $(document).ready(function () {
            var elem = $("#mainContent_lblQRemarks");
            $("#mainContent_txtQRemarks").limiter(400, elem);
            var elem = $("#mainContent_lblRRemarks");
            $("#mainContent_txtRRemarks").limiter(400, elem);
        });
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
    <div class="searchTable">
        <table border="0" cellpadding="0" cellspacing="0">
            <tr>
                <td>
                    Select Template
                </td>
                <td align="center" width="10">
                    :
                </td>
                <td width="200">
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">--All--</asp:ListItem>
                        <asp:ListItem Value="1">Single Cover- Open Tender</asp:ListItem>
                        <asp:ListItem Value="2">Two Cover- Open Tender</asp:ListItem>
                        <asp:ListItem Value="3">Three Cover- Open Tender</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td width="15">
                    &nbsp;
                </td>
                <td>
                    <asp:Button ID="btnShow" runat="server" Text="Show" OnClick="btnShow_Click" class="btn btn-success btn-sm" />
                </td>
            </tr>
        </table>
    </div>
    <div class="text-right">
        <div style="float: right" id="divPagingShow" runat="server" class="noPrint">
            <span class="text-muted">
                <asp:Literal ID="litStart" runat="server">1</asp:Literal>
                -
                <asp:Literal ID="litEnd" runat="server">10</asp:Literal>
                of
                <asp:Literal ID="litTotalRecord" runat="server"></asp:Literal></span>
            <asp:DropDownList ID="ddlsize" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlsize_SelectedIndexChanged">
                <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                <asp:ListItem Value="20">20</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
                <asp:ListItem Value="100">100</asp:ListItem>
                <asp:ListItem Value="500">500</asp:ListItem>
            </asp:DropDownList>
            <asp:HiddenField ID="hdnTotalCount" runat="server" />
        </div>
    </div>
    <div class="text-left">
        <asp:CheckBoxList ID="chkList" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="chkList_SelectedIndexChanged"
            AutoPostBack="True" ClientIDMode="AutoID">
            <asp:ListItem Value="0">EMD &nbsp;</asp:ListItem>
            <asp:ListItem Value="1">Cost of BOQ &nbsp;</asp:ListItem>
            <asp:ListItem Value="2">Estimated Cost &nbsp;</asp:ListItem>
            <asp:ListItem Value="3">Service Charge &nbsp;</asp:ListItem>
            <asp:ListItem Value="4">COT &nbsp;</asp:ListItem>
        </asp:CheckBoxList>
    </div>
    <div id="viewTable">
        <asp:GridView ID="grdTender" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered table-hover table-responsive"
            DataKeyNames="TenderId,NoofStage,WorkNo,AuthenticationStatus" EmptyDataText="No Record(s) Found..."
            OnRowDataBound="grdTender_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="2%" ItemStyle-Width="2%">
                    <ItemTemplate>
                        <%#Container.DataItemIndex + 1%>
                        <asp:HiddenField ID="hdnStatus" runat="server" Value='<%#Eval("Status") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TenderNo" HeaderText="Tender No." />
                <asp:BoundField DataField="WorkDec" HeaderText="Tender Description" />
                <asp:BoundField DataField="TenderCreationDate" HeaderText="Creation Date" HeaderStyle-Width="10%"
                    ItemStyle-Width="10%" />
                <asp:TemplateField HeaderText="Work No." HeaderStyle-Width="7%" ItemStyle-Width="7%">
                    <ItemTemplate>
                        <asp:UpdatePanel ID="U1" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lbtnShowDocument" runat="server" OnClick="lbtnD_Click" ToolTip="Show Doc"><%#Eval("WorkNo")%></asp:LinkButton>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="lbtnShowDocument" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="TenderRequestTo" HeaderText="Tender Request To" HeaderStyle-Width="10%"
                    ItemStyle-Width="10%" />
                <asp:BoundField DataField="EMD" HeaderText="EMD" HeaderStyle-Width="7%" ItemStyle-Width="7%" />
                <asp:BoundField DataField="CostofBOQ" HeaderText="Cost of BOQ" HeaderStyle-Width="7%"
                    ItemStyle-Width="7%" />
                <asp:BoundField DataField="EstimatedCost" HeaderText="Estimated Cost" HeaderStyle-Width="7%"
                    ItemStyle-Width="7%" />
                <asp:BoundField DataField="ServiceCharge" HeaderText="Service Charge" HeaderStyle-Width="7%"
                    ItemStyle-Width="7%" />
                <asp:BoundField DataField="COTDesc" HeaderText="COT" HeaderStyle-Width="12%" ItemStyle-Width="12%" />
                <asp:BoundField DataField="AuthorizedDate" HeaderText="Authorized Date" HeaderStyle-Width="10%"
                    ItemStyle-Width="10%" />
                <asp:TemplateField HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderText="Action">
                    <ItemTemplate>
                        <asp:UpdatePanel ID="U2" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblAward" runat="server" Text="Awarded"></asp:Label>
                                <asp:LinkButton ID="lbtnAward" runat="server" OnClick="lbtnAward_Click" class="btn btn-xs bigger btn-primary">Award</asp:LinkButton>
                                <asp:LinkButton ID="lbtnShowDoc" runat="server" OnClick="lbtnShowDoc_Onclick" class="btn btn-xs bigger btn-primary">Show Doc</asp:LinkButton>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="lbtnAward" />
                                <asp:PostBackTrigger ControlID="lbtnShowDoc" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
        <cc1:ModalPopupExtender ID="popup" runat="server" DropShadow="false" PopupControlID="pnlPopup"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <cc1:ModalPopupExtender ID="AwardPopUp" runat="server" DropShadow="false" PopupControlID="Panel1"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <cc1:ModalPopupExtender ID="MsgPopUp" runat="server" DropShadow="false" PopupControlID="Panel4"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <cc1:ModalPopupExtender ID="popupShow" runat="server" DropShadow="false" PopupControlID="pnlShow"
            TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <%--<table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th >
                        SL #</th>
                    <th>
                        Tender Name</th>
                    <th >
                        Work No</th>
                    <th >
                        EMD</th>
                   
                    <th>
                        Cost of BOQ</th>
                    <th >
                        COT</th>
                        <th >
                        Tender Authorized Date</th>
                        <th >
                        Action</th>
                   
                </tr>
            </thead>
            <tr>
                <td>


                    1</td>
                <td>
                    Test</td>
                <td>
                   <asp:LinkButton 
                        ID="LinkButton1" runat="server" >1</asp:LinkButton>
                </td>
          <td>
                    50000</td>
               
                <td>
                1000</td>
                <td>
                Civil</td>
                <td>
                28/11/2015</td>
                <td class="noPrint">
                    
                    <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Award</a>
                    <asp:LinkButton ID="LinkButton2" runat="server">Show Doc</asp:LinkButton>
                   
                </td>
                
            </tr>
            <tr>
                <td>


                    2</td>
                <td>
                    Test2</td>
                <td>
                   <asp:LinkButton 
                        ID="LinkButton3" runat="server" >2</asp:LinkButton>
                </td>
          <td>
                    60000</td>
               
                <td>
                7000</td>
                <td>
                Civil</td>
                <td>
               28/11/2015</td>
                <td class="noPrint">
                <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary"/>Award</a>
                    <asp:LinkButton ID="LinkButton4" runat="server">Show Doc</asp:LinkButton>
                </td>
                
            </tr>
            
        </table>--%>
    </div>
    &nbsp;<div class="pull-right">
        <div style="float: right;" class="noPrint" id="divPaging" runat="server">
            <uc1:Pagingnation ID="uclPager" runat="server" />
            <%--<uc1:pagingusercontrol id="uclPager" runat="server" />--%>
            <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
        </div>
        <%-- <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i>
                </a></li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>--%>
    </div>
    <br />
    <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" Style="display: none;
        padding-bottom: 500px" Width="650px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton2" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="myModalLabel">
                    Tender Award</h4>
            </div>
            <div class="modal-body">
                <h4>
                    Qualified Vendor</h4>
                <asp:HiddenField ID="hdnTenderId" runat="server" />
                <asp:GridView ID="grdVendors" CssClass="table table-striped table-bordered table-hover table-responsive"
                    runat="server" AutoGenerateColumns="false" Width="80%" DataKeyNames="BidderId">
                    <Columns>
                        <asp:TemplateField HeaderStyle-Width="40px" ItemStyle-Width="40px">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkAll" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelect" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="CompanyName" HeaderText="Name" />
                        <asp:BoundField DataField="Designation" HeaderText="Designation" />
                        <asp:BoundField DataField="ContactPerson" HeaderText="Contact Person" />
                    </Columns>
                </asp:GridView>
                <br />
                <table width="500">
                    <tr>
                        <td width="150">
                            Qualified Remarks
                        </td>
                        <td width="10" align="center">
                            :
                        </td>
                        <td>
                            <asp:TextBox class="form-control" ID="txtQRemarks" runat="server" TextMode="MultiLine"
                                TabIndex="12"></asp:TextBox><span class="requireed">*</span>
                            <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <asp:Label ID="lblQRemarks" runat="server" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
                        </td>
                    </tr>
                    <caption>
                        &nbsp;&nbsp;
                    </caption>
                    </tr>
                    <tr>
                        <td width="150">
                            Rejected Remarks
                        </td>
                        <td width="10" align="center">
                            :
                        </td>
                        <td>
                            <asp:TextBox class="form-control" ID="txtRRemarks" runat="server" TextMode="MultiLine"
                                TabIndex="12"></asp:TextBox>
                            <div class="chrtr_lmt">
                                <small>Maximum Characters
                                    <asp:Label ID="lblRRemarks" runat="server" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
                        </td>
                    </tr>
                </table>
                &nbsp;&nbsp;
                <div>
                    <%--OnClientClick="javascript:return SelectOne('mainContent_grdVendors',1),validate();"--%>
                    <asp:Button ID="btnAward" runat="server" Text="Award" class="btn btn-xs bigger btn-primary"
                        OnClick="btnAward_Click" />
                    <asp:Button ID="Button10" runat="server" Text="Reset" class="btn btn-xs bigger btn-primary" /></div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button1" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlPopup" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px" Height="600px" ScrollBars="Vertical">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton1" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <%--<asp:ImageButton ID="ImageButton1" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:ImageButton>--%>
                <%-- <asp:Button ID="close1" runat="server"  class="close"
                            OnClientClick="Javascript:window.close();" ><span aria-hidden="true">&times;</span></asp:Button>--%>
                <%--  <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span></button>--%>
                <h4 class="modal-title" id="H1">
                    Tender Details</h4>
            </div>
            <div class="modal-body">
                <div class="addTable" id="printdiv">
                    <div class="form-horizontal">
                        <h4 class="sml_hdng">
                            Tender Header</h4>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Tender Creation Date</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderDate" CssClass="form-control" runat="server" TabIndex="1"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Tender Number</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderNo" CssClass="form-control" runat="server" TabIndex="2" MaxLength="100"></asp:Label>
                                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" Enabled="True"
                                            TargetControlID="txtTenderNo" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                            ValidChars=".-/">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Work No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtWorkNo" CssClass="form-control" runat="server" TabIndex="3" MaxLength="100"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" Enabled="True"
                                            TargetControlID="txtWorkNo" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                            ValidChars=".-/">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Tender Type</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblTYpe" runat="server" CssClass="form-control"></asp:Label>
                                <%-- <asp:DropDownList ID="ddlProcurementId" runat="server" CssClass="form-control" TabIndex="4">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">A</asp:ListItem>
                                            <asp:ListItem Value="2">B</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                No of stages</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtNoofStages" CssClass="form-control" runat="server" TabIndex="5"
                                    MaxLength="2"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" Enabled="True"
                                            TargetControlID="txtNoofStages" FilterType="Numbers">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                Document Category</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblDocCat" runat="server" CssClass="form-control"></asp:Label>
                                <%-- <asp:DropDownList ID="ddlDocCatId" runat="server" CssClass="form-control" TabIndex="6">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">A</asp:ListItem>
                                            <asp:ListItem Value="2">B</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Tender Category</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderCalledFor" CssClass="form-control" runat="server" TabIndex="7"
                                    MaxLength="100"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                                            TargetControlID="txtTenderCalledFor" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                            ValidChars=". ">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Mobile No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="8" MaxLength="16"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                                            TargetControlID="txtMobileNo" FilterType="Numbers">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Email ID</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label class="form-control" ID="txtEmailId" runat="server" TabIndex="9" MaxLength="50"> </asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" Enabled="True"
                                            TargetControlID="txtEmailId" FilterType="Numbers,Custom,LowercaseLetters,UppercaseLetters"
                                            ValidChars=".-_@">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Phone No.</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label class="form-control" ID="txtPhoneNo" runat="server" TabIndex="10" MaxLength="16"> </asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" Enabled="True"
                                            TargetControlID="txtPhoneNo" FilterType="Numbers,Custom" ValidChars="+-">
                                        </cc1:FilteredTextBoxExtender>--%>
                                <%-- <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Tender Details</h4>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Estimated Cost</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtEstimatedCost" CssClass="form-control" runat="server" TabIndex="11"
                                    MaxLength="9" onchange="makeDecimal(this.id,2)"></asp:Label>
                                <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" Enabled="True"
                                            TargetControlID="txtEstimatedCost" FilterType="Numbers,Custom" ValidChars=".">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                EMD</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtEMD" CssClass="form-control" runat="server" TabIndex="12" onchange="makeDecimal(this.id,2)"
                                    MaxLength="9"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" Enabled="True"
                                            TargetControlID="txtEMD" FilterType="Numbers,Custom" ValidChars=".">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Cost of BOQ</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtCostofBOQ" CssClass="form-control" onchange="makeDecimal(this.id,2)"
                                    runat="server" TabIndex="13" MaxLength="9"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" Enabled="True"
                                            TargetControlID="txtCostofBOQ" FilterType="Numbers,Custom" ValidChars=".">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Service Charge</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="txtServiceCharge" CssClass="form-control" onchange="makeDecimal(this.id,2)"
                                    runat="server" TabIndex="14" MaxLength="9"></asp:Label>
                                <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                            TargetControlID="txtServiceCharge" FilterType="Numbers,Custom" ValidChars=".">
                                        </cc1:FilteredTextBoxExtender>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                                Region</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblRegion" runat="server" CssClass="form-control"></asp:Label>
                                <%-- <asp:DropDownList ID="ddlRegion" runat="server" CssClass="form-control" TabIndex="15">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">HQ,Ranchi</asp:ListItem>
                                            <asp:ListItem Value="2">Netrahat</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                                COT</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblCOT" runat="server" CssClass="form-control"></asp:Label>
                                <%-- <asp:DropDownList ID="ddlCOT" runat="server" CssClass="form-control" TabIndex="16">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">Civil</asp:ListItem>
                                            <asp:ListItem Value="2">Electrical</asp:ListItem>
                                            <asp:ListItem Value="3">IT</asp:ListItem>
                                        </asp:DropDownList>
                                        <span class="requireed">*</span>--%>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                Multiple Submission</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblMultipleSubmission" runat="server" CssClass="form-control"></asp:Label>
                                <%--<asp:RadioButtonList ID="rbtnMultipleSubmission" RepeatDirection="Horizontal" runat="server"
                                            TabIndex="17">
                                            <asp:ListItem Value="1">Yes</asp:ListItem>
                                            <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                                        </asp:RadioButtonList>
                                        <span class="requireed">*</span>--%>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                                General Document upload required</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label ID="lblGenDoc" runat="server" CssClass="form-control"></asp:Label>
                                <%--  <asp:RadioButtonList ID="rbtnGenDoc" RepeatDirection="Horizontal" runat="server"
                                            TabIndex="18">
                                            <asp:ListItem Value="1" Selected="True">Yes</asp:ListItem>
                                            <asp:ListItem Value="2">No</asp:ListItem>
                                        </asp:RadioButtonList>--%>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Description of work</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label class="form-control" ID="txtDescWork" runat="server" TextMode="MultiLine"
                                    Height="100px" TabIndex="19"></asp:Label>
                                <span class="requireed">*</span>
                                <div class="chrtr_lmt">
                                    <small>Maximum Characters
                                        <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                                <asp:HiddenField ID="hdnRemainChar" runat="server" />
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                                Remarks If Any</label>
                            <div class="col-sm-4">
                                <span class="colon">:</span>
                                <asp:Label class="form-control" ID="txtRemarks" runat="server" TextMode="MultiLine"
                                    Height="100px" TabIndex="20"></asp:Label>
                                <%--<span class="requireed">*</span>--%>
                                <div class="chrtr_lmt">
                                    <small>Maximum Characters
                                        <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                            </div>
                        </div>
                        <h4 class="sml_hdng">
                            Tender Dates</h4>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Request of Tender Document From</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <%--  <div class="input-group" style="width: 100%">--%>
                                <asp:Label ID="txtTenderReq" runat="server" CssClass="form-control"></asp:Label>
                                <%-- <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        </div>--%>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderReqTimeFr" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Request of Tender Document To</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderReqTo" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderReqTimeTo" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                BOQ Creation date and time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtBOQCreationDate" runat="server" CssClass="form-control"> </asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtBOQCreationTime" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Bid Clarification Date and Time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtBidDate" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtBidTime" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                                Tender Closing Date and Time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtTenderClosingDate" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtTenderClosingTime" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                                Cost Bid Open date and time</label>
                            <div class="col-sm-2">
                                <span class="colon">:</span>
                                <asp:Label ID="txtCostBidDate" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                            <div class="col-sm-2">
                                <asp:Label ID="txtCostBidTime" runat="server" CssClass="form-control"></asp:Label>
                            </div>
                        </div>
                        <div id="error-messages" style="display: none;">
                        </div>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnclose" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="Panel4" runat="server" CssClass="modalPopup" Style="display: none"
        Width="350px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton5" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H3">
                    Message</h4>
            </div>
            <div class="modal-body">
                <div width="100%" height="70px">
                    <asp:Label ID="lblMessage" runat="server" Font-Size="12px"></asp:Label></div>
                <br />
                <div align="center">
                    <asp:Button ID="btnOk" runat="server" Text="Ok" class="btn btn-xs bigger btn-primary" />
                </div>
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlShow" runat="server" CssClass="modalPopup" Style="display: none"
        Width="650px" Height="500px" ScrollBars="Vertical">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton3" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H2">
                    Tender Documents</h4>
            </div>
            <div class="modal-body">
                <div id="Div1" style="height: 400px">
                    <asp:GridView ID="grdShowDoc" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered table-hover table-responsive"
                        DataKeyNames="UploadDocId" OnRowDataBound="grdShowDoc_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="2%" ItemStyle-Width="2%">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                    <asp:HiddenField ID="hdnStatus" runat="server" Value='<%#Eval("Status") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:BoundField DataField="TenderNo" HeaderText="Tender No." />--%>
                            <asp:BoundField DataField="AttachMntNm" HeaderText="Document Name" HeaderStyle-Width="15%"
                                ItemStyle-Width="20%" />
                            <asp:TemplateField HeaderText="File Name" HeaderStyle-Width="15%" ItemStyle-Width="15%">
                                <ItemTemplate>
                                    <%--<a id="ancDwld" runat="server" target="_blank" title="Download Document">
                                        <%#Eval("UploadFile")%> </a> --%>
                                    <asp:LinkButton ID="DownloadLnk" OnClick="Download_Click" class="btn  btn-xs bigger btn-info"
                                        CommandName='<%#Eval("UploadFile") %>' Font-Underline="false" runat="server"
                                        ToolTip="Download Link"><%# Eval("UploadFile")%></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SeqNo" HeaderText="Sequence No." HeaderStyle-Width="15%"
                                ItemStyle-Width="20%" />
                            <asp:BoundField DataField="Description" HeaderText="Description" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="modal-footer">
                <%-- <asp:Button ID="Button2" runat="server" Text="Close"  class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />--%>
                <asp:Button ID="Button2" runat="server" Text="Close" class="btn btn-danger btn-sm close"
                    data-dismiss="modal" aria-hidden="true" />
            </div>
        </div>
    </asp:Panel>
    <style>
        body
        {
            margin: 0px;
        }
        #modalPage
        {
            display: none;
            position: absolute;
            width: 100%;
            height: 100%;
            top: 0px;
            left: 0px;
        }
        .modalBackground
        {
            filter: Alpha(Opacity=40);
            -moz-opacity: 0.4;
            opacity: 0.4;
            width: 100%;
            height: 100%;
            background-color: #999999;
            position: absolute;
            z-index: 500;
            top: 0px;
            left: 0px;
        }
        .modalContainer
        {
            position: absolute;
            width: 300px;
            left: 50%;
            top: 50%;
            z-index: 750;
        }
        .modal
        {
            background-color: white;
            border: solid 4px black;
            position: relative;
            top: -150px;
            left: -150px;
            z-index: 1000;
            width: 300px;
            height: 300px;
            padding: 0px;
        }
        .modalTop
        {
            width: 292px;
            background-color: #000099;
            padding: 4px;
            color: #ffffff;
            text-align: right;
        }
        .modalTop a, .modalTop a:visited
        {
            color: #ffffff;
        }
        .modalBody
        {
            padding: 10px;
        }
    </style>
    <script language="javascript" type="text/javascript">

        //       function validate(){
        $("#mainContent_btnAward").click(function (e) {
            if (SelectOne('mainContent_grdVendors', 1) == false)
                return false;
            if (!BlankTextBox('mainContent_txtQRemarks', 'Qualified Remarks')) {
                $("#mainContent_txtQRemarks").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtQRemarks')) {
                return false;
            }
        });
        function SelectOne(e, t) {
            try {
                var n = false; $("#" + e + " tr").find("td:nth-child(" + t + ")").each(function () {
                    if ($(this).find("input:checkbox").prop("checked") === true) { n = true }
                });
                if (n) {

                    return true

                } else {
                    setTimeout(function () {
                        alert("Please select at least one Vendor!");
                        $("#" + e + " tr").each(function () {
                            //if (!$(this).find("td:eq(" + (parseInt(t) - 1) + ")").find("input:checkbox").prop("disabled")) {
                            if ($(this).find("td:eq(" + (parseInt(t) - 1) + ")").find('.RowCheck').length > 0) {
                                $(this).find("td:eq(" + (parseInt(t) - 1) + ")").effect("highlight", { color: "#d9534f" }, 1e3)
                            }
                        })
                    }, 1); return false
                }
            } catch (r) { alert(r) }
        }


    </script>
</asp:Content>
