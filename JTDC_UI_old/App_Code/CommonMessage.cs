using System.ComponentModel;
    /// <summary>
    /// Summary description for CommonMessage
    /// </summary>
    public enum CommonMessages
    {
        [Description("Data Saved successfully!")]
        Created = 1,
        [Description("Data Updated successfully!")]
        Updated = 2,
        [Description("Data Deleted successfully!")]
        Deleted = 3,
        [Description("Duplicate Record!")]
        AlreadyExists = 4,
        [Description("Dependency record exists!")]
        DependencyRecord = 5,
        [Description("Transaction error occured.")]
        TransactionError = 59,
        [Description("Data archived successfully!")]
        Archive = 6,
        [Description("Data extracted successfully!")]
        Extract = 7,
        [Description("Alert send successfully!")]
        Alert = 8,
        [Description("Please select at least one checkbox !")]
        CheckBoxNotSelected=9,
        [Description("Visitor Blocked successfully!")]
        VBlock = 10,
        //9
        [Description("Visitor Unblocked successfully!")]
        VUBlock = 11,
        //10
        [Description("Visitor Updated successfully!")]
        VUpdate = 12,
        [Description("EmailId already exist.Enter another !")]
        EmailDuplicacy = 13,
        [Description("Approved Successfully !")]
        Approve = 14,
        [Description("Rejected Successfully !")]
        Reject  = 15,
        //11
        [Description("Invalid UserName or EmailId !")]
        InvalidCre = 16,

        [Description("Password has already sent to your emailId !")]
        ForgotPass = 17,

        [Description(" UserId and Password has already sent to your Mobile Number !")]
        Mobile = 18,
        [Description("UserId and Password has already sent to your emailId !")]
        EmailId = 19,

        // Added by Sonasri on 15-May-2017 for Sound and Light Module
        [Description("Duplicate Show name found against Unit name !")]
        ShowId = 20,
        [Description("In This Time other Show of this Unit has been planned !")]
        TimeId = 21,
        [Description("Against This Show Tickets are Booked.So you could not delete it !")]
        ShowDeleteId = 22,
        //----

        //----------------------------------- Tender Messages ----------------------------------------------

        [Description("Tender No. already Finished!")]
        AlreadyFinished = 700,
        [Description("Tender No. already Exists!")]
        AlreadyExistsTender = 701,
        [Description("Tender No. already Exits in other cover!")]
        AlreadyExistsinOther = 702,
        [Description("Tender No. Authorized Successfully!")]
        AuthorizedTender = 703,
        [Description("Tender Opened Successfully!")]
        AuthenticateTender = 704,
        [Description("Tender for General Cover Authenticated Successfully!")]
        GeneralTender = 705,
        [Description("Tender for Technical Cover Authenticated Successfully!")]
        TechTender = 706,
        [Description("Tender for Cost Cover Authenticated Successfully!")]
        CostTender = 707,
        [Description("Tender Cancelled Successfully!")]
        CancelTender = 708,
        [Description("EMD Authorized Successfully!")]
        EMDAuth = 709,
        [Description("EMD Rejected Successfully!")]
        EMDRejected = 710,
        [Description("BOQ Authorized Successfully!")]
        BOQAuth = 711,
        [Description("BOQ Rejected Successfully!")]
        BOQRejected = 712,
        [Description("Tender Disqualified!")]
        Disqualify = 713,
        [Description("Approved Successfully!")]
        Approved = 714,
        [Description("Detached Successfully!")]
        Detached = 715,
        [Description("No Files are there!")]
        NoFiles = 716,
        [Description("EMD Paid Successfully!")]
        EMDPay = 717,
        [Description("BOQ Paid Successfully!")]
        BOQPay = 718,
        //------------------- for Website -------------------------
        [Description("User Id Not Available!")]
        NotAvailable = 719,
        [Description("Registration Completed!")]
        RegistrationCompleted = 721,
        [Description("User Id Available!")]
        Available = 722,
        [Description("Password Changed Successfully!")]
        PasswordChanged = 723,
        //--------------------------------------End of Tender Messages ----------------------------------------
        //---------------------------------------------------------Transport-----------------------------------
        [Description("Payment Already Completed!")]
        Payment = 250,
        [Description("Booking can not be cancel!")]
        Cancel = 251,
        [Description("Booking cancelled successfully !")]
        CancelCompleted = 252,
        [Description("Invoice generate successfully !")]
        Invoice = 253,
        [Description("Payment successfully !")]
        Payment1 = 254,
        [Description("Duplicate Document No !")]
        DuplicateDocNo = 255,
        [Description("Booking confirmed successfully!")]
        Confirmation = 256,
        [Description("Vehicle has been allotted successfully!")]
        Allotted = 257,
        [Description("Transporter has been tagged successfully!")]
        Tagged = 258,
        [Description("Duplicate Route Name!")]
        DuplicateRoute = 259,
        [Description("Duplicate Bus No.!")]
        DuplicateBusNo = 260,
        [Description("Driver has been tagged successfully!")]
        DriverNo = 261,
        [Description("Category Name already exists !")]
        DuplicateCategoryName = 262,
        [Description("SubCategory Name already exists !")]
        DuplicateSubCategoryName = 263,

        [Description("Duplicate Agreement No !")]
        DuplicateAgreementNo = 264,
        [Description("Duplicate Fax No !")]
        DuplicateFaxNo = 265,
        [Description("Duplicate IFSC No !")]
        DuplicateIIFSCNo = 266,
        [Description("Duplicate Email Id !")]
        DuplicateEmail = 267,
        [Description("Duplicate Account No !")]
        DuplicateAccNo = 268,
        [Description("Out Station Rate is already exists !")]
        OutStationRate = 269,
        //---------------------------------------------------------------------------------------
        //----------------------------------- Messages related to Hotel Management module----------------------------------------------
        [Description("Booking Cancelled successfully !")]
        CancelBooking = 500,
        [Description("Booking cancellation approved succesfully !")]
        ApprovedCancelBooking = 501,
        [Description("Booking cancellation Payment Refunded successfully !")]
        CancelBookingPayment = 502,
        [Description("Booking Extended successfully !")]
        ExtendOnlineHotelBooking = 503,
        [Description("Resturant Invoice Generated successfully !")]
        ResturantInvoice = 504,
        //--------------------------------------End of Hotel Management Messages ----------------------------------------

        //----------------------------------- Messages related to Property Management module----------------------------------------------
        [Description("Property Transfered successfully !")]
        TransferProperty = 550,
        [Description("Transfer date should not be less/greater than the existing Agreement Period !")]
        TransferPropertyDateNotWithinAgreementPeriod = 551,
        [Description("Transfer date should not be less than / equal to the last payment date !")]
        TransferPropertyDateGreaterThenLastPayment = 552,
        [Description("Agreement period should be greater than Transfer date !")]
        AgreementPeriodGreaterThanTransferDate = 553,
        [Description("New Payment Configuration is not created for a defaulter Licence Holder !")]
        DefaulterLesseeCannotTakeAnotherLicenseAgreement = 554,
        [Description("Shop ownership is not in the allowed agreement period !")]
        InvalidOwnershipAgreementPeriod = 555,
        [Description("Transfer date should not be less than previous Transfer date !")]
        TrnsfrDtNotlessPrvs = 556,
        [Description("Duplicate Agreement Period Exist !")]
        DuplicateAgrmntPeriod = 557,
        [Description("Duplicate Mobile No. !")]
        DuplicateMobileNo = 558,
        [Description("Duplicate Email-Id !")]
        DuplicateEmailId = 559,
        [Description("Duplicate Address !")]
        DuplicateAddress = 560,
        //--------------------------------------End of Property Management Messages ----------------------------------------
        //
        [Description("Agent Successfully Unblocked !")]
        Unblock = 801,
        [Description("Agent Successfully Blocked !")]
        Block = 802,

        //--------------------------------------Affiliation Messages ----------------------------------------

        [Description("Rejected Successfully !")]
        AffiliationReject = 600,
        [Description("Blocked Successfully !")]
        AffiliationBlocked = 601,
        [Description("Unblocked Successfully !")]
        AffiliationUnblocked = 602,
        [Description("Approved Successfully !")]
        AffiliationApproved = 603,
        [Description("Fee already configured !")]
        AffiliationFee = 604,
        [Description("Issued Order Successfully !")]
        IssueOrder = 605,
        [Description("Application is Verified and Contract Assigned Successfully !")]
        ContractAssign = 606,
        [Description("Paymentlink has been reactivated Successfully !")]
        Reactivepay = 607,
        [Description("Permission given successfully !")]
        Permission = 608,
        [Description("Refunded Successfully !")]
        Refunded = 609,
        //--------------------------------------Tour Management Messages (150) ----------------------------------------
        [Description("Package Booked successfully !")]
        PackageBook = 150,
        [Description("Invoice generate successfully !")]
        Invoicee = 153,
        [Description("Your package booking is confirmed !")]
        PaymentT = 152,
        [Description(" You have cancelled your TourPackage booking sucessfully. Action will be taken with in 7 working days. !")]
        offCancel = 154,
        [Description("Local Sight Seeing is booked successfully !")]
        LocalSiteBooking = 155,
        [Description(" You have cancelled your Local Sight Seeing booking sucessfully. Action will be taken with in 7 working days. !")]
        offLocalCancel = 156,

        [Description("Existing Booking Dates Not Comming Under the Choosen Valid dates.Please Change Validity Dates !")]
        CheckValiddate= 157,
        [Description("Show Booked successfully !")]
        ShowBook = 158,
        [Description("Cheque/DD/Reference No. is used before !")]
        DupDDNo = 159,
        //--------------------------------------Tax/Revenue (650) -----------------------------------------------------------
        [Description("Effective from date should not be less than or equal to the existing effective from Date !")]
        LessEffectiveFromDate = 650,
        [Description("Effective from date should not be less than or equal to the Previous existing Effective To Date !")]
        EfctDtLesEqalPrevDate = 651,
        [Description("Effective from date should not be less than or equal to Commission Invoice Date !")]
        InvcDtGrterThanfctDt = 652,

    }
 

