using System.ComponentModel;
namespace JTDC_PHP.CustomClass
{
    /// <summary>
    /// Summary description for CommonMessage
    /// </summary>
    public enum CommonMessages
    {
        [Description("Data Saved successfully!")]   
        Created = 1,
        [Description("Data updated successfully!")]
        Updated = 2,
        [Description("Data deleted successfully!")]
        Deleted = 3,
        [Description("Duplicate Record!")]
        AlreadyExists = 4,
        [Description("Dependency record exists!")]
        DependencyRecord = 5,
        [Description("Transaction error occured.")]
        TransactionError = 59,
        [Description("Username already exist!")]
        UsernameExists = 7,
        [Description("Username available!")]//Username doesnot exits means it can be used.
        UsernameNotExists = 8,
        [Description("Valid User name or Password!")]
        ValidUser = 9,
        [Description("Invalid User name or Password!")]
        InvalidUser = 10,
        [Description("You have registered successfully. User name & Password will send to your emailId!")]
        RegistrationSuccess = 11,
        [Description("Password changed Successfully!")]
        ChangePassword = 12,
        [Description("Current password is wrong!")]
        CheckPassword = 13,
        [Description("EmailId already exists!")]
        EmailExists = 14,
        [Description("EmailId available!")] //Emailid doesnot exits means it can be used.
        EmailNotExists = 15,
        [Description("Valid Username or EmailId!")]
        UsernameEmailExists = 16,
        [Description("Invalid Username or EmailId!")]
        UsernameEmailNotExists = 17,
        [Description("Username and EmailId is matched!")]
        ForgetPassMsg = 18,
        [Description("Your password changed successfully!")]
        ForgetPass = 19,
        [Description("Current Password and Old Password can't be same!")]
        CurrentOldPass = 20,
        [Description("Profile updated successfully!")]
        UpdateProfile = 21,
        [Description("Affiliation submitted successfully!")]
        Affiliation = 22,
        [Description("Mobile No. already exists!")]
        MobileExistsAff = 23,
        [Description("Mobile No. Available!")]
        MobileAvailable = 35,
        [Description("Landline Number already exists!")]
        LandLineExistsAff = 24,
        [Description("You have registered successfully!")]
        AgencyReg = 25,
        [Description("Duplicate IFSC No !")]
        DuplicateIIFSCNo = 26,
        [Description("Error Occured !")]
        Error = 27,
        [Description("Aadhaar card No already exists!")]
        AadhaarExistsAff = 28,
        [Description("GSTIN No already exists!")]
        GSTINExistsAff = 29,
        [Description("PAN Card Document No already exists!")]
        PANExistsAff = 30,
        [Description("Account No already exists!")]
        AccountExistsAff = 31,
        [Description("Labour License Document No already exists!")]
        LabourExistsAff = 32,
        [Description("No Duplicacy Found!")]
        Duplicacy = 33,
        //--------------------------------------Affiliation Messages ----------------------------------------

        [Description("Rejected Successfully !")]
        AffiliationReject = 600,
        [Description("Blocked Successfully !")]
        AffiliationBlocked = 601,
        [Description("Unblocked Successfully !")]
        AffiliationUnblocked = 602,
        [Description("Approved Successfully !")]
        AffiliationApproved = 603,
        [Description("Payment paid Successfully !")]
        AffiliationPay = 604,
        [Description("Your profile has already been updated !")]
        profile = 605,
        [Description("Renewal is applied successfully !")]
        Renewal = 606,
       
        //--------------------------------------Tour Management Messages (150) ----------------------------------------
        [Description("Package Booked successfully !")]
        PackageBook = 150,
        [Description("Invoice generate successfully !")]
        Invoicee = 153,
        [Description("Payment successfully !")]
        PaymentT = 152,
       

    }
  
}
