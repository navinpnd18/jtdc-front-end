<%@ Page Title="" Language="C#" MasterPageFile="~/Registration/Registration.master" AutoEventWireup="true" CodeFile="Entertainment.aspx.cs" Inherits="Registration_Accom" %>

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
        <img src="../Registration/images/Entertainment.jpg" alt="Entertainment" class="slider-img">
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
                    <h4 class="margntop0 pull-left">Entertainment Unit Details</h4>
                    <div class="clearfix "></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-1">Name<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <input type="text" id="txtEntertainmentUnit" class="form-control" tabindex="22" value="" maxlength="200" autocomplete="off">
                                </div>
                                 <label class="col-sm-1">Location<sup class="requirred">*</sup></label>
                            <div class="col-sm-2">
                                <uc1:DistrictDropDown runat="server" ID="DistrictDropDown" />
                            </div>
                                <label class="col-sm-1">Mob No<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input type="text" id="txtMobileNo" class="form-control" maxlength="10" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                                </div>

                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-1">Email<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <input name="txtEmail" type="text" maxlength="100" id="txtEmail" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Tel.No</label>
                                <div class="col-sm-2">
                                    <input name="txtLandLineNo" type="text" id="txtLandLineNo" class="form-control" maxlength="30" tabindex="26" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Fax</label>
                                <div class="col-sm-3">
                                    <input name="txtFaxNo" type="text" id="txtFaxNo" class="form-control" tabindex="28" maxlength="20" value="" onkeyup="this.value=this.value.replace(/[^\d]/,'');" autocomplete="off">
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-1">Address<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <textarea rows="3" cols="3" id="txtAddress" class="form-control" tabindex="33" maxlength="200"></textarea>
                                </div>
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
                                <label class="col-sm-1">Mobile No<sup class="requirred">*</sup></label>
                                <div class="col-sm-2">
                                    <input type="text" maxlength="10" id="txtOwnerMobileNo" class="form-control" tabindex="29" onkeyup="this.value=this.value.replace(/[^\d]/,'');" value="" autocomplete="off">
                                </div>

                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-1">Tel.No</label>
                                <div class="col-sm-3">
                                    <input type="text" maxlength="100" id="txtOwnerTelephone" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                                <label class="col-sm-1">Fax</label>
                                <div class="col-sm-3">
                                    <input type="text" maxlength="30" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtOwnerFax" class="form-control" tabindex="29" value="" autocomplete="off">
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-1">Current Address<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <textarea rows="3" cols="3" id="txtOwnerCurrentAdd" class="form-control"
                                        tabindex="33" maxlength="200"></textarea>
                                </div>
                                <label class="col-sm-1">Permanent Address<sup class="requirred">*</sup></label>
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
                    <div class="form-horizontal well well-sm custom_color no-border">

                <div class="row">
                <div class="form-group">
                        <label class="col-sm-4">
                            Year of Construction<sup class="requirred">*</sup>
                        </label>
                        <div class="col-sm-2">
                            <div class="input-group" style="width: 100%">
                                <input name="txtYrConstruction" type="text" id="txtYrConstruction"
                                    class="form-control date-pickerYr" data-date-format="yyyy" readonly="readonly">

                                <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                               
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">

                        <div class="form-group">
                            <label class="col-sm-4">
                                Date of Starting of Entertainment Unit<sup class="requirred">*</sup>
                                (For Old Units)</label>
                            <div class="col-sm-2">
                                <div class="input-group" style="width: 100%">
                                    <input type="text" id="txtStartAccomUnit" class="form-control date-picker" data-date-format="dd-M-yyyy" readonly="readonly">

                                    <span class="input-group-addon"><i class="fa fa-calendar bigger-110"></i></span>
                                   
                                </div>
                                <%--   <input name="txtYrConstruction" maxlength="4" onkeyup="this.value=this.value.replace(/[^\d]/,'');" id="txtYrConstruction"
                                    tabindex="34" class="form-control" />--%>
                            </div>
                        </div>
                    </div>
                </div>
                    </div>      
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Manager Care / Taker Details</h4>
                    <div class="clearfix"></div>
                    <div class="form-horizontal well well-sm custom_color no-border">
                        <div class="form-group">
                            <div class="row">
                                <label class="col-sm-2">Name<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <input name="txtManagerName" id="txtManagerName" tabindex="34" class="form-control" />
                                </div>
                                <label class="col-sm-2">Last Edu.Qualification</label>
                                <div class="col-sm-4">
                                    <input type="file" caption="Last Edu.Qualification" name="fileUploads" value="Last Edu.Qualification" class="form-control" tabindex="52">
                                </div>
                            </div>
                        </div>
                        <div class="form-group">
                            <div class="row">
                                <label class="col-sm-2">Address<sup class="requirred">*</sup></label>
                                <div class="col-sm-3">
                                    <textarea name="txtManagerAdd" rows="2" cols="2" id="txtManagerAdd" class="form-control" tabindex="33" maxlength="6" value=""></textarea>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <div class="row">
                    </div>
                </div>
                <div class="clearfix marginb-10"></div>
                <div class="box-section pd-15">
                    <h4 class="margntop0 pull-left">Land Details of the Entertainment Unit</h4>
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
                                                <input type="file" caption="Registration Deed" name="fileUploads"  value="Registration Deed" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Copy of Approved/Sanctioned Building Map and
 Site Layout Plan</td>
                                            <td>
                                                <input type="file" caption="Approved/Sactioned" name="fileUploads"  value="Sactioned" class="form-control" tabindex="48">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Copy of Mutation</td>
                                            <td>
                                                <input type="file" caption="Mutation" name="fileUploads"  value="Mutation" class="form-control" tabindex="50">
                                            </td>
                                        </tr>
                                        <tr class="clsDocDeptTourism">
                                            <td>Statutory Status of the Property(Private Ownership, Lease, Rented, Partnership, etc)</td>
                                            <td>
                                                <input type="file" caption="Statutory Status of the Property(Private Ownership Lease,Rented)" name="fileUploads" value="Statutory Status" class="form-control" tabindex="52">
                                            </td>
                                        </tr>
                                        <tr class="clsDocDeptTourism">
                                            <td>Deatils of Rates Charged by the Unit</td>
                                            <td>
                                                <input type="file" caption="Details of Rates Charged by the Unit" name="fileUploads"
                                                    value="Rate Charged" class="form-control" tabindex="52">
                                            </td>
                                        </tr>
                                        <tr class="clsDocDeptTourism">
                                            <td>Details of License</td>
                                            <td>
                                                <input type="file" caption="License" name="fileUploads"  value="License" class="form-control" tabindex="52">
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
                    <div class="form-horizontal well well-sm custom_color no-border">

                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-4">Details of Facilities Available in the Entertainment Unit</label>
                                <div class="col-sm-7">
                                    <select id="ddlFacilities1" class="ddlFacilities" multiple="multiple" required="required" name="ddlFacilities[]">
                                        <option value="Public Utilities">Public Utilities</option>
                                        <option value="Banquet Hall">Banquet Hall</option>
                                        <option value="Car Parking">Car Parking</option>
                                        <option value="Other Facilities">Other Facilities</option>
                                    </select>
                                    <div class="clearfix"></div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group">
                                <label class="col-sm-4">Category of Entertainment Unit<sup class="requirred">*</sup></label>
                                <div class="col-sm-4">
                                    <select id="ddlCategory" name="Category" class="form-control tool-select"  required="required"  onchange='CheckColors(this.value);'>
    <option value="0">Select Category of Entertainment Unit</option>
                                        <option value="Entertainment">Entertainment</option>
                                        <option value="Theme">Theme</option>
                                        <option value="Amusement Park">Amusement Park</option>
                                        <option value="Golf Course">Golf Course</option>
                                        <option value="RopeWay">RopeWay</option>
                                        <option value="Sound & Light Show">Sound & Light Show</option>
                                        <option value="Angling (Fishing)">Angling (Fishing)</option>
                                        <option value="Other">Other</option>
                                    </select>
                                </div>

                                    <div class="col-sm-3">
                                        <input type="text" name="txtCategoryOther" class="form-control" id="txtCategoryOther" style='display:none;'/>
                                        </div>
                                    <div class="clearfix"></div>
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
                                            <td>Copy of safety/secured related<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fuRegistrationDeed" value="Safety Secured" caption="Copy of saftey/secured related" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Copy of Audited Balance Sheets<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fuRegistrationDeed" value="Balance Sheet" caption="Audited balance sheets" class="form-control" tabindex="46">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Copy of Profit & Loss<span class="viewMandatory">*</span></td>
                                            <td>
                                                <input type="file" name="fuRegistrationDeed" value="Profit Loss" caption="Copy of Profit & Loss" class="form-control" tabindex="46">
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
                <div class="clearfix "></div>
                <div class="form-horizontal well well-sm custom_color no-border">
                    <div class="form-group">
                        <div class="col-md-12">
                            <div class="checkbox">
                                <h5 class="declaration">
                                    <input id="accept" name="accept" type="checkbox" value="Y" />
                                    I/We hereby declare that all the aforementioned information is true and correct to the
best of my/our knowledge and I/We are completely aware of the fact that under any
circumstances if any of the aforesaid information is found to be false / incorrect, my/our
registration can be cancelled/rejected.
Thus, we request you to kindly register my/our said Entertainment Unit under the
Jharkhand Tourist Trade & Registration Rules, 2020.
                                    <br />The Certification Fee will be Rs.3000/- for Registration only.
                                </h5>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="form-horizontal" style="text-align: center;">
                    <div class="form-group">
                        <div style="padding-top: 10px;">
                            <input type="submit" name="btnSubmit" foldername="EntertainmentFiles" style="display: none;" value="Submit" id="btnSubmit" tabindex="59" class="btn btn-success btn-sm">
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
            background-image: url('../img/waiting.gif'); /* your icon gif file path */
            background-repeat: no-repeat;
            background-color: #FFF;
            background-position: center;
        }
    </style>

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
            let lsCategory = null;
            if($('#txtCategoryOther').is(':visible'))
            {
                lsCategory = $('#txtCategoryOther').val();
            }
            else {
                lsCategory = $('#ddlCategory :selected').val();
            }
          
            let InputParams = {
                stName: $('#txtEntertainmentUnit').val(),
                stLocation: $('#ddlDistrict :selected').val(),
                stAddress: $('#txtAddress').val(),
                stLandLineNo: $('#txtLandLineNo').val(),
                stFax: $('#txtFaxNo').val(),
                stMobileNo: $('#txtMobileNo').val(),
                stEmail: $('#txtEmail').val(),
                stNameOwner: $('#txtOwnerName').val(),
                stPermantAddOwner: $('#txtOwnerPermanentAdd').val(),
                stCurrentAddOwner: $('#txtOwnerCurrentAdd').val(),
                stLandLineNoOwner: $('#txtOwnerTelephone').val(),
                stMobileNoOwner: $('#txtMobileNo').val(),
                stEmailOwner: $('#txtOwnerEmail').val(),
                stFaxOwner: $('#txtOwnerFax').val(),
                inYrConstruction: $('#txtYrConstruction').val(),
                dtStartDateUnit: $('#txtStartAccomUnit').val(),
                stManagerName: $('#txtManagerName').val(),
                stManagerAddress: $('#txtManagerAdd').val(),
                stFacilities: $('#ddlFacilities1 :selected').map((_, e) => e.value).get().toString(),
                stCategoryUnit:lsCategory,
                stApplicationType: "Entertainment",
                stAppPrefix: "EN",
                stFolderName: "EntertainmentFiles",
                dcAppFee: 3000.00
            };
            InputParams =
                {
                    "Applications": InputParams,
                    Documents
                };
            let loPostedData = JSON.stringify({ 'foRegistration': InputParams });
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
    <script>
        function validateForm() {
            let isSuccess = true;
            if (!BlankTextBox('txtEntertainmentUnit', 'Entertainment Unit')) {
                isSuccess = false;
            }
            
            else if (!ValidateDropdown('ddlDistrict', 'Location')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtAddress', 'Permanent Address')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtMobileNo', 'Mobile No')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtEmail', 'Email')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerName', 'Owner Name')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtOwnerCurrentAdd', 'Owner Current Address')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerPermanentAdd', 'Owner Permanent Address')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtOwnerEmail', 'Owner Email')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtYrConstruction', 'Year of Construction')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtStartAccomUnit', 'Date of starting of Entertainment Unit(For Old Units)')) {
                isSuccess = false;
            }
            else if (!BlankTextBox('txtManagerName', 'Manager Name')) {
                isSuccess = false;
            }

            else if (!BlankTextBox('txtManagerAdd', 'Manager Address')) {
                isSuccess = false;
            }
            else if ($('#txtCategoryOther').is(":visible")) {
                if (!BlankTextBox('txtCategoryOther', 'Category of Entertainment Unit')) {
                    isSuccess = false;
                }
            }
            else if (!ValidateDropdown('ddlCategory', 'Category of Entertainment Unit')) {
                {
                    isSuccess = false;
                }
            }
            else {
                if (isSuccess) {
                    $("input[type='file']").each(function () {
                        if ($(this).val() == '') {
                            sweetReqAlert($(this).attr('caption') + ' document is required');
                            isSuccess = false;
                            return false;
                        }
                    });
                }
            }
            return isSuccess;
        }
    </script>
    <script type="text/javascript">
function CheckColors(val){
    var element = document.getElementById('txtCategoryOther');
    if (val == 'Other') {
        element.style.display = 'block';
       // $('#ddlCategory').css('display', 'none');
    }
    else {
        element.style.display = 'none';
       // $('#ddlCategory').css('display', 'block');
    }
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

