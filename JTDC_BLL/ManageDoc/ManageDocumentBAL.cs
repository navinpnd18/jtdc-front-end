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
    public partial class ManageDocumentBAL : IManageDocBAL
    {

        //[GlobalErrorBehavior(typeof(GlobalErrorHandler))]
        ManageDocumentDAL objdal = new ManageDocumentDAL();
        public string AddDoc(ManageDocE objDoc)
        {
          return  objdal.AddDoc( objDoc);
        }
        public List<ManageDocE> ViewDoc(ManageDocE objD)
        {
            return objdal.ViewDoc(objD);
        }
    }
}
