<%@ Page Title="" Language="C#" MasterPageFile="~/DefaultMaster.Master" AutoEventWireup="true" CodeFile="GenerateShopPaymentInvoice.aspx.cs" Inherits="GenerateShopPaymentInvoice" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
<script type="text/javascript" language="javascript">
    MasterTitle = "Generate Invoice";
    printMe = true;
    backMe = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">

        <div id="viewTable">
                 <table border="0" cellspacing="0" cellpadding="2" class="table table-bordered">
                    <tr>
                        <td>
                            <strong>Shopping Complex</strong>
                        </td>
                        <td width="8px">
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblShopComplx" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <strong>Shop No.</strong>
                        </td>
                        <td width="8px">
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblShopNo" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <strong>Shop Owner</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblShopOwner" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <strong>Area (in Square Feet)</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblShopArea" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <strong>Rent (Per 1 Square Feet)</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblRntPerSqrFt" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <strong>Agreement Period</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblAgrmntPrd" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <strong>Frequency of Payments</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblPymntFrqncy" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <strong>Late Payment interest (in %)</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblLatePymntIntrstTyp" runat="server" Text=""></asp:Label>&nbsp;
                            <asp:Label ID="lblLatePymntIntrst" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <strong>Tax (in %)</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblSrvcTax" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <strong>Annual Incrementation (in %)</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblAnualIncrmnt" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td id="Td1" runat="server">
                            <strong>Auto Alert</strong>
                        </td>
                        <td>
                            :
                        </td>
                        <td>
                            &nbsp;<asp:Label ID="lblAutoAlrt" runat="server" Text=""></asp:Label>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td id="DaysAlrtMsg" runat="server">
                            <strong>Before how many days ?</strong>
                        </td>
                        <td id="MsgColon" runat="server">
                            :
                        </td>
                        <td id="tdDaysAlrt" runat="server">
                            &nbsp;<asp:Label ID="lblAlrtBfrDys" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                </table>
                    <h5 class="margint-15"><asp:Label ID="lblheading" runat="server" Text=""></asp:Label></h5>
               <div class="table-responsive">
                   <asp:GridView ID="grdInvoiceDtls" runat="server" AutoGenerateColumns="False" ShowFooter="true" CellPadding="0" ItemStyle-VerticalAlign="Top" class="table table-bordered table-responsive" HeaderStyle-CssClass="GVHeader" onrowcreated="grdInvoiceDtls_RowCreated" onrowdatabound="grdInvoiceDtls_RowDataBound"> 
                <Columns>
                    <asp:BoundField HeaderText="SL #" ItemStyle-Width="5%">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Due Date" NullDisplayText="-" DataField="DueDate">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Due Amount(in Rs.)" NullDisplayText="-" DataField="DueAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Int. calculated in month
                            <br />
                            <br />
                            (B)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblMonthDiff" runat="server" Text='<%#Eval("DueMonthDiff") %>' style="text-align:right"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" BackColor="#EBEBEB" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Int. @ per month" NullDisplayText="-" DataField="InterestAmount">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" BackColor="#EBEBEB" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Total Amount with Interest
                            <br />
                            <br />
                            (D=A+C)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblAmtWithInt" runat="server" Text='<%#Eval("AmountWithInterest","{0:0.00}") %>'></asp:Label> 
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" BackColor="#EBEBEB" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Tax @ (in %)
                            <br />
                            <br />
                            (E)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblSrvcTax" runat="server" Text='<%#Eval("ServiceTax") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" BackColor="#EBEBEB" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            Tax Amount
                            <br />
                            <br />
                            (F=D*E/100)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblSrvcTaxAmt" runat="server" Text='<%#Eval("ServiceTaxAmount","{0:0.00}") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" BackColor="#EBEBEB" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                           Maintainance Charges(Including Tax)
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblMaintainanceChargesWithTax"  runat="server" Text='<%#Eval("MaintainanceCharges","{0:0.00}") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle VerticalAlign="Middle" HorizontalAlign="Center" />
                        <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
                    </asp:TemplateField>
                     <asp:TemplateField>
                        <HeaderTemplate>
                           Corporation Tax 
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblorporationTax"  runat="server" Text='<%#Eval("CorporationTaxCharges","{0:0.00}") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle VerticalAlign="Middle" HorizontalAlign="Center" />
                        <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Amount To be paid Till Date (in Rs.) <br> (F=(C+E))"
                        NullDisplayText="-" DataField="TotalAmountWithTax">
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" />
                    </asp:BoundField>
                </Columns>
                <EmptyDataTemplate>
                    <div style="height: 20px; padding: 5px; font-weight: bold; font-size: medium; color: silver">
                        No Records Found.
                    </div>
                </EmptyDataTemplate>
                <HeaderStyle Font-Bold="True" />
                <PagerStyle CssClass="paging" />
            </asp:GridView> 
        </div>        </div>
    
</asp:Content>
