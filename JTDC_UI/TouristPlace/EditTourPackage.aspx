<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="TouristPlace_EditTourPackagee, App_Web_edittourpackage.aspx.cce745be" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <script type="text/javascript">
        MasterTitle = "Book Tour Package";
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="table-responsive">
                <h4>
                    Primary Guest Details</h4>
                <div class="addTable">
                    <%--   <div class="form-horizontal">--%>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Guest Name</label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtNm" CssClass="form-control" runat="server" TabIndex="1" MaxLength="50"></asp:TextBox>

                             <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtNm"
                                FilterType="Numbers" Enabled="True" FilterMode="InvalidChars" ValidChars="" InvalidChars="1234567890">
                            </cc1:FilteredTextBoxExtender>

                            <span class="requireed">*</span>
                        </div>
                        <label class=" col-sm-2 control-label col-sm-offset-1 no-padding-right" for="Mobile">
                            Mobile</label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox class="form-control" ID="txtMbl" runat="server" Rows="1" TabIndex="2"
                                MaxLength="10"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMbl"
                                FilterType="Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Email-Id</label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtEmailId" runat="server" CssClass="form-control " MaxLength="50"
                                TabIndex="3"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtEmailId"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars="@_.">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                            Address</label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtAddrss" runat="server" CssClass="form-control " TextMode="MultiLine"
                                TabIndex="4"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtAddrss"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters,Numbers" Enabled="True"
                                FilterMode="ValidChars" ValidChars=" @#()$^&*.-/',">
                            </cc1:FilteredTextBoxExtender>
                            <div class="chrtr_lmt">
                                <span id="Span2" style="color: Red; float: right;">Maximum 500 characters are allowed.</span></div>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group">
                        <label class="col-sm-2" for="ddlIdentity">
                            Identity Type</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlIdentityType" runat="server" CssClass="form-control" TabIndex="5"
                                AutoPostBack="True">
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1" for="txtIdentity">
                            Identity No</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtIdentity" runat="server" Text="" TabIndex="6" autocomplete="off"
                                CssClass="form-control"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" Enabled="True"
                                FilterType="Custom, Numbers,LowercaseLetters,UppercaseLetters" TargetControlID="txtIdentity"
                                ValidChars=" ">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                    <%--      </div>--%>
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
                            <asp:TextBox ID="txtReceiverName" runat="server" autocomplete="off" Text="" TabIndex="7"
                                MaxLength="150" CssClass="form-control"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtReceiverName"
                                FilterType="Custom, UppercaseLetters, LowercaseLetters " Enabled="True" FilterMode="ValidChars"
                                ValidChars=" .-/">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <label class="col-sm-2 col-sm-offset-1" for="ddlAgentName">
                            Address</label>
                        <div class="col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtReceAddress" CssClass="form-control" runat="server" TabIndex="8"
                                TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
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
                            <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="9"
                                AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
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
                            <asp:TextBox ID="txtGSTIN" runat="server" TabIndex="10" CssClass="form-control" MaxLength="15"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" Enabled="True"
                                FilterType="UppercaseLetters,Numbers,LowercaseLetters" TargetControlID="txtGSTIN"
                                ValidChars="">
                            </cc1:FilteredTextBoxExtender>
                        </div>
                        <div class="clearfix">
                        </div>
                    </div>
                </div>
                <h4>
                    Booking Details</h4>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Select Package</label>
                            <div class="col-sm-8">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlPackage" CssClass="form-control" Enabled="false" runat="server"
                                    OnSelectedIndexChanged="ddlPackage_SelectedIndexChanged" AutoPostBack="True">
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right" for="Mobile">
                                Booking Date</label>
                            <div class="col-lg-3 col-sm-2">
                                <span class="colon">:</span>
                                <div class="input-group">
                                    <asp:TextBox ID="txtBookingdt" TabIndex="21" runat="server" Style="cursor: pointer;"
                                        CssClass="form-control date-picker" data-date-format="dd-M-yyyy" OnTextChanged="txtBookingdt_TextChanged"
                                        AutoPostBack="True"></asp:TextBox>
                                    <span class="input-group-addon dateAddon"><i class="fa fa-calendar bigger-110"></i>
                                    </span>
                                </div>
                                <span class="requireed">*</span>
                            </div>
                        </div>
                    </div>
                </div>
                <h4>
                    Accomodation Details</h4>
                <asp:GridView ID="grvAccomm" runat="server" class="table table-striped table-bordered table-hover white-bg"
                    AutoGenerateColumns="false" DataKeyNames="intRoomType,intHotelName">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="vchUnitName" HeaderText="Hotel Name" />
                        <asp:BoundField DataField="vchRoomType" HeaderText="Room Type" />
                        <asp:BoundField DataField="intNoOfNight" HeaderText="No. of Night" />
                        <asp:BoundField DataField="intNoOfDays" HeaderText="No. of Days" />
                        <asp:TemplateField HeaderText="Sl#">
                            <HeaderTemplate>
                                Room Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblroomprc" runat="server" Text='<%#Eval("dcmRoomPrice") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sl#">
                            <HeaderTemplate>
                                Ext Pax Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblextprc" runat="server" Text='<%#Eval("dcmExtPaxPrice") %>'></asp:Label>
                                <asp:HiddenField ID="hdnRmId" runat="server" Value='<%#Eval("intRoomType") %>' />
                                <asp:HiddenField ID="hdnHtlId" runat="server" Value='<%#Eval("intHotelName") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <h4 id="hvehicle" runat="server">
                    Vehicle Details</h4>
                <asp:GridView ID="grdVehicle" runat="server" class="table table-striped table-bordered table-hover white-bg"
                    AutoGenerateColumns="false" DataKeyNames="intPriceId">
                    <Columns>
                        <asp:TemplateField HeaderText="Sl#">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="vchCategoryName" HeaderText="Vehicle Name" />
                        <%--   <asp:BoundField DataField="Price" HeaderText="Price" />--%>
                        <asp:TemplateField HeaderText="Sl#">
                            <HeaderTemplate>
                                Price (<i class="ace-icon fa fa-inr icon-only bigger-110"></i>)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblprc" runat="server" Text='<%#Eval("vchPrice") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="intSeatNo" HeaderText="Total Seat No" />
                        <asp:BoundField DataField="intBackSeatNo" HeaderText="Back Seat No" />
                    </Columns>
                </asp:GridView>
                <h4 class="heading-text">
                    Price Detail</h4>
                <div class="table-responsive">
                    <table class="table table-striped table-bordered table-hover">
                        <thead>
                            <tr>
                                <th id="thvehicle" runat="server">
                                    Vehicle<%--<span style="color: #FF0000">*</span>--%></th>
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
                                <th>
                                    Extra Pax
                                </th>
                                <th>
                                    Room
                                </th>
                                <th width="15%">
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td id="tdvehicle" runat="server">
                                    <asp:DropDownList ID="ddlprice" runat="server" class="form-control" AutoPostBack="true"
                                        TabIndex="11" OnSelectedIndexChanged="ddlprice_SelectedIndexChanged">
                                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:HiddenField ID="hdnPrice" Value="0" runat="server" />
                                    <asp:HiddenField ID="hdnCatId" Value="0" runat="server" />
                                </td>
                                <td style="margin-left: 80px" id="tdseat" runat="server">
                                    <asp:TextBox ID="txtSeat" CssClass="form-control" runat="server" TabIndex="12"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtSeat"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td id="tdAvail" runat="server" visible="False">
                                    <asp:DropDownList ID="ddlAvailableSt" runat="server" class="form-control">
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtadult" CssClass="form-control" runat="server" TabIndex="13" AutoPostBack="True"
                                        OnTextChanged="txtadult_TextChanged"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" TargetControlID="txtadult"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtchild" CssClass="form-control" runat="server" TabIndex="14"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtchild"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td style="margin-left: 40px">
                                    <asp:TextBox ID="txtextpax" CssClass="form-control" runat="server" TabIndex="15"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtextpax"
                                        FilterType="Custom,Numbers" Enabled="True" FilterMode="ValidChars" ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td style="margin-left: 40px">
                                    <asp:TextBox ID="txtroom" runat="server" CssClass="form-control" TabIndex="16"></asp:TextBox>
                                    <asp:HiddenField ID="hdnroomNo" Value="0" runat="server" />
                                    <cc1:FilteredTextBoxExtender ID="txtroomPrice_FilteredTextBoxExtender" runat="server"
                                        Enabled="True" FilterMode="ValidChars" FilterType="Custom,Numbers" TargetControlID="txtroom"
                                        ValidChars="">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td align="right">
                                    <%-- <a class="btn btn-xs bigger btn-primary" href="#" title="Add More" id="ancAddMore"
                                                    runat="server" onclick="document.getElementById('mainContent_btnAddmore').click();">
                                                    <i class="fa fa-plus"></i></a>--%>
                                    <asp:Button ID="btnAddmore" OnClick="btnAddmore_Click" CssClass="btn btn-xs bigger btn-primary"
                                        runat="server" Text="Add" TabIndex="17" />
                                    &nbsp;&nbsp;&nbsp;<asp:Button ID="btnAccomoAddmoreCncle" CssClass="btn btn-xs bigger btn-danger"
                                        runat="server" Text="Cancel" TabIndex="18" OnClick="btnAccomoAddmoreCncle_Click" />
                                </td>
                            </tr>
                            <asp:HiddenField ID="hdnSeatsBooked" Value="" runat="server" />
                        </tbody>
                    </table>
                    <h6 id="hSeat" runat="server" visible="false">
                        Select Seat</h6>
                    <div style="width: 100%" class="addTable table-responsive" id="DivSeat" visible="false"
                        runat="server">
                        <asp:CheckBoxList ID="chkBus" Visible="false" RepeatLayout="Flow" runat="server"
                            TabIndex="19" RepeatDirection="Horizontal">
                        </asp:CheckBoxList>
                    </div>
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
                            <asp:BoundField DataField="intExtPax" HeaderText="Extra Pax" />
                            <asp:BoundField DataField="intRoomNo" HeaderText="Room" />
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
                </div>
                <h4>
                    Check Availability</h4>
                <div class="addTable">
                    <div class="form-horizontal">
                        <div class="form-group">
                            <label class="col-sm-2 control-label no-padding-right">
                                Select PickUp Point</label>
                            <div class="col-lg-3 col-sm-2">
                                <span class="colon">:</span>
                                <asp:DropDownList ID="ddlPickUp" TabIndex="20" CssClass="form-control" runat="server">
                                    <asp:ListItem>--Select--</asp:ListItem>
                                </asp:DropDownList>
                                <span class="requireed">*</span>
                                <div style="color: #FF0000;" id="divtagPick" runat="server">
                                    Tag PickUp point with package</div>
                            </div>
                            <div class="col-lg-3 col-sm-2">
                                <asp:Button ID="btnChkavl" runat="server" TabIndex="22" CssClass=" btn btn-success btn-sm"
                                    Text="Check Available" OnClick="btnChkavl_Click" />
                                <asp:Button ID="btnCalPrice" TabIndex="23" Visible="false" CssClass="btn btn-success btn-sm"
                                    runat="server" Text="Calculate Package Price" OnClick="btnCalPrice_Click" />
                            </div>
                        </div>
                        <%-- <div class="form-group text-center">
                          
                        </div>--%>
                        <%-- <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            No of Adult</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlAdult" CssClass="form-control" AutoPostBack="true" runat="server"
                                OnSelectedIndexChanged="ddlAdult_SelectedIndexChanged">
                                <asp:ListItem>--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                        <label class="col-sm-2 control-label col-sm-offset-1 no-padding-right" for="txtAddress">
                            No of Child</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlChild" CssClass="form-control" runat="server">
                                <asp:ListItem>--Select--</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-lg-1 col-sm-offset-1 col-sm-2">
                            <asp:Button ID="btnChkavl" runat="server" CssClass="btn btn-success btn-sm" Text="Check Available"
                                OnClick="btnChkavl_Click" />
                        </div>
                    </div>--%>
                        <%-- <div class="form-group">
                        <label class="col-sm-2 control-label no-padding-right">
                            Select PickUp Point</label>
                        <div class="col-lg-2 col-sm-3">
                            <span class="colon">:</span>
                            <asp:DropDownList ID="ddlPickUp" CssClass="form-control" runat="server">
                                <asp:ListItem>--Select--</asp:ListItem>
                            </asp:DropDownList>
                            <span class="requireed">*</span>
                        </div>
                    </div>--%>
                        <div class="well well-sm custom_color" id="divCkhavl" runat="server" visible="false">
                            <asp:Label ID="lblchk" runat="server" Text=""></asp:Label>
                            <asp:HiddenField ID="hdnFrom" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnTo" runat="server" Value="0" />
                        </div>
                    </div>
                    <div class="clearfix">
                    </div>
                </div>
                <div class="col-lg-12 col-md-6 col-sm-6 col-xs-12 no-padding" id="divPay" runat="server">
                    <asp:GridView ID="grdPaymentDetails" runat="server" AutoGenerateColumns="False" CellPadding="0"
                        ItemStyle-VerticalAlign="Top" PagerStyle-PageButtonCount="10" class="table table-bordered table-responsive"
                        HeaderStyle-CssClass="GVHeader">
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
                <div class=" addTable form-horizontal">
                    <div class="form-group" id="trMdPay" visible="false" runat="server">
                        <label class=" col-sm-3" for="txtEmailId">
                            Mode of Payment</label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <asp:RadioButtonList ID="rdbModPymnt" TabIndex="24" runat="server" RepeatDirection="Horizontal"
                                AutoPostBack="true" OnSelectedIndexChanged="rdbModPymnt_SelectedIndexChanged">
                                <asp:ListItem Value="1" Text="&nbsp;Cash&nbsp" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="2" Text="&nbsp;Cheque&nbsp"></asp:ListItem>
                                <asp:ListItem Value="3" Text="&nbsp;DD&nbsp"></asp:ListItem>
                                <asp:ListItem Value="4" Text="Card Swipe"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div class="form-group" runat="server" id="trIssueDt">
                        <label class=" col-sm-3" for="ddlAgentName">
                            Issue Date</label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtIssueDate" TabIndex="25" runat="server" Style="cursor: pointer;"
                                    CssClass="form-control date-picker" data-date-format="dd-M-yyyy"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </div>
                    </div>
                    <div class="form-group" id="trChqDDNo" runat="server">
                        <label class="col-sm-3" for="ddlAgentName">
                            Cheque/DD No.</label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtChqDDNo" runat="server" TabIndex="26" CssClass="form-control"
                                MaxLength="6"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="Flt_txtChqDDNo" runat="server" TargetControlID="txtChqDDNo"
                                FilterMode="ValidChars" FilterType="Custom, Numbers">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group" id="trRef" runat="server">
                        <label class="col-sm-3" for="ddlAgentName">
                            Reference No.</label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <asp:TextBox ID="txtRefNo" runat="server" CssClass="form-control" 
                                MaxLength="15"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRefNo"
                                FilterMode="ValidChars" FilterType="Custom, Numbers,UppercaseLetters,LowercaseLetters">
                            </cc1:FilteredTextBoxExtender>
                            <span class="requireed">*</span>
                        </div>
                    </div>
                    <div class="form-group" id="trPaydt" visible="false" runat="server">
                        <label class=" col-sm-3">
                            Payment Date
                        </label>
                        <div class="col-lg-3 col-sm-3">
                            <span class="colon">:</span>
                            <div class="input-group">
                                <asp:TextBox ID="txtPymntDate" runat="server" TabIndex="27" Style="cursor: pointer;"
                                    CssClass="form-control date-picker" data-date-format="dd-M-yyyy" AutoPostBack="True"
                                    OnTextChanged="txtPymntDate_TextChanged"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                            </div>
                        </div>
                    </div>
                    <div class="text-center">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" TabIndex="28" runat="server"
                            Text="Make Payment" OnClick="btnSubmit_Click" />
                        <asp:Button ID="btnCancel" CssClass="btn btn-danger btn-sm" TabIndex="29" runat="server"
                            Text="Cancel" OnClick="btnCancel_Click" />
                        <asp:HiddenField ID="HiddenField1" runat="server" Value="0" />
                        <asp:HiddenField ID="HiddenField2" runat="server" Value="0" />
                        <asp:HiddenField ID="hdnExtraPrice" runat="server" Value="0" />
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
    <script type="text/javascript" language="javascript">
        $('document').ready(function () {
            loadNavigation('TourpackageBooking', 'glOther', 'Tourpackage Booking', '', '');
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
            $('.date-picker').datepicker({
                autoclose: true,
                todayHighlight: true
            });
            valueChanged();
        });

        function pageLoad() {

            $("#mainContent_txtAddrss").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'Span2');

                $("#mainContent_txtdis").blur(function () {
                    makeDecimal(this);

                });
            });
            chkMaxLength(document.getElementById('mainContent_txtAddrss'), 500, 'Span2');


            $("#mainContent_txtReceAddress").bind('input propertychange', function () {
                chkMaxLength(this, 500, 'SpanRecv');
            });
            chkMaxLength(document.getElementById('mainContent_txtReceAddress'), 500, 'SpanRecv');


        }

        function ValidateBus() {
            debugger;
            var oItems;

            oItems = document.getElementById("mainContent_chkBus");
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

        Sys.Application.add_load(function () {

            $("#mainContent_btnAddmore").click(function (e) {

                if (!BlankTextBox('mainContent_txtBookingdt', 'Booking Date')) {
                    return false;
                };
                if (!CheckLessDate('mainContent_txtBookingdt', 'Booking Date')) {
                    return false;
                };

                if ($("#mainContent_ddlAvailableSt").length != 0) {
                    if (!ValidateDropdown('mainContent_ddlAvailableSt', 'Bus Seat')) {
                        return false;
                    };

                }
                //                var opt = 'Bus';
                //                // if (($("#mainContent_ddlprice").val() == '38') || ($('#mainContent_ddlprice option:contains(' + opt + ')').length)) {
                //                if ($("#mainContent_ddlprice").val() == '38') {

                //                    //                    if (!ValidateDropdown('mainContent_ddlprice', 'Vehicle')) {
                //                    //                        return false;
                //                    //                    };

                //                    if (!ValidateBus()) {
                //                        return false;
                //                    }
                //                }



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
                $("#mainContent_txtextpax").val("");
                $("#mainContent_txtroom").val("");

            });

            $("#mainContent_btnCancel").click(function (e) {
                if (!confirm('Are you sure you want to cancel?')) {
                    return false;
                }
                else {
                    return true;
                }

            });


            $("#mainContent_btnChkavl").click(function (e) {
            
                if (!ValidateDropdown('mainContent_ddlPackage', 'Select Package')) {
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

                    $('#mainContent_btnAddmore').focus();
                    return false;
                }

                if (!ValidateDropdown('mainContent_ddlPickUp', 'PickUp Point')) {
                    return false;
                };

                //                if (!ValidateDropdown('mainContent_ddlprice', 'Vehicle')) {
                //                    return false;
                //                };

                //                if (!ValidateDropdown('mainContent_ddlAdult', 'No of Adult')) {
                //                    return false;
                //                };


                makeDecimal('mainContent_lblAftrDisAmt');
                makeDecimal('mainContent_lblServiceTax');
                makeDecimal('mainContent_lblLuxuryTax');
            });


            $("#mainContent_btnSubmit").click(function (e) {

                if (!BlankTextBox('mainContent_txtNm', 'Guest Name')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtNm')) {
                    return false;
                };

                if (!BlankTextBox('mainContent_txtMbl', 'Mobile')) {
                    return false;
                };
                if (!MinimumLengthValidation('mainContent_txtMbl', 10)) {
                    return false;
                };


                if (!IsSpecialCharacter1stPalce('mainContent_txtMbl')) {
                    return false;
                };



                if (!BlankTextBox('mainContent_txtEmailId', 'Email-Id')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtEmailId')) {
                    return false;
                };
                var emailReg = new RegExp(/^(("[\w-\s]+")|([\w-]+(?:\.[\w-]+)*)|("[\w-\s]+")([\w-]+(?:\.[\w-]+)*))(@((?:[\w-]+\.)*\w[\w-]{0,66})\.([a-z]{2,6}(?:\.[a-z]{2})?)$)|(@\[?((25[0-5]\.|2[0-4][0-9]\.|1[0-9]{2}\.|[0-9]{1,2}\.))((25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\.){2}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[0-9]{1,2})\]?$)/i);
                var res = $("#mainContent_txtEmailId").val();
                if ($.trim(res).length != 0) {
                    if (!emailReg.test(res)) {
                        $('#mainContent_txtEmailId').focus();
                        alert('Enter a valid email address.');
                        return false;
                    }

                }

                if (!BlankTextBox('mainContent_txtAddrss', 'Address')) {
                    return false;
                };

                if (!IsSpecialCharacter1stPalce('mainContent_txtAddrss')) {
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
                    //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                    //                    return false;
                    //                };

                    //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                    //                    return false;
                    //                };
                    //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                    //                    return false;
                    //                };
                    //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                    //                    return false;
                    //                };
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
                    //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                    //                    return false;
                    //                };
                    //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                    //                    return false;
                    //                };
                    //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                    //                    return false;
                    //                };
                    //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                    //                    return false;
                    //                };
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
                    //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                    //                    return false;
                    //                };
                    //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                    //                    return false;
                    //                };
                    //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                    //                    return false;
                    //                };
                    //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                    //                    return false;
                    //                };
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
                    //                if (!BlankTextBox('mainContent_txtRecevState', 'State')) {
                    //                    return false;
                    //                };
                    //                if (!IsSpecialCharacter1stPalce('mainContent_txtRecevState')) {
                    //                    return false;
                    //                };
                    //                if (!BlankTextBox('mainContent_txtReceivStateCode', 'State Code')) {
                    //                    return false;
                    //                };
                    //                if (!IsSpecialCharacter1stPalce('mainContent_txtReceivStateCode')) {
                    //                    return false;
                    //                };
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

                if (!ValidateDropdown('mainContent_ddlPackage', 'Select Package')) {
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

                    $('#mainContent_btnAddmore').focus();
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
                    alert('Tour Package is not available !')
                    return false;
                };

                if ($('#mainContent_grdPaymentDetails').length == 0) {

                    alert('Please calculate package price !');

                    $('#mainContent_btnCalPrice').focus();
                    return false;
                }

                if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "1" && $("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "4") {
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
                if ($("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "1" && $("#<%=rdbModPymnt.ClientID%>").find(":checked").val() != "4") {
                    if (!CompareDateRange('mainContent_txtIssueDate', 'mainContent_txtPymntDate', 'Issue date', 'Payment date')) {
                        return false;
                    };
                }

                //              if ($('#txtAmount').val() == '0.00') {
                //                  alert('Amount can not be Zero');
                //                  $('#txtAmount').focus();
                //                  return false;
                //              }
                if (!CheckLessDate('mainContent_txtBookingdt', 'Booking Date')) {
                    return false;
                };
                if (!confirm('Are you sure you want to Book Package?')) {
                    return false;
                }
                else {
                    return true;
                }


                //return ConfirmAction('<%=btnSubmit.ClientID%>')






            });





        });
    </script>
</asp:Content>
