using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RN.CLAIM_COMMON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Text;
using System.Web.Script.Serialization;
using RN.CLAIM_COMMON;
using System.Web.UI.WebControls;
using System.Web;

namespace RN.CLAIM_MODEL
{
  
    public class FraudModel
    {
        #region PRIVATE FIELDS
        Login_BIS objComm_Login = new Login_BIS();
        Common objCommon = new Common();
        readonly string WebAPIURL = ConfigurationManager.AppSettings["webapi_url"].ToString();
        readonly string WebAPIURL_Core = ConfigurationManager.AppSettings["webapi_url_core"].ToString();
        string IBMClientId = ConfigurationManager.AppSettings["IBMClientId"].ToString();
        string IBMClientSecretId = ConfigurationManager.AppSettings["IBMClientSecretId"].ToString();
        //readonly string LGDAPIURL = ConfigurationManager.AppSettings["lgdapi_url"].ToString();
        //string Cookies = ConfigurationManager.AppSettings["Cookies"].ToString();
        #endregion
        #region CONSTRUCTOR
        public FraudModel()
        {

        }
        #endregion
        public string GetEFTFiles(string TPACode, string RequestType)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/Fraud/GetFraudTriggers?TPACode={0}&RequestType={1}", TPACode, RequestType);

                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetSuspiciousData(string userRole, string RequestType, string Entitypcode, string entityType,string FilterType,string userID)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/Fraud/GetSuspiciousData?userRole={0}&RequestType={1}&Entitypcode={2}&entityType={3}&FilterType={4}&userID={5}", userRole, RequestType, Entitypcode, entityType, FilterType, userID);

                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string UpdateSuspiciousData(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/Fraud/UpdateSuspiciousData");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {

            }
            return responseJson;
        }
        public string GetActionTypes()
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/Fraud/GetActionTypes");
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetBeneficiarySuspHistory(string refno,string RequestType)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/Fraud/GetBeneficiarySuspHistory?refno={0}&RequestType={1}", refno, RequestType);

                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
    }
}
