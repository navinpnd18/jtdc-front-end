
using System.Configuration;
using System;
using System.Data;
using System.Reflection;
using System.Collections.Generic;

namespace JTDC.DAL.Data
{
    /// <summary>
    /// Get the Connectionstring name
    /// </summary>
    /// <auther>Manas Bej</auther>
    public static class DataBaseHelper
    {
        /// <summary>
        /// Get : the connection string name
        /// </summary>
        public static string ConnectionString 
        {
            get
            {
                try
                {
                    return ConfigurationManager.AppSettings["ActiveConnection"].ToString();
                }
                catch (Exception)
                {
                    throw new Exception("ActiveConnection not found in appSettings section");
                }
            }
        }
        public static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            try
            {

                foreach (DataRow row in dt.Rows)
                {
                    T item = GetItem<T>(row);

                    data.Add(item);
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
            return data;
        }
        
        public static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {

                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    try
                    {
                        if (String.Equals(pro.Name, column.ColumnName, StringComparison.OrdinalIgnoreCase))
                        //if (pro.Name == column.ColumnName)
                        {

                            object value = dr[column.ColumnName];
                            if (value == DBNull.Value)
                                value = null;
                            pro.SetValue(obj, value, null);
                        }
                        else
                            continue;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }

            return obj;
        }
        public static T ToObject<T>(this DataRow dataRow)
     where T : new()
        {
            T item = new T();
            foreach (DataColumn column in dataRow.Table.Columns)
            {
                if (dataRow[column] != DBNull.Value)
                {
                    PropertyInfo prop = item.GetType().GetProperty(column.ColumnName);
                    if (prop != null)
                    {
                        object result = Convert.ChangeType(dataRow[column], prop.PropertyType);
                        prop.SetValue(item, result, null);
                        continue;
                    }
                    else
                    {
                        FieldInfo fld = item.GetType().GetField(column.ColumnName);
                        if (fld != null)
                        {
                            object result = Convert.ChangeType(dataRow[column], fld.FieldType);
                            fld.SetValue(item, result);
                        }
                    }
                }
            }
            return item;
        }

    }
}