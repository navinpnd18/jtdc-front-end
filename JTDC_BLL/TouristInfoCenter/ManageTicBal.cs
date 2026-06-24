using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using JTDC_Entity;
using JTDC_DAL;


namespace JTDC_BLL.Business
{
    public partial class ManageTicBal :IManageTicBal
    {


        ManageTicDal objdal = new ManageTicDal();
        public string AddTic(ManageTicE objTic)
        {
            return objdal.AddTic(objTic);
        }
        public List<ManageTicE> ViewTic(ManageTicE objTic)
        {
            return objdal.ViewTic(objTic);
        }

        public List<ManageTicE> Fillddlst(ManageTicE objfldlst)
        {
            return objdal.Fillddlst(objfldlst);
        }
        public string ManageDocCategory(ManageTicE objTic)
        {
            return objdal.ManageDocCategory(objTic);
        }
        public List<ManageTicE> ViewDocCategory(ManageTicE objTic)
        {
            return objdal.ViewDocCategory(objTic);
        }
    }
}