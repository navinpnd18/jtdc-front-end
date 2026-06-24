using Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AccomRegBLL
/// </summary>
public class RegBLL : IDisposable
{
    void IDisposable.Dispose()
    {

    }
    public RegBLL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public DataTable GetAccomDetail(RegEntity.RegRequest foReq)
    {
        DataTable loDataTable = null;
        using (DAL.DAL dal = new DAL.DAL())
        {
            loDataTable = new DataTable();
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_Action", foReq.Action);
            loParam.Add("@P_PageIndex", foReq.PageIndex);
            loParam.Add("@P_PageSize", foReq.PageSize);
            loDataTable = dal.GetDataSP("usp_GetRegDetail", loParam);

        }
        return loDataTable;
    }
    public DataSet GetAccomDetailsById(RegEntity.RegRequest foReq)
    {
        DataSet loDataSet = null;
        using (DAL.DAL dal = new DAL.DAL())
        {
            loDataSet = new DataSet();
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_Action", foReq.Action);
            loParam.Add("@P_RegId", foReq.inRegId);
            loDataSet = dal.GetDataSet("usp_GetRegDetailsById", loParam,null);

        }
        return loDataSet;
    }
    public string  TakeActionOnApp(RegEntity.RegRequest foReq)
    {
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_Action", foReq.Action);
            loParam.Add("@P_inRegId", foReq.inRegId);
            loParam.Add("@P_stStatus", foReq.stStatus);
            loParam.Add("@P_stRemarks", foReq.stRemarks);
            loParam.Add("@P_dcApprovedAmt", foReq.dcApprovedAmt);
            loParam.Add("@P_inActionById", foReq.inActionById);
            return dal.ExecuteSP("usp_TakeActionOnApp", loParam, "@P_MsgOut");
        }
    }
    public string ActionByDGM(RegEntity.RegRequest foReq)
    {
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_Action", foReq.Action);
            loParam.Add("@P_inRegId", foReq.inRegId);
            loParam.Add("@P_stCategory", foReq.stCategory);
            loParam.Add("@P_inCategoryAmt", foReq.inCategoryAmt);
            loParam.Add("@P_bitApprovedByDGM", foReq.bitApprovedByDGM);
            loParam.Add("@P_stApprovedByDGMRemarks", foReq.stApprovedByDGMRemarks);
            return dal.ExecuteSP("usp_ActionByDGM_GM", loParam, "@P_MsgOut");
        }
    }
    public string ActionByGM(RegEntity.RegRequest foReq)
    {
        using (DAL.DAL dal = new DAL.DAL())
        {
            Dictionary<string, object> loParam = new Dictionary<string, object>();
            loParam.Add("@P_Action", foReq.Action);
            loParam.Add("@P_inRegId", foReq.inRegId);
            loParam.Add("@P_bitApprovedByGM", foReq.bitApprovedByGM);
            loParam.Add("@P_stApprovedByGMRemarks", foReq.stApprovedByGMRemarks);
            return dal.ExecuteSP("usp_ActionByDGM_GM", loParam, "@P_MsgOut");
        }
    }
}