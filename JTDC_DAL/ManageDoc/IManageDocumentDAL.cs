using JTDC_Entity;
using System.Collections.Generic;
namespace JTDC_DAL
{
   
        public interface IManageDocument
        {

            string AddDoc(ManageDocE objDoc);
            List<ManageDocE> ViewDoc(ManageDocE objD);
           
        }
   
}
