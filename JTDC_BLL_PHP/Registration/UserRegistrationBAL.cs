using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JTDC_Entity.Registration;
using JTDC_DAL.UserRegistrationDAL;
using JTDC_BLL.Fault;
using JTDC_DAL;
using JTDC_PHP.CustomClass;
using System.Configuration;

namespace JTDC_PHP.Registration
{
    [GlobalErrorBehavior(typeof(GlobalErrorHandler))]
  public  class UserRegistrationBAL:IUserRegistrationBAL
    {
        string rval1;
        UserRegistrationDAL objdal = new UserRegistrationDAL();
        CommonDAL objCom = new CommonDAL();
        public string AddUserRegistration(UserRegistration objUser)
        {



            /////////CONFIGURE MAIL 
            ///SEND USER NAME PASSWORD TO USER
            
            //////
            //////////

            string rval = objdal.AddUserRegistration(objUser);
            string[] rvalarray ;
            if (rval.Contains("/"))
            {
                    rvalarray = rval.Split('/');

                    if (rvalarray[0] == "11")
                    {
                        rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rvalarray[0])) +"/"+ rvalarray[1].ToString();
                    }
                    else if (rvalarray[0] == "19")
                    {

                        rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rvalarray[0])) + "/" + rvalarray[1].ToString();
                    }

            }


            else if (rval == "4")
            {

                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "21")
            {

                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "7")
            {

                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "8")
            {

                rval1 = "3" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "14")
            {

                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "15")
            {

                rval1 = "3" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "12")
            {

                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "13")
            {

                rval1 = "3" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "20")
            {

                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "16")
            {

                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "17")
            {

                rval1 = "3" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "27")
            {

                rval1 = "3" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "2")
            {

                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "59")
            {

                rval1 = "2" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else 
            {

                rval1 = "2" + "/" + CommonHelper.GetEnumDescription((CommonMessages)59);
            }
            return rval1 ;



        }

        public List<UserRegistration> ListUser(UserRegistration objUser)
        {
            List<UserRegistration> loList = new List<UserRegistration>();
            loList = objdal.ListUser(objUser);
            try
            {
                var loUsername = loList.Where(x => x.Username != null).FirstOrDefault();
                ConfigurationManager.AppSettings["UserName"] = loUsername.Username;
            }
            catch
            {

            }
            return loList;
        }

        public List<country> GetCountry(UserRegistration objUser)
        {
            return objdal.GetCountry(objUser);
        }

        public List<state> GetState(UserRegistration objUser)
        {
            return objdal.GetState(objUser);
        }

        public int MAXPHOTOID()
        {
            return objCom.GetMaxUploadId("A");
        }

        public string CheckAvailability(UserRegistration UserName)
        {
            string rval = objdal.CheckAvailability(UserName);
            string rval1 = CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            if (rval == "7")
            {
                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if(rval=="8")
            {
                rval1 = "3" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "23")
            {
                rval1 = "1" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }
            else if (rval == "35")
            {
                rval1 = "3" + "/" + CommonHelper.GetEnumDescription((CommonMessages)int.Parse(rval));
            }

            return rval1;
           
        }
        




        public List<UserType> GetUserType(UserRegistration objUser)
        {
           return objdal.GetUserType(objUser);
        }


        public string ViewFacilityMaster()
        {
            PropertyManageDAL obj = new PropertyManageDAL();

            return "This is VIEW";
        }



        public List<Identity> GetIdentity(UserRegistration objUser)
        {
            return objdal.GetIdentity(objUser);
        }
    }
}
