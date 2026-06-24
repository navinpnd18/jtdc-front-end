
<%--#region Page Info
//**********************************************************************************************
// File Name             : TagDriver.aspx.aspx
// Description           : This page used to tag driver
// Created by            : Subhashree Chinaray
// Created on            :  04/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_TM_VehicleBooking
// **********************************************************************************************'*****************
#endregion--%>
<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TransportManagement_TagDriver" CodeFile="TagDriver.aspx.cs" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
<script type="text/javascript">
    MasterTitle = "Tagging Driver";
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
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" Runat="Server">

      
			<div id="viewTable" class="table-responsive">
                     <asp:GridView ID="grdTransport" runat="server" AutoGenerateColumns="False" CellPadding="0"
                                ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                                DataKeyNames="intDriverId" HeaderStyle-CssClass="GVHeader" 
                         onrowdatabound="grdTransport_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-CssClass="noPrint" 
                                        FooterStyle-CssClass="noPrint" ItemStyle-CssClass="noPrint">
                                        <ItemTemplate>
                                            
                                           <asp:RadioButton ID="rdItem" runat="server" GroupName="Items" OnClick="javascript:SelectSingleRadiobutton(this.id)" />
                                            <asp:HiddenField ID="hdnDriverId" runat="server" Value='<%#Eval("intDriverId") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle Width="35px" />
                                    <ItemStyle Width="35px"  />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sl#">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Driver Name" DataField="vchDriverName"></asp:BoundField>
                                    <asp:BoundField HeaderText="Mobile No" DataField="vchMob"></asp:BoundField>
                                    <asp:BoundField HeaderText="Vehicle No" DataField="vchVehicleNo"></asp:BoundField>
                                   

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
    <asp:HiddenField ID="hddnintDriverId" runat="server" Value="0" />
     <asp:HiddenField ID="hddnDriverMobileNo" runat="server" Value="0" />
      <asp:HiddenField ID="hddnVehicleNo" runat="server" Value="0" />
      <asp:HiddenField ID="hddnVisitorMob" runat="server" Value="0" />
         <asp:HiddenField ID="hddnPickUpdate" runat="server" Value="0" />
         <asp:HiddenField ID="hddnPickUptime" runat="server" Value="0" />
			<asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Tag"
                     OnClick="btnSubmit_Click"/>

                     <script type="text/javascript" language="javascript">
                        
                         $("#mainContent_btnSubmit").click(function (e) {
                             var count = $('table[id*="grdTransport"] input[type="radio"]:checked').length;
                             if (count == 0) {
                                 alert('Select one Record To Tag');
                                 e.preventDefault();
                                 return;
                             }
                             if (!confirm('Are you sure you want to Tag?')) {
                                 return false;
                             }
                             else {
                                 return true;
                             }
                         });
                         function SelectSingleRadiobutton(rdBtnID) {
                             //process the radio button Being checked.
                             var rduser = $(document.getElementById(rdBtnID));
                             rduser.closest('TR').addClass('SelectedRowStyle');
                             rduser.checked = true;
                             // process all other radio buttons (excluding the the radio button Being checked).
                             var list = rduser.closest('table').find("INPUT[type='radio']").not(rduser);
                             list.attr('checked', false);
                             list.closest('TR').removeClass('SelectedRowStyle');
                         }
       </script>
</asp:Content>

