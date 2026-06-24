<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OpenTender, App_Web_opentender.aspx.8a32ac66" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../js/custom.js" type="text/javascript"></script>
    <script type="text/javascript">
        MasterTitle = "Open Tender";
    </script>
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
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlType_SelectedIndexChanged">
                        <asp:ListItem Value="0">-All-</asp:ListItem>
                        <asp:ListItem Value="1">Single Cover- Open Tender</asp:ListItem>
                        <asp:ListItem Value="2">Two Cover- Open Tender</asp:ListItem>
                        <asp:ListItem Value="3">Three Cover- Open Tender</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td width="15">
                    &nbsp;
                </td>
                <td>
                    Select Tender
                </td>
                <td align="center" width="10">
                    :
                </td>
                <td width="200">
                    <asp:DropDownList ID="ddlTender" runat="server" CssClass="form-control" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlTender_SelectedIndexChanged">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td width="15">
                    &nbsp;
                </td>
                <td>
                    Select Work No.
                </td>
                <td align="center" width="10">
                    :
                </td>
                <td width="200">
                    <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </td>
                <td>
                    <asp:Button ID="btnShow" runat="server" Text="Show" class="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                    <%--<input class="btn btn-success btn-sm" type="submit" value="Show" />--%>
                </td>
            </tr>
        </table>
    </div>
    <div id="DetailsDiv" runat="server">
        <div class="addTable" id="Div3">
            <h4>
                Tender Details</h4>
            <table class="table table-bordered">
                <tr>
                    <td>
                        Tender
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblTenderNo" runat="server" Text="Tender 1"></asp:Label>
                    </td>
                    <td>
                        Work No
                    </td>
                    <td align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblWno" runat="server" Text="4"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="150">
                        Estimated Cost
                    </td>
                    <td width="20" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblEstcost" runat="server" Text="500000"></asp:Label>
                    </td>
                    <td width="150">
                        COT
                    </td>
                    <td width="20" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblCOT" runat="server" Text="50000"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="150">
                        Cost of BOQ
                    </td>
                    <td width="20" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblCOB" runat="server" Text="40"></asp:Label>
                    </td>
                    <td width="150">
                        EMD
                    </td>
                    <td width="20" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblEMD" runat="server" Text="60"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="150">
                        General Open Date and Time
                    </td>
                    <td width="20" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblGenOpenDate" runat="server" Text="05/06/2016,10.00am"></asp:Label>
                    </td>
                    <td width="150">
                        Technical Open Date
                    </td>
                    <td width="20" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblTechOpenDate" runat="server" Text="05/06/2016,10.00am"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="150">
                        Cost Open Date
                    </td>
                    <td width="20" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblCostOpenDate" runat="server" Text="05/06/2016,10.00am"></asp:Label>
                    </td>
                    <td width="150">
                        Tender Description
                    </td>
                    <td width="20" align="center">
                        :
                    </td>
                    <td>
                        <asp:Label ID="lblDesc" runat="server" Text="Okkk"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <%-- <div class="text-right">--%>
        <%-- <a href="#">All</a> Results 1 - 2 Of 2</div>--%>
        <div id="viewTable">
            <asp:GridView ID="grdVenders" runat="server" AutoGenerateColumns="false" EmptyDataText="No Record(s) Found!"
                CssClass="table table-striped table-bordered table-hover table-responsive" DataKeyNames="BidderId">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CompanyName" HeaderText="Company Name" />
                    <asp:BoundField DataField="Designation" HeaderText="Designation" />
                    <asp:BoundField DataField="ContactPerson" HeaderText="Contact Person" />
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                              <asp:UpdatePanel ID="U2" runat="server"><ContentTemplate>
                            <asp:LinkButton ID="lbtnShowDoc" runat="server" class="btn btn-xs bigger btn-primary"
                                OnClick="lbtnShowDoc_Onclick">Show Doc</asp:LinkButton>
                            <asp:LinkButton ID="lbtnEMD" runat="server" OnClick="lbtnEMD_Click" class="btn btn-xs bigger btn-primary">EMD View</asp:LinkButton>
                            <asp:LinkButton ID="lbtnBOQ" runat="server" OnClick="lbtnBOQ_Click" class="btn btn-xs bigger btn-primary">BOQ View</asp:LinkButton>
                            <asp:LinkButton ID="lbtnDisqualify" runat="server" OnClick="lbtnDisqualify_Click"
                                class="btn btn-xs bigger btn-primary">Disqualify</asp:LinkButton>
                            </ContentTemplate>
                        <Triggers>
                         <asp:PostBackTrigger ControlID="lbtnShowDoc"/>
                        <asp:PostBackTrigger ControlID="lbtnEMD"/>
                         <asp:PostBackTrigger ControlID="lbtnBOQ"/>
                          <asp:PostBackTrigger ControlID="lbtnDisqualify"/>
                        </Triggers>
                        </asp:UpdatePanel>
                            <%--<a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary" />
                            Show Doc</a> <a href="#" data-toggle="modal" data-target="#Div1" class="btn btn-xs bigger btn-primary" />
                            EMD View</a> <a href="#" data-toggle="modal" data-target="#divBOQ" class="btn btn-xs bigger btn-primary" />
                            BOQ View</a> <a href="#" data-toggle="modal" data-target="#Div4" class="btn btn-xs bigger btn-primary" />
                            Disqualify</a>--%>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <%--<table class="table table-striped table-bordered table-hover table-responsive">
            <thead>
                <tr>
                    <th>
                        SL #
                    </th>
                    <th>
                        Vender Name
                    </th>
                    <th>
                        Status
                    </th>
                    <th>
                        Remarks
                    </th>
                    <th>
                        Action
                    </th>
                </tr>
            </thead>
            <tr>
                <td>
                    1
                </td>
                <td>
                    Test
                </td>
                <td>
                    Technicalopen
                </td>
                <td>
                    In the race
                </td>
                <td class="noPrint">
                    <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary" />
                    Show Doc</a> <a href="#" data-toggle="modal" data-target="#Div1" class="btn btn-xs bigger btn-primary" />
                    EMD View</a> <a href="#" data-toggle="modal" data-target="#divBOQ" class="btn btn-xs bigger btn-primary" />
                    BOQ View</a> <a href="#" data-toggle="modal" data-target="#Div4" class="btn btn-xs bigger btn-primary" />
                    Disqualify</a>
                </td>
            </tr>
            <tr>
                <td>
                    2
                </td>
                <td>
                    Test2
                </td>
                <td>
                    Technicalopen
                </td>
                <td>
                    In the race
                </td>
                <td class="noPrint">
                    <a href="#" data-toggle="modal" data-target="#myModal" class="btn btn-xs bigger btn-primary" />
                    Show Doc</a> <a href="#" data-toggle="modal" data-target="#Div1" class="btn btn-xs bigger btn-primary" />
                    EMD View</a> <a href="#" data-toggle="modal" data-target="#divBOQ" class="btn btn-xs bigger btn-primary" />
                    BOQ View</a> <a href="#" data-toggle="modal" data-target="#Div4" class="btn btn-xs bigger btn-primary" />
                    Disqualify</a>
                </td>
            </tr>
        </table>--%>
            <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
            <cc1:ModalPopupExtender ID="EMDPopup" runat="server" DropShadow="false" PopupControlID="Panel1"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
            <cc1:ModalPopupExtender ID="BOQPopup" runat="server" DropShadow="false" PopupControlID="Panel2"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
            <cc1:ModalPopupExtender ID="DisqualifyPopup" runat="server" DropShadow="false" PopupControlID="Panel6"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
            <cc1:ModalPopupExtender ID="MsgPopup" runat="server" DropShadow="false" PopupControlID="Panel4"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
            <cc1:ModalPopupExtender ID="popupShow" runat="server" DropShadow="false" PopupControlID="pnlShow"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
        </div>
        &nbsp;<%--<div class="pull-right">
        <ul class="pagination">
            <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
            </li>
            <li class="active"><a href="#">1</a> </li>
            <li><a href="#">2</a> </li>
            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>
        </ul>
    </div>--%>
    </div>
    <br />
    <asp:Panel ID="pnlShow" runat="server" CssClass="modalPopup" Style="display: none"
        Width="650px" Height="500px" ScrollBars="Vertical">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton8" runat="server" class="close" OnClientClick="Javascript:this.hide();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H5">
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
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="FilesName" HeaderText="Document Name" HeaderStyle-Width="15%"
                                ItemStyle-Width="20%" />
                            <asp:TemplateField HeaderText="File Name" HeaderStyle-Width="15%" ItemStyle-Width="15%">
                                <ItemTemplate>
                                    <a id="ancDwld" runat="server" target="_blank" title="Download Document">
                                        <%#Eval("UploadFile")%>
                                    </a>
                                    <asp:Label ID="lblFile" runat="server" Text='<%#Eval("UploadFile") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button3" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:this.hide();" />
            </div>
        </div>
    </asp:Panel>
    <%--<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="myModalLabel">
                        Tender Documents</h4>
                </div>
                <div class="modal-body">
                    <div class="addTable" id="printdiv">
                        <h5>
                            Tender Notification</h5>
                        <table class="table table-bordered" width="300">
                            <tr>
                                <td>
                                    <asp:LinkButton ID="LinkButton1" runat="server">xyz.pdf</asp:LinkButton>
                                </td>
                                <td>
                                    <asp:LinkButton ID="LinkButton2" runat="server">xbdz.pdf</asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                        <h5>
                            Private Tender Document</h5>
                        <table class="table table-bordered" width="300">
                            <tr>
                                <td>
                                    <asp:LinkButton ID="LinkButton3" runat="server">xyz.jpg</asp:LinkButton>
                                </td>
                                <td>
                                    <asp:LinkButton ID="LinkButton4" runat="server">xbdz.pdf</asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
                        Close</button>
                </div>
            </div>
        </div>
    </div>--%>
    <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton7" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H1">
                    EMD View</h4>
            </div>
            <div class="modal-body">
                <div id="Div2">
                    <asp:GridView ID="grdVendersEMD" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered table-hover table-responsive"
                        DataKeyNames="BidderId">
                        <Columns>
                            <%--<asp:TemplateField HeaderText="Sl#">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                    </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CompanyName" HeaderText="Company Name" />
                            <asp:BoundField DataField="EMDStatus" HeaderText="Payment Details" />
                            <asp:BoundField DataField="TenderRequstFrom" HeaderText="Date" />
                            <asp:BoundField DataField="EMD" HeaderText="Amount" />
                            <asp:BoundField DataField="RegionName" HeaderText="Remarks" />
                        </Columns>
                    </asp:GridView>
                    <%--<table class="table table-striped table-bordered table-hover table-responsive">
                            <thead>
                                <tr>
                                    <th width="3%" class="noPrint">
                                        <span title="Check All">
                                            <input id="CheckBox1" type="checkbox" name="CheckBox1"></span>
                                    </th>
                                    <th>
                                        SL #
                                    </th>
                                    <th>
                                        Vender Name
                                    </th>
                                    <th>
                                        Payment Details
                                    </th>
                                    <th>
                                        Date
                                    </th>
                                    <th>
                                        Amount
                                    </th>
                                    <th>
                                        Remarks
                                    </th>
                                    <th>
                                        Documents
                                    </th>
                                </tr>
                            </thead>
                            <tr>
                                <th class="noPrint">
                                    <input id="ctl00" type="checkbox">
                                </th>
                                <td>
                                    1
                                </td>
                                <td>
                                    Vendor1
                                </td>
                                <td>
                                    1111
                                </td>
                                <td>
                                    05/Dec/2015
                                </td>
                                <td>
                                    60000
                                </td>
                                <td>
                                    OK
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <th class="noPrint">
                                    <input id="Checkbox2" type="checkbox">
                                </th>
                                <td>
                                    2
                                </td>
                                <td>
                                    Vendor1
                                </td>
                                <td>
                                    1111
                                </td>
                                <td>
                                    09/Dec/2015
                                </td>
                                <td>
                                    60000
                                </td>
                                <td>
                                    OK
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>--%>
                    <div>
                        <table width="500">
                            <tr>
                                <td width="150">
                                    Remarks
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </div>
                    &nbsp;&nbsp;
                    <div>
                        <asp:Button ID="btnAuthEMD" runat="server" Text="Auth EMD" class="btn btn-xs bigger btn-primary"
                            OnClick="btnAuthEMD_Click" />
                        <asp:Button ID="btnEMDRejected" runat="server" Text="Reject EMD" class="btn btn-xs bigger btn-primary"
                            OnClick="btnEMDRejected_Click" />
                        <asp:Button ID="btnReconcile" runat="server" Text="Reconcile Detail" class="btn btn-xs bigger btn-primary" />
                        <%--<asp:Button ID="bidDetail" runat="server" Text="BID Detail" class="btn btn-xs bigger btn-primary" />--%>
                        <asp:Button ID="btnReset" runat="server" Text="Reset" class="btn btn-xs bigger btn-primary"
                            OnClick="btnReset_Click" /></div>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button2" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="Panel2" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton6" runat="server" class="close" OnClientClick="Javascript:this.hide();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H3">
                    BOQ View</h4>
            </div>
            <div class="modal-body">
                <div id="Div7">
                    <asp:GridView ID="grdVendorForBOQ" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered table-hover table-responsive"
                        EmptyDataText="No Record Found!" DataKeyNames="BidderId">
                        <Columns>
                            <%--<asp:TemplateField HeaderText="Sl#">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="server" />
                                    </ItemTemplate>
                                    </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Sl#">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="CompanyName" HeaderText="Company Name" />
                            <asp:BoundField DataField="BOQStatus" HeaderText="Payment Details" />
                            <asp:BoundField DataField="TenderRequestTo" HeaderText="Date" />
                            <asp:BoundField DataField="CostofBOQ" HeaderText="Amount" />
                            <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                        </Columns>
                    </asp:GridView>
                    <%--<table class="table table-striped table-bordered table-hover table-responsive">
                            <thead>
                                <tr>
                                    <th width="3%" class="noPrint">
                                        <span title="Check All">
                                            <input id="CheckBox3" type="checkbox" name="CheckBox1"></span>
                                    </th>
                                    <th>
                                        SL #
                                    </th>
                                    <th>
                                        Vender Name
                                    </th>
                                    <th>
                                        Payment Details
                                    </th>
                                    <th>
                                        Date
                                    </th>
                                    <th>
                                        Amount
                                    </th>
                                    <th>
                                        Remarks
                                    </th>
                                    <th>
                                        Documents
                                    </th>
                                </tr>
                            </thead>
                            <tr>
                                <th class="noPrint">
                                    <input id="Checkbox4" type="checkbox">
                                </th>
                                <td>
                                    1
                                </td>
                                <td>
                                    Vendor1
                                </td>
                                <td>
                                    1111
                                </td>
                                <td>
                                    05/Dec/2015
                                </td>
                                <td>
                                    60000
                                </td>
                                <td>
                                    OK
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <th class="noPrint">
                                    <input id="Checkbox5" type="checkbox">
                                </th>
                                <td>
                                    2
                                </td>
                                <td>
                                    Vendor1
                                </td>
                                <td>
                                    1111
                                </td>
                                <td>
                                    09/Dec/2015
                                </td>
                                <td>
                                    60000
                                </td>
                                <td>
                                    OK
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>--%>
                    <div>
                        <table width="500">
                            <tr>
                                <td width="150">
                                    Remarks
                                </td>
                                <td width="10" align="center">
                                    :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBOQRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </div>
                    &nbsp;&nbsp;
                    <div>
                        <asp:Button ID="btnAuthBOQ" runat="server" Text="Auth BOQ" class="btn btn-xs bigger btn-primary"
                            OnClick="btnAuthBOQ_Click" />
                        <asp:Button ID="btnRejectBOQ" runat="server" Text="Reject BOQ" class="btn btn-xs bigger btn-primary"
                            OnClick="btnRejectBOQ_Click" />
                        <asp:Button ID="btnBOQReconcile" runat="server" Text="Reconcile Detail" class="btn btn-xs bigger btn-primary" />
                        <%--<asp:Button ID="Button11" runat="server" Text="BID Detail" class="btn btn-xs bigger btn-primary" />--%>
                        <asp:Button ID="btnBOQReset" runat="server" Text="Reset" class="btn btn-xs bigger btn-primary"
                            OnClick="btnBOQReset_Click" /></div>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnclose" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:this.hide();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="Panel6" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton1" runat="server" class="close" OnClientClick="Javascript:this.hide();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H2">
                    Disqualify</h4>
            </div>
            <div class="modal-body">
                <div id="Div5">
                    <table width="500">
                        <tr>
                            <td width="150">
                                Reason
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td>
                                <asp:TextBox ID="txtDisRemarks" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                    &nbsp;&nbsp;
                    <div>
                        <asp:Button ID="btnDisqualify" runat="server" Text="DisQualify" class="btn btn-xs bigger btn-primary"
                            OnClick="btnDisqualify_Click" />
                        <asp:Button ID="btnDisReset" runat="server" Text="Reset" class="btn btn-xs bigger btn-primary"
                            OnClick="btnDisReset_Click" /></div>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button1" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:this.hide();" />
            </div>
        </div>
    </asp:Panel>
    <asp:Panel ID="Panel4" runat="server" CssClass="modalPopup" Style="display: none"
        Width="350px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton5" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H4">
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
        $("#mainContent_btnShow").click(function (e) {
            debugger;
            if (!ValidateDropdown('mainContent_ddlWorkNo', 'Work No.')) {
                $("#mainContent_ddlWorkNo").focus()
                return false;
            }
        });
        $("#mainContent_btnDisqualify").click(function (e) {
            debugger;
            if (!BlankTextBox('mainContent_txtDisRemarks', 'Remarks')) {
                $("#mainContent_txtDisRemarks").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtDisRemarks')) {
                return false;
            }

        });
        $("#mainContent_btnAuthEMD").click(function (e) {
            debugger;
            //             if (!SelectAtleastOne('mainContent_grdVendersBoQ', 1)) {
            //                 $("#mainContent_grdVendersBoQ").focus()
            //                 return false;
            //             }
            if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                $("#mainContent_txtRemarks").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                return false;
            }

        });
        $("#mainContent_btnEMDRejected").click(function (e) {
            debugger;
            //             if (!SelectAtleastOne('mainContent_grdVendersBoQ', 1)) {
            //                 $("#mainContent_grdVendersBoQ").focus()
            //                 return false;
            //             }
            if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                $("#mainContent_txtRemarks").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                return false;
            }

        });
        $("#mainContent_btnAuthBOQ").click(function (e) {
            debugger;
            //             if (!SelectAtleastOne('mainContent_grdVendorForEMD', 1)) {
            //                 $("#mainContent_grdVendorForEMD").focus()
            //                 return false;
            //             }
            if (!BlankTextBox('mainContent_txtBOQRemarks', 'Remarks')) {
                $("#mainContent_txtBOQRemarks").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtBOQRemarks')) {
                return false;
            }

        });
        $("#mainContent_btnRejectBOQ").click(function (e) {
            debugger;
            //             if (!SelectAtleastOne('mainContent_grdVendorForEMD', 1)) {
            //                 $("#mainContent_grdVendorForEMD").focus()
            //                 return false;
            //             }
            if (!BlankTextBox('mainContent_txtBOQRemarks', 'Remarks')) {
                $("#mainContent_txtBOQRemarks").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtBOQRemarks')) {
                return false;
            }

        });

        //         Sys.Application.add_load(SelectAtleastOne());
        function SelectAtleastOne(e, t) {
            try {
                var n = false; $("#" + e + " tr").find("td:nth-child(" + t + ")").each(function () {
                    if ($(this).find("input:checkbox").prop("checked") === true) { n = true }
                });
                if (n) {
                    return true
                } else {
                    setTimeout(function () {
                        alert("Please select at least one Record !");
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
