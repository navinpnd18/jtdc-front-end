<%@ Page Title="" Language="C#" MasterPageFile="~/Registration/Registration.master" AutoEventWireup="true" CodeFile="~/Registration/Tourism.aspx.cs" Inherits="Registration_Tourism" %>

<%@ Register Src="~/Registration/DistrictDropDown.ascx" TagPrefix="uc1" TagName="DistrictDropDown" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .empty {
            border: 1px solid red;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-slider-in" class="no-inner-banner noprint">
        <img src="../Registration/images/AdventureToursim.jpg" alt="Adventure Toursim" class="slider-img">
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
                    <h4 class="margntop0 pull-left">Adventure Tourism Related Unit Details</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                            <div class="form-group">
                                <label class="col-sm-2">Name<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <input type="text" id="txtAdventureUnit" class="form-control" tabindex="22" value="" maxlength="200" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Location<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <uc1:DistrictDropDown runat="server" ID="DistrictDropDown" />
                            </div>
                                <label class="col-sm-1">Mobile No<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input type="text" id="txtMobileNo" class="form-control" maxlength="10" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2">Email<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <input name="txtEmail" type="text" maxlength="100" id="txtEmail" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Tel.No</label>
                                <div class="col-sm-2">
                                    <input name="txtLandLineNo" type="text" id="txtLandLineNo" class="form-control" maxlength="30" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                                </div>

                                <label class="col-sm-1">Fax</label>
                                <div class="col-sm-2">
                                    <input name="txtFaxNo" type="text" id="txtFaxNo" class="form-control" tabindex="28" maxlength="20" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                                </div>
                            </div>
                            <div class="form-group">
                                <label class="col-sm-2">Current Address<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <textarea rows="3" cols="3" id="txtCurrentAddress" class="form-control"
                                        tabindex="33" maxlength="200"></textarea>
                                </div>
                                <div class="col-sm-1">
                                    <label>
                                        <input type="checkbox" id="chkCurrentAdd">Check if same with Current Address</label></div>
                                <label class="col-sm-1">Permanent Address<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <textarea rows="3" cols="3" id="txtPerAddress" class="form-control" tabindex="33" maxlength="200"></textarea>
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
                    <h4 class="margntop0 pull-left">Owner / Partner Details</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-1">Name<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <input type="text" maxlength="100" id="txtOwnerName" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Email<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <input type="text" maxlength="100" id="txtOwnerEmail" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Mob No<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input type="text" maxlength="10" id="txtOwnerMobileNo" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>

                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-1">Pan No</label>
                                <div class="col-sm-3">
                                    <input type="text" maxlength="20" id="txtOwnerPan" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Tel.No</label>
                                <div class="col-sm-3">
                                    <input type="text" maxlength="20" id="txtOwnerTelephone" onkeyup="this.value=this.value.replace(/[^\d]/,'');" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Fax</label>
                                <div class="col-sm-3">
                                    <input type="text" maxlength="20" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtOwnerFax" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-1">Current Address</label>
                                <div class="col-sm-4">
                                    <textarea rows="3" cols="3" id="txtOwnerCurrentAdd" class="form-control"
                                        tabindex="33" maxlength="200"></textarea>
                                </div>
                                <label class="col-sm-1">Permanent Address</label>
                                <div class="col-sm-4">
                                    <textarea rows="3" cols="3" id="txtOwnerPermanentAdd" class="form-control"
                                        tabindex="33" maxlength="200"></textarea>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Manager / Care Taker Details</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-2">Name<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <input name="txtManagerName" id="txtManagerName" tabindex="34" class="form-control" />
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-2">Last Edu.Qualification<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <input type="file" name="fileUploads" value="Last Edu Qualification" caption="Last Edu Qualification" class="form-control" tabindex="46">
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">

                                <label class="col-sm-2">Address<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <textarea name="txtManagerAdd" rows="3" cols="3" id="txtManagerAdd" class="form-control" tabindex="33" maxlength="200" value=""></textarea>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Details of the Office Premises</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-2">Office Area (sq.mtrs)<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtOfficeArea" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-2">Location Area<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <label class="checkbox-inline">
                                        <input type="radio" name="chkOfficeLocationArea" value="Commercial" />Commercial
                                    </label>
                                    <label class="checkbox-inline">
                                        <input type="radio" name="chkOfficeLocationArea" value="Residential" />Residential
                                    </label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-2">Reception Area (sq.mtrs)<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input type="text" maxlength="8" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtOfficeReceptionArea" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-2">Toilet Facility<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <label class="checkbox-inline">
                                        <input type="radio" value="Yes" name="chkOfficeToiletFacility" />Yes
                                    </label>
                                    <label class="checkbox-inline">
                                        <input type="radio" value="No" name="chkOfficeToiletFacility" tabindex="29" />No
                                    </label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="box-section pd-15">
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-6">Date of Starting of Adventure Tourism Unit (For Old Units)<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <div class="input-group" style="width: 100%">
                                        <input name="txtStartAccomUnit" type="text" id="txtStartAccomUnit" class="form-control date-picker" data-date-format="dd-M-yyyy" readonly="readonly">
                                        <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-6">Category of adventure sports activity for which registration is applied<sup class="requirred">*</sup></label>
                                <div class="col-sm-6">
                                    <select id="ddlFacilities1" class="ddlFacilities" multiple="multiple" required="required" name="ddlFacilities[]">
                                        <option value="Adventure Tour Operator">Adventure Tour Operator</option>
                                        <option value="Kayaking">Kayaking</option>
                                        <option value="Canoeing">Canoing</option>
                                        <option value="Sailing">Sailing</option>
                                        <option value="Yachting/Boating">Yachting/Boating</option>
                                        <option value="Water Skiing">Water Skiing</option>
                                        <option value="Trekking">SailingTrekking</option>
                                        <option value="Mountaineering">Mountaineering</option>
                                        <option value="Rock/Artificial Wall Climbing">Rock/Artificial Wall
Climbing</option>
                                        <option value="Mountain Biking">Mountain Biking</option>

                                        <option value="Wild Life Safari/Bird
Watching">Wild Life Safari/Bird
Watching</option>

                                        <option value="Motor Car/Motorcycle Rally">Motor Car/Motorcycle Rally</option>


                                        <option value="Para Sailing/Gliding">Para
Sailing/Gliding</option>

                                        <option value="Bungee Jumping">Bungee Jumping</option>

                                        <option value="Hot Air Ballooning">Hot Air Ballooning</option>

                                        <option value="Flying Fox">Flying Fox</option>
                                        <option value="Ice Skating">Ice Skating</option>
                                        <option value="Adventure Club">Adventure Club</option>
                                        <option value="River Rafting">River Rafting,</option>
                                        <option value="Others">Others</option>
                                        <option value="Others">River Rafting,</option>


                                    </select>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Required Documents</h4>
                    <div class="clearfix "></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="form-horizontal">
                            <div class="table-responsive">
                                <table class="table table-striped table-bordered table-hover">
                                    <thead>
                                        <tr>
                                            <th width="500">Document Type</th>
                                            <th width="300">Document Upload <span style="color: Red;">( Upload Only doc,docx or PDF files Size limit is 1 MB)</span></th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td>Experience of Working in the Field of Adventure Tourism<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Experience Adventure Tourism" caption="Experience of Working in the Field of Adventure Tourism" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Details of the Participation of the Local Community
in Employment Generation<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Participation Local Community" caption="Details of the Participation of the Local Community" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Details of Adventure Sports related Equipments<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Adventure Sports Equipments" caption="Details of Adventure Sports related Equipments" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Details of Safety/Security related Equipments<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Safety Security Related Equipments" caption="Details of Safety/Security related Equipments" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Details of Insurance<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" value="Insurance" name="fileUploads" caption="Details of Insurance" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Details of Activity-wise Rates Charged(Enclose Tariff Cards)<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Rates Charged" caption="Details of Activity-wise Rates Charged" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Name of Bank (Enclose concerned letter from the bank)<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" value="Bank Enclose" name="fileUploads" caption="Name of Bank (Enclose concerned
letter from the bank)"
                                                    class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Attach permit<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Attach Permit" caption="Attach Permit"
                                                    class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>License<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="License" caption="License"
                                                    class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Area of Operation<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Area Operation" caption="Area of Operation"
                                                    class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Period of Operation<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fileUploads" value="Period of Operation" caption="Period of Operation"
                                                    class="form-control" tabindex="46">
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
                        <div class="col-md-12">
                            <div class="checkbox">
                                <h5 class="declaration">
                                    <input id="accept" name="accept" type="checkbox" value="Y" />I/We hereby declare that all the aforementioned information is true and correct
                            to the best of my / our knowledge and I/We are completely aware of the fact that under any
                            circumstances if any of the aforesaid information is found to be false/incorrect, my / our
                            registration can be canceled/rejected.
                            Thus, we request you to kindly register my/our said Entertainment Unit under
                            the Jharkhand Tourist Trade & Registration Rules, 2020
                                    <br />
                                    The Certification Fee will be Rs.3000/- for Registration only.
                                </h5>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-horizontal" style="text-align: center;">
                    <div class="form-group">
                        <div style="padding-top: 10px;">
                            <input type="button" name="btnSubmit" foldername="TourismFiles" style="display: none;" value="Submit" id="btnSubmit" tabindex="59" class="btn btn-success btn-sm">
                            <input type="button" name="btnReset" value="Reset" id="btnReset" tabindex="60" class="btn btn-danger btn-sm" onclick="resetModal()">
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>

        function SaveProperty(Documents) {
            let InputParams = {
                stName: $('#txtAdventureUnit').val(),
                stLocation: $('#ddlDistrict :selected').val(),
                stPermantAdd: $('#txtPerAddress').val(),
                stCurrentAdd: $('#txtCurrentAddress').val(),
                stLandLineNo: $('#txtLandLineNo').val(),
                stFax: $('#txtFaxNo').val(),
                stMobileNo: $('#txtMobileNo').val(),
                stEmail: $('#txtEmail').val(),
                //Company / Firm Details
                stNameFirm: $('#txtCompanyFirmName').val(),
                stRegNoFirm: $('#txtRegistrationNoFirm').val(),
                stGstNoFirm: $('#txtGSTFirm').val(),
                stPanNoFirm: $('#txtPanCardFirm').val(),
                stNameOwner: $('#txtOwnerName').val(),
                stPermantAddOwner: $('#txtOwnerPermanentAdd').val(),
                stCurrentAddOwner: $('#txtOwnerCurrentAdd').val(),
                stPanNoOwner: $('#txtOwnerPan').val(),
                stMobileNoOwner: $('#txtOwnerMobileNo').val(),
                stEmailOwner: $('#txtOwnerEmail').val(),
                stLandLineNoOwner: $('#txtOwnerTelephone').val(),
                stFaxOwner: $('#txtOwnerFax').val(),
                inOfficeArea: $('#txtOfficeArea').val(),
                stOfficeLocationArea: $('input[name=chkOfficeLocationArea]:checked').val(),
                inOfficeReceptionArea: $('#txtOfficeReceptionArea').val(),
                bIsOfficeToiletFacility: $('input[name=chkOfficeToiletFacility]').is(':checked'),
                dtStartDateUnit: $('#txtStartAccomUnit').val(),
                stManagerName: $('#txtManagerName').val(),
                stManagerAddress: $('#txtManagerAdd').val(),
                stActivities: $('#ddlFacilities1 :selected').map((_, e) => e.value).get().toString(),

                stApplicationType: "Tourism",
                stAppPrefix: "TM",
                stFolderName: "TourismFiles",
                dcAppFee: 3000.00
            };
            InputParams =
                {
                    "Applications": InputParams,
                    "Documents": Documents
                };
            let loPostedData = JSON.stringify({ 'foRegistration': InputParams });
            //loPostedData = JSON.stringify({ 'foRegistration': InputParams });
            $.ajax({
                type: "POST",
                url: '../Registration/RegService.asmx' + '/' + 'SaveRegistration',
                dataType: "JSON",
                data: loPostedData,
                cache: false,
                processData: false,
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    if (response.d != null && response.d != 'undefined') {
                        let loresult = response.d.split('|');
                        if (loresult[0] == 'S') {
                            $('#btnSubmit').css('display', 'none');
                            Promises('Thank you for registration ! \n\n" Your Application No is ' + loresult[2] + '\n\nPlease keep/note this application no for further references', 'http://jharkhandtourism.gov.in/');
                            //window.setTimeout(function () {
                            //    window.location = 'http://jharkhandtourism.gov.in/';
                            //}, 3000);
                        }
                        else {
                            sweetErrorAlert('Please try again!');
                        }
                    }
                    else {
                        sweetErrorAlert('Please try again!');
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
    <script>
        function validateForm() {
            let isSuccess = true;
            if (!BlankTextBox('txtAdventureUnit', 'Adventure Tourism Name')) {
                isSuccess = false;
            }
            else if (!ValidateDropdown('ddlDistrict', 'Location')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtMobileNo', 'Mobile No')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtEmail', 'Email')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtCurrentAddress', 'Current Address')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtPerAddress', 'Permanent Address')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtCompanyFirmName', 'Company/Firm Name')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerName', 'Owner Name')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerEmail', 'Owner Email')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtOwnerCurrentAdd', 'Owner Current Add')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerPermanentAdd', 'Owner Permanent Add')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOfficeArea', 'Office Area (sq.mtrs)')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtManagerName', 'Manager Name')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtManagerAdd', 'Manager Address')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtStartAccomUnit', 'Date of Starting of Adventure Tourism Unit (For Old Units)')) {
                isSuccess = false;
            }

            else if (!$('input[name=chkOfficeLocationArea]').is(':checked')) {
                sweetAlert('Please check Location Area');
                isSuccess = false;
            }
            else if (!$('input[name=chkOfficeToiletFacility]').is(':checked')) {
                sweetAlert('Please check Toilet Facility');
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOfficeReceptionArea', 'Reception Area (sq.mtrs)')) {
                isSuccess = false;
            }

            else {
                if (isSuccess) {
                    $("input[type='file']").each(function () {
                        if ($(this).val() == '') {
                            sweetReqAlert($(this).attr('caption') + ' document is required!');
                            isSuccess = false;
                            return false;
                        }
                    });
                }
            }
            return isSuccess;
        }
    </script>

    <link rel="stylesheet" href="https://jharkhandtourism.gov.in/css/jquery-ui.css">
    <script src="https://jharkhandtourism.gov.in/js/jquery-ui.js"></script>
    <link rel="stylesheet" href="../Registration/css/popup-multiselect.min.css" />
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-multiselect/0.9.16/css/bootstrap-multiselect.min.css" type="text/css">
    <script type="text/javascript" src="../Registration/js/popup-multiselect.min.js"></script>
    <link rel="stylesheet" type="text/css" href="https://cdn.jsdelivr.net/npm/daterangepicker/daterangepicker.css" />
</asp:Content>

