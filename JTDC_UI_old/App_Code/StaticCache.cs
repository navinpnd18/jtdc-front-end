using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using System.Web.Caching;


    public class StaticCache
    {
        private const string CACHE_PRIFIX = "HPGLOBALUSER";
        public static XElement LoadStaticCache()
        {
            XElement xmlData = null;
            string userId = HttpContext.Current.Session[CommonHelper.SessionUserKey].ToString();
            string key = string.Format("HPGLOBALUSER{0}GSBBSYHNAAFGA", userId);

            if (HttpContext.Current.Cache.Get(key) == null)
            {
                string filePath = HttpContext.Current.Server.MapPath("~/UserXML/" + userId + ".xml");
                if (!System.IO.File.Exists(filePath))
                    return null;
                xmlData = XElement.Load(filePath);
                HttpContext.Current.Cache.Insert(key, xmlData, new CacheDependency(filePath));
            }
            else
            {
                xmlData = (XElement)HttpContext.Current.Cache.Get(key);
            }
            return xmlData;
        }


    }
    public enum CacheDataType
    {
        LEFT_MENU,
        BUTTON,
        TAB
    }
