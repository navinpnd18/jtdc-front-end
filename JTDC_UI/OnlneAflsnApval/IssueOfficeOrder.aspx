<%--#region Page Info
//**********************************************************************************************
// File Name             :  IssueOfficeOrder.aspx
// Description           :  This page is used to Issue Office Order Against Agency Requested Form 
// Created by            :  Subhashree Chinaray
// Created on            :  3/12/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_AFF_MANAGE_Agency_Registration
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="OnlneAflsnApval_IssueOfficeOrder" CodeFile="IssueOfficeOrder.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Issue Office Order";
        indicate = true;
    </script>
    <style type="text/css">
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
        .print-container
        {
            border: 3px solid #000;
            padding: 19px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <h4 class="margint-35">
                Officer Detail</h4>
            <div class="table-responsive" style="width: 60%">
                <table class="table table-striped table-bordered table-hover">
                    <thead>
                        <tr>
                            <th width="400px">
                                Officer name<span style="color: #FF0000">*</span>
                            </th>
                            <th width="400px">
                                Designation<span style="color: #FF0000">*</span>
                            </th>
                            <th width="400px">
                            </th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtOffName" runat="server" class="form-control" MaxLength="100"
                                    TabIndex="1"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" TargetControlID="txtOffName"
                                    FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                    ValidChars=".,@()_- ">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtdesig" CssClass="form-control" runat="server" TabIndex="2" MaxLength="50"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtdesig"
                                    FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                    ValidChars=".,@()_- ">
                                </cc1:FilteredTextBoxExtender>
                                <asp:HiddenField ID="hdnIssueOffId" runat="server" Value="0" />
                                <asp:HiddenField ID="hdnAgencyId" runat="server" Value="0" />
                            </td>
                            <td colspan="11" align="right">
                                <%--  <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="accAddMoreVehicle"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddMoreVehicle').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                <asp:Button ID="btnAddMoreVehicle" CssClass="btn btn-xs bigger btn-primary" OnClick="btnAddMoreVehicle_Click"
                                    runat="server" Text="Add" TabIndex="3" />&nbsp;&nbsp;&nbsp;<asp:Button ID="btnVehicleAMcncle"
                                        CssClass="btn btn-xs bigger btn-danger" runat="server" Text="Cancel" TabIndex="4"
                                        OnClientClick="return confirm('Are you sure you want to Cancel?')" OnClick="btnVehicleAMcncle_Click1" />
                            </td>
                        </tr>
                    </tbody>
                </table>
                <asp:GridView ID="grdVehicle" runat="server" class="table table-bordered table-condensed"
                    AutoGenerateColumns="false" OnRowUpdating="grdVehicle_RowUpdating" OnRowDeleting="grdVehicle_RowDeleting"
                    DataKeyNames="intOffId">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="vchOfficerName" HeaderText="Officer Name" />
                        <asp:BoundField DataField="vchDesig" HeaderText="Designation" />
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server" TabIndex="5"
                                    CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server" TabIndex="6"
                                    OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                TabIndex="7" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                TabIndex="8" OnClick="btnReset_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="UpdatePanel1"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">

        function pageLoad() {
            $("#mainContent_btnAddMoreVehicle").click(function (e) {
                if (!BlankTextBox('mainContent_txtOffName', 'Officer name')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtOffName')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtdesig', 'Designation')) {
                    return false;
                };
                if (!IsSpecialCharacter1stPalce('mainContent_txtdesig')) {
                    return false;
                };
                return ConfirmAction('<%=btnAddMoreVehicle.ClientID%>')
            });
            $("#mainContent_btnVehicleAMcncle").click(function (e) {


                $("#mainContent_txtOffName").val("");
                $("#mainContent_txtdesig").val("");


            });
            $("#mainContent_btnSubmit").click(function (e) {
                if ($('#mainContent_grdVehicle').length == 0) {

                    alert('Please add Officer Detail !');
                    $('#mainContent_txtOffName').focus();
                    return false;
                }
                return ConfirmAction('<%=btnSubmit.ClientID%>')
            });
            $("#mainContent_btnReset").click(function (e) {
                return ConfirmAction('<%=btnReset.ClientID%>')

              });
        }
    </script>
</asp:Content>
