<%--#region Page Info
//**********************************************************************************************
// File Name             :  BookTourPackage.aspx.cs
// Description           :  This page Book Tour Package
// Created by            :  Subhashree Chinaray
// Created on            :  28/02/2016
// Modification History  :
//                           <CR no.>                      <Date>             <Modified by>                    <Modification Summary>' 
//Function Name          : 
// Procedures Used       :  USP_JTDC_Tour_TourPackage
// **********************************************************************************************'*****************
#endregion--%>

<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_EditLocalSiteSeeing, App_Web_editlocalsiteseeing.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Book Local Sight seeing";
        backMe = true;   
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
        .date-picker
        {}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <%-- <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">--%>
            <h4 class="heading-text">
                Primary Guest Details</h4>
            <div class="addTable">
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Guest Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtVisitorNm" CssClass="form-control" MaxLength="50" runat="server"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtVisitorNm"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                            ValidChars=" .">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                        Mobile</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtMobile" CssClass="form-control" MaxLength="12" runat="server"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMobile"
                            FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="-">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Email-Id</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server" MaxLength="50"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtEmail"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars="@_.">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                        Address</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                            MaxLength="500"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtAddress"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                            FilterMode="ValidChars" ValidChars=" @#()$^&*.-/,">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                        <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="ddlIdentity">
                        Identity Type</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlIdentityType" runat="server" CssClass="form-control" AutoPostBack="True">
                        </asp:DropDownList>
                        <span class="requireed">*</span>
                    </div>
                    <label class="col-sm-2 col-sm-offset-1" for="txtIdentity">
                        Identity No</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtIdentity" runat="server" Text="" autocomplete="off" CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" Enabled="True"
                            FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtIdentity"
                            ValidChars=" ">
                        </cc1:FilteredTextBoxExtender>
                        <span class="requireed">*</span>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
            </div>
            <h4 class="heading-text">
                <asp:CheckBox ID="chkGST" runat="server" onchange="valueChanged()" />
                Add GST Number for this booking (optional)</h4>
            <div class="addTable" id="divGst" runat="server">
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Name</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtReceiverName" runat="server" autocomplete="off" Text="" MaxLength="150"
                            CssClass="form-control"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtReceiverName"
                            FilterType="Custom, UppercaseLetters, LowercaseLetters " Enabled="True" FilterMode="ValidChars"
                            ValidChars=" .-/,">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                        Address</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtReceAddress" CssClass="form-control" runat="server" TextMode="MultiLine"
                            Rows="3" MaxLength="500"></asp:TextBox>
                        <div class="chrtr_lmt">
                            <span id="SpanRecv" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                        <asp:HiddenField ID="hdnRecv" runat="server" />
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        State</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" AutoPostBack="True"
                            OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                            <%--OnSelectedIndexChanged="ddlState_SelectedIndexChanged"--%>
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                        State Code</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtReceivStateCode" runat="server" Enabled="false" MaxLength="6"
                            CssClass="form-control"></asp:TextBox>
                        <%--<asp:Label ID="lblAddress" runat="server" Text=" " CssClass="mrgn-top-4"></asp:Label>--%>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        GSTIN</label>
                    <div class="col-sm-3">
                        <span class="colon">:</span>
                        <asp:TextBox ID="txtGSTIN" runat="server" CssClass="form-control" MaxLength="15"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                            FilterType="UppercaseLetters,Numbers,LowercaseLetters" TargetControlID="txtGSTIN"
                            ValidChars="">
                        </cc1:FilteredTextBoxExtender>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
            </div>
            <%-- </div>--%>
            <%-- <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">--%>
            <h4 class="heading-text">
                Booking Details
            </h4>
            <div class="addTable">
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Package Name</label>
                    <div class="col-sm-10">
                        <span class="colon">:</span>
                        <asp:Label ID="lblPkgNm" runat="server" Text="Label"></asp:Label>
                        <%--<asp:DropDownList ID="ddlPackage" CssClass="form-control" runat="server" OnSelectedIndexChanged="ddlPackage_SelectedIndexChanged"
                                                AutoPostBack="True">
                                            </asp:DropDownList>--%>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Valid From</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblvalidFrm" runat="server" Text="Label"></asp:Label>
                    </div>
                    <label class="col-sm-2" for="txtEmailId">
                        Valid To</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblvalidTo" runat="server" Text="Label"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Departure Time</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lbldeptime" runat="server" Text="Label"></asp:Label>
                    </div>
                    <label class="col-sm-2" for="txtEmailId">
                        Arrival Time</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblaritime" runat="server" Text="Label"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Fooding Charge(per head)</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblFoodPrice" runat="server" Text=""></asp:Label>
                    </div>
                    <label class="col-sm-2">
                        Recreation Charge(per head)</label>
                    <div class="col-sm-4">
                        <span class="colon">:</span>
                        <asp:Label ID="lblRecreationPrice" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Package Iteration</label>
                    <div class="col-sm-10">
                        <span class="colon">:</span>
                        <asp:Label ID="lblpkgIter" runat="server" Text="Label"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2" for="txtEmailId">
                        Snippet</label>
                    <div class="col-sm-10">
                        <span class="colon">:</span>
                        <asp:Label ID="lblsnpt" runat="server" Text="Label"></asp:Label>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="form-group">
                    <label class="col-sm-2">
                        Booking Date</label>
                    <div class="col-sm-3">
                     <span class="colon">:</span>
                        <div class="input-group">
                           
                            <asp:TextBox ID="txtBookingdt" runat="server" CssClass="form-control date-picker"
                                data-date-format="dd-M-yyyy" AutoPostBack="True" 
                                OnTextChanged="txtBookingdt_TextChanged" Style="cursor: pointer;"></asp:TextBox>
                            <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                            </span>
                        </div>
                        <span class="requireed">*</span>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
            </div>
            <h4 class="heading-text">
                Vehicle Details
            </h4>
            <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover white-bg"
                AutoGenerateColumns="false" DataKeyNames="PriceId">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CatS" HeaderText="Vehicle Name" />
                    <asp:BoundField DataField="dcmPrice" HeaderText="Price" />
                    <asp:BoundField DataField="intNoofAdlt" HeaderText="Total Seat No" />
                    <asp:BoundField DataField="intNoofChlid" HeaderText="Back Seat No" />
                    <asp:BoundField DataField="vchChqueDDNo" HeaderText="Bus Name" />
                </Columns>
            </asp:GridView>
            <h4 class="heading-text">
                Price Detail</h4>
            <table class="table table-striped table-bordered table-hover">
                <thead>
                    <tr>
                        <th id="thvehicle" runat="server">
                            Vehicle<span style="color: #FF0000">*</span>
                        </th>
                        <th id="thseat" runat="server">
                            <asp:Label ID="lblthSeat" runat="server" Text="Total Seat"></asp:Label>
                        </th>
                        <th id="thAvailble" runat="server" visible="False">
                            Bus Seat
                        </th>
                        <th width="200">
                            Adult (+9)<span style="color: #FF0000">*</span>
                        </th>
                        <th>
                            Child (0-9)
                        </th>
                        <th width="15%">
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td id="tdvehicle" runat="server">
                            <asp:DropDownList ID="ddlprice" CssClass="form-control" AutoPostBack="true" runat="server"
                                OnSelectedIndexChanged="ddlprice_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:HiddenField ID="hdnPricee" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnCatId" Value="0" runat="server" />
                        </td>
                        <td style="margin-left: 80px" id="tdseat" runat="server">
                            <asp:TextBox ID="txtSeat" CssClass="form-control" MaxLength="2" runat="server"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtSeat"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </td>
                        <td id="tdAvail" runat="server" visible="False">
                            <asp:DropDownList ID="ddlAvailableSt" runat="server" class="form-control">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:TextBox ID="txtadult" CssClass="form-control" runat="server" MaxLength="2"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtadult"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </td>
                        <td>
                            <asp:TextBox ID="txtchild" CssClass="form-control" runat="server" MaxLength="2"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" TargetControlID="txtchild"
                                FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </td>
                        <td align="right">
                            <asp:Button ID="btnAdd" CssClass="btn btn-xs bigger btn-primary" runat="server" Text="Add"
                                OnClick="btnAdd_Click" />
                            &nbsp;&nbsp;&nbsp;<asp:Button ID="btnAccomoAddmoreCncle" CssClass="btn btn-xs bigger btn-danger"
                                runat="server" Text="Cancel" OnClick="btnAccomoAddmoreCncle_Click" />
                        </td>
                    </tr>
                </tbody>
                <asp:HiddenField ID="hdnSeatsBooked" runat="server" Value="" />
            </table>
            <h6 id="hSeat" runat="server" visible="false">
                Select Seat</h6>
            <div style="width: 100%" class="addTable table-responsive" id="DivSeat" visible="false"
                runat="server">
                <asp:CheckBoxList ID="chkBus" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow"
                    TabIndex="19">
                </asp:CheckBoxList>
            </div>
            <br />
            <%--<div style="width: 50%">
                                        <asp:CheckBoxList ID="chkBus" Visible="false" runat="server" RepeatDirection="Horizontal">
                                        </asp:CheckBoxList>
                                    </div>--%>
            <asp:GridView ID="grdPrice" runat="server" class="table table-bordered table-condensed"
                AutoGenerateColumns="false" OnRowUpdating="grdPrice_RowUpdating" OnRowDeleting="grdPrice_RowDeleting"
                DataKeyNames="intTourPackageId">
                <Columns>
                    <asp:TemplateField HeaderText="Sl#">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="vchCategory" HeaderText="Vehicle" />
                    <asp:BoundField DataField="intSeatNo" HeaderText="Total Seat" />
                    <asp:TemplateField HeaderText="Bus Seat No(s)">
                        <ItemTemplate>
                            <asp:Label ID="lblSeatNO" runat="server" Text='<%#Eval("intNoOfNight") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="intAdult" HeaderText="Adult" />
                    <asp:BoundField DataField="intChild" HeaderText="Child" />
                    <asp:TemplateField HeaderText="Edit">
                        <ItemTemplate>
                            <asp:LinkButton ID="imgBtnUpdate" CssClass="btn btn-xs bigger btn-primary" runat="server"
                                CommandName="Update"><i class="ace-icon fa fa-pencil-square-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delete">
                        <ItemTemplate>
                            <asp:LinkButton ID="imgbtnDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                            </asp:LinkButton>
                            <asp:HiddenField ID="hdnCatid" runat="server" Value='<%#Eval("intCategory") %>' />
                             <asp:HiddenField ID="hdnPriceId" runat="server" Value='<%#Eval("intpriceid") %>' />
                            <asp:HiddenField ID="hdnVehclePrc" runat="server" Value='<%#Eval("decvehiclePrc") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <h4 class="heading-text">
                Check Availability</h4>
            <div class="form-group">
                <label class="col-sm-2" for="ddlPickUp">
                    Select PickUp Point</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlPickUp" CssClass="form-control" runat="server">
                        <asp:ListItem>--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <div class="col-sm-3" style="color: #FF0000;" id="divtagPick" runat="server">
                    Tag PickUp point with local Sightseeing</div>
                <div class="clearfix">
                </div>
            </div>
            <div class="form-group">
                <div class="col-sm-4">
                    <asp:Button ID="btnChkavl" runat="server" CssClass="btn btn-success btn-sm" Text="Check Available"
                        OnClick="btnChkavl_Click" />
                    <asp:Button ID="btnCalPrice" Visible="false" CssClass="btn btn-success btn-sm" runat="server"
                        Text="Calculate Package Price" OnClick="btnCalPrice_Click" />
                </div>
                <div class="clearfix">
                </div>
            </div>
            <div class="well well-sm custom_color" id="divCkhavl" runat="server" visible="false">
                <asp:Label ID="lblchk" runat="server" Text=""></asp:Label>
            </div>
            <%--  </div>--%>
            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding" id="divPay" runat="server">
                <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                    ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                    HeaderStyle-CssClass="GVHeader" OnRowDataBound="grdPaymentDetails_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                Payment Detail
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblTaxType" runat="server" Text='<%# Eval("vchInvoiceNo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblTaxAmount" runat="server" Text='<%# Eval("numbaseAmt") %>'></asp:Label>
                            </ItemTemplate>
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
            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 no-padding">
                <h3 class="heading-text">
                    Passenger Details
                </h3>
                <div class="col-sm-12 col-xs-12 no-padding">
                    <table class="table table-bordered table-responsive">
                        <thead>
                            <tr>
                                <th width="145px">
                                    Title <span style="color: #FF0000">*</span>
                                </th>
                                <th>
                                    Name <span style="color: #FF0000">*</span>
                                </th>
                                <th width="75px">
                                    Age <span style="color: #FF0000">*</span>
                                </th>
                                <%--<th>
                               Seat No
                            </th>--%>
                                <th width="75px">
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlTitle" runat="server" CssClass="form-control">
                                        <asp:ListItem Value="0">--Select Title--</asp:ListItem>
                                        <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                        <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                        <asp:ListItem Value="Miss">Miss</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtName" CssClass="form-control" runat="server" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtName"
                                        FilterType="Custom, UppercaseLetters, LowercaseLetters" Enabled="True" FilterMode="ValidChars"
                                        ValidChars=" .">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtAge" CssClass="form-control" Width="50px" runat="server" MaxLength="3"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtAge"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td align="right">
                                    <a class="btn btn-xs btn-primary" href="#" title="Add More" id="ancAddMore" runat="server"
                                        onclick="document.getElementById('mainContent_btnAddmore').click();"><i class="glyphicon glyphicon-plus">
                                        </i></a>
                                    <asp:Button ID="btnAddmore" CssClass="btn btn-primary btn-sm" runat="server" Text="Add More"
                                        Style="display: none;" OnClick="btnAddmore_Click" />
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <asp:GridView ID="grvTarif" runat="server" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader" AutoGenerateColumns="false" Visible="true" DataKeyNames="intBookingId"
                        OnRowUpdating="grvTarif_RowUpdating" OnRowDeleting="grvTarif_RowDeleting">
                        <Columns>
                            <asp:TemplateField HeaderText="Sl#" HeaderStyle-Width="45px">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Title" HeaderStyle-Width="10%" DataField="Title" />
                            <asp:BoundField HeaderText="Name" HeaderStyle-Width="50%" DataField="Name" />
                            <asp:BoundField HeaderText="Age" HeaderStyle-Width="10%" DataField="Age" />
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnPssDelete" CssClass="btn btn-xs bigger btn-danger" runat="server"
                                        OnClientClick="return confirm('Are you sure you want to delete ?')" CommandName="Delete"><i class="ace-icon fa fa-trash-o icon-only bigger-110"></i>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <div class="form-horizontal">
                    <div class="form-group" id="trMdPay" visible="false" runat="server">
                        <label class=" col-sm-2" for="txtEmailId">
                            Mode of Payment</label>
                        <div class="col-lg-3 col-sm-5">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rdbModPymnt" runat="server" RepeatDirection="Horizontal"
                                AutoPostBack="true" OnSelectedIndexChanged="rdbModPymnt_SelectedIndexChanged">
                                <asp:ListItem Value="1" Text="Cash" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Cheque"></asp:ListItem>
                                <asp:ListItem Value="3" Text="DD"></asp:ListItem>
                                <asp:ListItem Value="4" Text="Card Swipe"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="form-group" runat="server" id="trIssueDt">
                        <label class=" col-sm-2" for="ddlAgentName">
                            Issue Date</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtIssueDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group" id="trChqDDNo" runat="server">
                        <label class="col-sm-2" for="ddlAgentName">
                            Cheque/DD No.</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtChqDDNo" runat="server" CssClass="form-control" MaxLength="6"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                FilterMode="ValidChars" FilterType="Custom, Numbers">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group" id="trRef" runat="server">
                        <label class="col-sm-2" for="ddlAgentName">
                            Reference No.</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control" 
                                MaxLength="15"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" TargetControlID="txtRefNo"
                                FilterMode="ValidChars" FilterType="Custom, Numbers,UppercaseLetters,LowercaseLetters">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group" id="trPaydt" visible="false" runat="server">
                        <label class=" col-sm-2">
                            Payment Date
                        </label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtPymntDate" runat="server" CssClass="form-control date-picker"
                                    data-date-format="dd-M-yyyy" AutoPostBack="true" OnTextChanged="txtPymntDate_TextChanged"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Make Payment"
                            OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnCancel" CssClass="btn btn-danger btn-sm" runat="server" Text="Cancel"
                            OnClick="btnCancel_Click" />
                        <asp:HiddenField ID="HiddenField1" runat="server" Value="0" />
                        <asp:HiddenField ID="HiddenField2" runat="server" Value="0" />
                    </div>
                </div>
            </div>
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
    <asp:HiddenField ID="hddnvchBookingTypeId" runat="server" />
    <asp:HiddenField ID="hddnintUserType" runat="server" />
    <asp:HiddenField ID="hddnUserId" runat="server" />
    <asp:HiddenField ID="hddnlocalPkgId" runat="server" />
    <asp:HiddenField ID="hddnintLevelDetailId" runat="server" Value="0" />
    <asp:HiddenField ID="hdnValidFrm" runat="server" Value="0" />
    <asp:HiddenField ID="hdnValidTo" runat="server" Value="0" />
    <asp:HiddenField ID="hdnPrice" runat="server" Value="0.00" />
    <asp:HiddenField ID="hdnAcc1" runat="server" Value="0" />
    <asp:HiddenField ID="hdnBookingId" runat="server" Value="0" />
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('LocalSite Seeing', 'glOther', 'LocalSite Seeing', '', '');     
          });
        function valueChanged() {
            if ($('#mainContent_chkGST').is(":checked")) {
                $("#mainContent_divGst").show();
            }
            else {
                $("#mainContent_divGst").hide();
                $('#mainContent_txtReceiverName').val("");
                $('#mainContent_txtReceAddress').val("");
                $("#mainContent_ddlState").prop('selectedIndex', 0);
                $('#mainContent_txtReceivStateCode').val("");
                $('#mainContent_txtGSTIN').val("");
            }
        }

        Sys.Application.add_load(function () {
            $("#mainContent_txtAddress").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');
            });
            chkMaxLength(document.getElementById('mainContent_txtAddress'), 500, 'Span2');
            if ($('#mainContent_chkGST').is(":checked")) {
               
                $("#mainContent_divGst").show();
            }
            else {
                $("#mainContent_divGst").hide();
                $('#mainContent_txtReceiverName').val("");
                $('#mainContent_txtReceAddress').val("");
                $("#mainContent_ddlState").prop('selectedIndex', 0);
                $('#mainContent_txtReceivStateCode').val("");
                $('#mainContent_txtGSTIN').val("");
            }
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            $("#mainContent_txtReceAddress").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'SpanRecv');
            });
            chkMaxLength(document.getElementById('mainContent_txtReceAddress'), 500, 'SpanRecv');
            function ValidateBus() {
                var oItems;

                oItems = document.getElementById("mainContent_txtVisitorNm_chkBus");
                var chkList = oItems.getElementsByTagName("input");
                chkFlag = 0;

                for (var i = 0; i < chkList.length; i++) {
                    if (chkList[i].checked) {
                        chkFlag = 1;

                    }
                }

                if (chkFlag == 0) {
                    alert("Please select seat !")
                    return false;
                }
                else {
                    return true;
                }

            }
            $("#mainContent_btnAdd").click(function (e) {
                if ($("#mainContent_ddlprice").length != 0) {

                }
                if (!ValidateDropdown('mainContent_ddlprice', 'Vehicle')) {
                    return false;
                };
                if ($("#mainContent_hdnCatId").val() == '38') {
                    if (!ValidateDropdown('mainContent_ddlAvailableSt', 'Bus Seat')) {
                        return false;
                    };

                }
                if (!BlankTextBox('mainContent_txtadult', 'Adult')) {
                    return false;
                };

            });
            $("#mainContent_btnAccomoAddmoreCncle").click(function (e) {
                if ($("#mainContent_ddlprice").length != 0) {
                    $("#mainContent_ddlprice").prop("selectedIndex", 0);
                }
                if ($("#mainContent_txtSeat").length != 0) {
                    $("#mainContent_txtSeat").val("");
                }
                $("#mainContent_txtadult").val("");
                $("#mainContent_txtchild").val("");



            });

            $("#mainContent_btnChkavl").click(function (e) {

                if (!BlankTextBox('mainContent_txtVisitorNm', 'Guest Name')) {
                    return false;
                };

                if (!MinimumLengthValidation('mainContent_txtVisitorNm', 5)) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtVisitorNm')) {
                    return false;
                };
                if (!BlankTextBox('txtMobile', 'mainContent_txtMobile')) {
                    return false;
                };

                if (!MinimumLengthValidation('mainContent_txtMobile', 10)) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtMobile')) {
                    return false;
                };


                if (!BlankTextBox('mainContent_txtEmail', 'Email-Id')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtEmail')) {
                    return false;
                };
                var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
                var res = $("#mainContent_txtEmail").val();
                if ($.trim(res).length != 0) {
                    if (!emailReg.test(res)) {
                        $('#mainContent_txtEmail').focus();
                        alert('Enter a valid email address.');
                        return false;
                    }

                }

                if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                    return false;
                };

                if (!ValidateDropdown('mainContent_ddlIdentityType', 'Identity Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtIdentity', 'Identity No.')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtIdentity')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtBookingdt', 'Booking Date')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtBookingdt', 'Booking Date')) {
                    return false;
                };

                if ($('#mainContent_grdPrice').length == 0) {

                    alert('Please add Price Detail !');

                    $('#mainContent_btnAdd').focus();
                    return false;
                }

                if (!ValidateDropdown('mainContent_ddlPickUp', 'PickUp Point')) {
                    return false;
                };

                //            if (!BlankTextBox('mainContent_txtnoofchild', 'No of Child')) {
                //                return false;
                //            };

            });

            $("#mainContent_btnSubmit").click(function (e) {

                if (!BlankTextBox('mainContent_txtVisitorNm', 'Guest Name')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtVisitorNm', 5)) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtVisitorNm')) {
                    return false;
                };


                if (!BlankTextBox('mainContent_txtMobile', 'Mobile')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtMobile', 10)) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtMobile')) {
                    return false;
                };


                if (!BlankTextBox('mainContent_txtEmail', 'Email-Id')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtEmail')) {
                    return false;
                };
                var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
                var res = $("#mainContent_txtEmail").val();
                if ($.trim(res).length != 0) {
                    if (!emailReg.test(res)) {
                        $('#mainContent_txtEmail').focus();
                        alert('Enter a valid email address.');
                        return false;
                    }

                }

                if (!BlankTextBox('mainContent_txtAddress', 'Address')) {
                    return false;
                };

                if (!ValidateDropdown('mainContent_ddlIdentityType', 'Identity Type')) {
                    return false;
                };
                if (!BlankTextBox('mainContent_txtIdentity', 'Identity No.')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtIdentity')) {
                    return false;
                };


                var receiverName = $('#mainContent_txtReceiverName').val();

                if (receiverName != null && receiverName != '') {

                    if (!BlankTextBox('mainContent_txtReceiverName', 'Name')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtReceiverName')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtReceAddress', 'Address')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtReceAddress')) {
                        return false;
                    };

                    if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtGSTIN', 'GSTIN')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtGSTIN')) {
                        return false;
                    };
                }
                var receiverAdd = $('#mainContent_txtReceAddress').val();
                if (receiverAdd != null && receiverAdd != '') {

                    if (!BlankTextBox('mainContent_txtReceiverName', 'Name')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtReceiverName')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtReceAddress', 'Address')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtReceAddress')) {
                        return false;
                    };
                    if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtGSTIN', 'GSTIN')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtGSTIN')) {
                        return false;
                    };
                }
                var state = $('#mainContent_ddlState :selected').val();
                if (state != '0') {

                    if (!BlankTextBox('mainContent_txtReceiverName', 'Name')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtReceiverName')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtReceAddress', 'Address')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtReceAddress')) {
                        return false;
                    };
                    if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtGSTIN', 'GSTIN')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtGSTIN')) {
                        return false;
                    };
                }
                var gstin = $('#mainContent_txtGSTIN').val();
                var statecode = $('#mainContent_txtReceivStateCode').val();

                if (gstin != null && gstin != '') {

                    if (!BlankTextBox('mainContent_txtReceiverName', 'Name')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtReceiverName')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtReceAddress', 'Address')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtReceAddress')) {
                        return false;
                    };
                    if (!ValidateDropdown('mainContent_ddlState', 'State')) {
                        return false;
                    };
                    if (!BlankTextBox('mainContent_txtGSTIN', 'GSTIN')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtGSTIN')) {
                        return false;
                    };
                    if ((gstin.substring(0, 2) != statecode) || (gstin.length < 15)) {
                        $('#mainContent_txtGSTIN').focus();
                        alert('Invalid GSTIN No.');

                        return false;
                    }
                }
                if (!BlankTextBox('mainContent_txtBookingdt', 'Booking Date')) {
                    return false;
                };


                if ($('#mainContent_grdPrice').length == 0) {

                    alert('Please add Price Detail !');

                    $('#mainContent_btnAdd').focus();
                    return false;
                }

                if (!ValidateDropdown('mainContent_ddlPickUp', 'PickUp Point')) {
                    return false;
                };



                if ($('#mainContent_lblchk').length == 0) {
                    alert('Check availability of package!')
                    $('#mainContent_btnChkavl').focus();

                    return false;
                };


                var lblcolor = "rgb(255, 0, 0)";

                if ($('#mainContent_lblchk').css('color') == lblcolor) {
                    alert('Local Sightseeing is not available !')
                    return false;
                };

                if ($('#mainContent_grdPaymentDetails').length == 0) {

                    alert('Please calculate package price !');

                    $('#mainContent_btnCalPrice').focus();
                    return false;
                }

                if ($('#mainContent_grvTarif').length == 0) {

                    alert('Please add passenger details !');
                    $('#mainContent_ddlTitle').focus();
                    return false;

                };



                if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "1" && $("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "4" ) {
                    if (!BlankTextBox('<%=txtIssueDate.ClientID%>', 'Issue Date')) {
                        return false;
                    }
                    if (!BlankTextBox('<%=txtChqDDNo.ClientID%>', 'Cheque/DD No.')) {
                        return false;
                    }

                    if ($.trim($("#mainContent_txtChqDDNo").val()).length != 6) {
                        alert('Please enter 6 digit Cheque/Draft No.');
                        $('#mainContent_txtChqDDNo').focus();
                        return false;
                    }
                    if (($.trim($("#mainContent_txtChqDDNo").val()).length) == (($("#mainContent_txtChqDDNo").val()).split(/0/g).length - 1)) {
                        alert('Please enter valid Cheque/Draft No.');
                        $("#mainContent_txtChqDDNo").focus();
                        return false;
                    }
                }
                if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() == "4") {
                    if (!BlankTextBox('mainContent_txtRefNo', 'Reference No.')) {
                        return false;
                    };
                    if (!IsSpecialCharacter1stPalce('mainContent_txtRefNo')) {
                        return false;
                    };
                }
                if (!BlankTextBox('<%=txtPymntDate.ClientID%>', 'Payment Date')) {
                    return false;
                }
                if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "1" && $("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "4" ) {
                    if (!CompareDateRange('mainContent_txtIssueDate', 'mainContent_txtPymntDate', 'Issue date', 'Payment date')) {
                        return false;
                    };
                }


                //        if (!CheckLessDate('mainContent_txtPymntDate', 'Payment Date')) {
                //            return false;
                //        };

                if (!confirm('Are you sure you want to proceed for payment?')) {
                    return false;
                }
                else {
                    return true;
                }

            });

        });
    </script>
</asp:Content>
