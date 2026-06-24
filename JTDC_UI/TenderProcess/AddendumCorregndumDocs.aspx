<%--#region Page Info
//**********************************************************************************************
// File Name             : AddndmCorgndmDocs.aspx.cs
// Description           : Display Addendum/Corrigendum Files.
// Created by            : Bindeswari Sahoo
// Created on            : 01-March-2016
// Modification History  :
//                         <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          :  

// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="AddendumCorregndumDocs" CodeFile="AddendumCorregndumDocs.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../UserControls/Pagingnation.ascx" TagName="Pagingnation" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../js/custom.js" type="text/javascript"></script>
    <script type="text/javascript">
        MasterTitle = "Addendum/Corrigendum";
        $(document).ready(function () {
            var elem = $("#mainContent_lblRemarks");
            $("#mainContent_txtRemarks").limiter(400, elem);
           
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="searchTable">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-1">
                    Tender No.</label>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlTenderNo" runat="server" CssClass="form-control" TabIndex="5"
                        Enabled="true" AutoPostBack="true" OnSelectedIndexChanged="ddlTenderNo_SelectedIndexChanged">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-1">
                    Work No.</label>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlWorkNo" runat="server" CssClass="form-control" TabIndex="5"
                        Enabled="true">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2">
                    Document Type</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:RadioButtonList ID="rbtnList" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem Value="A" Selected="True">Addendum</asp:ListItem>
                        <asp:ListItem Value="C">Corrigendum</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <div class="col-sm-1">
                    <asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn btn-success btn-sm"
                        OnClick="btnShow_Click" />
                </div>
            </div>
        </div>
    </div>
    <div style="float: right" id="divPagingShow" runat="server" class="noPrint">
        <span class="text-muted">Result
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
    <div id="viewTable">
        <asp:GridView ID="grvTenderDocs" runat="server" AutoGenerateColumns="false" CssClass="table table-striped table-bordered table-hover table-responsive"
            DataKeyNames="DocCategoryId" EmptyDataText="No Record Found!" 
            onrowdatabound="grvTenderDocs_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sl#">
                    <ItemTemplate>
                        <%#Container.DataItemIndex + 1%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="RefNo" HeaderText="Reference" HeaderStyle-Width="25%" />
                <asp:BoundField DataField="FileType" HeaderText="File Type" HeaderStyle-Width="10%" />
                <asp:BoundField DataField="FilesName" HeaderText="File Name" HeaderStyle-Width="10%" />
                <asp:BoundField DataField="Remarks" HeaderText="Remarks" HeaderStyle-Width="15%" />
                <asp:BoundField DataField="UploadFile" HeaderText="Status" HeaderStyle-Width="15%" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:UpdatePanel ID="u2" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lbtnApprove" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    OnClick="lbtnApprove_Click">Approve</asp:LinkButton>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="lbtnApprove" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
         <asp:LinkButton ID="lnkFake" runat="server"></asp:LinkButton>
            <cc1:ModalPopupExtender ID="AddPopUp" runat="server" DropShadow="false" PopupControlID="Panel1"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
             <cc1:ModalPopupExtender ID="MsgPopup" runat="server" DropShadow="false" PopupControlID="Panel2"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
              <cc1:ModalPopupExtender ID="MsgConfPopup" runat="server" DropShadow="false" PopupControlID="Panel3"
                TargetControlID="lnkFake" BackgroundCssClass="modalBackground">
            </cc1:ModalPopupExtender>
        <%--<table class="table table-striped table-bordered table-hover table-responsive">
                <thead>
                  <tr>
                    <th width="50">SL #</th>
                    <th>Tender No.</th>                     
                    <th>Work No</th>
                    <th>Estimated Cost</th>
                    <th>EMD</th>
                    <th>Cost of BOQ </th> 
                    <th>Document Type</th> 
                    <th>File Name</th>                 
                     <th>Download</th>                      
                  </tr>
                </thead>
                <tbody>
                  <tr>
                    <td>1</td>
                    <td>JTDC0251111101</td>
                    <td>0251111101/1</td>
                    <td>23000</td>
                    <td>2300</td>
                    <td>3000</td> 
                    <td>Addendum</td>  
                    <td>Adm1.pdf</td>                                    
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" data-toggle="modal" href="#" title="Request">Download</a> 
                        </td>
                  </tr>
                   <tr>
                    <td>2</td>
                    <td>JTDC0251111102</td>
                    <td>0251111101/2</td>
                    <td>17000</td>
                    <td>3000</td>
                    <td>3050</td>   
                     <td>Corrigendum</td>  
                    <td>Crg1.pdf</td>                                    
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request" data-toggle="modal">Download</a></td>
                  </tr>
                   <tr>
                    <td>3</td>
                    <td>JTDC0251111104</td>
                    <td>0251111101/4</td>
                    <td>23000</td>
                    <td>1500</td>
                    <td>3500</td>   
                    <td>Addendum</td>  
                    <td>Admt6.pdf</td>                                      
                    <td class="noPrint"><a class="btn btn-xs bigger btn-primary" href="#" title="Request">Download</a> </td>
                  </tr>
                </tbody>
              </table>--%>
        <div class="pull-right noPrint" id="divPaging" runat="server">
            <ul class="pagination">
                <uc1:Pagingnation ID="uclPager" runat="server" />
                <asp:HiddenField ID="hdnCurrentIndex" runat="server" Value="Blank Value" />
                <%-- <li class="disabled"><a href="#"><i class="ace-icon fa fa-angle-double-left"></i></a>
                            </li>
                            <li class="active"><a href="#">1</a> </li>
                            <li><a href="#">2</a> </li>
                            <li><a href="#"><i class="ace-icon fa fa-angle-double-right"></i></a></li>--%>
            </ul>
        </div>
    </div>
    <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" Style="display: none"
        Width="850px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton4" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H3">
                    Approve</h4>
            </div>
            <div class="modal-body">
                <div class="addTable">
                    <table>
                        <tr>
                            <td>
                                Remarks
                            </td>
                            <td width="10" align="center">
                                :
                            </td>
                            <td width="300">
                                <asp:HiddenField ID="hdnRow" runat="server" />
                                <asp:TextBox ID="txtRemarks" CssClass="form-control" runat="server" TextMode="MultiLine"></asp:TextBox>
                                <div class="chrtr_lmt">
                                    <small>Maximum Characters
                                        <asp:Label ID="lblRemarks" runat="server" Text="400" class="remaining" ForeColor="#FF0066"></asp:Label></small></div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td width="10" align="center">
                            </td>
                            <td>
                                <asp:Button ID="btnApprove" CssClass="btn btn-success btn-sm" runat="server" Text="Approve" OnClick="btnApprove_Click" />
                                <asp:Button ID="btnDiscard" CssClass="btn btn-danger btn-sm" runat="server" Text="Discard" OnClick="btnDiscard_Click" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="modal-footer">
                <asp:Button ID="Button10" runat="server" Text="Close" class="btn btn-danger btn-sm"
                    OnClientClick="Javascript:window.close();" />
            </div>
        </div>
    </asp:Panel>
     <asp:Panel ID="Panel2" runat="server" CssClass="modalPopup" Style="display: none"
        Width="350px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton5" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H5">
                    Message</h4>
            </div>
            <div class="modal-body">
                <div width="100%" height="70px">
                    <asp:Label ID="lblMessage" runat="server" Font-Size="12px"></asp:Label></div>
                <br />
                <div align="center">
                    <asp:Button ID="btnOk" runat="server" Text="Ok" class="btn btn-xs bigger btn-primary" OnClick="btnOk_Click"/>
                </div>
            </div>
        </div>
    </asp:Panel>
     <asp:Panel ID="Panel3" runat="server" CssClass="modalPopup" Style="display: none"
        Width="350px">
        <div class="modal-content">
            <div class="modal-header">
                <asp:LinkButton ID="LinkButton1" runat="server" class="close" OnClientClick="Javascript:window.close();"><span aria-hidden="true">&times;</span></asp:LinkButton>
                <h4 class="modal-title" id="H1">
                    Message</h4>
            </div>
            <div class="modal-body">
                <div width="100%" height="70px">
                    <asp:Label ID="lblConfMsg" runat="server" Font-Size="12px"></asp:Label></div>
                <br />
                <div align="center">
                    <asp:Button ID="btnConfirm" runat="server" Text="Ok" class="btn btn-xs bigger btn-primary" OnClick="btnConfirm_Click"/>
                     <asp:Button ID="btnConfCancel" runat="server" Text="Cancel" class="btn btn-xs bigger btn-primary" OnClick="btnConfCancel_Click"/>
                </div>
            </div>
        </div>
    </asp:Panel>
    <script type="text/javascript">
        
        $("#mainContent_btnApprove").click(function (e) {
            if (!BlankTextBox('mainContent_txtRemarks', 'Remarks')) {
                $("#mainContent_txtRemarks").focus()
                return false;
            }
            if (!IsSpecialCharacter1stPalce('mainContent_txtRemarks')) {
                return false;
            };
            if (!confirm('Are you sure you want to Save?')) {
                return false;
            }
            else {
                return true;
            }
        });
        $("#mainContent_btnDiscard").click(function (e) {
            if (!confirm('Are you sure you want to Discard?')) {
                return false;
            }
            else {
                return true;
            }
        });
    </script>
</asp:Content>
