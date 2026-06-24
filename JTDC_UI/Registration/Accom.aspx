<%@ Page Title="" Language="C#" MasterPageFile="~/Registration/Registration.master" AutoEventWireup="true" CodeFile="Accom.aspx.cs" Inherits="Registration_Accom" %>

<%@ Register Src="~/Registration/DistrictDropDown.ascx" TagPrefix="uc1" TagName="DistrictDropDown" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .empty {
            border: 1px solid red;
        }
        #scrollMe {
            height: 150px;
            background-color: yellow;
            overflow: inherit !important;
            padding: 20px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-slider-in" class="no-inner-banner noprint">
        <img src="../Registration/images/1.jpg" alt="Accommodation" class="slider-img">
    </div>

    <div class="inner-content">
        <div class="topdiv">
            <div class="container" style="min-height: 55px;">
                <div class="alert alert-danger" id="forDuplicate" style="display: none;"></div>
                <div class="clearfix"></div>
                <!-- <a class="btn btn-success btn-sm pull-right trackStatus" href="#" title="Track your Status">Track your Status</a>  -->
                <div class="mandatory" id="indicate" style="margin-right: 15px;">
                    <img src="../Registration/images/indicates.gif" align="absmiddle">(*) indicates mandatory field
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Accommodation Details</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border box-collection">
                        <div class="form-group">
                            <label class="col-sm-2">Name of Accomm Unit<sup class="requirred">*</sup></label>
                            <div class="col-sm-4">
                                <input name="txtAccom" type="text" id="txtAccom" class="form-control" tabindex="22" value="" maxlength="200" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Location<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <uc1:DistrictDropDown runat="server" ID="DistrictDropDown" />
                                <!--              <label class="text-danger errMobile" style="">Mobile Number Already in Use</label>-->
                            </div>
                            <label class="col-sm-1">Area (Sq)<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <input name="txtAreaSqUnit" type="text" maxlength="8" id="txtAreaSqUnit" class="form-control" tabindex="24" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">

                                <!--              <label class="text-danger errMobile" style="">Mobile Number Already in Use</label>-->
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">Mobile No<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <input type="text" id="txtMobileNo" class="form-control" maxlength="10" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Email<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <input name="txtEmail" type="text" maxlength="100" id="txtEmail" class="form-control" tabindex="29" value="" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Tel.No</label>
                            <div class="col-sm-2">
                                <input name="txtLandLineNo" type="text" id="txtLandLineNo" class="form-control" maxlength="30" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                            </div>
                        </div>
                        <div class="form-group">
                            <label class="col-sm-2">Fax</label>
                            <div class="col-sm-2">
                                <input name="txtFaxNo" type="text" id="txtFaxNo" class="form-control" tabindex="28" maxlength="20" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                            </div>
                            <label class="col-sm-1">Address<sup class="requirred">*</sup></label>
                            <div class="col-sm-3">
                                <textarea rows="3" cols="3" id="txtAddress" class="form-control" maxlength="500" autocomplete="off"></textarea>

                            </div>

                        </div>
                    </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15">
                        <h4 class="margntop0 pull-left">Company / Firm Details</h4>
                        <div class="clearfix "></div>
                        <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-group">
                                <label class="col-sm-1">Name<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <input type="text" id="txtCompanyFirmName" maxlength="100" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Reg No.<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <input name="txtRegistrationNoFirm" type="text" id="txtRegistrationNoFirm" maxlength="50" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">GST No.<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input name="txtGSTFirm" type="text" id="txtGSTFirm" class="form-control"
                                        tabindex="33" maxlength="20" value="" autocomplete="off">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-1">Pan Card No.<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <input name="txtPanCardFirm" id="txtPanCardFirm" maxlength="20" tabindex="34" class="form-control" />

                                    <%--<small> (Maximum&nbsp; <span id="lblChar" style="color:Red;">500</span> &nbsp; characters allowed) </small>--%>
                                </div>
                                <label class="col-sm-1">Others</label>
                                <div class="col-sm-3">
                                    <textarea name="txtOthersFirm" rows="3" cols="3" id="txtOthersFirm" tabindex="35" maxlength="200" class="form-control"></textarea>
                                    <small>(Maximum&nbsp; <span id="lblChar1" style="color: Red;">200</span> &nbsp; characters allowed) </small>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15">
                        <h4 class="margntop0 pull-left">Partner / Owner Details</h4>
                        <div class="clearfix"></div>
                        <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-group">
                                <label class="col-sm-1">Name</label>
                                <div class="col-sm-3">
                                    <input type="text" id="txtOwnerName" maxlength="100" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Pan No.</label>
                                <div class="col-sm-3">
                                    <input type="text" id="txtOwnerPanNo" maxlength="20" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Email</label>
                                <div class="col-sm-3">
                                    <input name="txtOwnerEmail" id="txtOwnerEmail" tabindex="34" class="form-control" />

                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-1">Mobile No</label>
                                <div class="col-sm-3">
                                    <input name="txtOwnerMobileNo" id="txtOwnerMobileNo" tabindex="35" onkeyup="this.value=this.value.replace(/[^\d]/,'');" maxlength="10" class="form-control" />
                                </div>
                                <label class="col-sm-1">Permanent Address</label>
                                <div class="col-sm-3">
                                    <textarea rows="3" cols="3" name="txtOwnerPermanentAdd" id="txtOwnerPermanentAdd" class="form-control"
                                        tabindex="33" maxlength="200"></textarea>

                                </div>
                                <label class="col-sm-1">Current Address</label>
                                <div class="col-sm-3">
                                    <textarea rows="3" cols="3" name="txtCurrentAdd" id="txtCurrentAdd" class="form-control"
                                        tabindex="33" maxlength="200"></textarea>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15">
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-3">Year of Construction<sup class="requirred">*</sup> </label>
                                <div class="col-sm-2">
                                    <div class="input-group" style="width: 100%">
                                        <input name="txtYrConstruction" type="text" id="txtYrConstruction"
                                            class="form-control date-pickerYr" data-date-format="yyyy" readonly="readonly">
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                        <span class="requireed">*</span>
                                    </div>
                                    <%--   <input name="txtYrConstruction" maxlength="4" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtYrConstruction"
                                    tabindex="34" class="form-control" />--%>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-3">Whether on Building or Rented<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <span class="radio-inline">
                                        <input class="radDeptTourismStatus" type="radio" name="rbRented" value="0" tabindex="38">
                                        No </span><span id="Label8" class="radio-inline">
                                            <input class="radDeptTourismStatus" type="radio" name="rbRented" value="1" tabindex="39">
                                            Yes </span>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-3">
                                    Date of Starting of Accommodation Unit 
                                <br />
                                    (For Old Units)<sup class="requirred">*</sup>
                                </label>
                                <div class="col-sm-2">
                                    <div class="input-group" style="width: 100%">
                                        <input name="txtStartAccomUnit" type="text" id="txtStartAccomUnit" class="form-control date-picker" data-date-format="dd-M-yyyy" readonly="readonly">
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <%-- <input name="txtStartAccomUnit" id="txtStartAccomUnit"
                                    tabindex="34" class="form-control" />--%>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15">
                        <h4 class="margntop0 pull-left">Manager / Care Taker Details</h4>
                        <div class="clearfix"></div>
                        <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-group">
                                <label class="col-sm-1">Name</label>
                                <div class="col-sm-3">
                                    <input name="txtManagerName" id="txtManagerName" tabindex="34" class="form-control" />

                                </div>
                                <label class="col-sm-2">Last Edu.Qualification<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <input type="file" caption="Last Edu.Qualification" name="fileUploads" value="Last Edu Qualification" class="form-control" tabindex="46">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-1">Address<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <textarea name="txtManagerAdd" rows="3" cols="3" id="txtManagerAdd" class="form-control" tabindex="33" maxlength="6" value=""></textarea>

                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15">
                        <h4 class="margntop0 pull-left">Land & Details of the Accomm. Unit Documents Required</h4>
                        <div class="clearfix "></div>
                        <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-horizontal">
                                <div class="table-responsive">
                                    <table class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <th width="200">Document Type</th>
                                                <th width="500">Document Upload <span id="Label2" style="color: Red;">( Upload Only doc,docx or PDF files Size limit is 1 MB)</span></th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>Registration Deed<span class="viewMandatory">*</span></td>
                                                <td>
                                                    <input type="file" caption="Registration Deed" name="fileUploads" id="FileUploadPanRegDeed" value="Registration Deed" class="form-control" tabindex="46">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Approved/Sactioned</td>
                                                <td>
                                                    <input type="file" caption="Approved/Sactioned" name="fileUploads" id="FileUploadLabLicence" value="Sactioned" class="form-control" tabindex="48">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Mutation</td>
                                                <td>
                                                    <input type="file" caption="Mutation" name="fileUploads" id="fuMutation" value="Mutation" class="form-control" tabindex="50">
                                                </td>
                                            </tr>
                                            <tr class="clsDocDeptTourism">
                                                <td>Statutory Status of the Property(Private Ownership Lease,Rented)</td>
                                                <td>
                                                    <input type="file" caption="Statutory Status of the Property(Private Ownership Lease,Rented)" name="fileUploads" id="fufuStatoryNo" value="Statutory Status" class="form-control" tabindex="52">
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15">
                        <h4 class="margntop0 pull-left">Details of Accommodation</h4>
                        <div class="clearfix "></div>
                        <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-horizontal">
                                <div id="viewTable" class="table-responsive">
                                    <table class="table table-striped table-bordered table-hover" id="tblAccom">
                                        <thead>
                                            <tr>
                                                <th width="500">Guest Room</th>
                                                <th width="80">No of Room</th>
                                                <th width="100">Area (Sq.Ft)</th>
                                                <th width="400">Facilities</th>
                                                <th width="100">Tariff</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>Single Bed Rooms<span class="viewMandatory"></span></td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom1" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtAreaSqFt1" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <%-- <uc1:MultiSelect runat="server" ID="MultiSelect2" />--%>
                                                    <%--<div id="scrollMe" class="col-md-12">--%>
                                                    <select id="ddlFacilities1" class="ddlFacilities" multiple="multiple" required="required" name="ddlFacilities[]">
                                                        <option value="Television">Television</option>
                                                        <option value="Intercom">Intercom</option>
                                                        <option value="Attached Bathroom">Attached Bathroom</option>
                                                        <option value="Room Heater">Room Heater</option>
                                                        <option value="Central Heating System">Central Heating System</option>
                                                        <option value="Geyser">Geyser</option>
                                                        <option value="Lift">Lift</option>
                                                        <option value="24 Hrs Running Water">24 Hrs Running Water</option>
                                                    </select>
                                                        <%--</div>--%>
                                                </td>
                                                <td>
                                                    <input name="txtRoomTariff" type="text" maxlength="8" id="txtRoomTariff1" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Double Bed Rooms </td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" id="txtNoOfGuestRoom2" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" id="txtAreaSqFt2" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <select id="ddlFacilities2" multiple="multiple" class="ddlFacilities" required="required" name="ddlFacilities[]">
                                                        <option value="Television">Television</option>
                                                        <option value="Intercom">Intercom</option>
                                                        <option value="Attached Bathroom">Attached Bathroom</option>
                                                        <option value="Room Heater">Room Heater</option>
                                                        <option value="Central Heating System">Central Heating System</option>
                                                        <option value="Geyser">Geyser</option>
                                                        <option value="Lift">Lift</option>
                                                        <option value="24 Hrs Running Water">24 Hrs Running Water</option>
                                                    </select>
                                                </td>
                                                <td>
                                                    <input name="txtRoomTariff" type="text" maxlength="8" id="txtRoomTariff2" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Suit Room</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" id="txtNoOfGuestRoom3" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" id="txtAreaSqFt3" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>

                                                    <select id="ddlFacilities3" multiple="multiple" class="ddlFacilities" required="required" name="ddlFacilities[]">
                                                        <option value="Television">Television</option>
                                                        <option value="Intercom">Intercom</option>
                                                        <option value="Attached Bathroom">Attached Bathroom</option>
                                                        <option value="Room Heater">Room Heater</option>
                                                        <option value="Central Heating System">Central Heating System</option>
                                                        <option value="Geyser">Geyser</option>
                                                        <option value="Lift">Lift</option>
                                                        <option value="24 Hrs Running Water">24 Hrs Running Water</option>
                                                    </select>
                                                </td>
                                                <td>
                                                    <input name="txtRoomTariff" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtRoomTariff3" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>No. of Family Suites (4 Bedded)</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" id="txtNoOfGuestRoom4" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" id="txtAreaSqFt4" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>

                                                    <select id="ddlFacilities4" multiple="multiple" class="ddlFacilities" required="required" name="ddlFacilities[]">
                                                        <option value="Television">Television</option>
                                                        <option value="Intercom">Intercom</option>
                                                        <option value="Attached Bathroom">Attached Bathroom</option>
                                                        <option value="Room Heater">Room Heater</option>
                                                        <option value="Central Heating System">Central Heating System</option>
                                                        <option value="Geyser">Geyser</option>
                                                        <option value="Lift">Lift</option>
                                                        <option value="24 Hrs Running Water">24 Hrs Running Water</option>
                                                    </select>
                                                </td>
                                                <td>
                                                    <input name="txtRoomTariff" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtRoomTariff4" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Dormitory</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoom5" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" id="txtAreaSqFt5" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>

                                                    <select id="ddlFacilities5" multiple="multiple" class="ddlFacilities" required="required" name="ddlFacilities[]">
                                                        <option value="Television">Television</option>
                                                        <option value="Intercom">Intercom</option>
                                                        <option value="Attached Bathroom">Attached Bathroom</option>
                                                        <option value="Room Heater">Room Heater</option>
                                                        <option value="Central Heating System">Central Heating System</option>
                                                        <option value="Geyser">Geyser</option>
                                                        <option value="Lift">Lift</option>
                                                        <option value="24 Hrs Running Water">24 Hrs Running Water</option>
                                                    </select>
                                                </td>
                                                <td>
                                                    <input name="txtRoomTariff" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtRoomTariff5" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Reception & Lounge </td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" id="txtNoOfGuestRoom6" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFt6" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbReception_Lounge" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbReception_Lounge" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                                <%--<td></td>--%>
                                            </tr>
                                            <tr>
                                                <td>Dinning</td>
                                                <td>
                                                    <input type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoomDinning" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFtDinning" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <input  onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" placeholder="Seating Capacity" class="form-control" tabindex="45" value="" autocomplete="off" style="width: 150px;" id="txtSeatingCapacityDinning">
                                                </td>
                                                <td>
    <input  onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtRoomTariffDinning" class="form-control" tabindex="45" value="" autocomplete="off">

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Conference</td>
                                                <td>
                                                    <input type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoomConference" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFtConference" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <input  onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" placeholder="Seating Capacity" class="form-control" tabindex="45" value="" autocomplete="off" style="width: 150px;" id="txtSeatingCapacityConference">
                                                </td>
                                                                                                <td>
    <input  onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtRoomTariffConference" class="form-control" tabindex="45" value="" autocomplete="off">

                                                </td>

                                            </tr>
                                            <tr>
                                                <td>Banquet Hall</td>
                                                <td>
                                                    <input  type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoomBanquetHall" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFtBanquetHall" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <input onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" placeholder="Seating Capacity" class="form-control" tabindex="45" value="" autocomplete="off" style="width: 150px;" id="txtSeatingCapacityBanquetHall">
                                                </td>
                                                <td>
    <input  onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtRoomTariffBanquetHall" class="form-control" tabindex="45" value="" autocomplete="off">

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Restaurant</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoomRestaurant" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoomRestaurant" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFtRestaurant" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <input name="txtSeatingCapacity" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" placeholder="Seating Capacity" class="form-control" tabindex="45" value="" autocomplete="off" style="width: 150px;"  id="txtSeatingCapacityRestaurant">
                                                </td>
                                                <td>
    <input  onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtRoomTariffRestaurant" class="form-control" tabindex="45" value="" autocomplete="off">

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Facilities for physically challenged persons</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoom8" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFt8" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbChallengedPerson" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbChallengedPerson" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Provision of Cloak Rooms for ladies and gents separately in public areas</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom9" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtAreaSqFt9" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbProvisionofcloakrooms" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbProvisionofcloakrooms" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Water Purifying System</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoom10" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFt10" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbWaterpurifyingsystem" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbWaterpurifyingsystem" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Laundry Facilities</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom11" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtAreaSqFt11" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbLaundryfacilities" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbLaundryfacilities" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Staff Cafeteria</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoom12" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFt12" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbStaffcafeteria" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbStaffcafeteria" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Staff Staircase</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoOfGuestRoom13" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtAreaSqFt13" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbStaffStaircase" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbStaffStaircase" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Staff Uniform</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom14" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFt14" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbStaffUniform" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbStaffUniform" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Emergency Exit</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom15" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" id="txtAreaSqFt15" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbEmergencyExit" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbEmergencyExit" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Parking Areas – Vehicle Capacity</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom16" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" maxlength="8" id="txtAreaSqFt16" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbParkingAreasVehicleCapacity" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbParkingAreasVehicleCapacity" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Health Club </td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom17" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" onkeyup="this.value=this.value.replace(/[^\d]/,'');" maxlength="8" id="txtAreaSqFt17" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbHealthClub" value="0" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbHealthClub" value="1" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Swimming Pool</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom18" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" onkeyup="this.value=this.value.replace(/[^\d]/,'');" maxlength="8" id="txtAreaSqFt18" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbSwimmingPool" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbSwimmingPool" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Library</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom19" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFt19" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbLibrary" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbLibrary" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Boutique Shops</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom20" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" type="text" onkeyup="this.value=this.value.replace(/[^\d]/,'');" maxlength="8" id="txtAreaSqFt20" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbBoutiqueShops" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbBoutiqueShops" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Garden</td>
                                                <td>
                                                    <input name="txtNoOfGuestRoom" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtNoOfGuestRoom21" class="form-control" tabindex="45" value="" autocomplete="off"></td>
                                                <td>
                                                    <input name="txtAreaSqFt" onkeyup="this.value=this.value.replace(/[^\d]/,'');" type="text" maxlength="8" id="txtAreaSqFt21" class="form-control" tabindex="45" value="" autocomplete="off">
                                                </td>
                                                <td>
                                                    <span class="radio-inline">
                                                        <input class="radDeptTourismStatus" type="radio" name="rbGarden" value="No" tabindex="38">
                                                        No </span><span class="radio-inline">
                                                            <input class="radDeptTourismStatus" type="radio" name="rbGarden" value="Yes" tabindex="39">
                                                            Yes </span>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15" style="display: none;">
                        <h4 class="margntop0 pull-left">Detail of Staff</h4>
                        <div class="clearfix "></div>
                        <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-group">
                                <label class="col-sm-2">No of staff/Emp</label>
                                <div class="col-sm-3">
                                    <input name="txtNoofStaff" maxlength="6" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtNoofStaff" tabindex="34" class="form-control" />

                                </div>
                                <label class="col-sm-2">Name</label>
                                <div class="col-sm-3">
                                    <input type="text" name="txtStaffName" id="txtStaffName" class="form-control" tabindex="33" maxlength="100" value="" />

                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2">Designation</label>
                                <div class="col-sm-3">
                                    <input type="text" name="txtStaffDesignation" id="txtStaffDesignation" class="form-control" tabindex="33" maxlength="50" value="" />

                                </div>
                                <label class="col-sm-2">Designation</label>
                                <div class="col-sm-3">
                                    <input type="text" name="txtDesignation" id="txtDesignation" class="form-control" tabindex="33" maxlength="50" value="" />

                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2">Address</label>
                                <div class="col-sm-3">
                                    <textarea name="txtStaffAdddress" rows="2" cols="20" id="txtStaffAdddress" tabindex="35" class="form-control"></textarea>

                                </div>
                                <label class="col-sm-2">Exp.</label>
                                <div class="col-sm-3">
                                    <input type="text" name="txtStaffExp" id="txtStaffExp" class="form-control" tabindex="33" maxlength="100" value="" />

                                </div>
                            </div>

                            <div class="form-group">
                                <label class="col-sm-2">Education</label>
                                <div class="col-sm-3">
                                    <input type="text" name="txtStaffEducation" id="txtStaffEducation" class="form-control" tabindex="33" maxlength="100" value="" />

                                </div>
                                <label class="col-sm-2">Salary</label>
                                <div class="col-sm-3">
                                    <input type="text" name="txtStaffSalary" id="txtStafSalary" class="form-control" tabindex="33" maxlength="100" value="" />

                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2">DOJ</label>
                                <div class="col-sm-3">
                                    <input type="text" name="txtStaffDOJ" id="txtStafDOJ" class="form-control" tabindex="33" maxlength="100" value="" />

                                </div>
                                <label class="col-sm-2">Others</label>
                                <div class="col-sm-3">
                                    <input type="text" name="txtStaffOthers" id="txtStaffOthers" class="form-control" tabindex="33" maxlength="100" value="" />

                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15">
                        <h4 class="margntop0 pull-left">Other Details</h4>
                        <div class="clearfix "></div>
                        <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-group">
                                <label class="col-sm-5">Details of the participation of the local community in employment generation</label>
                                <div class="col-sm-6">
                                    <input id="txtLocalParticipation" tabindex="34" class="form-control" />

                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <div class="box-section pd-15">
                        <h4 class="margntop0 pull-left">Documents Required</h4>
                        <div class="clearfix "></div>
                        <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-horizontal">
                                <div class="table-responsive">
                                    <table class="table table-striped table-bordered table-hover">
                                        <thead>
                                            <tr>
                                                <th width="500">Document Type</th>
                                                <th width="300">Document Upload <span style="color: Red;">( Upload Only doc,docx or PDF files Size limit is 100 KB)</span></th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>Copy of safety/secured related<span class="viewMandatory">*</span></td>
                                                <td>
                                                    <input type="file" name="fileUploads" value="Safety Secured" caption="Copy of saftey/secured related" class="form-control" tabindex="46">
                                                </td>
                                            </tr>
                                           <%-- <tr>
                                                <td>Copy of Audited balance sheets<span class="viewMandatory">*</span></td>
                                                <td>
                                                    <input type="file" name="fileUploads" value="Balance Sheet" caption="Audited balance sheets" class="form-control" tabindex="46">
                                                </td>
                                            </tr>--%>
                                            <%--<tr>
                                                <td>Copy of Profit & Loss<span class="viewMandatory">*</span></td>
                                                <td>
                                                    <input type="file" name="fileUploads" value="Profit Loss" caption="Copy of Profit & Loss" class="form-control" tabindex="46">
                                                </td>
                                            </tr>--%>
                                            <tr>
                                                <td>Identification and address proof<span class="viewMandatory">*</span></td>
                                                <td>
                                                    <input type="file" name="fileUploads" value="Identification Add Proof" caption="Identification and address proof" class="form-control" tabindex="46">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Power of attorney in favor of the authorized signatory/applicant in case of
Partnership firm or Company</td>
                                                <td>
                                                    <input type="file" name="fileUploads" caption="Power of attorney in favor of the authorized signatory/applicant in case of
Partnership firm or Company"
                                                        value="Power Attorney" class="form-control" tabindex="48">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Company / Proprietorship Firm/ Partnership firm registration certificate (in case of
company/ proprietorship firm/ partnership firm)</td>
                                                <td>
                                                    <input type="file" name="fileUploads" caption="Company / Proprietorship Firm/ Partnership firm registration certificate (in case of
company/ proprietorship firm/ partnership firm)"
                                                        value="Registration Certificate" class="form-control" tabindex="50">
                                                </td>
                                            </tr>
                                            <tr class="clsDocDeptTourism">
                                                <td>Copy of registered deed of land on which hotel is constructed</td>
                                                <td>
                                                    <input type="file" name="fileUploads" caption="Copy of registered deed of land on which hotel is constructed" value="Registered Deed" class="form-control" tabindex="52">
                                                </td>
                                            </tr>
                                            <tr class="clsDocDeptTourism">
                                                <td>Copy of approved/sanctioned building map and site layout plan.</td>
                                                <td>
                                                    <input type="file" value="Sanctioned Layout Plan" caption="Copy of approved/sanctioned building map and site layout plan" name="fileUploads" class="form-control" tabindex="52">
                                                </td>
                                            </tr>
                                            <tr class="clsDocDeptTourism">
                                                <td>Copy of land mutation</td>
                                                <td>
                                                    <input type="file" name="fileUploads" caption="Copy of land mutation" value="Land Mutation" class="form-control" tabindex="52">
                                                </td>
                                            </tr>
                                            <tr class="clsDocDeptTourism">
                                                <td>NOC from Fire Service</td>
                                                <td>
                                                    <input type="file" name="fileUploads" value="NOC Fire Service" caption="NOC from Fire Service" class="form-control" tabindex="52">
                                                </td>
                                            </tr>
                                            <tr class="clsDocDeptTourism">
                                                <td>Copy of lease document (in case of leased or rented building)</td>
                                                <td>
                                                    <input type="file" name="fileUploads" value="Lease Document" caption="Copy of lease document (in case of leased or rented building)" class="form-control" tabindex="52">
                                                </td>
                                            </tr>
                                            <tr class="clsDocDeptTourism">
                                                <td>Affidavit of undertaking that applicants. (Individuals / Directors or company /
proprietor of firm) have not been declared insolvent and not convicted as per
section 17 (b) & 17 (a) respectively of Jharkhand Tourism Development and
Registration Act, 2015</td>
                                                <td>
                                                    <input type="file" name="fileUploads" value="Affidavit Company" caption="Affidavit of undertaking that applicants. (Individuals / Directors or company /
proprietor of firm) have not been declared insolvent and not convicted as per
section 17 (b) & 17 (a) respectively of Jharkhand Tourism Development and
Registration Act, 2015"
                                                        class="form-control" tabindex="52">
                                                </td>
                                            </tr>
                                            <tr class="clsDocDeptTourism">
                                                <td>Any other document mentioned required by prescribed authority</td>
                                                <td>
                                                    <input type="file" value="Other Document" caption="Any other document mentioned required by prescribed authority" name="fileUploads" class="form-control" tabindex="52">
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="clearfix marginb-10"></div>
                    <h4 class="margntop0 pull-left">Declaration</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="form-group">
                              <div class="checkbox">
                               <h5 class="declaration">
                                <input id="accept" name="accept" type="checkbox" value="y" />
                                    I / We hereby declare that all the aforementioned information is true and correct to
the best of my/our knowledge and I / We are completely aware of the fact that under any
circumstances if any of the aforesaid information is found to be false / incorrect, my / our
registration can be cancelled/rejected.
Thus, we request you to kindly register my / our said Accommodation Unit under the
Jharkhand Tourist Trade & Registration Rules, 2020.
                                    <br />The Certification Fee will be Rs.9000/- for Registration only.
                                </h5>
                            </div>
                            </div>
                    </div>
                    <div class="form-horizontal" style="text-align: center;">
                        <div class="form-group">
                            <div style="padding-top: 10px;">
                                <input type="button" name="btnSubmit" foldername="AccomodationFiles" style="display: none;" value="Submit" id="btnSubmit" tabindex="59" class="btn btn-success btn-sm">
                                <input type="button" name="btnReset" value="Reset" id="btnReset" tabindex="60" class="btn btn-danger btn-sm" onclick="resetModal()">
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <style>
            #stop-scrolling {
                height: 100% !important;
                overflow: hidden !important;
            }

            .preloader {
                position: absolute;
                top: 0;
                left: 0;
                bottom: 0;
                right: 0;
                width: 100%;
                height: 100vh;
                z-index: 99999999;
                background-image: URL('../img/waiting.gif'); /* your icon gif file path */
                background-repeat: no-repeat;
                background-color: #FFF;
                background-position: center;
            }
        </style>
        <link rel="stylesheet" href="../Registration/css/jquery-ui.css">
        <script src="../Registration/js/jquery-ui.js"></script>
        <link rel="stylesheet" href="../Registration/css/popup-multiselect.min.css" />
        <script src="../Registration/js/bootstrap.min.js"></script>
        <link rel="stylesheet" href="../Registration/css/bootstrap-multiselect.min.css" type="text/css">
        <script type="text/javascript" src="../Registration/js/popup-multiselect.min.js"></script>
        <link rel="stylesheet" type="text/css" href="../Registration/css/daterangepicker.css" />
        <script>
            function validateForm() {
                let isSuccess = true;
                if (!BlankTextBox('txtAccom', 'Accommodation Unit')) {
                    isSuccess = false;
                }
                else if (!ValidateDropdown('ddlDistrict', 'Location')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtAddress', 'Address')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtAreaSqUnit', 'Area in Sq Unit ')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtMobileNo', 'Mobile No')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtEmail', 'Email')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtRegistrationNoFirm', 'Registration No Firm')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtGSTFirm', 'GST No Firm')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtPanCardFirm ', 'Pan Card Firm')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtOwnerName', 'Owner Name')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtOwnerPanNo', 'Owner Pan No')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtOwnerPermanentAdd', 'Owner Address')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtOwnerEmail', 'Owner Email')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtOwnerMobileNo', 'Owner Contact No')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtCurrentAdd', 'Current Add')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtYrConstruction', 'Year of Construction')) {
                    isSuccess = false;
                }

                else if ($("input[name='rbRented']:checked").val() == undefined) {
                    sweetReqAlert('Whether on Building or rented');
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtStartAccomUnit', 'DATE OF STARTING OF ACCOMMODATION UNIT (For Old Units)')) {
                    isSuccess = false;
                }
                else if (!BlankTextBox('txtManagerName', 'Manager Name')) {
                    isSuccess = false;
                }

                else if (!BlankTextBox('txtManagerAdd', 'Manager Address')) {
                    isSuccess = false;
                }
                
                else {
                    if (isSuccess) {
                        $("input[type='file']").each(function () {
                            if ($(this).val() == '') {
                                sweetReqAlert($(this).attr('caption') + ' document is required', $(this));
                                isSuccess = false;
                                return false;
                            }
                        });
                    }
                }
                return isSuccess;
            }

        </script>

        <script>

            //document.onreadystatechange = function () {
            //    var state = document.readyState
            //    if (state == 'interactive') {
            //        setLoading(true);
            //        $('body-load').css('display',none)
            //        //document.getElementsByClassName('topdiv').style.visibility = "hidden";
            //    } else if (state == 'complete') {
            //        debugger;
            //        setLoading(false);
            //        setTimeout(function () {
            //            //document.getElementsByClassName('topdiv').style.visibility = "visible";
            //        }, 1000);
            //    }
            //}

            function SaveProperty(Documents) {
                let InputParams = {
                    stName: $('#txtAccom').val(),
                    stLocation: $('#ddlDistrict :selected').val(),
                    inAreaSqUnit: $('#txtAreaSqUnit').val(),
                    stAddress: $('#txtAddress').val(),
                    stLandLineNo: $('#txtLandLineNo').val(),
                    stFax: $('#txtFaxNo').val(),
                    stMobileNo: $('#txtMobileNo').val(),
                    stEmail: $('#txtEmail').val(),

                    //Company / Firm Details
                    stNameFirm: $('#txtCompanyFirmName').val(),
                    stRegNoFirm: $('#txtRegistrationNoFirm').val(),
                    stGstNoFirm: $('#txtGSTFirm').val(),
                    stPanNoFirm: $('#txtPanCardFirm').val(),
                    //Partner / Owner Details
                    stNameOwner: $('#txtOwnerName').val(),
                    stPanNoOwner: $('#txtOwnerPanNo').val(),
                    stPermantAddOwner: $('#txtOwnerPermanentAdd').val(),
                    stEmailOwner: $('#txtOwnerEmail').val(),
                    stMobileNoOwner: $('#txtOwnerMobileNo').val(),
                    stCurrentAddOwner: $('#txtCurrentAdd').val(),
                    stFaxOwner: $('#txtCurrentAdd').val(),
                    inYrConstruction: $('#txtYrConstruction').val(),
                    bitRented: $("input[name='rbRented']:checked").val() == 1 ? true : false,
                    dtStartDateUnit: $('#txtStartAccomUnit').val(),
                    stManagerName: $('#txtManagerName').val(),
                    stManagerAddress: $('#txtManagerAdd').val(),
                    stLocalParticipation: $('#txtLocalParticipation').val(),

                    stApplicationType: "Accommodation",
                    stAppPrefix: "AC",
                    stFolderName:"AccomodationFiles",
                    dcAppFee:9000.00
                };
                let loAccom = [];
                let loData = {};
                loData.stGuestRoom = "Single Bed Rooms"; loData.stNoRoom = $('#txtNoOfGuestRoom1').val(); loData.stAreaSqUnit = $('#txtAreaSqFt1').val(); loData.stFacilities = $('#ddlFacilities1 :selected').map((_, e) => e.value).get().toString(); loData.stRoomTariff = $('#txtRoomTariff1').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Double Bed Rooms"; loData.stNoRoom = $('#txtNoOfGuestRoom2').val(); loData.stAreaSqUnit = $('#txtAreaSqFt2').val(); loData.stFacilities = $('#ddlFacilities2 :selected').map((_, e) => e.value).get().toString(); loData.stRoomTariff = $('#txtRoomTariff2').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Suit Room"; loData.stNoRoom = $('#txtNoOfGuestRoom3').val(); loData.stAreaSqUnit = $('#txtAreaSqFt3').val(); loData.stFacilities = $('#ddlFacilities3 :selected').map((_, e) => e.value).get().toString(); loData.stRoomTariff = $('#txtRoomTariff3').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "No. of Family Suites (4 Bedded)"; loData.stNoRoom = $('#txtNoOfGuestRoom4').val(); loData.stAreaSqUnit = $('#txtAreaSqFt4').val(); loData.stFacilities = $('#ddlFacilities4 :selected').map((_, e) => e.value).get().toString(); loData.stRoomTariff = $('#txtRoomTariff4').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Dormitory"; loData.stNoRoom = $('#txtNoOfGuestRoom5').val(); loData.stAreaSqUnit = $('#txtAreaSqFt5').val(); loData.stFacilities = $('#ddlFacilities5 :selected').map((_, e) => e.value).get().toString(); loData.stRoomTariff = $('#txtRoomTariff5').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Reception & Lounge"; loData.stNoRoom = $('#txtNoOfGuestRoom6').val(); loData.stAreaSqUnit = $('#txtAreaSqFt6').val(), loData.stFacilities = $('input[name="rbReception_Lounge"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Dinning"; loData.stNoRoom = $('#txtNoOfGuestRoomDinning').val(); loData.stAreaSqUnit = $('#txtAreaSqFtDinning').val(); loData.stFacilities = $('#txtSeatingCapacityDinning').val() == '' ? '' : $('#txtSeatingCapacityDinning').val() + '(Seating Capacity)'; loData.stRoomTariff = $('#txtRoomTariffDinning').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Conference"; loData.stNoRoom = $('#txtNoOfGuestRoomConference').val(); loData.stAreaSqUnit = $('#txtAreaSqFtConference').val(); loData.stFacilities = $('#txtSeatingCapacityConference').val() == '' ? '' : $('#txtSeatingCapacityConference').val() + '(Seating Capacity)'; loData.stRoomTariff = $('#txtRoomTariffConference').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Banquet Hall"; loData.stNoRoom = $('#txtNoOfGuestRoomBanquetHall').val(); loData.stAreaSqUnit = $('#txtAreaSqFtBanquetHall').val(); loData.stFacilities = $('#txtSeatingCapacityBanquetHall').val() == '' ? '' : $('#txtSeatingCapacityBanquetHall').val() + '(Seating Capacity)'; loData.stRoomTariff = $('#txtRoomTariffBanquetHall').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Restaurant"; loData.stNoRoom = $('#txtNoOfGuestRoomRestaurant').val(); loData.stAreaSqUnit = $('#txtAreaSqFtRestaurant').val(); loData.stFacilities = $('#txtSeatingCapacityRestaurant').val() == '' ? '' : $('#txtSeatingCapacityRestaurant').val() + '(Seating Capacity)'; loData.stRoomTariff = $('#txtRoomTariffRestaurant').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Facilities for Physically Challenged Persons"; loData.stNoRoom = $('#txtNoOfGuestRoom8').val(); loData.stAreaSqUnit = $('#txtAreaSqFt8').val(); loData.stFacilities = $('input[name="rbChallengedPerson"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Provision of cloak rooms for ladies and gents separately in public areas"; loData.stNoRoom = $('#txtNoOfGuestRoom9').val(); loData.stAreaSqUnit = $('#txtAreaSqFt9').val(), loData.stFacilities = $('input[name="rbProvisionofcloakrooms"]:checked').val(), loData.stRoomTariff = $('#txtRoomTariff9').val();
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Water Purifying System", loData.stNoRoom = $('#txtNoOfGuestRoom10').val(); loData.stAreaSqUnit = $('#txtAreaSqFt10').val(); loData.stFacilities = $('input[name="rbWaterpurifyingsystem"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Laundry Facilities"; loData.stNoRoom = $('#txtNoOfGuestRoom11').val(), loData.stAreaSqUnit = $('#txtAreaSqFt11').val(); loData.stFacilities = $('input[name="rbLaundryfacilities"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Staff Cafeteria"; loData.stNoRoom = $('#txtNoOfGuestRoom12').val(); loData.stAreaSqUnit = $('#txtAreaSqFt12').val(); loData.stFacilities = $('input[name="rbStaffcafeteria"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Staff Staircase"; loData.stNoRoom = $('#txtNoOfGuestRoom13').val(); loData.stAreaSqUnit = $('#txtAreaSqFt13').val(); loData.stFacilities = $('input[name="rbStaffStaircase"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Staff Uniform"; loData.stNoRoom = $('#txtNoOfGuestRoom14').val(); loData.stAreaSqUnit = $('#txtAreaSqFt14').val(); loData.stFacilities = $('input[name="rbStaffUniform"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Emergency Exit"; loData.stNoRoom = $('#txtNoOfGuestRoom15').val(); loData.stAreaSqUnit = $('#txtAreaSqFt15').val(); loData.stFacilities = $('input[name="rbEmergencyExit"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Parking Areas – Vehicle Capacity"; loData.stNoRoom = $('#txtNoOfGuestRoom16').val(), loData.stAreaSqUnit = $('#txtAreaSqFt16').val(), $('input[name="rbEmergencyExit"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Health Club"; loData.stNoRoom = $('#txtNoOfGuestRoom17').val(); loData.stAreaSqUnit = $('#txtAreaSqFt17').val(); loData.stFacilities = $('input[name="rbParkingAreasVehicleCapacity"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Swimming Pool"; loData.stNoRoom = $('#txtNoOfGuestRoom18').val(); loData.stAreaSqUnit = $('#txtAreaSqFt18').val(); loData.stFacilities = $('input[name="rbSwimmingPool"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Library"; loData.stNoRoom = $('#txtNoOfGuestRoom19').val(); loData.stAreaSqUnit = $('#txtAreaSqFt19').val(); loData.stFacilities = $('input[name="rbLibrary"]:checked').val(), loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Boutique Shops"; loData.stNoRoom = $('#txtNoOfGuestRoom20').val(); loData.stAreaSqUnit = loData.stAreaSqUnit = $('#txtAreaSqFt20').val(); loData.stFacilities = $('input[name="rbBoutiqueShops"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);

                loData = {};
                loData.stGuestRoom = "Garden"; loData.stNoRoom = $('#txtNoOfGuestRoom21').val(); loData.stAreaSqUnit = $('#txtAreaSqFt21').val(); loData.stFacilities = $('input[name="rbGarden"]:checked').val(); loData.stRoomTariff = null;
                loAccom.push(loData);
                //let loDoc = JSON.stringify({ Documents });
                InputParams =
                    {
                        "Applications": InputParams,
                        "Accom": loAccom,
                        "Documents": Documents
                    };
                //let loPostedData = JSON.stringify({ 'foRegistration': InputParams });
                let loPostedData = JSON.stringify({ 'foRegistration': InputParams });
                $.ajax({
                    type: "POST",
                    url: '../Registration/RegService.asmx' + '/' + 'SaveRegistration',
                    dataType: "JSON",
                    data: loPostedData,
                    crossDomain: true,
                    cache: false,
                    processData: false,
                    contentType: "application/json; charset=utf-8",
                    success: function (response) {
                        if (response.d != null && response.d != 'undefined') {
                            let loresult = response.d.split('|');
                            if (loresult[0] == 'S') {
                                $('#btnSubmit').css('display', 'none');
                                Promises('Thank you for registration ! \n\n" Your Application No is ' + loresult[2] + '\n\nPlease keep/note this application no for further references', 'http://jharkhandtourism.gov.in/');
                            }
                            else {
                                sweetErrorAlert('Please try again');
                            }
                        }
                        else {
                            sweetErrorAlert('Please try again');
                        }
                    },
                    beforeSend: function (response) {
                        setLoading(true);
                    },
                    complete: function (response) {
                        setLoading(false);
                    },
                    error: function (XMLHttpRequest, textStatus, errorThrown) {
                        setLoading(false);
                    }
                });
            }
        </script>
</asp:Content>

