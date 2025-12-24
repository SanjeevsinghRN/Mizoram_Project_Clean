using RN.CLAIM_COMMON;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_MODEL
{
    public class TMS_Preauth_Model
    {
        readonly string WebAPIURL = ConfigurationManager.AppSettings["webapi_url_core"].ToString();
        Common objCommon = new Common();
        public string GetTms_MemberSearch(string searchBy, string searchValue)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetMemberDetails?searchBy={0}&searchValue={1}", searchBy, searchValue);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string SaveUpdatePreAuthDraft(string PreauthDraft)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreAuthDraftDetails");
                responseJson = objCommon.PostRequest_test(uri, PreauthDraft);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertPreAuthPatientDetails(string strPreauth)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreAuthPatientDetails");
                responseJson = objCommon.PostRequest_test(uri, strPreauth);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertPreMedicalDetials(string strPreauth)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreMedicalDetials");
                responseJson = objCommon.PostRequest_test(uri, strPreauth);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertPreAuthHospDetails(string strPreauth)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreAuthHospDetails");
                responseJson = objCommon.PostRequest_test(uri, strPreauth);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertAllPreAuthDetails(string strPreauth)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertAllPreAuthDetails");
                responseJson = objCommon.PostRequest_test(uri, strPreauth);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertRerequestPreAuthdetails(string strPreauth)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertRerequestPreAuthdetails");
                responseJson = objCommon.PostRequest_test(uri, strPreauth);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string FetchPreAuthSubmittedDetails(string refno, bool IsEmergency)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchPreAuthSubmittedDetails?refno={0}&IsEmergency={1}", refno, IsEmergency);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetINSCode(string instext)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchInscode?InsText={0}", instext);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string SavePreAuthDraftFiles(string strPreauthDraftFiles)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/SavePreAuthDraftFiles");
                responseJson = objCommon.PostRequest_test(uri, strPreauthDraftFiles);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        #region Preauth Logic
        public string FetchPreAuthInboxSearch(string HospCode, string Refno, string Name, string Urnno, string Cardno, string Entitycode)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchPreAuthInboxSearch?HospCode={0}&Refno={1}&Name={2}&Urnno={3}&Cardno={4}&Entitycode={5}", HospCode, Refno, Name, Urnno, Cardno, Entitycode);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string FetchHISInfoSubmittedData(string refno)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchHISInfoSubmittedData?refno={0}", refno);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string FetchHISPatientDetails(string Refno)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchHISPatientDetails?Refno={0}", Refno);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public DataTable PreAuthDisplay(string HospCode, string refno)
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/PreAuthDisplay?HospCode={0}&Refno={1}", HospCode, refno);
                responseJson = objCommon.GetRequest(uri);
                dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return dt;
        }
        #endregion

        #region Discharge Logic
        public string FetchDischargeInbox(string hospCode, string btnType, string entitycode)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchDischargeInbox?hospCode={0}&btnType={1}&entitycode={2}", hospCode, btnType, entitycode);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string FetchDischargeInboxSearch(string HospCode, string Refno, string Name, string Urnno, string Cardno, string Entitycode)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchDischargeInboxSearch?HospCode={0}&Refno={1}&Name={2}&Urnno={3}&Cardno={4}&Entitycode={5}", HospCode, Refno, Name, Urnno, Cardno, Entitycode);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertPreauthDischargeTreatmentDetails(string strRequestJSON)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreauthDischargeTreatmentDetails");
                responseJson = objCommon.PostRequest_test(uri, strRequestJSON);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertPreauthDischargeFollowUpDetails(string strRequestJSON)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreauthDischargeFollowUpDetails");
                responseJson = objCommon.PostRequest_test(uri, strRequestJSON);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertPreauthDischargeLAMADAMADetails(string strLAMADAMA)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreauthDischargeLAMADAMADetails");
                responseJson = objCommon.PostRequest_test(uri, strLAMADAMA);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertPreauthFinalDischargeDate(string strRequestJSON)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreauthFinalDischargeDate");
                responseJson = objCommon.PostRequest_test(uri, strRequestJSON);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string FetchPreauthDischargeTreatmentDetails(string strRefNo)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchPreauthDischargeTreatmentDetails?Refno={0}", strRefNo);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string FetchPreauthDischargeFollowUpDetails(string strRefNo)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchPreauthDischargeFollowUpDetails?Refno={0}", strRefNo);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string FetchPreauthDischargeLAMADAMADetails(string strRefNo)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchPreauthDischargeLAMADAMADetails?Refno={0}", strRefNo);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string FetchPreauthDischargeDateDetails(string strRefNo)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchPreauthDischargeDateDetails?Refno={0}", strRefNo);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public DataTable FillReRequestDetails(string HospCode, string refno)
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FetchReRequestDetails?HospCode={0}&Refno={1}", HospCode, refno);
                responseJson = objCommon.GetRequest(uri);
                dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return dt;
        }
        public string RevokeDeniedCase(string refno)
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/RevokeDeniedCase?Refno={0}", refno);
                responseJson = objCommon.GetRequest(uri);
                //dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string DeletePreauthDraft(string json)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/DeletePreauthDraft");
                responseJson = objCommon.PostRequest_test(uri, json);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public DataTable GetPeratuhInbox(string hospCode, string BtnType, string provoider)
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetPreauthInbox?hospCode={0}&BtnType={1}&provoider={2}", hospCode, BtnType, provoider);
                responseJson = objCommon.GetRequest(uri);
                dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return dt;
        } 
        public DataTable GetPeratuhInboxSearch(string hospCode, string refno, string name, string urnno, string cardno, string entitycode)
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetPreauthInboxSearch?hospCode={0}&refno={1}&name={2}&urnno={3}&entitycode={4}&name={5}", hospCode, refno, name, urnno, cardno, entitycode);
                responseJson = objCommon.GetRequest(uri);
                dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return dt;
        }
        public DataTable GetHisInfoSubmittedData(string refno)
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetHisInfoSubmittedData?refno={0}",  refno);
                responseJson = objCommon.GetRequest(uri);
                dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return dt;
        }
        public DataTable getAllUrlPath()
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetAllUrlPath");
                responseJson = objCommon.GetRequest(uri);
                dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return dt;
        }
        #endregion

        public bool isPageExits(string entitytype, string userRole, string url)
        {
            //OleDbCommand entityURLCmd = null;
            //OleDbDataReader entityURLDR = null;
            bool result = false;
            DataTable dtP = new DataTable();
            int pageCnt = 0;
            try
            {
                if (System.Web.HttpContext.Current.Application["AllUrlPath"] == null)
                {
                    System.Web.HttpContext.Current.Application["AllUrlPath"] = getAllUrlPath();
                }
                if (System.Web.HttpContext.Current.Application["AllUrlPath"] != null)
                {
                    dtP = (DataTable)System.Web.HttpContext.Current.Application["AllUrlPath"];
                }
                DataView dv = new DataView(dtP);
                DataView dvUrl = new DataView(dtP);
                dvUrl.RowFilter = "Entitytype='" + entitytype + "' and Role='" + userRole + "' and url='" + url + "'";
                if (dvUrl.ToTable().Rows.Count > 0)
                {
                    pageCnt = dvUrl.ToTable().Rows.Count;
                }

                //string cmdString = "Select count(*) from Entity_URL_PAGE where Entitytype=? and Role=? and url=?";
                //entityURLCmd = new OleDbCommand(cmdString, conn);
                //entityURLCmd.Parameters.AddWithValue("@Entitytype", entitytype);
                //entityURLCmd.Parameters.AddWithValue("@Role", userRole);
                //entityURLCmd.Parameters.AddWithValue("@url", url);
                //conn.Open();
                //int pageCnt = (int)entityURLCmd.ExecuteScalar();

                result = pageCnt > 0 ? true : false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //if (entityURLDR != null)
                //{
                //    entityURLDR.Close();
                //    entityURLDR.Dispose();
                //}
                //if (entityURLCmd != null) entityURLCmd.Dispose();
                //if (conn.State == ConnectionState.Open)
                //{
                //    conn.Close();
                //}
            }
            return result;
        }

        public string GetMandatoryDocu(string proCode, string Level , string isGov)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetMandatoryDocu?proCode={0}&Level={1}&isGov={2}", proCode, Level, isGov);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string UpdateBrowseDetails(string strPreauthDraftFiles)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/UpdateBrowseDetails");
                responseJson = objCommon.PostRequest_test(uri, strPreauthDraftFiles);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string SubmitPreAuth(string strPreauth)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/SubmitPreAuth");
                responseJson = objCommon.PostRequest_test(uri, strPreauth);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetpreAuthDocu(string refNo)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetpreAuthDocu?refNo={0}", refNo);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetSumAssuredBalance(string refNo)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetSumAssuredBalance?refNo={0}", refNo);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string CheckProceduresAutoApproved(string ProCodes, string isGov)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/CheckProceduresAutoApproved?proCode={0}&isGov={1}", ProCodes, isGov);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetProcedurePopupMappingAsync(string ReferenceNo, string Role, string procedureCode, string isGov)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetProcedurePopupMapping?ReferenceNo={0}&Role={1}&procedureCode={2}&isGov={3}", ReferenceNo, Role, procedureCode, isGov);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string InsertUploadRabFile(string refno, int hid, string filename, string createdBy, string module)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertUploadRabFile?refno={0}&hid={1}&filename={2}&createdBy={3}&module={4}", refno, hid, filename, createdBy, module);
                responseJson = objCommon.PostRequest_test(uri,"");
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetUploadRabData(string refno, string module)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetUploadRabData?refno={0}&module={1}", refno, module);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public DataTable isValidateMUHCSIdFormat(string muhcsid)
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/isValidateMUHCSIdFormat?muhcsid={0}", muhcsid);
                responseJson = objCommon.GetRequest(uri);
                dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return dt;
        }
        public string GetPreauthValidation(string refno, string historyid)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetPreauthValidation?refno={0}&historyid={1}", refno, historyid);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetTPAHistory(string refno)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetTPAHistory?refno={0}", refno);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string FillReportGridView(string refno, string historyid)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FillReportGridView?refno={0}&historyid={1}", refno, historyid);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetPreAuthDisplay(string entitycode, string refno)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/GetPreAuthDisplay?entitycode={0}&refno={1}", entitycode, refno);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public DataTable FillMasterHospitalDetails()
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/FillMasterHospitalDetails");
                responseJson = objCommon.GetRequest(uri);
                dt = objCommon.ConvertJsonToDataTable(responseJson);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return dt;
        }
        public string UpdateOfflineHospital(string hospcode, bool toggle_status)
        {
            DataTable dt = null;
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/UpdateOfflineHospital?Hospcode={0}&toggle_status={1}", hospcode, toggle_status);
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

