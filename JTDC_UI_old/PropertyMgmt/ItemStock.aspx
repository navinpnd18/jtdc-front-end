<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true"
    CodeFile="ItemStock.aspx.cs" Inherits="ItemStock" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
        MasterTitle = "Item Stock Entry"
        $(function () {
            $('#<%=ddItemNames.ClientID%>').chosen({ no_results_text: 'No Items found for ' });
        });


        function pageLoad() {
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });

            $("#mainContent_btnAddmore").click(function (e) {

                if (!ValidateDropdown('mainContent_ddItemCategory', 'Item Category')) {
                    return false;


                };

                if (!ValidateDropdown('mainContent_ddItemNames', 'Item Names')) {
                    return false;


                };


                //                if (!BlankTextBox('mainContent_txtNoOfItems', 'No Of Items')) {
                //                    return false;
                //                };


                if (!BlankTextBox('mainContent_txtPurchaseDate', 'Purchase Date')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtSerialNo', 'Serial No')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtInvoiceNo', 'Invoice No')) {
                    return false;
                };




            });
            $("#mainContent_btnSubmit").click(function (e) {

                var rowscount = $(".gridrow").length;

                if (rowscount == "0" && $('hdnId').val() == "0") {
                    alert("Please Add at least one detail !");
                    $("#mainContent_ancAddMore").focus();
                    return false;
                }

                if ($('#mainContent_ddUser option:selected').index() == "3") {

                    if (!ValidateDropdown('mainContent_ddLocation', 'Location')) {
                        return false;

                    }
                };

                if ($('#mainContent_ddUser option:selected').index() == "3") {

                    if (!ValidateDropdown('mainContent_ddLocation', 'TIC')) {
                        return false;

                    }

                    if (!ValidateDropdown('mainContent_ddHotelName', 'Hotel Name')) {
                        return false;



                    }

                }
                if (!confirm('Are you sure you want to Save?')) {
                    return false;
                }
                else {
                    return true;
                }

            });

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
   
            <div class="searchTable">
                <div class="form-horizontal">
                    <div class="form-group">
                        <asp:Label class="col-md-3 col-sm-4" runat="server" ID="lblSelect">
                        Select Office</asp:Label>
                        <div class="col-md-4 col-sm-6">
                            <asp:DropDownList ID="ddUser" CssClass="form-control" runat="server" AutoPostBack="True"
                                OnSelectedIndexChanged="ddUser_SelectedIndexChanged">
                                <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                <asp:ListItem Value="1">Head office</asp:ListItem>
                                <asp:ListItem Value="2">TIC</asp:ListItem>
                                <asp:ListItem Value="3">Unit</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group" runat="server" id="divLocation">
                        <asp:Label class="col-md-3 col-sm-4" runat="server" ID="lblLocation">
                        Location</asp:Label>
                        <div class="col-md-4 col-sm-6">
                            <asp:DropDownList ID="ddLocation" CssClass="form-control" runat="server" AutoPostBack="True"
                                OnSelectedIndexChanged="ddLocation_SelectedIndexChanged">
                                <asp:ListItem Value="0">-- Select --</asp:ListItem>
                              
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group" runat="server" id="divHotel">
                        <asp:Label class="col-md-3 col-sm-4" runat="server" ID="lblHotelName">
                        Hotel Name</asp:Label>
                        <div class="col-md-4 col-sm-6">
                            <asp:DropDownList ID="ddHotelName" CssClass="form-control" runat="server">
                                <asp:ListItem Value="0">-- Select --</asp:ListItem>
                              
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                </div>
            </div>
            <div class="table-responsive">
                <table class="table table-striped table-bordered table-hover">
                    <thead>
                        <tr>
                            <th>
                                Item Category
                            </th>
                            <th>
                                Item Subcategory
                            </th>
                            <th>
                                Item Name
                            </th>
                            <th style="display: none">
                                No. of Items
                            </th>
                            <th>
                                Purchase Date
                            </th>
                            <th>
                                Serial No.
                            </th>
                            <th>
                                Invoice No.
                            </th>
                            <th width="80" class="noPrint">
                            </th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>
                                <asp:DropDownList ID="ddItemCategory" CssClass="form-control" runat="server" AutoPostBack="True"
                                    Width="150px" OnSelectedIndexChanged="ddItemCategory_SelectedIndexChanged">
                                    <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddItemSubCategory" CssClass="form-control" runat="server" AutoPostBack="True"
                                    OnSelectedIndexChanged="ddItemSubCategory_SelectedIndexChanged" Width="150px">
                                    <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddItemNames" CssClass="form-control" runat="server" Width="150px">
                                    <asp:ListItem Value="0">-- Select --</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td style="display: none">
                                <asp:TextBox ID="txtNoOfItems" CssClass="form-control" runat="server" ></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="txtNoOfItemsE" runat="server" TargetControlID="txtNoOfItems"
                                    FilterType="Numbers">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td width="180px">
                                <div class="input-group">
                                    <asp:TextBox ID="txtPurchaseDate" runat="server" CssClass="form-control date-picker"
                                        data-date-format="dd-M-yyyy"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                </div>
                            </td>
                            <td>
                                <asp:TextBox ID="txtSerialNo" CssClass="form-control" runat="server" MaxLength="9"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="txtSerialNoE" runat="server" TargetControlID="txtSerialNo"
                                    FilterType="Numbers">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td>
                                <asp:TextBox ID="txtInvoiceNo" CssClass="form-control" runat="server" 
                                    MaxLength="30"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="txtInvoiceNoE" runat="server" TargetControlID="txtInvoiceNo"
                                    FilterType="LowercaseLetters,UpperCaseLetters,Numbers,Custom" ValidChars="().">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td class="noPrint">
                                <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                                    onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                    </i></a>
                                <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                    Style="display: none;" OnClick="btnAddmore_Click" />
                                <asp:HiddenField ID="hdnDetailID" runat="server" Value="0" />
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
            <div>
                <asp:GridView ID="gvItemStock" runat="server" class="table table-bordered table-condensed"
                    AutoGenerateColumns="false" OnRowUpdating="gvItemStock_RowUpdating" OnRowDeleting="gvItemStock_RowDeleting"
                   >
                    <RowStyle CssClass="gridrow" />
                    <Columns>
                        <%-- <asp:TemplateField HeaderStyle-CssClass="noPrint" FooterStyle-CssClass="noPrint"
                                ItemStyle-CssClass="noPrint">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAll" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelectSingle" runat="server" class="RowCheck" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ItemCategoryName" HeaderText="Item Category" />
                        <asp:BoundField DataField="ItemSubCategoryName" HeaderText="Item Sub Category" />
                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                        <%-- <asp:BoundField DataField="NoOfItems" HeaderText="No. Of Items" />--%>
                        <asp:BoundField DataField="PurchaseDate" HeaderText="Purchase Date" />
                        <asp:BoundField DataField="SerialNo" HeaderText="Serial No." />
                        <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice No." />
                        <asp:TemplateField HeaderText="Edit">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                    CommandName="Update">
                                    <i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                                    <asp:HiddenField ID="hdnItemStockEntryId" runat="server" Value='<%#Eval("ItemStockEntryId") %>' />
                                    <asp:HiddenField ID="hdnItemSubCategoryId" runat="server" Value='<%#Eval("ItemSubCategoryId") %>' />
                                    <asp:HiddenField ID="hdnItemId" runat="server" Value='<%#Eval("ItemId") %>' />
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                    OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <div class="form-group">
                <div class="col-sm-6 col-md-offset-3 col-sm-offset-4">
                    <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                        OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                        OnClick="btnReset_Click" />
                    <asp:HiddenField ID="hdnId" runat="server" Value="0" />
                </div>
            </div>
       
    
</asp:Content>
