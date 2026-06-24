using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace DAL
{
    public class DAL : IDisposable
    {
        void IDisposable.Dispose()
        {

        }
        public SqlConnection moSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString);
        SqlCommand moSqlCommand = null; SqlDataAdapter moSqlDataAdapter = null;
        public DAL()
        {
            try
            {

                OpenConnection();
            }
            catch
            {

            }
        }
        private static readonly object m_Lock = new object();
        private SqlConnection OpenConnection()
        {
            lock (m_Lock)
            {
                if (this.moSqlConnection.State == ConnectionState.Closed || this.moSqlConnection.State == ConnectionState.Broken)
                    this.moSqlConnection.Open();
                return this.moSqlConnection;
            }
        }
        
        public DataTable GetDataSP(string fsSpName, Dictionary<string, object> fInputParameters=null)
        {
            DataTable loRecords = new DataTable();
            try
            {
                using (moSqlCommand = new SqlCommand())
                {
                    using (moSqlDataAdapter = new SqlDataAdapter())
                    {
                        moSqlCommand.Connection = this.OpenConnection();

                        if (fInputParameters != null)
                        {
                            foreach (KeyValuePair<string, object> var in fInputParameters)
                            {

                                moSqlCommand.Parameters.AddWithValue(var.Key, var.Value);
                            }
                        }
                        moSqlCommand.CommandType = CommandType.StoredProcedure;
                        moSqlCommand.CommandText = fsSpName.Trim();
                        this.moSqlDataAdapter.SelectCommand = moSqlCommand;
                        moSqlCommand.CommandTimeout = 600;
                        this.moSqlDataAdapter.Fill(loRecords);
                    }
                }
                return loRecords;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                moSqlConnection.Close();
            }
        }
        public DataTable GetDataSP(string fsSpName, Dictionary<string, object> fInputParameters, out int FiResult)
        {
            DataTable loRecords = new DataTable();
            try
            {
                using (moSqlCommand = new SqlCommand())
                {
                    using (moSqlDataAdapter = new SqlDataAdapter())
                    {
                        moSqlCommand.Connection = this.OpenConnection();

                        if (fInputParameters != null)
                        {
                            foreach (KeyValuePair<string, object> var in fInputParameters)
                            {

                                moSqlCommand.Parameters.AddWithValue(var.Key, var.Value);
                            }

                            SqlParameter loSqlParameter = new SqlParameter
                            {
                                ParameterName = "@P_MsgOut",
                                IsNullable = true,
                                Direction = ParameterDirection.Output,
                                DbType = DbType.Int32,
                                Size = 4,
                                Value = 0
                            };
                            moSqlCommand.Parameters.Add(loSqlParameter);
                        }
                        moSqlCommand.CommandType = CommandType.StoredProcedure;
                        moSqlCommand.CommandText = fsSpName.Trim();
                        this.moSqlDataAdapter.SelectCommand = moSqlCommand;
                        moSqlCommand.CommandTimeout = 600;
                        this.moSqlDataAdapter.Fill(loRecords);
                        FiResult = Convert.ToInt32(moSqlCommand.Parameters["@P_MsgOut"].Value);
                    }
                }
                return loRecords;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                moSqlConnection.Close();
            }
        }
        public DataTable GetDataQry(string fsQry, Dictionary<string, object> fInputParameters = null)
        {
            DataTable loRecords = new DataTable();
            ArrayList loArrayList = null;
            try
            {
                using (moSqlCommand = new SqlCommand())
                {
                    using (moSqlDataAdapter = new SqlDataAdapter())
                    {
                        moSqlCommand.Connection = this.OpenConnection();

                        if (fInputParameters != null)
                        {
                            foreach (KeyValuePair<string, object> var in fInputParameters)
                            {

                                moSqlCommand.Parameters.AddWithValue(var.Key, var.Value);
                            }
                        }
                        moSqlCommand.CommandType = CommandType.Text;
                        moSqlCommand.CommandText = fsQry.Trim();
                        this.moSqlDataAdapter.SelectCommand = moSqlCommand;
                        moSqlCommand.CommandTimeout = 600;
                        this.moSqlDataAdapter.Fill(loRecords);
                        foreach (SqlParameter loSqlCommand in moSqlCommand.Parameters)
                        {
                            if (loSqlCommand.Direction == ParameterDirection.Output)
                            {
                                loArrayList.Add(loSqlCommand.Value);
                            }
                        }
                    }
                }
                return loRecords;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                moSqlConnection.Close();
            }
        }
        public DataSet GetDataSet(string fsSpName, Dictionary<string, object> fInputParameters, Dictionary<string, object> fOutputParameters)
        {
            DataSet loRecords = new DataSet();
            ArrayList loArrayList = null;
            try
            {
                using (moSqlCommand = new SqlCommand())
                {
                    using (moSqlDataAdapter = new SqlDataAdapter())
                    {
                        moSqlCommand.Connection = this.OpenConnection();

                        if (fInputParameters != null)
                        {
                            foreach (KeyValuePair<string, object> var in fInputParameters)
                            {
                                moSqlCommand.Parameters.AddWithValue(var.Key, var.Value);
                            }
                            // moSqlCommand.Parameters.Add("@RecordCount", SqlDbType.Int, 4);
                            //moSqlCommand.Parameters["@RecordCount"].Direction = ParameterDirection.Output;
                            SqlParameter loSqlParameter = null;
                            if (fOutputParameters != null)
                            {
                                foreach (KeyValuePair<string, object> loOutputParameters in fOutputParameters)
                                {
                                    loSqlParameter = new SqlParameter(loOutputParameters.Key, loOutputParameters.Value);
                                    loSqlParameter.Direction = ParameterDirection.Output;
                                    moSqlCommand.Parameters.Add(loSqlParameter);
                                }
                            }
                        }
                        moSqlCommand.CommandType = CommandType.StoredProcedure;
                        moSqlCommand.CommandText = fsSpName.Trim();
                        moSqlCommand.CommandTimeout = 600;
                        moSqlCommand.ExecuteNonQuery();
                        this.moSqlDataAdapter.SelectCommand = moSqlCommand;
                        this.moSqlDataAdapter.Fill(loRecords);
                        loArrayList = new ArrayList();
                        if (fOutputParameters != null)
                        {
                            foreach (KeyValuePair<string, object> loOutputParameters in fOutputParameters)
                            {
                                loArrayList.Add(moSqlCommand.Parameters[loOutputParameters.Key.ToString()].Value);
                            }
                        }
                        //if (foOutResult != null)
                        //    foOutResult.Result = loArrayList;
                    }

                }
                return loRecords;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                moSqlConnection.Close();
            }
        }

        //public bool ExecuteSP(string fsSpName, Dictionary<string, object> fInputParameters = null)
        //{
        //    bool lisSucess = false;
        //    try
        //    {
        //        using (moSqlCommand = new SqlCommand())
        //        {
        //            moSqlCommand.Connection = this.OpenConnection();
        //            moSqlCommand.CommandType = CommandType.StoredProcedure;
        //            moSqlCommand.CommandTimeout = 600;
        //            if (fInputParameters != null)
        //            {
        //                foreach (KeyValuePair<string, object> loInputParameters in fInputParameters)
        //                {
        //                    moSqlCommand.Parameters.AddWithValue(loInputParameters.Key, loInputParameters.Value);
        //                }
        //            }
        //            moSqlCommand.CommandText = fsSpName.Trim();
        //            moSqlCommand.ExecuteNonQuery();
        //            lisSucess = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        lisSucess = false;
        //        throw ex;
        //    }
        //    finally
        //    {
        //        moSqlConnection.Close();
        //    }
        //    return lisSucess;
        //}

        public string ExecuteSP(string fsSpName, Dictionary<string, object> fInputParameters, string  fsOutParameter=null)
        {
            string loresult = String.Empty;
            try
            {
                using (moSqlCommand = new SqlCommand())
                {
                    moSqlCommand.Connection = this.OpenConnection();
                    moSqlCommand.CommandType = CommandType.StoredProcedure;
                    moSqlCommand.CommandTimeout = 600;
                    if (fInputParameters != null)
                    {
                        foreach (KeyValuePair<string, object> loInputParameters in fInputParameters)
                        {
                            moSqlCommand.Parameters.AddWithValue(loInputParameters.Key, loInputParameters.Value);
                        }
                        if (fsOutParameter != null)
                        {
                            if (!fsOutParameter.Contains("@"))
                            {
                                fsOutParameter="@" + fsOutParameter;
                            }
                            SqlParameter loSqlParameter = new SqlParameter
                            {
                                ParameterName = fsOutParameter,
                                IsNullable = true,
                                Direction = ParameterDirection.Output,
                                DbType = DbType.String,
                                Size = 200,
                                Value = "0"
                            };
                            moSqlCommand.Parameters.Add(loSqlParameter);
                        }
                    }
                    moSqlCommand.CommandText = fsSpName.Trim();
                    moSqlCommand.ExecuteNonQuery();
                    if (fsOutParameter != null)
                    {
                        loresult = Convert.ToString(moSqlCommand.Parameters[fsOutParameter].Value);
                    }
                    else
                    {
                        loresult = "Success";
                    }
                }
            }
            catch (Exception ex)
            {
                loresult = "0";
            }
            finally
            {
                moSqlConnection.Close();
            }
            return loresult;
        }
        public bool ExecuteQry(string fsqry = null,Dictionary < string, object> fInputParameters = null)
        {
            bool lisSucess = false;
            try
            {
                using (moSqlCommand = new SqlCommand())
                {
                    moSqlCommand.Connection = this.OpenConnection();
                    moSqlCommand.CommandType = CommandType.Text;
                    moSqlCommand.CommandTimeout = 600;
                    if (fInputParameters != null)
                    {
                        foreach (KeyValuePair<string, object> loInputParameters in fInputParameters)
                        {
                            moSqlCommand.Parameters.AddWithValue(loInputParameters.Key, loInputParameters.Value);
                        }
                    }
                    moSqlCommand.CommandText = fsqry.Trim();
                    moSqlCommand.ExecuteNonQuery();
                    lisSucess = true;
                }
            }
            catch (Exception ex)
            {
                lisSucess = false;
                throw ex;
            }
            finally
            {
                moSqlConnection.Close();
            }
            return lisSucess;
        }
        public object ExecuteScalarSp(string fsSPName, Dictionary<string, object> foInputParameters)
        {
            object loScalarValue = null;
            try
            {
                using (moSqlCommand = new SqlCommand())
                {
                    moSqlCommand.Connection = this.OpenConnection();
                    moSqlCommand.CommandType = CommandType.StoredProcedure;
                    moSqlCommand.CommandTimeout = 600;
                    if (foInputParameters != null)
                    {
                        foreach (KeyValuePair<string, object> foInputParameter in foInputParameters)
                        {
                            if (!foInputParameter.Key.Contains("@"))
                            {
                                moSqlCommand.Parameters.AddWithValue("@" + foInputParameter.Key, foInputParameter.Value);
                            }
                            else
                            {
                                moSqlCommand.Parameters.AddWithValue(foInputParameter.Key, foInputParameter.Value);
                            }
                        }
                    }
                    moSqlCommand.CommandText = fsSPName.Trim();
                    loScalarValue = moSqlCommand.ExecuteScalar();
                    if (loScalarValue == null)
                        loScalarValue = "0";
                    else
                    {
                        if (loScalarValue.GetType() == typeof(string))
                        {
                            loScalarValue = Convert.ToString(loScalarValue, CultureInfo.CurrentCulture);
                        }
                        else if (loScalarValue.GetType() == typeof(double))
                        {
                            loScalarValue = Convert.ToDouble(loScalarValue, CultureInfo.CurrentCulture);
                        }
                        else if (loScalarValue.GetType() == typeof(Int32))
                        {
                            loScalarValue = Convert.ToInt32(loScalarValue, CultureInfo.CurrentCulture);
                        }
                        else if (loScalarValue.GetType() == typeof(Int64))
                        {
                            loScalarValue = Convert.ToInt32(loScalarValue, CultureInfo.CurrentCulture);
                        }
                        else if (loScalarValue == null)
                        {
                            loScalarValue = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                moSqlConnection.Close();
            }
            return loScalarValue;

        }
        public object ExecuteScalarQry(string fsQry, Dictionary<string, object> foInputParameters=null)
        {
            object loScalarValue = null;
            try
            {
                using (moSqlCommand = new SqlCommand())
                {
                    moSqlCommand.Connection = this.OpenConnection();
                    moSqlCommand.CommandType = CommandType.Text;
                    moSqlCommand.CommandTimeout = 600;
                    if (foInputParameters != null)
                    {
                        foreach (KeyValuePair<string, object> foInputParameter in foInputParameters)
                        {
                            if (!foInputParameter.Key.Contains("@"))
                            {
                                moSqlCommand.Parameters.AddWithValue("@" + foInputParameter.Key, foInputParameter.Value);
                            }
                            else
                            {
                                moSqlCommand.Parameters.AddWithValue(foInputParameter.Key, foInputParameter.Value);
                            }
                        }
                    }
                    moSqlCommand.CommandText = fsQry.Trim();
                    loScalarValue = moSqlCommand.ExecuteScalar();
                    if (loScalarValue == null)
                        loScalarValue = "0";
                    else
                    {
                        if (loScalarValue.GetType() == typeof(string))
                        {
                            loScalarValue = Convert.ToString(loScalarValue, CultureInfo.CurrentCulture);
                        }
                        else if (loScalarValue.GetType() == typeof(double))
                        {
                            loScalarValue = Convert.ToDouble(loScalarValue, CultureInfo.CurrentCulture);
                        }
                        else if (loScalarValue.GetType() == typeof(Int32))
                        {
                            loScalarValue = Convert.ToInt32(loScalarValue, CultureInfo.CurrentCulture);
                        }
                        else if (loScalarValue.GetType() == typeof(Int64))
                        {
                            loScalarValue = Convert.ToInt32(loScalarValue, CultureInfo.CurrentCulture);
                        }
                        else if (loScalarValue == null)
                        {
                            loScalarValue = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                moSqlConnection.Close();
            }
            return loScalarValue;

        }

    }
}
