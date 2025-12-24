#region Namespace

using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Reflection;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Practices.EnterpriseLibrary.ExceptionHandling;
using Microsoft.Practices.EnterpriseLibrary.ExceptionHandling.Logging;
using Microsoft.Practices.EnterpriseLibrary.ExceptionHandling.Configuration;
using Microsoft.Practices.EnterpriseLibrary.ExceptionHandling.Instrumentation;
using Microsoft.Practices.EnterpriseLibrary.ExceptionHandling.Properties;
using Microsoft.Practices.EnterpriseLibrary.Logging;


#endregion // Namespace

namespace RN.CLAIM_COMMON
{
    public class SoapExceptionHelper : Exception
    {
        #region Public Constructor

        public SoapExceptionHelper()
        {
            // This will be the empty public constructor.
        }

        #endregion

        public static SoapException GetSoapException(Exception serviceException)
        {
            XmlDocument doc = null;
            XmlNode rootNode = null;
            XmlNode errorNode = null;
            XmlNode errorType = null;
            SoapException soapErr = null;
            try
            {
                doc = new XmlDocument();

                rootNode = doc.CreateNode(XmlNodeType.Element, SoapException.DetailElementName.Name, SoapException.DetailElementName.Namespace);

                errorNode = doc.CreateNode(XmlNodeType.Element, "Exception", SoapException.DetailElementName.Namespace);

                //errorNode.InnerText = serviceException.GetType().ToString();
                errorNode.InnerText = serviceException.Message;

                rootNode.AppendChild(errorNode);
                //SoapException soapErr = null;
                //Form the final soapexception and return it.
                soapErr = new SoapException("Exception", SoapException.ServerFaultCode, "", rootNode);
                if (serviceException is SqlException)
                {
                    errorType = doc.CreateNode(XmlNodeType.Element, "ExceptionType", "SQLEXCEPTION");
                }
                else
                {
                    errorType = doc.CreateNode(XmlNodeType.Element, "ExceptionType", "SYSTEMEXCEPTION");
                }
                rootNode.AppendChild(errorType);
                soapErr = new SoapException("Exception", SoapException.ServerFaultCode, "", rootNode);                
            }           
            finally
            {
                if(doc != null)
                {
                    doc = null;
                }
                if (rootNode != null)
                {
                    rootNode = null;
                }
                if(errorNode != null)
                {
                    errorNode = null;
                }
                if (errorType != null)
                {
                    errorType = null;
                }
            }
            return soapErr;

        }
        public static string Unwrap(SoapException se)
        {
             string innerEx = (se.InnerException != null) ? se.InnerException.Message : string.Empty;
            if (se.Detail.ChildNodes[1].NamespaceURI == "SQLEXCEPTION")
            {
                return se.Detail.InnerText + "~" + "SQLEXCEPTION {newline}Error:" + se.Message + " {newline}Stack Trace:" + se.StackTrace + " {newline}Inner Exception:" + innerEx; ;
            }
            else
            {
                return se.Detail.InnerText+ "{newline}Error:"+se.Message + " {newline}Stack Trace:" + se.StackTrace + " {newline}Inner Exception:" + innerEx;
            }
        }

        public static void ThrowException(SoapException se)
        {
            if (se.Detail.ChildNodes[1].NamespaceURI == "SQLEXCEPTION")
            {
                throw new CIBSBusinessException(se.Detail.InnerText);
            }
            else
            {
                throw new Exception(se.Detail.InnerText);
            }
        }

    }
}
