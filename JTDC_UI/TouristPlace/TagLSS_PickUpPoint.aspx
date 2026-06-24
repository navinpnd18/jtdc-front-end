<%--#region Page Info
//**********************************************************************************************
// File Name             : TagLSS_PickUpPoint.aspx
// Description           : This page is for Tag pickUp Point with Local Site Seeing
// Created by            : Subhashree Chinaray
// Created on            : 01/12/2017
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TOUR_LSS_PICKUPPOINT
// **********************************************************************************************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_TagLSS_PickUpPoint, App_Web_taglss_pickuppoint.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
 <script type="text/javascript">
     printMe = true;
     MasterTitle = "Tag PickUp Point" 
    </script>
    <style type="text/css">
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">

    <asp:UpdatePanel ID="udpTagPick" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <label class="col-lg-2 col-sm-2">
                            Local Sightseeing</label>
                        <div class="col-md-6 col-sm-6">
                            <asp:DropDownList ID="ddlPkgNm" runat="server" CssClass="form-control" TabIndex="5"
                                OnSelectedIndexChanged="ddlTour_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>
            <div class="clearfix">
            </div>
            <div id="viewTable" class="table-responsive">
                <asp:GridView ID="grdTag" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    DataKeyNames="intPickUpId" HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdTag_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                            ItemStyle-CssClass="noPrint">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkSelectAll" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                <asp:HiddenField ID="hdnTagID" runat="server" Value='<%# Eval("intPickupTagId") %>' />
                                <asp:HiddenField ID="hdnFacilityID" runat="server" Value='<%# Eval("intPickUpId") %>' />
                                <asp:HiddenField ID="hdnStatus" runat="server" Value='<%# Eval("Status") %>' />
                            </ItemTemplate>
                            <HeaderStyle Width="35px" />
                            <ItemStyle Width="35px" />
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="Sl #">
                            <HeaderStyle Width="55px" />
                            <ItemStyle Width="55px" />
                        </asp:BoundField>
                        <asp:BoundField HeaderText="Pickup Point" DataField="vchPickUpPtNm"></asp:BoundField>
                         <asp:BoundField HeaderText="Pickup Time" DataField="vchPickUpTime"></asp:BoundField>
                    </Columns>
                    <EmptyDataTemplate>
                        <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                            No Records Found.
                        </div>
                    </EmptyDataTemplate>
                    <HeaderStyle Font-Bold="True" />
                </asp:GridView>
            </div>
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-success btn-sm"
                Visible="false" OnClick="btnSubmit_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="UpdateProgress1" DynamicLayout="true" AssociatedUpdatePanelID="udpTagPick"
        runat="server">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Label ID="lblWait" runat="server" Text=" Please wait... " />
                <asp:Image ID="imgWait" runat="server" ImageAlign="Middle" ImageUrl="~/img/waiting.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript" language="javascript">

        Sys.Application.add_load(function () {
            var totChk = $('.RowCheck input[type="checkbox"]').length;
            $("#mainContent_grdTag_chkSelectAll").change(function () {
                if ($(this).is(':checked')) {
                    $('.RowCheck input[type="checkbox"]').prop('checked', true);
                } else {
                    $('.RowCheck input[type="checkbox"]').prop('checked', false);
                }

            });
            $('.RowCheck input[type="checkbox"]').change(function () {
                debugger;
                var totChecked;
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == totChk) {
                    $('[id$=chkSelectAll]').prop('checked', true);
                } else {
                    $('[id$=chkSelectAll]').prop('checked', false);
                }
            });
            $("#mainContent_btnSubmit").click(function (e) {
                if (!ValidateDropdown('mainContent_ddlPkgNm', 'Local Sightseeing')) {
                    return false;
                };
                totChecked = $('.RowCheck input[type="checkbox"]:checked').length;
                if (totChecked == 0) {
                    alert('Select Record(s) Want To Submit');
                    e.preventDefault();
                    return;
                }
                if (!confirm('Are you sure you want to Submit?')) {
                    return false;
                }
                else {
                    return true;
                }
            });
        });
    </script>
</asp:Content>

