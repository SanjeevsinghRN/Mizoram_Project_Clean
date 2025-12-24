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
   public  class PaymentModel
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
        public PaymentModel()
        {

        }
        #endregion

        public string GetCashLessFillPaymentData(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/GetCashLessFillPaymentData");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetMemberBankAccountInfo(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/GetMemberBankAccountInfo");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string CreateEftPaymentAsync(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/CreateEft");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch(Exception ex)
            {

            }
            return responseJson;
        }
        public string ApprovePayment(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/ApprovePayment");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {

            }
            return responseJson;
        }
        public string GetEFTFiles(string searchquery, string condquery, string entitycode,string status,string role)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/ClaimsPayment/GetEFTFiles?searchquery={0}&condquery={1}&entitycode={2}&status={3}&role={4}", searchquery, condquery, entitycode,status, role);
             
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetTaxTDSDetails()
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/ClaimsPayment/GetTaxTDSDetails");
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetScheme(string payercode)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/ClaimsPayment/getPayerScheme?entityCode={0}", payercode);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetHospital(string entitycode, string entityType)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/ClaimsPayment/GetHospital?entityCode={0}?entityType={1}", entitycode, entityType);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetCashLessFillDraftPaymentData(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/GetCashLessFillDraftPaymentData");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string getEFTFileCaseDetails(string EFTFILE)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/ClaimsPayment/getEFTFileCaseDetails?EFTFile={0}", EFTFILE);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string UpdateEFTFilestatus(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/UpdateEFTFileStatus");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {

            }
            return responseJson;
        }

        //public string CalculateTDS(TDsCalcRequest Tdsrequest)
        //{
        //    string responseJson = string.Empty;
        //    string url = string.Empty;
        //    try
        //    {
        //        url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/CalculateTDS");
        //        string jsonContent = JsonConvert.SerializeObject(Tdsrequest, Formatting.None);
        //        responseJson = objCommon.PostRequest_test(url, jsonContent);
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return responseJson;
        //}
        public string UpdatePenalty(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/UpdatePenalty");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {

            }
            return responseJson;
        }
        public string GetDetailedEFTData(string EFTFILE)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/ClaimsPayment/GetDetailedEFTData?eftID={0}", EFTFILE);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string getHospitalPenaltySummary(string EFTFILE,string searchstr)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/ClaimsPayment/getHospitalPenaltySummary?EFTID={0}&searchstr={1}", EFTFILE, searchstr);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string UpdatePaymentQueries(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/UpdatePaymentQueries");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {

            }
            return responseJson;
        }
        public string UpdateUTRDetail(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/UpdateUTRDetail");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {

            }
            return responseJson;
        }
        public string getUTRRefnos(string jsonPayload)
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/getUTRRefnos");
                responseJson = objCommon.PostRequest_test(url, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string getSequenceno()
        {
            string responseJson = string.Empty;
            string url = string.Empty;
            try
            {
                url = string.Format(WebAPIURL_Core + "api/ClaimsPayment/GetSequenceno");
                responseJson = objCommon.GetRequest(url);
               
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
