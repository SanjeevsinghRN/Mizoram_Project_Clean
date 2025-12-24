using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RN.CLAIM_COMMON;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Text;


namespace RN.CLAIM_MODEL
{

    #region CONSTRUCTOR
    public class Grievance_ComplaintDeatils_Model
    {
        #region PRIVATE FIELDS      
        readonly string WebAPIURL = ConfigurationManager.AppSettings["webapi_url"].ToString();
        Common objCommon = new Common();
        #endregion

        #region CONSTRUCTOR
        public Grievance_ComplaintDeatils_Model()
        {

        }
        #endregion

        public string Grievance_Insert_ComplaintDetails(List<Grievance_Complaint> objListComplaintDtls)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = WebAPIURL + "api/GrievanceController/InsertGrievanceComplaintDetails";
                string jsonContent = JsonConvert.SerializeObject(objListComplaintDtls, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;

        }
        public string Grievance_Update_ComplaintDetails(List<Grievance_Complaint> objListComplaintDtls)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = WebAPIURL + "api/GrievanceController/UpdateGrievanceComplaintDetails";
                string jsonContent = JsonConvert.SerializeObject(objListComplaintDtls, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;

        }
        public DataTable GetMasterData()
        {
            DataTable dt = null;
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/GrievanceController/GetMasterData";
                strResponse = objCommon.GetRequest(strlUrl);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dt = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dt;
        }
        public string GetHistoryData(string refno, string hid, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/GrievanceController/GetHistoryData";
                var queryParams = new Dictionary<string, string>{
                        { "refno", refno??"" },
                        { "hid", hid??"" },
                };
                var result = objCommon.GetRequest(strURL, queryParams, null);
                dtresult = new DataTable();
                string Resultdata = result;
                if (!string.IsNullOrEmpty(Resultdata))
                {
                    dtresult = Encryption.Tabulate(Resultdata);
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }
        public string Grievance_InsertUpdate_OTP(Grievance_Request_OTP objLoginOTP)
        {
            string strResponse = string.Empty;
            StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = WebAPIURL + "api/GrievanceController/GenerateOTP";
                postData.Length = 0;
                postData.AppendUrlEncoded("MobileNumber", objLoginOTP.MobileNumber);
                strResponse = objCommon.PostRequest(strURL, postData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }
        public string SaveGrievanceFiles(List<GrievanceFiles_Request> objFiles)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/GrievanceController/SaveGrievanceFiles";
                string jsonContent = JsonConvert.SerializeObject(objFiles, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }
        public string Grievance_OtpDetails(Grievance_OtpMatch_Request objLogin)
        {
            string strResponse = string.Empty;
            StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = WebAPIURL + "api/GrievanceController/Grievance_OtpDetails";
                postData.Length = 0;
                postData.AppendUrlEncoded("MobileNumber", objLogin.MobileNumber);
                postData.AppendUrlEncoded("OTPType", objLogin.OTPType);
                postData.AppendUrlEncoded("OTP", objLogin.OTP);
                postData.AppendUrlEncoded("IpAddress", objLogin.IpAddress);
                postData.AppendUrlEncoded("SystemInfo", objLogin.SystemInfo);
                strResponse = objCommon.PostRequest(strURL, postData);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }
        public string GetInboxData(Int16 noofdays, string refno, string comName, string mobileNo, string entitycode, string status, string EsclatedTo, string userrole, string hospcode, string moneycollect, string FromDate, string ToDate, string searchCC, string caseType,string district, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/GrievanceController/GetInboxData";
                var queryParams = new Dictionary<string, string>{
                        { "refno", refno??"" },
                        { "comName", comName??"" },
                        { "mobileNo", mobileNo??"" },
                        { "entitycode", entitycode??"" },
                        { "EsclatedTo", EsclatedTo??"" },
                        { "userrole", userrole??"" },
                        { "hospcode", hospcode??"" },
                        { "FromDate", FromDate??"" },
                        { "ToDate", ToDate??"" },
                        { "searchCC", searchCC??"" },
                        { "caseType", caseType??"" },
                        { "district", district??"" },
                };
                var result = objCommon.GetRequest(strURL, queryParams, null);
                dtresult = new DataTable();
                string Resultdata = result;
                if (!string.IsNullOrEmpty(Resultdata))
                {
                    dtresult = Encryption.Tabulate(Resultdata);
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }

        public string GetTrakingData( string refno, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/GrievanceController/GetTrakingData";
                var queryParams = new Dictionary<string, string>{
                        { "refno", refno??"" }
                };
                var result = objCommon.GetRequest(strURL, queryParams, null);
                dtresult = new DataTable();
                string Resultdata = result;
                if (!string.IsNullOrEmpty(Resultdata))
                {
                    dtresult = Encryption.Tabulate(Resultdata);
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "success";
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }

        public string Grievance_Insert_FeedBack(List<FeedbackModel> objListComplaintDtls)
        {
            string strResponse = string.Empty;           
            try
            {
                string strURL = WebAPIURL + "api/Feedback/SubmitFeedback";
                string jsonContent = JsonConvert.SerializeObject(objListComplaintDtls, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;

        }
    } 
    #endregion
}
