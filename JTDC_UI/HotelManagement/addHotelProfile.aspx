<%@ page title="" language="C#" masterpagefile="~/DefaultMaster.Master" autoeventwireup="true" inherits="addHotelProfile, App_Web_addhotelprofile.aspx.72b5ea1a" enableviewstatemac="false" viewStateEncryptionMode="Always" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        indicate = true;
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="mainContent" runat="server">
    <div class="addTable table-responsive">
        <div class="form-horizontal">
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Hotel Name</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="TextBox2" CssClass="form-control" runat="server"></asp:TextBox>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                    Hotel Type</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlPropertyType" runat="server" CssClass="form-control">
                        <asp:ListItem Value="0">-Select-</asp:ListItem>
                        <asp:ListItem Value="1">Self Run Hotel</asp:ListItem>
                        <asp:ListItem Value="2">Out Source Hotel</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                    Contact Person</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="TextBox3" CssClass="form-control" runat="server"></asp:TextBox>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 control-label no-padding-right" for="txtMobileNo">
                    Mobile No</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtMobileNo" CssClass="form-control" runat="server" TabIndex="6"
                        MaxLength="10"></asp:TextBox>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtContactNo">
                    Landline Number</label>
                <div class="col-sm-1">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtLandlineSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                        TabIndex="7" MaxLength="6">
                    </asp:TextBox>
                </div>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:TextBox class="form-control" ID="txtContactNo" runat="server" Placeholder="Number"
                        TabIndex="8" MaxLength="20">
                    </asp:TextBox>
                </div>
                <label class="col-sm-2 control-label no-padding-right" for="txtFaxNo">
                    Fax</label>
                <div class="col-sm-1">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtFaxSTDCode" runat="server" CssClass="form-control" Placeholder="STD Code"
                        TabIndex="9" MaxLength="6">
                    </asp:TextBox>
                </div>
                <div class="col-sm-2">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtFaxNo" CssClass="form-control" runat="server" Placeholder="Number"
                        TabIndex="10" MaxLength="20"></asp:TextBox>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="txtEmailId">
                    Email Id</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="txtEmailId" CssClass="form-control" runat="server" TabIndex="11"
                        MaxLength="50"></asp:TextBox>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 control-label no-padding-right" for="txtAddress">
                    Address for Correspondence</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox class="form-control" ID="TextBox1" runat="server" TextMode="MultiLine"
                        TabIndex="12"></asp:TextBox>
                    <span class="requireed">*</span>
                    <div class="chrtr_lmt">
                        <small>Maximum Characters
                            <input size="3" value="400" name="text_num" readonly="readonly" class="remaining" /></small></div>
                    <asp:HiddenField ID="hdnRemainChar" runat="server" />
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                    State</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control" TabIndex="13">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="1">Jharkhand</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 control-label no-padding-right" for="dropDownDistrict">
                    City</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control" TabIndex="14">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                        <asp:ListItem Value="1">Ranchi</asp:ListItem>
                    </asp:DropDownList>
                    <span class="requireed">*</span>
                </div>
            </div>
            <div class="form-group">
                <label class="col-sm-2 control-label no-padding-right" for="inputPIN">
                    PIN</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox class="form-control" ID="txtPIN" runat="server" TabIndex="15" MaxLength="6">
                    </asp:TextBox>
                    <span class="requireed">*</span>
                </div>
                <label class="col-sm-2 control-label no-padding-right" for="ddlHeadOffice">
                    No. of Rooms Available</label>
                <div class="col-sm-3">
                    <span class="colon">:</span>
                    <asp:TextBox ID="TextBox4" CssClass="form-control" runat="server"></asp:TextBox>
                    <span class="requireed">*</span>
                </div>
            </div>
        </div>
        <div>
            &nbsp;</div>
        <div class="table-responsive">
            <table class="table table-striped table-bordered table-hover">
                <thead>
                    <tr>
                        <th>
                            Room No.
                        </th>
                        <th>
                            Room Type
                        </th>
                        <th>
                            Add Facilities
                        </th>
                        <th>
                            Price per Day
                        </th>
                        <th>
                            Add Tax Types
                        </th>
                        <th width="80" class="noPrint">
                            Add More
                        </th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            <asp:TextBox ID="TextBox7" CssClass="form-control" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control">
                                <asp:ListItem Value="0">-Select-</asp:ListItem>
                                <asp:ListItem Value="1">AC Deluxe</asp:ListItem>
                                <asp:ListItem Value="2">Single AC</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <a href="#" data-toggle="modal" data-target="#myModal">Enter facilities</a>
                        </td>
                        <td>
                            <asp:TextBox ID="TextBox9" CssClass="form-control" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <a href="#" data-toggle="modal" data-target="#myModal1">Enter tax types</a>
                        </td>
                        <td class="noPrint">
                            <a class="btn btn-xs bigger btn-primary" title="Add More"><i class="fa fa-plus"></i>
                            </a>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <div class="form-group">
            <div class="col-sm-12 text-center" style="padding-top: 10px;">
                <asp:Button ID="btnSubmit" CssClass="btn btn-success btn-sm" runat="server" Text="Submit"
                    TabIndex="16" />
                <asp:Button ID="btnReset" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset"
                    TabIndex="17" />
            </div>
        </div>
        <!-- Modal -->
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span></button>
                        <h4 class="modal-title" id="myModalLabel">
                            Add Tax Types</h4>
                    </div>
                    <div class="modal-body">
                        <div class="addTable">
                            <table>
                                <tr>
                                    <td>
                                        Facilities
                                    </td>
                                    <td width="10" align="center">
                                        :
                                    </td>
                                    <td width="300">
                                        <asp:DropDownList ID="DropDownList1" CssClass="form-control" runat="server">
                                            <asp:ListItem>-- Select --</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                    <td width="10" align="center">
                                    </td>
                                    <td>
                                        <asp:Button ID="Button1" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                                        <asp:Button ID="Button2" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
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
        </div>
        <!-- Modal 1-->
        <div class="modal fade" id="myModal1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span></button>
                        <h4 class="modal-title" id="H1">
                            Add Facilities</h4>
                    </div>
                    <div class="modal-body">
                        <div class="addTable">
                            <table>
                                <tr>
                                    <td>
                                        Tax Type
                                    </td>
                                    <td width="10" align="center">
                                        :
                                    </td>
                                    <td width="300">
                                        <asp:DropDownList ID="DropDownList2" CssClass="form-control" runat="server">
                                            <asp:ListItem>-- Select --</asp:ListItem>
                                            <asp:ListItem>Others</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                    <td align="center">
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox11" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Tax (in %)
                                    </td>
                                    <td align="center">
                                        :
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox10" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                    <td width="10" align="center">
                                    </td>
                                    <td>
                                        <asp:Button ID="Button3" CssClass="btn btn-success btn-sm" runat="server" Text="Submit" />
                                        <asp:Button ID="Button4" CssClass="btn btn-danger btn-sm" runat="server" Text="Reset" />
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
        </div>
</asp:Content>
