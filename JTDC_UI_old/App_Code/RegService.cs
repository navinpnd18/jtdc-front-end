using Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.Web.Services;
/// <summary>
/// Summary description for Registration
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class RegService : System.Web.Services.WebService
{

    public RegService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }


    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public string SaveRegistration(RegEntity.Registration foRegistration)
    {
        //"AccomodationFiles"
        string lsMsg = null;
        UploadFile_DB(foRegistration.Documents, foRegistration.Applications.stFolderName);
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_stName", CommonHelper.CheckDBNullValue(foRegistration.Applications.stName));
            loParam.Add("@P_stLocation", CommonHelper.CheckDBNullValue(foRegistration.Applications.stLocation));
            loParam.Add("@P_stMobileNo", CommonHelper.CheckDBNullValue(foRegistration.Applications.stMobileNo));
            loParam.Add("@P_stFax", CommonHelper.CheckDBNullValue(foRegistration.Applications.stFax));
            loParam.Add("@P_stEmail", CommonHelper.CheckDBNullValue(foRegistration.Applications.stEmail));
            loParam.Add("@P_stLandLineNo", CommonHelper.CheckDBNullValue(foRegistration.Applications.stLandLineNo));
            loParam.Add("@P_stAddress", CommonHelper.CheckDBNullValue(foRegistration.Applications.stAddress));
            loParam.Add("@P_stPermantAdd", CommonHelper.CheckDBNullValue(foRegistration.Applications.stPermantAdd));
            loParam.Add("@P_stCurrentAdd", CommonHelper.CheckDBNullValue(foRegistration.Applications.stCurrentAdd));

            loParam.Add("@P_stAdharCardNo", CommonHelper.CheckDBNullValue(foRegistration.Applications.stAdharCardNo));
            loParam.Add("@P_stPanCardNo", CommonHelper.CheckDBNullValue(foRegistration.Applications.stPanCardNo));

            loParam.Add("@P_bIsAffilated", CommonHelper.CheckDBNullValue(foRegistration.Applications.bIsAffilated));
            loParam.Add("@P_inSizeOffice", CommonHelper.CheckDBNullValue(foRegistration.Applications.inSizeOffice));
            loParam.Add("@P_inAreaSqUnit", CommonHelper.CheckDBNullValue(foRegistration.Applications.inAreaSqUnit));
            loParam.Add("@P_stOfficeLocationArea", CommonHelper.CheckDBNullValue(foRegistration.Applications.stOfficeLocationArea));
            loParam.Add("@P_inOfficeReceptionArea", CommonHelper.CheckDBNullValue(foRegistration.Applications.inOfficeReceptionArea));
            loParam.Add("@P_bIsOfficeToiletFacility", CommonHelper.CheckDBNullValue(foRegistration.Applications.bIsOfficeToiletFacility));

            loParam.Add("@P_inYrConstruction", CommonHelper.CheckDBNullValue(foRegistration.Applications.inYrConstruction));
            loParam.Add("@P_dtStartDateUnit", CommonHelper.CheckDBNullValue(foRegistration.Applications.dtStartDateUnit));
            loParam.Add("@P_stActivities", CommonHelper.CheckDBNullValue(foRegistration.Applications.stActivities));
            loParam.Add("@P_stCategoryUnit", CommonHelper.CheckDBNullValue(foRegistration.Applications.stCategoryUnit));

            loParam.Add("@P_stStatutoryPos", CommonHelper.CheckDBNullValue(foRegistration.Applications.stStatutoryPos));

            loParam.Add("@P_bitRented", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitRented));
            loParam.Add("@P_stAreaApplied", CommonHelper.CheckDBNullValue(foRegistration.Applications.stAreaApplied));


            loParam.Add("@P_bitHindiSpeak", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitHindiSpeak));

            loParam.Add("@P_bitHindiWrite", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitHindiWrite));

            loParam.Add("@P_bitHindiRead", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitHindiRead));
            loParam.Add("@P_bitEngSpeak", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitEngSpeak));
            loParam.Add("@P_bitEngWrite", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitEngWrite));
            loParam.Add("@P_bitEngRead", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitEngRead));
            loParam.Add("@P_stOther1Lang", CommonHelper.CheckDBNullValue(foRegistration.Applications.stOther1Lang));
            loParam.Add("@P_bitOther1Speak", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitOther1Speak));
            loParam.Add("@P_bitOther1Write", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitOther1Write));
            loParam.Add("@P_bitOther1Read", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitOther1Write));
            loParam.Add("@P_stOther2Lang", CommonHelper.CheckDBNullValue(foRegistration.Applications.stOther2Lang)); 
            loParam.Add("@P_bitOther2Speak" , CommonHelper.CheckDBNullValue(foRegistration.Applications.bitOther2Speak));
            loParam.Add("@P_bitOther2Write", CommonHelper.CheckDBNullValue(foRegistration.Applications.bitOther1Write));
            loParam.Add("@P_bitOther2Read" , CommonHelper.CheckDBNullValue(foRegistration.Applications.bitOther1Read));



            //BEGIN Company / Firm Details
            loParam.Add("@P_stNameFirm", CommonHelper.CheckDBNullValue(foRegistration.Applications.stNameFirm));
            loParam.Add("@P_stRegNoFirm", CommonHelper.CheckDBNullValue(foRegistration.Applications.stRegNoFirm));
            loParam.Add("@P_stGstNoFirm", CommonHelper.CheckDBNullValue(foRegistration.Applications.stGstNoFirm));
            loParam.Add("@P_stPanNoFirm", CommonHelper.CheckDBNullValue(foRegistration.Applications.stPanNoFirm));

            //END Company / Firm Details 

            loParam.Add("@P_stNameOwner", CommonHelper.CheckDBNullValue(foRegistration.Applications.stNameOwner));
            loParam.Add("@P_stPanNoOwner", CommonHelper.CheckDBNullValue(foRegistration.Applications.stPanNoOwner));
            loParam.Add("@P_stFaxOwner", CommonHelper.CheckDBNullValue(foRegistration.Applications.stFaxOwner));
            loParam.Add("@P_stLandLineNoOwner", CommonHelper.CheckDBNullValue(foRegistration.Applications.stLandLineNoOwner));

            loParam.Add("@P_stPermantAddOwner", CommonHelper.CheckDBNullValue(foRegistration.Applications.stPermantAddOwner));
            loParam.Add("@P_stCurrentAddOwner", CommonHelper.CheckDBNullValue(foRegistration.Applications.stCurrentAddOwner));
            loParam.Add("@P_stMobileNoOwner", CommonHelper.CheckDBNullValue(foRegistration.Applications.stMobileNoOwner));
            loParam.Add("@P_stEmailOwner", CommonHelper.CheckDBNullValue(foRegistration.Applications.stEmailOwner));

            if (foRegistration.Applications.dtDOB==null)
            loParam.Add("@P_dtDOB",DBNull.Value);
            else
            loParam.Add("@P_dtDOB", foRegistration.Applications.dtDOB);


            loParam.Add("@P_dcAppFee", foRegistration.Applications.dcAppFee);


            //Manager / Care Taker Details

            loParam.Add("@P_stManagerName", CommonHelper.CheckDBNullValue(foRegistration.Applications.stManagerName));
            loParam.Add("@P_stManagerAddress", CommonHelper.CheckDBNullValue(foRegistration.Applications.stManagerAddress));

            loParam.Add("@P_stApplicationType", CommonHelper.CheckDBNullValue(foRegistration.Applications.stApplicationType));
            loParam.Add("@P_stAppPrefix", CommonHelper.CheckDBNullValue(foRegistration.Applications.stAppPrefix));

            loParam.Add("@P_stLocalParticipation", CommonHelper.CheckDBNullValue(foRegistration.Applications.stLocalParticipation));
            if (foRegistration.Documents == null)
            {
                loParam.Add("@P_XML_Documents", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Documents", CommonHelper.SerializeToXMLString(foRegistration.Documents));
            }
            if (foRegistration.Accom == null)
            {
                loParam.Add("@P_XML_Accom", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Accom", CommonHelper.SerializeToXMLString(foRegistration.Accom));
            }
            lsMsg = dal.ExecuteSP("usp_SaveApplications", loParam, "@P_MsgOut");
        }
        return lsMsg;
    }
    private void UploadFile_DB(dynamic foDocuments, string fsFolderName)
    {
        string lsMsg = "", lsPath2 = null;
        string lsPath1 = Server.MapPath("~/Registration/temp");
        if (!Directory.Exists("~/Registration/" + fsFolderName))
        {
            Directory.CreateDirectory(Server.MapPath("~/Registration/" + fsFolderName));
            lsPath2 = Server.MapPath("~/Registration/" + fsFolderName);
        }
        foreach (var loData in foDocuments)
        {
            // Move the file.  
            File.Move(lsPath1 + "/" + loData.stDocName, lsPath2 + "/" + loData.stDocName);
            if (File.Exists(lsPath1 + "/" + loData.stDocName))
                File.Delete(lsPath1 + "/" + loData.stDocName);
        }
    }

    [WebMethod]
    public string SaveTravelAgent(RegEntity.TravelAgentReg foRegistration)
    {
        string lsMsg = "", lsPath2 = null;
        string lsPath1 = Server.MapPath("~/Registration/temp");
        if (!Directory.Exists("~/Registration/TravelAgentFiles"))
        {
            Directory.CreateDirectory(Server.MapPath("~/Registration/TravelAgentFiles"));
            lsPath2 = Server.MapPath("~/Registration/TravelAgentFiles");
        }
        foreach (var loData in foRegistration.Documents)
        {
            // Move the file.  
            File.Move(lsPath1 + "/" + loData.stDocName, lsPath2 + "/" + loData.stDocName);
            if (File.Exists(lsPath1 + "/" + loData.stDocName))
                File.Delete(lsPath1 + "/" + loData.stDocName);
        }
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_bIsAffilated", foRegistration.TravelAgeDetails.bIsAffilated);
            loParam.Add("@P_stName", foRegistration.TravelAgeDetails.stName);
            loParam.Add("@P_stLocation", foRegistration.TravelAgeDetails.stLocation);
            loParam.Add("@P_stFax", foRegistration.TravelAgeDetails.stFax);
            loParam.Add("@P_stMobileNo", foRegistration.TravelAgeDetails.stMobileNo);
            loParam.Add("@P_stEmail", foRegistration.TravelAgeDetails.stEmail);
            loParam.Add("@P_stLandLineNo", foRegistration.TravelAgeDetails.stLandLineNo);
            loParam.Add("@P_stAddress", foRegistration.TravelAgeDetails.stAddress);
            loParam.Add("@P_inSize", foRegistration.TravelAgeDetails.inSize);
            loParam.Add("@P_inAreaSqUnit", foRegistration.TravelAgeDetails.inAreaSqUnit);
            loParam.Add("@P_stOfficeLocationArea", foRegistration.TravelAgeDetails.stOfficeLocationArea);
            loParam.Add("@P_inOfficeReceptionArea", foRegistration.TravelAgeDetails.inOfficeReceptionArea);
            loParam.Add("@P_bIsOfficeToiletFacility", foRegistration.TravelAgeDetails.bIsOfficeToiletFacility);
            loParam.Add("@P_dtStartDateUnit", foRegistration.TravelAgeDetails.dtStartDateUnit);
            loParam.Add("@P_stActivities", foRegistration.TravelAgeDetails.stActivities);
            loParam.Add("@P_stStatutoryPos", foRegistration.TravelAgeDetails.stStatutoryPos);
            loParam.Add("@P_stCompanyName", foRegistration.TravelAgeDetails.stFirmName);
            loParam.Add("@P_stRegNoFirm", foRegistration.TravelAgeDetails.stRegNoFirm);
            loParam.Add("@P_stGstNoFirm", foRegistration.TravelAgeDetails.stGstNoFirm);
            loParam.Add("@P_stPanNoFirm", foRegistration.TravelAgeDetails.stPanNoFirm);
            loParam.Add("@P_stOtherFirm", foRegistration.TravelAgeDetails.stOtherFirm);
            //Partner / Owner / Director Details

            loParam.Add("@P_stNameOwner", foRegistration.TravelAgeDetails.stNameOwner);
            loParam.Add("@P_stPanNoOwner", foRegistration.TravelAgeDetails.stPanNoOwner);
            loParam.Add("@P_stPermantAddOwner", foRegistration.TravelAgeDetails.stPermantAddOwner);
            loParam.Add("@P_stCurrentAddOwner", foRegistration.TravelAgeDetails.stCurrentAddOwner);
            loParam.Add("@P_stMobileNoOwner", foRegistration.TravelAgeDetails.stMobileNoOwner);
            loParam.Add("@P_stEmailOwner", foRegistration.TravelAgeDetails.stEmailOwner);
            loParam.Add("@P_stLocalParticipation", foRegistration.TravelAgeDetails.stLocalParticipation);
            loParam.Add("@P_dcAppFee", 3000.00);

            if (foRegistration.Documents == null)
            {
                loParam.Add("@P_XML_Documents", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Documents", CommonHelper.SerializeToXMLString(foRegistration.Documents));
            }
            lsMsg = dal.ExecuteSP("usp_SaveTravelAgent", loParam, "@P_MsgOut");
        }
        return lsMsg;
    }
    [WebMethod]
    public string SaveEntertainment(RegEntity.EntertainmentReg foRegistration)
    {
        string lsMsg = "", lsPath2 = null;
        string lsPath1 = Server.MapPath("~/Registration/temp");
        if (!Directory.Exists("~/Registration/EntertainmentFiles"))
        {
            Directory.CreateDirectory(Server.MapPath("~/Registration/EntertainmentFiles"));
            lsPath2 = Server.MapPath("~/Registration/EntertainmentFiles");
        }
        foreach (var loData in foRegistration.Documents)
        {
            // Move the file.  
            File.Move(lsPath1 + "/" + loData.stDocName, lsPath2 + "/" + loData.stDocName);
            if (File.Exists(lsPath1 + "/" + loData.stDocName))
                File.Delete(lsPath1 + "/" + loData.stDocName);
        }
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_stEntertainmentUnit", foRegistration.EntertainmentDetails.stEntertainmentUnit);
            loParam.Add("@P_stAddress", foRegistration.EntertainmentDetails.stAddress);
            loParam.Add("@P_stLandLineNo", foRegistration.EntertainmentDetails.stLandLineNo);
            loParam.Add("@P_stFax", foRegistration.EntertainmentDetails.stFax);
            loParam.Add("@P_stMobileNo", foRegistration.EntertainmentDetails.stMobileNo);
            loParam.Add("@P_stEmail", foRegistration.EntertainmentDetails.stEmail);
            loParam.Add("@P_stNameOwner", foRegistration.EntertainmentDetails.stOwnerName);
            loParam.Add("@P_stPermantAddOwner", foRegistration.EntertainmentDetails.stPermantAddOwner);
            loParam.Add("@P_stCurrentAddOwner", foRegistration.EntertainmentDetails.stCurrentAddOwner);
            loParam.Add("@P_stMobileNoOwner", foRegistration.EntertainmentDetails.stMobileNoOwner);
            loParam.Add("@P_stLandLineNoOwner", foRegistration.EntertainmentDetails.stLandLineNoOwner);
            loParam.Add("@P_stEmailOwner", foRegistration.EntertainmentDetails.stEmailOwner);
            loParam.Add("@P_stFaxOwner", foRegistration.EntertainmentDetails.stFaxOwner);
            loParam.Add("@P_stManagerName", foRegistration.EntertainmentDetails.stManagerName);
            loParam.Add("@P_stManagerAddress", foRegistration.EntertainmentDetails.stManagerAddress);
            loParam.Add("@P_inYrConstruction", foRegistration.EntertainmentDetails.inYrConstruction);
            loParam.Add("@P_dtStartDateUnit", foRegistration.EntertainmentDetails.dtStartDateUnit);
            loParam.Add("@P_stFacilities", foRegistration.EntertainmentDetails.stFacilities);
            loParam.Add("@P_stCategoryEntertainment", foRegistration.EntertainmentDetails.stCategoryEntertainment);
            if (foRegistration.Documents == null)
            {
                loParam.Add("@P_XML_Documents", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Documents", CommonHelper.SerializeToXMLString(foRegistration.Documents));
            }
            lsMsg = dal.ExecuteSP("usp_SaveEntertainment", loParam, "@P_MsgOut");
        }
        return lsMsg;
    }
    [WebMethod]
    public string SaveTourism(RegEntity.TourismReg foRegistration)
    {
        string lsMsg = "", lsPath2 = null;
        string lsPath1 = Server.MapPath("~/Registration/temp");
        if (!Directory.Exists("~/Registration/TourismFiles"))
        {
            Directory.CreateDirectory(Server.MapPath("~/Registration/TourismFiles"));
            lsPath2 = Server.MapPath("~/Registration/TourismFiles");
        }
        foreach (var loData in foRegistration.Documents)
        {
            // Move the file.  
            File.Move(lsPath1 + "/" + loData.stDocName, lsPath2 + "/" + loData.stDocName);
            if (File.Exists(lsPath1 + "/" + loData.stDocName))
                File.Delete(lsPath1 + "/" + loData.stDocName);
        }
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_stTourismUnit", foRegistration.TourismDetails.stTourismUnit);
            loParam.Add("@P_stPermantAddress", foRegistration.TourismDetails.stPermantAddress);
            loParam.Add("@P_stCurrentAddress", foRegistration.TourismDetails.stCurrentAddress);
            loParam.Add("@P_stLandLineNo", foRegistration.TourismDetails.stLandLineNo);
            loParam.Add("@P_stFax", foRegistration.TourismDetails.stFax);
            loParam.Add("@P_stMobileNo", foRegistration.TourismDetails.stMobileNo);
            loParam.Add("@P_stEmail", foRegistration.TourismDetails.stEmail);
            loParam.Add("@P_stCompanyName", foRegistration.TourismDetails.stCompanyName);
            loParam.Add("@P_stNameOwner", foRegistration.TourismDetails.stOwnerName);
            loParam.Add("@P_stPanNoOwner", foRegistration.TourismDetails.stPanNoOwner);
            loParam.Add("@P_stPermantAddOwner", foRegistration.TourismDetails.stPermantAddOwner);
            loParam.Add("@P_stOwnerCurrentAdd", foRegistration.TourismDetails.stCurrentAddOwner);
            loParam.Add("@P_stOwnerMobileNo", foRegistration.TourismDetails.stMobileNoOwner);
            loParam.Add("@P_stOwnerTelephone", foRegistration.TourismDetails.stOwnerTelephone);
            loParam.Add("@P_stEmailOwner", foRegistration.TourismDetails.stEmailOwner);
            loParam.Add("@P_stFaxOwner", foRegistration.TourismDetails.stFaxOwner);
            loParam.Add("@P_stManagerName", foRegistration.TourismDetails.stManagerName);
            loParam.Add("@P_stManagerAddress", foRegistration.TourismDetails.stManagerAddress);
            loParam.Add("@P_stOfficeLocationArea", foRegistration.TourismDetails.stOfficeLocationArea);
            loParam.Add("@P_inOfficeReceptionArea", foRegistration.TourismDetails.inOfficeReceptionArea);
            loParam.Add("@P_stOfficeToiletFacility", foRegistration.TourismDetails.stOfficeToiletFacility);
            loParam.Add("@P_dtStartDateUnit", foRegistration.TourismDetails.dtStartDateUnit);
            loParam.Add("@P_stCategoryAdventure", foRegistration.TourismDetails.stCategoryAdventure);
            if (foRegistration.Documents == null)
            {
                loParam.Add("@P_XML_Documents", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Documents", CommonHelper.SerializeToXMLString(foRegistration.Documents));
            }
            lsMsg = dal.ExecuteSP("usp_TourismReg", loParam, "@P_MsgOut");
        }
        return lsMsg;
    }

    [WebMethod]
    public string SaveTourOperator(RegEntity.TourOperatorReg foRegistration)
    {
        string lsMsg = "", lsPath2 = null;
        string lsPath1 = Server.MapPath("~/Registration/temp");
        if (!Directory.Exists("~/Registration/TourOperatorFiles"))
        {
            Directory.CreateDirectory(Server.MapPath("~/Registration/TourOperatorFiles"));
            lsPath2 = Server.MapPath("~/Registration/TourOperatorFiles");
        }
        foreach (var loData in foRegistration.Documents)
        {
            File.Move(lsPath1 + "/" + loData.stDocName, lsPath2 + "/" + loData.stDocName);
            if (File.Exists(lsPath1 + "/" + loData.stDocName))
                File.Delete(lsPath1 + "/" + loData.stDocName);
        }
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_stTourOperatorUnit", foRegistration.TourOperatorDetails.stTourOperatorUnit);
            loParam.Add("@P_stPermantAddress", foRegistration.TourOperatorDetails.stPermantAddress);
            loParam.Add("@P_stLandLineNo", foRegistration.TourOperatorDetails.stLandLineNo);
            loParam.Add("@P_stFax", foRegistration.TourOperatorDetails.stFax);
            loParam.Add("@P_stMobileNo", foRegistration.TourOperatorDetails.stMobileNo);
            loParam.Add("@P_stEmail", foRegistration.TourOperatorDetails.stEmail);
            loParam.Add("@P_stNameOwner", foRegistration.TourOperatorDetails.stOwnerName);
            loParam.Add("@P_stPanNoOwner", foRegistration.TourOperatorDetails.stPanNoOwner);
            loParam.Add("@P_stPermantAddOwner", foRegistration.TourOperatorDetails.stPermantAddOwner);
            loParam.Add("@P_stOwnerCurrentAdd", foRegistration.TourOperatorDetails.stCurrentAddOwner);
            loParam.Add("@P_stOwnerMobileNo", foRegistration.TourOperatorDetails.stMobileNoOwner);
            loParam.Add("@P_stOwnerTelephone", foRegistration.TourOperatorDetails.stOwnerTelephone);
            loParam.Add("@P_stEmailOwner", foRegistration.TourOperatorDetails.stEmailOwner);
            loParam.Add("@P_stFaxOwner", foRegistration.TourOperatorDetails.stFaxOwner);
            loParam.Add("@P_inOfficeArea", foRegistration.TourOperatorDetails.inOfficeArea);
            loParam.Add("@P_stOfficeLocationArea", foRegistration.TourOperatorDetails.stOfficeLocationArea);
            loParam.Add("@P_inOfficeReceptionArea", foRegistration.TourOperatorDetails.inOfficeReceptionArea);
            loParam.Add("@P_stOfficeToiletFacility", foRegistration.TourOperatorDetails.stOfficeToiletFacility);
            loParam.Add("@P_dtStartDateUnit", foRegistration.TourOperatorDetails.dtStartDateUnit);
            loParam.Add("@P_stActivities", foRegistration.TourOperatorDetails.stActivities);
            if (foRegistration.Documents == null)
            {
                loParam.Add("@P_XML_Documents", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Documents", CommonHelper.SerializeToXMLString(foRegistration.Documents));
            }
            lsMsg = dal.ExecuteSP("usp_TourOperatorReg", loParam, "@P_MsgOut");
        }
        return lsMsg;
    }
    [WebMethod]
    public string SaveTourGuide(RegEntity.TourGuideReg foRegistration)
    {
        string lsMsg = "", lsPath2 = null;
        string lsPath1 = Server.MapPath("~/Registration/temp");
        if (!Directory.Exists("~/Registration/TourGuideFiles"))
        {
            Directory.CreateDirectory(Server.MapPath("~/Registration/TourGuideFiles"));
            lsPath2 = Server.MapPath("~/Registration/TourGuideFiles");
        }
        foreach (var loData in foRegistration.Documents)
        {
            // Move the file.  
            File.Move(lsPath1 + "/" + loData.stDocName, lsPath2 + "/" + loData.stDocName);
            if (File.Exists(lsPath1 + "/" + loData.stDocName))
                File.Delete(lsPath1 + "/" + loData.stDocName);
        }
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@p_stName", foRegistration.TourGuideDetails.stName);
            loParam.Add("@P_dtDOB", foRegistration.TourGuideDetails.dtDOB);
            loParam.Add("@P_stAdharCardNo", foRegistration.TourGuideDetails.stAdharCardNo);
            loParam.Add("@P_stPanCardNo", foRegistration.TourGuideDetails.stPanCardNo);
            loParam.Add("@P_stMobileNo", foRegistration.TourGuideDetails.stMobileNo);
            loParam.Add("@P_stEmail", foRegistration.TourGuideDetails.stEmail);
            loParam.Add("@P_stAreaApplied", foRegistration.TourGuideDetails.stAreaApplied);
            loParam.Add("@P_stPermantAdd", foRegistration.TourGuideDetails.stPermantAdd);
            loParam.Add("@P_stCurrentAdd", foRegistration.TourGuideDetails.stCurrentAdd);
            loParam.Add("@P_bitHindiSpeak", foRegistration.TourGuideDetails.bitHindiSpeak);
            loParam.Add("@P_bitHindiWrite", foRegistration.TourGuideDetails.bitHindiWrite);
            loParam.Add("@P_bitHindiRead", foRegistration.TourGuideDetails.bitHindiRead);
            loParam.Add("@P_bitEngSpeak", foRegistration.TourGuideDetails.bitEngSpeak);
            loParam.Add("@P_bitEngWrite", foRegistration.TourGuideDetails.bitEngWrite);
            loParam.Add("@P_bitEngRead", foRegistration.TourGuideDetails.bitEngRead);
            loParam.Add("@P_stOther1Lang", foRegistration.TourGuideDetails.stOther1Lang);
            loParam.Add("@P_bitOther1Speak", foRegistration.TourGuideDetails.bitOther1Speak);
            loParam.Add("@P_bitOther1Write", foRegistration.TourGuideDetails.bitOther1Write);
            loParam.Add("@P_bitOther1Read", foRegistration.TourGuideDetails.bitOther1Read);
            loParam.Add("@P_stOther2Lang", foRegistration.TourGuideDetails.stOther2Lang);
            loParam.Add("@P_bitOther2Speak", foRegistration.TourGuideDetails.bitOther2Speak);
            loParam.Add("@P_bitOther2Write", foRegistration.TourGuideDetails.bitOther2Write);
            loParam.Add("@P_bitOther2Read", foRegistration.TourGuideDetails.bitOther2Read);
            if (foRegistration.Documents == null)
            {
                loParam.Add("@P_XML_Documents", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Documents", CommonHelper.SerializeToXMLString(foRegistration.Documents));
            }
            lsMsg = dal.ExecuteSP("usp_TourGuideReg", loParam, "@P_MsgOut");
        }
        return lsMsg;
    }
    [WebMethod]
    public string SavePhotography(RegEntity.PhotoGraphyReg foRegistration)
    {
        string lsMsg = "", lsPath2 = null;
        string lsPath1 = Server.MapPath("~/Registration/temp");
        if (!Directory.Exists("~/Registration/PhotoGraphyFiles"))
        {
            Directory.CreateDirectory(Server.MapPath("~/Registration/PhotoGraphyFiles"));
            lsPath2 = Server.MapPath("~/Registration/PhotoGraphyFiles");
        }
        foreach (var loData in foRegistration.Documents)
        {
            File.Move(lsPath1 + "/" + loData.stDocName, lsPath2 + "/" + loData.stDocName);
            if (File.Exists(lsPath1 + "/" + loData.stDocName))
                File.Delete(lsPath1 + "/" + loData.stDocName);
        }
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@p_stName", foRegistration.PhotoGraphyDetails.stName);
            loParam.Add("@P_dtDOB", foRegistration.PhotoGraphyDetails.dtDOB);
            loParam.Add("@P_stAdharCardNo", foRegistration.PhotoGraphyDetails.stAdharCardNo);
            loParam.Add("@P_stPanCardNo", foRegistration.PhotoGraphyDetails.stPanCardNo);
            loParam.Add("@P_stMobileNo", foRegistration.PhotoGraphyDetails.stMobileNo);
            loParam.Add("@P_stEmail", foRegistration.PhotoGraphyDetails.stEmail);
            loParam.Add("@P_stAreaApplied", foRegistration.PhotoGraphyDetails.stAreaApplied);
            loParam.Add("@P_stPermantAdd", foRegistration.PhotoGraphyDetails.stPermantAdd);
            loParam.Add("@P_stCurrentAdd", foRegistration.PhotoGraphyDetails.stCurrentAdd);
            loParam.Add("@P_bitHindiSpeak", foRegistration.PhotoGraphyDetails.bitHindiSpeak);
            loParam.Add("@P_bitHindiWrite", foRegistration.PhotoGraphyDetails.bitHindiWrite);
            loParam.Add("@P_bitHindiRead", foRegistration.PhotoGraphyDetails.bitHindiRead);
            loParam.Add("@P_bitEngSpeak", foRegistration.PhotoGraphyDetails.bitEngSpeak);
            loParam.Add("@P_bitEngWrite", foRegistration.PhotoGraphyDetails.bitEngWrite);
            loParam.Add("@P_bitEngRead", foRegistration.PhotoGraphyDetails.bitEngRead);
            loParam.Add("@P_stOther1Lang", foRegistration.PhotoGraphyDetails.stOther1Lang);
            loParam.Add("@P_bitOther1Speak", foRegistration.PhotoGraphyDetails.bitOther1Speak);
            loParam.Add("@P_bitOther1Write", foRegistration.PhotoGraphyDetails.bitOther1Write);
            loParam.Add("@P_bitOther1Read", foRegistration.PhotoGraphyDetails.bitOther1Read);
            loParam.Add("@P_stOther2Lang", foRegistration.PhotoGraphyDetails.stOther2Lang);
            loParam.Add("@P_bitOther2Speak", foRegistration.PhotoGraphyDetails.bitOther2Speak);
            loParam.Add("@P_bitOther2Write", foRegistration.PhotoGraphyDetails.bitOther2Write);
            loParam.Add("@P_bitOther2Read", foRegistration.PhotoGraphyDetails.bitOther2Read);
            if (foRegistration.Documents == null)
            {
                loParam.Add("@P_XML_Documents", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Documents", CommonHelper.SerializeToXMLString(foRegistration.Documents));
            }
            lsMsg = dal.ExecuteSP("usp_PhotoGraphyReg", loParam, "@P_MsgOut");
        }
        return lsMsg;
    }
    [WebMethod]
    public string SaveBoatOperator(RegEntity.BoatOperatorReg foRegistration)
    {
        string lsMsg = "", lsPath2 = null;
        string lsPath1 = Server.MapPath("~/Registration/temp");
        if (!Directory.Exists("~/Registration/BoatOpertorFiles"))
        {
            Directory.CreateDirectory(Server.MapPath("~/Registration/BoatOpertorFiles"));
            lsPath2 = Server.MapPath("~/Registration/BoatOpertorFiles");
        }
        foreach (var loData in foRegistration.Documents)
        {
            File.Move(lsPath1 + "/" + loData.stDocName, lsPath2 + "/" + loData.stDocName);
            if (File.Exists(lsPath1 + "/" + loData.stDocName))
                File.Delete(lsPath1 + "/" + loData.stDocName);
        }
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@p_stName", foRegistration.BoatOperatorDetails.stName);
            loParam.Add("@P_dtDOB", foRegistration.BoatOperatorDetails.dtDOB);
            loParam.Add("@P_stAdharCardNo", foRegistration.BoatOperatorDetails.stAdharCardNo);
            loParam.Add("@P_stPanCardNo", foRegistration.BoatOperatorDetails.stPanCardNo);
            loParam.Add("@P_stMobileNo", foRegistration.BoatOperatorDetails.stMobileNo);
            loParam.Add("@P_stEmail", foRegistration.BoatOperatorDetails.stEmail);
            loParam.Add("@P_bitBoatRented", foRegistration.BoatOperatorDetails.bitBoatRented);
            loParam.Add("@P_stAreaApplied", foRegistration.BoatOperatorDetails.stAreaApplied);
            loParam.Add("@P_stPermantAdd", foRegistration.BoatOperatorDetails.stPermantAdd);
            loParam.Add("@P_stCurrentAdd", foRegistration.BoatOperatorDetails.stCurrentAdd);
            loParam.Add("@P_bitHindiSpeak", foRegistration.BoatOperatorDetails.bitHindiSpeak);
            loParam.Add("@P_bitHindiWrite", foRegistration.BoatOperatorDetails.bitHindiWrite);
            loParam.Add("@P_bitHindiRead", foRegistration.BoatOperatorDetails.bitHindiRead);
            loParam.Add("@P_bitEngSpeak", foRegistration.BoatOperatorDetails.bitEngSpeak);
            loParam.Add("@P_bitEngWrite", foRegistration.BoatOperatorDetails.bitEngWrite);
            loParam.Add("@P_bitEngRead", foRegistration.BoatOperatorDetails.bitEngRead);
            loParam.Add("@P_stOther1Lang", foRegistration.BoatOperatorDetails.stOther1Lang);
            loParam.Add("@P_bitOther1Speak", foRegistration.BoatOperatorDetails.bitOther1Speak);
            loParam.Add("@P_bitOther1Write", foRegistration.BoatOperatorDetails.bitOther1Write);
            loParam.Add("@P_bitOther1Read", foRegistration.BoatOperatorDetails.bitOther1Read);
            loParam.Add("@P_stOther2Lang", foRegistration.BoatOperatorDetails.stOther2Lang);
            loParam.Add("@P_bitOther2Speak", foRegistration.BoatOperatorDetails.bitOther2Speak);
            loParam.Add("@P_bitOther2Write", foRegistration.BoatOperatorDetails.bitOther2Write);
            loParam.Add("@P_bitOther2Read", foRegistration.BoatOperatorDetails.bitOther2Read);
            loParam.Add("@P_stActivity", foRegistration.BoatOperatorDetails.stActivity);
            if (foRegistration.Documents == null)
            {
                loParam.Add("@P_XML_Documents", DBNull.Value);
            }
            else
            {
                loParam.Add("@P_XML_Documents", CommonHelper.SerializeToXMLString(foRegistration.Documents));
            }
            lsMsg = dal.ExecuteSP("usp_BoatOperatorReg", loParam, "@P_MsgOut");
        }
        return lsMsg;
    }
    [WebMethod]
    public string TrackApplication(string fsAppNo)
    {
        string lsResult = "";
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@p_stAppNo", fsAppNo);
            DataTable loDatable = dal.GetDataSP("usp_TrackApp", loParam);
            if (loDatable != null && loDatable.Rows.Count > 0)
            {
                lsResult = ConvertDataTabletoString(loDatable);
            }
        }
        return lsResult;
    }
    public string ConvertDataTabletoString(DataTable foDataTable)
    {
        System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        List<Dictionary<string, object>> rows = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in foDataTable.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in foDataTable.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            rows.Add(row);
        }
        return serializer.Serialize(rows);
    }
}
