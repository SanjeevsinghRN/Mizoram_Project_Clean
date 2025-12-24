using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RN.CLAIM_COMMON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;

namespace RN.CLAIM_MODEL
{
    public class HEM_Model
    {
        readonly string WebAPIURL = ConfigurationManager.AppSettings["webapi_url_core"].ToString();
        //readonly string WebAPIURL = "https://localhost:44371/";

        Common objCommon = new Common();
        public string GetEntityName(string entitycode)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetEntityName";
                var queryParams = new Dictionary<string, string>{
                        { "entityCode", entitycode } };
                strResponse  = objCommon.GetRequest(strURL, queryParams, null);
               
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return strResponse;

        }
        public string GetCurrentStatus(string strRefId, string strHid)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetCurrentStatus";
                var queryParams = new Dictionary<string, string>{
                        { "strRefId", strRefId } ,
                    { "strHid",strHid} };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                string cachkey = "EmpanelProviderStatus_" + strRefId + "_" + strHid;
                HttpRuntime.Cache.Insert(cachkey, strResponse, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));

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
        public bool CheckAvailabePayerCode(string PayerCode)
        {
            bool isAvailable;
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetEntityName";
                var queryParams = new Dictionary<string, string>{
                        { "entityCode", PayerCode } };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (strResponse != null)
                {
                    return isAvailable = true;
                }
                return isAvailable=false;
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return isAvailable;
        }
        public bool CheckBlackList(string inputstr)
        {
            string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/", "__" };
            bool retval = false;
            for (int i = 0; i < blacklist.Length; i++)
            {
                if (inputstr.Contains(blacklist[i].ToString()))
                {
                    retval = true;
                    break;
                }
            }
            return retval;
        }
        public  DataTable GetPayerHealthScheme(string entitycode)
        {
            string strResponse = string.Empty;
            DataTable dtresult = new DataTable();
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetPayerHealthScheme";
                var queryParams = new Dictionary<string, string>{
                        { "entitycode", entitycode } };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
                string cachekey = "HCPayerHealthScheme_" + entitycode;
                if (dtresult.Rows.Count > 0)
                {
                    HttpRuntime.Cache.Insert(cachekey, dtresult, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;

        }
        public string DeleteSpecistDetailsBasedOnType(string refno, string hid, string specialityId, string type)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/DeleteSpecistDetailsBasedOnType";
                var queryParams = new Dictionary<string, string>{
                        { "refno", refno },
                        { "hid", hid },
                        { "specialityId", specialityId },
                        { "type", type },
                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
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
        public string GetHidwithdraft(string entitycode)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetHidwithdraft";
                var queryParams = new Dictionary<string, string>{
                        { "reffno", entitycode } };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);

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
        public DataTable GetMasterTypeDate(string entitycode, string entityType, string MasterType)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetMasterTypeDate";
                var queryParams = new Dictionary<string, string>{
                        { "entitycode", entitycode },
                { "entityType", entityType } ,
                { "MasterType", MasterType } };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;

        }
        public DataTable GetEmpanelmentData(string strRefId, string strHid)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                strHid = strHid.Trim().Replace("\\", "").Trim('"');
                string strUrl = WebAPIURL + "api/HEM/GetEmpanelmentData";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefId",strRefId },
                    {"strHid",strHid }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
                if (dtresult != null)
                {
                    var columnValues = new List<Dictionary<string, string>>();
                    foreach (DataRow row in dtresult.Rows)
                    {
                        var rowValues = new Dictionary<string, string> {
                             {"CURRENT_STATUS", row["CURRENT_STATUS"].ToString()},
                             {"APPROVE_STATUS", row["APPROVE_STATUS"].ToString()},
                             {"VERIFIER_STATUS", row["VERIFIER_STATUS"].ToString()},
                             {"VALIDATOR_STATUS", row["VALIDATOR_STATUS"].ToString()}
                        };
                        columnValues.Add(rowValues);
                    }

                    string cachkey = "EmpanelData_" + strRefId + "_" + strHid;
                    HttpRuntime.Cache.Insert(cachkey, new { dtresult, columnValues }, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable getCriterion(string strRefId, string strHid, string entitytype, string entitycode, string masterType)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/FetchCriterion";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefId",strRefId },
                    {"strHid",strHid },
                    {"entitytype",entitytype },
                    {"entitycode",entitycode },
                    {"masterType",masterType }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable FetchDetailsBasedOnTheType(string strRefId, string strHid,string type)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/FetchDetailsBasedOnTheType";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefId",strRefId },
                    {"strHid",strHid },
                    {"type",type}
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable SelectMedicalSpeciality(string entityType)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/SelectMedicalSpeciality";
                var queryParams = new Dictionary<string, string>
                {
                    {"entityType",entityType }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetEmpanelmentData_Employee(string strRefId, string strHid)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                strHid = strHid.Trim().Replace("\\", "").Trim('"');
                string strlUrl = WebAPIURL + "api/HEM/GetEmpanelmentData_Employee";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefId",strRefId },
                    {"strHid",strHid }
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult=Encryption.Tabulate(strResponse);
                }              
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable isEmpanelmentExists(string MD_MOBILE, string MD_EMAIL)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/isEmpanelmentExists";
                var queryParams = new Dictionary<string, string>
                {
                    //{"PAYERCODE",PAYERCODE },
                    //{"PROVIDER_TYPE",PROVIDER_TYPE },
                    //{"PINCODE",PINCODE},
                    {"MD_MOBILE",MD_MOBILE },
                    {"MD_EMAIL" ,MD_EMAIL},
                    //{"REFNO",REFNO }
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable PayerDistrict(string entityCode)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/GetPayerDistrict";
                var queryParams = new Dictionary<string, string>
                {
                    {"entitycode",entityCode }          
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetSpecilityUnits(string refNo, string hid, string specilaityid,string units)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/FetchSpecialityUnit";
                var queryParams = new Dictionary<string, string>
                {
                    {"refNo",refNo },
                    {"hid",hid },
                    {"specialityid",specilaityid },
                    {"Unit",units }
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetSpecialityICU(string refNo, string hid, string specilaityid, string Unit, string Designation)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/FetchSpecialityICU";
                var queryParams = new Dictionary<string, string>
                {
                    {"refNo",refNo },
                    {"hid",hid },
                    {"specialityid",specilaityid },
                    {"Unit",Unit },
                    {"Designation" ,Designation}
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable getInfraDesignation(string refNo, string hid, string Unit, string Designation)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/FetchInfraDesignation";
                var queryParams = new Dictionary<string, string>
                {
                    {"refno",refNo },
                    {"hid",hid },
                    {"Unit",Unit },
                    {"Designation",Designation }
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dtresult;
        }
        public DataTable GetDetailsBasedOnTypeWithEntityType(string refno, string hid, string entitytype, string entitycode, string Type)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/FetchDetailsBasedOnEntityType";
                var queryParams = new Dictionary<string, string>
                {
                    {"refno",refno },
                    {"hid",hid },
                    {"entitytype",entitytype },
                    {"entitycode",entitycode },
                    {"Type" ,Type}
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }       
            return dtresult;
        }
        public string[] InsertHospitalEmpanelmentDemographic(HospitalEmpanelmentDataBO_v1 HospitalEmpanelmentData)
        {
            string[] result = new string[2];
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertHospitalEmpanelmentDemographic";
                string jsonContent= JsonConvert.SerializeObject(HospitalEmpanelmentData, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
                var objects = JsonConvert.DeserializeObject<List<object>>(strResponses);
                 result = objects.Select(obj => JsonConvert.SerializeObject(obj)).ToArray();
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return result;
        }
        public void InsertUpdateHospitalSpecialistInfo(HospitalSpecialistInfo hospitalSpecialistInfo)
        {
            
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertUpdateHospitalSpecialistInfo";
                string jsonContent = JsonConvert.SerializeObject(hospitalSpecialistInfo, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
         
        }
        public void InsertEmpanelCriterion(EmpanelCriterion empanelCriterion)
        {

            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertEmpanelCriterion";
                string jsonContent = JsonConvert.SerializeObject(empanelCriterion, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertGeneralInfrastructure(GeneralInfrastructureInfo generalInfrastructureInfo)
        {
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertGeneralInfrastructure";
                string jsonContent = JsonConvert.SerializeObject(generalInfrastructureInfo, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertRehabdetails(HospEmpanelRehabBO objHospEmpanelRehabBO)
       {

            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertRehabdetails";
                string jsonContent = JsonConvert.SerializeObject(objHospEmpanelRehabBO, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertRehabdetails1(HospEmpanelRehab2BO objHospEmpanelRehab2BO)
        {

            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertRehabdetails1";
                string jsonContent = JsonConvert.SerializeObject(objHospEmpanelRehab2BO, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertRehabdetails2(HospEmpanelRehab1BO objHospEmpanelRehab1BO)
        {

            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertRehabdetails2";
                string jsonContent = JsonConvert.SerializeObject(objHospEmpanelRehab1BO, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public void InsertRehabdetails3(HospEmpanelRehab3BO objHospEmpanelRehab3BO)
        {

            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertRehabdetails3";
                string jsonContent = JsonConvert.SerializeObject(objHospEmpanelRehab3BO, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public DataTable GetRehabilitationData(string strRefId, string strHid)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                strHid = strHid.Trim().Replace("\\", "").Trim('"');
                string strUrl = WebAPIURL + "api/HEM/GetRehabilitationData";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefId",strRefId },
                    {"strHid",strHid }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }

        public string InsertHospitalEmpanelEmployee(List<Employee>emp,string RefNo,string Hid)
        {
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertHospitalEmpanelEmployee";
                HospitalEmpanelEmployeeRequest EmployeeRequest = new HospitalEmpanelEmployeeRequest();
                EmployeeRequest.Employeelst = emp;
                EmployeeRequest.RefNo = RefNo;
                EmployeeRequest.Hid = Hid;
                string jsonContent = JsonConvert.SerializeObject(EmployeeRequest, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
             
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponses;
        }
        public string InsertAuthorizedApplicantInfo(HospitalEmpanelmentDataBO_v1 hospitalEmpanelment)
        {
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertAuthorizedApplicantInfo";
                string jsonContent = JsonConvert.SerializeObject(hospitalEmpanelment, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponses;
        }
        public string InsertEmpanalmentRequest(HospitalEmpanelmentDataBO_v1 hospitalEmpanelmentData)
        {
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertEmpanalmentRequest";
                string jsonContent = JsonConvert.SerializeObject(hospitalEmpanelmentData, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponses;
        }
        public void GetPayerDistrict(string entitycode)
        {
            DataTable dt = null;
            DataTable dt1 = null;
            string cachekey = "";
            try
            {
                dt1 = new DataTable();
                dt = PayerDistrict(entitycode);
                cachekey = entitycode + "EnablePayerDistrict";
                if (dt.Rows.Count > 0)
                {
                    HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                    dt1 = PayerDistrict(entitycode);
                    cachekey = "EntityDistrict_" + entitycode;
                    HttpRuntime.Cache.Insert(cachekey, dt1, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
                }
                else
                {
                    HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            finally
            {

                if (dt != null)
                {
                    dt.Dispose();
                }
                if (dt1 != null)
                {
                    dt1.Dispose();
                }
            }
        }
        public string InsertUpdatePanTanDetail(HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataB)
        {
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertUpdatePanTanDetail";
                string jsonContent = JsonConvert.SerializeObject(objHospitalEmpanelmentDataB, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponses;
        }
        public List<string> ValidateDemographicFieldsData(HospitalEmpanelmentDataBO_v1 Details)
        {
            string strResponses = string.Empty;
            List<string> result = new List<string>();
            try
            {
                string strUrl = WebAPIURL + "api/HEM/ValidateDemographicFields";
                string jsonContent = JsonConvert.SerializeObject(Details, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

                // Check if strResponses is empty or null
                if (string.IsNullOrEmpty(strResponses))
                {
                    // Return an empty list or log the issue
                    return result; // result will already be empty
                }

                // If the response is not empty, deserialize it
                var objects = JsonConvert.DeserializeObject<List<object>>(strResponses);
                result = objects.Select(obj => JsonConvert.SerializeObject(obj)).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }
        public List<string> validatepantandetail(HospitalEmpanelmentDataBO_v1 Details)
        {
            string strResponses = string.Empty;
            List<string> result = new List<string>();
            try
            {
                string strUrl = WebAPIURL + "api/HEM/ValidatePanTanDetails";
                string jsonContent = JsonConvert.SerializeObject(Details, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

                // Check if strResponses is empty or null
                if (string.IsNullOrEmpty(strResponses))
                {
                    // Return an empty list or log the issue
                    return result; // result will already be empty
                }

                // If the response is not empty, deserialize it
                var objects = JsonConvert.DeserializeObject<List<object>>(strResponses);
                result = objects.Select(obj => JsonConvert.SerializeObject(obj)).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }
        public List<string> ValidateApplicantInfo(HospitalEmpanelmentDataBO_v1 Details)
        {
            string strResponses = string.Empty;
            List<string> result = new List<string>();
            try
            {
                string strUrl = WebAPIURL + "api/HEM/ValidateApplicantInfo";
                string jsonContent = JsonConvert.SerializeObject(Details, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

                // Check if strResponses is empty or null
                if (string.IsNullOrEmpty(strResponses))
                {
                    // Return an empty list or log the issue
                    return result; // result will already be empty
                }

                // If the response is not empty, deserialize it
                var objects = JsonConvert.DeserializeObject<List<object>>(strResponses);
                result = objects.Select(obj => JsonConvert.SerializeObject(obj)).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        public string InsertUpdateBankDetail(HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataB)
        {
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertUpdateBankDetail";
                string jsonContent = JsonConvert.SerializeObject(objHospitalEmpanelmentDataB, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponses;
        }
        public  DataTable GetSpecialityCriteriaProcedureICUDetail(string typeOfDetails,string refNo, string hid, string specialityid)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            string strlUrl = string.Empty;
            try
            {
                if (typeOfDetails == "Criteria")
                {
                     strlUrl = WebAPIURL + "api/HEM/FetchSpecialityCriteria";
                }
                else if(typeOfDetails== "Procedure")
                {
                    strlUrl = WebAPIURL + "api/HEM/FetchSpecialityProcedure";
                }
                else if(typeOfDetails== "SpecialityDetail")
                {
                    strlUrl = WebAPIURL + "api/HEM/FetchSpecialityDetail"; 
                }
                else if (typeOfDetails == "ICU")
                {
                    strlUrl = WebAPIURL + "api/HEM/FetchSpecialityICU";
                }
                var queryParams = new Dictionary<string, string>
                {
                    {"refNo",refNo },
                     {"hid",hid },
                      {"specialityid",specialityid },

                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        //public string InsertMedicalCareEstablishmentRegistrationDetails(HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO, DataTable dtTable)
        //{
        //    string strResponses = string.Empty;
        //    try
        //    {
        //        EmpanelAccountCertificate empanelAccount = new EmpanelAccountCertificate();

        //        if (dtTable.Rows.Count > 0)
        //        {
        //            DataRow firstRow = dtTable.Rows[0];
        //            {
        //                empanelAccount.RefNo = firstRow["REFNO"].ToString();
        //                empanelAccount.HID = firstRow["HID"].ToString();
        //                empanelAccount.AccCerTypeId = firstRow["ACC_CERT_TYPE_ID"].ToString();
        //                empanelAccount.EffectiveDate = firstRow["EFFECTIVE_DATE"]?.ToString();
        //                empanelAccount.UploadFile = firstRow["UPLOAD_FILE"].ToString();
        //                empanelAccount.CreatedBy = firstRow["CREATED_BY"].ToString();
        //                empanelAccount.CreatedOn = firstRow["CREATED_ON"].ToString(); ;
        //            }
        //        }

        //            MedicalCareEstablishmentRegistrationDetails objMedicalRegistrationData1 = new MedicalCareEstablishmentRegistrationDetails();
        //            objMedicalRegistrationData1.hospitalEmpanelmentDataBO = objHospitalEmpanelmentDataBO;
        //            objMedicalRegistrationData1.empanelAccount = empanelAccount;

        //            string strUrl = WebAPIURL + "api/HEM/InsertMedicalCareEstablishmentRegistrationDetails";
        //            string jsonContent = JsonConvert.SerializeObject(objMedicalRegistrationData1, Newtonsoft.Json.Formatting.Indented);
        //            strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return strResponses;
        //}


        public string InsertMedicalCareEstablishmentRegistrationDetails(HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO, DataTable dtTable)
        {
            string strResponses = string.Empty;
            try
            {
                List<EmpanelAccountCertificate> empanelAccountList = new List<EmpanelAccountCertificate>();

                foreach (DataRow row in dtTable.Rows)
                {
                    EmpanelAccountCertificate empanelAccount = new EmpanelAccountCertificate
                    {
                        RefNo = row["REFNO"].ToString(),
                        HID = row["HID"].ToString(),
                        AccCerTypeId = row["ACC_CERT_TYPE_ID"].ToString(),
                        EffectiveDate = row["EFFECTIVE_DATE"]?.ToString(),
                        UploadFile = row["UPLOAD_FILE"].ToString(),
                        CreatedBy = row["CREATED_BY"].ToString(),
                        CreatedOn = row["CREATED_ON"].ToString()
                    };

                    empanelAccountList.Add(empanelAccount);
                }

                MedicalCareEstablishmentRegistrationDetails objMedicalRegistrationData = new MedicalCareEstablishmentRegistrationDetails
                {
                    hospitalEmpanelmentDataBO = objHospitalEmpanelmentDataBO,
                    empanelAccountList = empanelAccountList  
                };

                string strUrl = WebAPIURL + "api/HEM/InsertMedicalCareEstablishmentRegistrationDetails";
                string jsonContent = JsonConvert.SerializeObject(objMedicalRegistrationData, Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return strResponses;
        }


        //bhavya
        public DataTable FetchAccreditationsCertifications(string strRefno, string strHid, string strentitytype, string strentitycode)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/FetchAccreditationsCertifications";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefno",strRefno },
                    {"strHid",strHid },
                    {"strentitytype",strentitytype },
                    {"strentitycode",strentitycode }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetAutoAffiliation(string entitycode)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/GetAutoAffiliation";
                var queryParams = new Dictionary<string, string>
                {
                    {"entitycode",entitycode }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public string existHopitalregNO(string regno, string tpacode, string type)
        {
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/existHopitalregNO";
                var queryParams = new Dictionary<string, string>
                {
                    {"regno",regno },
                    {"tpacode",tpacode },
                    {"type",type }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
               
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
        public DataTable GetMasterTypeData(string MasterTypeCode, string entitycode)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/GetMasterTypeData";
                var queryParams = new Dictionary<string, string>
                {
                    {"MasterTypeCode",MasterTypeCode },
                    {"entitycode",entitycode }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable FillEmpSpecialistInfoGrid(string Reffno, string Hid)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/FillEmpSpecialistInfoGrid";
                var queryParams = new Dictionary<string, string>
                {
                    {"Reffno",Reffno },
                    {"Hid",Hid }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetSpecialityCriteria(string refNo, string hid, string SPECIALITYID) //sp
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/GetSpecialityCriteria";
                var queryParams = new Dictionary<string, string>
                {
                    {"refno",refNo },
                    {"hid",hid },
                    {"SPECIALITYID",SPECIALITYID }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetSpecialityProcedure(string refNo, string hid, string SPECIALITYID)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/GetSpecialityProcedure";
                var queryParams = new Dictionary<string, string>
                {
                    {"refno",refNo },
                    {"hid",hid },
                    {"SPECIALITYID",SPECIALITYID }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetSpecialityDetail(string refNo, string hid, string SPECIALITYID)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/GetSpecialityDetail";
                var queryParams = new Dictionary<string, string>
                {
                    {"refno",refNo },
                    {"hid",hid },
                    {"SPECIALITYID",SPECIALITYID }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable SelectCategoriesWiseBedInfrastructure(string REFNO, string HID, string entitytype, string entitycode)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/SelectCategoriesWiseBedInfrastructure";
                var queryParams = new Dictionary<string, string>
                {
                    {"REFNO",REFNO },
                    {"HID",HID },
                    {"entitytype",entitytype },
                    {"entitycode",entitycode }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public string GetPackageListFileName(string entitycode)
        {
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/GetPackageListFileName";
                var queryParams = new Dictionary<string, string>
                {
                    {"entitycode",entitycode}
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);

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
        public DataTable SearchEmpanelmentdata(string Refno, string CEOMobile, string CEOEmail, string EntityPANNo, string EntityREGNo)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/SearchEmpanelmentdata";
                var queryParams = new Dictionary<string, string>
                {
                    {"Refno",Refno },
                    {"CEOMobile",CEOMobile },
                    {"CEOEmail",CEOEmail },
                    {"EntityPANNo",EntityPANNo },
                    {"EntityREGNo",EntityREGNo }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetRegistrationDetails(string tabname)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetRegistrationDetails";
                var queryParams = new Dictionary<string, string>{
                        { "tabname", tabname },
                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;

        }
        public string UpdateRegistrationStatus(UpdateRegistrationStatus UpdateRegistrationStatus)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/UpdateRegistrationStatus";
                //var queryParams = new Dictionary<string, string>
                //{
                //    { "refno", refno },
                //    { "action", action }
                //};
                //strResponse = objCommon.GetRequest(strURL, queryParams, null);
                string jsonContent = JsonConvert.SerializeObject(UpdateRegistrationStatus, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                strResponse = "Error: " + ex.Message;
            }
            finally
            {

            }
            return strResponse;
        }
        public DataTable GetSVCRegistrationDetails()
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetSVCRegistrationDetails";
                //var queryParams = new Dictionary<string, string>{
                //        { "tabname", tabname },
                //};
                strResponse = objCommon.GetRequest(strURL, null, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;

        }
        public DataTable GetDVCRegistrationDetails()
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetDVCRegistrationDetails";
                //var queryParams = new Dictionary<string, string>{
                //        { "tabname", tabname },
                //};
                strResponse = objCommon.GetRequest(strURL, null, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;

        }
        public string UpdateVerificationStatus(UpdateVerificationStatus updateVerificationStatus)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/UpdateVerificationStatus";
                //var queryParams = new Dictionary<string, string>
                //{
                //    { "refno", refNo },
                //    { "isVerified", isVerified }
                //};
                //strResponse = objCommon.GetRequest(strURL, queryParams, null);
                string jsonContent = JsonConvert.SerializeObject(updateVerificationStatus, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                strResponse = "Error: " + ex.Message;
            }
            finally
            {

            }
            return strResponse;
        }
        public DataTable GetProviderStatus(string userrole, string lookup_type_id)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetProviderStatus";
                var queryParams = new Dictionary<string, string>
                {
                    {"userrole",userrole },
                    {"lookup_type_id",lookup_type_id }
                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public string UpdateTDS(UpdateTDS_Percent updateTDS_Percent)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/UpdateTDS";
                string jsonContent = JsonConvert.SerializeObject(updateTDS_Percent, Newtonsoft.Json.Formatting.Indented);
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
        public DataTable GetHospitalEmpanelmentSearchData(string hospRefNo,string hospName ,string hospCode ,string district ,string email ,string phoneNo,string hospType)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetHospitalEmpanelmentSearchData";
                var queryParams = new Dictionary<string, string>
                {
                    {"hospRefNo",hospRefNo },
                    {"hospName",hospName },
                    {"hospCode",hospCode },
                    {"district",district },
                    {"email",email },
                    {"phoneNo",phoneNo },
                    {"hospType",hospType }
                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable LoadRegistrationEmpanelmentRecords(string buttonType)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/LoadRegistrationEmpanelmentRecords";
                var queryParams = new Dictionary<string, string>
                {
                    {"buttonType",buttonType}
                    
                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable LoadVerificationEmpanelmentRecords(string buttonType)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/LoadVerificationEmpanelmentRecords";
                var queryParams = new Dictionary<string, string>
                {
                    {"buttonType",buttonType}

                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable LoadValidationEmpanelmentRecords(string buttonType)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/LoadValidationEmpanelmentRecords";
                var queryParams = new Dictionary<string, string>
                {
                    {"buttonType",buttonType}

                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable LoadApprovalEmpanelmentRecords(string buttonType)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/LoadApprovalEmpanelmentRecords";
                var queryParams = new Dictionary<string, string>
                {
                    {"buttonType",buttonType}

                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable GetIncentiveScoringDetails()
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/GetIncentiveScoringDetails";
                //var queryParams = new Dictionary<string, string>{
                //        { "tabname", tabname },
                //};
                strResponse = objCommon.GetRequest(strURL, null, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;

        }

        public DataTable GetIncentiveMaster(string strRefId)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                //strHid = strHid.Trim().Replace("\\", "").Trim('"');
                string strlUrl = WebAPIURL + "api/HEM/GetIncentiveMaster";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefId",strRefId }
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }

        public string UpdateIncentiveScoring(UpdateIncentiveScoring updateIncentiveScoring)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/UpdateIncentiveScoring";
                string jsonContent = JsonConvert.SerializeObject(updateIncentiveScoring, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                strResponse = "Error: " + ex.Message;
            }
            finally
            {

            }
            return strResponse;
        }

        public DataTable LoadIncentivesEmpanelmentRecords(string buttonType)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/LoadIncentivesEmpanelmentRecords";
                var queryParams = new Dictionary<string, string>
                {
                    {"buttonType",buttonType}

                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }


        #region Re-Request empanelment

        public string[] Create_NewHistory_Id(NewHistoryDetails newHistoryDetails, DataTable dtTableMed=null, DataTable dtTableFunct=null, DataTable dtTableSpec=null, DataTable dtCategories=null, DataTable dtCritical=null, DataTable dtEquipment=null, DataTable dtTablePast=null, DataTable dtSpecialists=null, DataTable dtOtStaff=null)
        {
            string[] result = new string[2];
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/Create_NewHistory_Id";
                string jsonContent = JsonConvert.SerializeObject(newHistoryDetails, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
                //var response = JsonConvert.DeserializeObject<ApiResponse_dt>(strResponses);

                var jsonObj = JObject.Parse(strResponses);
                var dataToken = jsonObj["Data"];
                var message = jsonObj["Message"]?.ToString();
                if (dataToken != null && dataToken.Type == JTokenType.Array)
                {                   
                    var response = JsonConvert.DeserializeObject<ApiResponse_dt>(strResponses);
                    result[0] = JsonConvert.SerializeObject(response.Data); // the DataTable
                }
                else
                {
                    result[0] = dataToken?.ToString();
                }

                result[1] = message;
            

               // result[0] = JsonConvert.SerializeObject(response.Data);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }


        #endregion

        #region MOU
        public DataTable GetApprovedHEMDetails()
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                //strHid = strHid.Trim().Replace("\\", "").Trim('"');
                string strlUrl = WebAPIURL + "api/HEM/GetApprovedHEMDetails";           
                strResponse = objCommon.GetRequest(strlUrl, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public string UpdateMOUDetails(UpdateMOUDetails objMOU)
        {
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/UpdateMOUDetails";
                string jsonContent = JsonConvert.SerializeObject(objMOU, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponses;
        }
        public DataTable GetMOUSavedRecords(string payer_code,string hosp_code)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/GetMOUSavedRecords";
                var queryParams = new Dictionary<string, string>
                {
                    {"payer_code",payer_code },
                    {"hosp_code",hosp_code }
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public string DeleteMOUDetails(UpdateMOUDetails objMou)
        {
            string strResponses = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/DeleteMOUDetails";
                var queryParams = new Dictionary<string, string>
                {
                   { "provider_code", objMou.Mou_ProviderCode } ,
                   { "payer_code",objMou.Mou_PayerCode},
                   {"refno",objMou.Refno},
                   {"hid",objMou.Hid.ToString()}
                };
                strResponses = objCommon.GetRequest(strURL, queryParams, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponses;
        }
        public DataTable GetProviderCode(string strRefId, string strHid)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                strHid = strHid.Trim().Replace("\\", "").Trim('"');
                string strUrl = WebAPIURL + "api/HEM/GetProviderCode";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefId",strRefId },
                    {"strHid",strHid }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }

        public DataTable LoadMOUEmpanelmentRecords(string buttonType)
        {
            DataTable dtresult = new DataTable();
            string strResponse;
            try
            {
                string strURL = WebAPIURL + "api/HEM/LoadMOUEmpanelmentRecords";
                var queryParams = new Dictionary<string, string>
                {
                    {"buttonType",buttonType}

                };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }

        #endregion

        #region HelperModel
        public ListItem[] GetState()
        {
            ListItem[] status = new ListItem[2];

            status[0] = new ListItem("SELECT", "SELECT");
            status[1] = new ListItem("MIZORAM", "MIZORAM");
            //status[2] = new ListItem("KARNATAKA", "KARNATAKA");
            //status[3] = new ListItem("KERALA", "KERALA");
            //status[4] = new ListItem("PONDICHERRY", "PONDICHERRY");
            //status[5] = new ListItem("TAMILNADU", "TAMILNADU");
            //status[6] = new ListItem("TELANGANA", "TELANGANA");

            return status;
        }
        public string SpecialCharacterErrorMsg()
        {
            //string str = "Please Remove Special Characters (',--,;,<,/>,/*,*/,__,>)";
            string str = "Please Remove Special Characters < \\' -- ; /> /* */ __ > ";
            return str;
        }
        public bool checkSpecialChar(string input)
        {
            string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/", "__", ">" };
            bool retval = true;
            for (int i = 0; i < blacklist.Length; i++)
            {
                if (input.Contains(blacklist[i].ToString()))
                {
                    return false;
                }
            }
            if (retval)
            {
                retval = Regex.IsMatch(input, @"^[a-zA-Z\s0-9,-.:{}|_ ?\/&%+=@#!+$^*()\[\]]+$");
            }
            return retval;
        }
        public bool checkNumeric(string input)
        {
            //foreach (char c in checkvalue)
            //{
            //    if (!char.IsDigit(c) && c != '.')
            //    {
            //        return false;
            //    }
            //}

            //return true;

            return Regex.IsMatch(input, @"^[0-9]+$");
        }
        public bool IsEmail(string Email)
        {
            string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
                @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
                @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
            Regex re = new Regex(strRegex);
            if (re.IsMatch(Email))
                return (true);
            else
                return (false);
        }
        public ListItem[] GetDistrict(string state)
        {
            ListItem[] status = new ListItem[1];

            if (state == "ANDHRA PRADESH")
            {
                status = new ListItem[2];
                status[0] = new ListItem("SELECT", "SELECT");
                status[1] = new ListItem("CHITTOOR", "CHITTOOR");
            }
            else if (state == "KARNATAKA")
            {
                status = new ListItem[2];
                status[0] = new ListItem("SELECT", "SELECT");
                status[1] = new ListItem("BANGALORE", "BANGALORE");
            }
            else if (state == "KERALA")
            {
                status = new ListItem[7];
                status[0] = new ListItem("SELECT", "SELECT");
                status[1] = new ListItem("ERNAKULAM", "ERNAKULAM");
                status[2] = new ListItem("KOLLAM", "KOLLAM");
                status[3] = new ListItem("KOTTAYAM", "KOTTAYAM");
                status[4] = new ListItem("PALAKKAD", "PALAKKAD");
                status[5] = new ListItem("THIRUVANANTHAPURAM", "THIRUVANANTHAPURAM");
                status[6] = new ListItem("WAYANAD", "WAYANAD");
            }
            else if (state == "PONDICHERRY")
            {
                status = new ListItem[3];
                status[0] = new ListItem("SELECT", "SELECT");
                status[1] = new ListItem("KARAIKAL", "KARAIKAL");
                status[2] = new ListItem("PONDICHERRY", "PONDICHERRY");
            }
            else if (state == "TELANGANA")
            {
                status = new ListItem[2];
                status[0] = new ListItem("SELECT", "SELECT");
                status[1] = new ListItem("HYDERABAD", "HYDERABAD");
            }
            else if (state == "MIZORAM")
            {
                status = new ListItem[9];
                status[0] = new ListItem("SELECT", "SELECT");
                status[1] = new ListItem("AIZAWL", "AIZAWL");
                status[2] = new ListItem("KOLASIB", "KOLASIB");
                status[3] = new ListItem("KHAWZAWL", "KHAWZAWL");
                status[4] = new ListItem("CHAMPHAI", "CHAMPHAI");
                status[5] = new ListItem("SERCHHIP", "SERCHHIP");
                status[6] = new ListItem("LAWNGTLAI", "LAWNGTLAI");
                status[7] = new ListItem("SIAHA", "SIAHA");
                status[8] = new ListItem("TUIPANG", "TUIPANG");
            }
            else
            {
                status[0] = new ListItem("SELECT", "SELECT");
            }

            return status;
        }
        public ListItem[] PanCardType()
        {
            ListItem[] Pan = new ListItem[3];
            Pan[0] = new ListItem("Permanent", "00");
            Pan[1] = new ListItem("Temporary", "01");
            Pan[2] = new ListItem("Corporate", "02");
            return Pan;
        }
        public ListItem[] GetAccType()
        {
            ListItem[] AccType = new ListItem[3];

            AccType[0] = new ListItem("Select Account Type", "0");
            AccType[1] = new ListItem("Current", "11");
            AccType[2] = new ListItem("Savings", "10");
            return AccType;
        }
        public ListItem[] GetEmployeeType()
        {
            ListItem[] EmpType = new ListItem[7];
            EmpType[0] = new ListItem("Full-Time Permanent", "0");
            EmpType[1] = new ListItem("Part-Time Permanent", "1");
            EmpType[2] = new ListItem("Full-Time Contract", "2");
            EmpType[3] = new ListItem("Part-Time Contract", "3");
            EmpType[4] = new ListItem("Full-Time Trainee", "4");
            EmpType[5] = new ListItem("Part-Time Trainee", "5");
            EmpType[6] = new ListItem("On Probation", "6");


            return EmpType;
        }
        public bool checkPanCard(string input)
        {
            bool s = Regex.IsMatch(input, @"^([a-zA-Z]){5}([0-9]){4}([a-zA-Z]){1}");
            return s;
        }
        public ListItem[] GetGeneralDept()
        {
            ListItem[] Dept = new ListItem[41];
            Dept[0] = new ListItem("Select Department", "0");
            Dept[1] = new ListItem("Accounts & Finance", "1");
            Dept[2] = new ListItem("Customer Relations", "2");
            Dept[3] = new ListItem("Customer Technical Support", "3");
            Dept[4] = new ListItem("General Administration", "4");
            Dept[5] = new ListItem("House Keeping", "5");
            Dept[6] = new ListItem("Human Resource & Recruitment", "6");
            Dept[7] = new ListItem("Investor Relations", "7");
            Dept[8] = new ListItem("IT Administration", "8");
            Dept[9] = new ListItem("Legal", "9");
            Dept[10] = new ListItem("Marketing & Corporate Relations", "10");
            Dept[11] = new ListItem("Operations", "11");
            Dept[12] = new ListItem("Production/Engineering", "12");
            Dept[13] = new ListItem("Purchase, Supply-Chain", "13");
            Dept[14] = new ListItem("Research & Development", "14");
            Dept[15] = new ListItem("Sales & Business Development", "15");
            Dept[16] = new ListItem("Technology Hardware Development", "16");
            Dept[17] = new ListItem("Technology Software Development", "17");
            Dept[18] = new ListItem("Press Relations", "18");
            Dept[19] = new ListItem("Technical Maintenance", "19");
            Dept[20] = new ListItem("Insurance Operations", "20");
            Dept[21] = new ListItem("Top Management", "21");
            Dept[22] = new ListItem("Medical Services", "22");
            Dept[23] = new ListItem("Medical Services Planning and Commissioning", "23"); // New Departments: Cocoon
            Dept[24] = new ListItem("Operations and Strategy", "24");
            Dept[25] = new ListItem("Project Coordination", "25");
            Dept[26] = new ListItem("Project Planning and Budget", "26");
            Dept[27] = new ListItem("Project Execution", "27");
            Dept[28] = new ListItem("Protocols and Public Relations", "28");
            Dept[29] = new ListItem("Systems Protocol and IT", "29");
            Dept[30] = new ListItem("Clinical-Obs and  Gynae", "30");
            Dept[31] = new ListItem("Clinical-Emergency", "31");
            Dept[32] = new ListItem("Clinical-Neonatology", "32");
            Dept[33] = new ListItem("Clinical-Anesthesia", "33");
            Dept[34] = new ListItem("Clinical-Dermatology", "34");
            Dept[35] = new ListItem("Clinical-Dietetics", "35");
            Dept[36] = new ListItem("Nursing", "36");
            Dept[37] = new ListItem("Medical Technician", "37");
            Dept[38] = new ListItem("Facility Maintenance Services", "38");
            Dept[39] = new ListItem("Food and Beverage", "39");
            Dept[40] = new ListItem("Retail", "40");

            return Dept;
        }
        #region JobRolesByDepartment
        public ListItem[] GetJobRole(string value)
        {
            switch (value)
            {
                case "1":
                    return JobRoles_1();
                    break;
                case "2":
                    return JobRoles_2();
                    break;
                case "3":
                    return JobRoles_3();
                    break;
                case "4":
                    return JobRoles_4();
                    break;
                case "5":
                    return JobRoles_5();
                    break;
                case "6":
                    return JobRoles_6();
                    break;
                case "7":
                    return JobRoles_7();
                    break;
                case "8":
                    return JobRoles_8();
                    break;
                case "9":
                    return JobRoles_9();
                    break;

                case "10":
                    return JobRoles_10();
                    break;
                case "11":
                    return JobRoles_11();
                    break;
                case "12":
                    return JobRoles_12();
                    break;
                case "13":
                    return JobRoles_13();
                    break;
                case "14":
                    return JobRoles_14();
                    break;
                case "15":
                    return JobRoles_15();
                    break;
                case "16":
                    return JobRoles_16();
                    break;

                case "17":
                    return JobRoles_17();
                    break;
                case "18":
                    return JobRoles_18();
                    break;
                case "19":
                    return JobRoles_19();
                    break;
                case "20":
                    return JobRoles_20();
                    break;
                case "21":
                    return JobRoles_21();
                    break;
                case "22":
                    return JobRoles_22();
                    break;
                case "23":
                    return JobRoles_23();
                    break;
                case "24":
                    return JobRoles_24();
                    break;
                case "25":
                    return JobRoles_25();
                    break;
                case "26":
                    return JobRoles_26();
                    break;
                case "27":
                    return JobRoles_27();
                    break;
                case "28":
                    return JobRoles_28();
                    break;
                case "29":
                    return JobRoles_29();
                    break;
                case "30":
                    return JobRoles_30();
                    break;
                case "31":
                    return JobRoles_31();
                    break;

                case "32":
                    return JobRoles_32();
                    break;
                case "33":
                    return JobRoles_33();
                    break;
                case "34":
                    return JobRoles_34();
                    break;
                case "35":
                    return JobRoles_35();
                    break;
                case "36":
                    return JobRoles_36();
                    break;
                case "37":
                    return JobRoles_37();
                    break;
                case "38":
                    return JobRoles_38();
                    break;

                case "39":
                    return JobRoles_39();
                    break;
                case "40":
                    return JobRoles_40();
                    break;
                default:
                    return GetDefaultJobRoles();
                    break;
            }
        }
        public ListItem[] JobRoles_1()
        {
            ListItem[] Role = new ListItem[33];
            Role[0] = new ListItem("Accounts Exec./Accountant");
            Role[1] = new ListItem("Accounts Manager");
            Role[2] = new ListItem("Chartered Accountant");
            Role[3] = new ListItem("Cost Accountant");
            Role[4] = new ListItem("Financial Accountant");
            Role[5] = new ListItem("ICWA");
            Role[6] = new ListItem("Taxation(Direct) Manager");
            Role[7] = new ListItem("Taxation(Indirect) Manager");
            Role[8] = new ListItem("Credit / Control Executive");
            Role[9] = new ListItem("Credit / Control Manager");
            Role[10] = new ListItem("Finance / Budgeting Manager");
            Role[11] = new ListItem("Finance Exec");
            Role[12] = new ListItem("Financial Analyst");
            Role[13] = new ListItem("Manager - Finance");
            Role[14] = new ListItem("GM - Accounts");
            Role[15] = new ListItem("GM - Budget");
            Role[16] = new ListItem("GM - Finance");
            Role[17] = new ListItem("Head - Finance");
            Role[18] = new ListItem("Assistant Financial Analyst");
            Role[19] = new ListItem("Assistant Manager - Finance");
            Role[20] = new ListItem("Senior Financial Analyst");
            Role[21] = new ListItem("Senior Manager - Finance");
            Role[22] = new ListItem("Senior Manager - Accounts ");
            Role[23] = new ListItem("Senior Chartered Accountant");
            Role[24] = new ListItem("Senior Manager - Accounts and Finance");
            Role[25] = new ListItem("Manager - Accounts and Finance");
            Role[26] = new ListItem("Manager - Budget");
            Role[27] = new ListItem("Senior Manager - Budget");
            Role[28] = new ListItem("Assistant Manager - Accounts and Finance");
            Role[29] = new ListItem("Deputy Manager - Accounts and Finance");
            Role[30] = new ListItem("Senior Executive - Accounts and Finance");
            Role[31] = new ListItem("Junior Executive - Accounts and Finance");
            Role[32] = new ListItem("Trainee - Accounts and Finance");
            return Role;
        }
        public ListItem[] JobRoles_2()
        {
            ListItem[] Role = new ListItem[17];
            Role[0] = new ListItem("Customer Relations Manager");
            Role[1] = new ListItem("PR Manager");
            Role[2] = new ListItem("PR Executive");
            Role[3] = new ListItem("Senior PR  Manager");
            Role[4] = new ListItem("GM - Customer Relations");
            Role[5] = new ListItem("GM - PR");
            Role[6] = new ListItem("Head - PR");
            Role[7] = new ListItem("Deputy Manager-CRM");
            Role[8] = new ListItem("Assistant Manager-CRM");
            Role[9] = new ListItem("Assistant Manager-Value Add and Events");
            Role[10] = new ListItem("Senior Executive-CRM");
            Role[11] = new ListItem("Junior Executive-CRM");
            Role[12] = new ListItem("Trainee-CRM");
            Role[13] = new ListItem("Front Office Executive-CRM");
            Role[14] = new ListItem("Genie");
            Role[15] = new ListItem("Executive-CRM");
            Role[16] = new ListItem("Associate-CRM");
            return Role;
        }
        public ListItem[] JobRoles_3()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Customer Support Engineer");
            Role[1] = new ListItem("GM-Tech. Support");
            Role[2] = new ListItem("Technical Support Manager");
            Role[3] = new ListItem("Head - Customer Support");
            Role[4] = new ListItem("AVP- IT Support");
            Role[5] = new ListItem("Assistant Manager - IT");
            return Role;
        }
        public ListItem[] JobRoles_4()
        {
            ListItem[] Role = new ListItem[9];
            Role[0] = new ListItem("Office Admin");
            Role[1] = new ListItem("General Administrator");
            Role[2] = new ListItem("Senior Office Admin");
            Role[3] = new ListItem("GM-Administration");
            Role[4] = new ListItem("Manager-Administration");
            Role[5] = new ListItem("Deputy Manager-Administration");
            Role[6] = new ListItem("Assistant Manager-Administration");
            Role[7] = new ListItem("Senior Executive-Administration");
            Role[8] = new ListItem("Junior Executive-Administration");
            return Role;
        }
        public ListItem[] JobRoles_5()
        {
            ListItem[] Role = new ListItem[8];

            Role[0] = new ListItem("Office Boy");
            Role[1] = new ListItem("Ward Boy");
            Role[2] = new ListItem("Cleaner");
            Role[3] = new ListItem("House keeping Incharge");
            Role[4] = new ListItem("Peon");
            Role[5] = new ListItem("Head Peon");
            Role[6] = new ListItem("Cook");
            Role[7] = new ListItem("Manager - House Keeping");
            return Role;
        }

        public ListItem[] JobRoles_6()
        {
            ListItem[] Role = new ListItem[27];
            Role[0] = new ListItem("HR Admin");
            Role[1] = new ListItem("Executive Secretary");
            Role[2] = new ListItem("Senior HR Manager");
            Role[3] = new ListItem("Trainee-HR");
            Role[4] = new ListItem("HR Executive");
            Role[5] = new ListItem("HR Manager");
            Role[6] = new ListItem("Industrial Relations/Personnel Manager");
            Role[7] = new ListItem("Management Trainee");
            Role[8] = new ListItem("Assistant HR Manager");
            Role[9] = new ListItem("External Consultant");
            Role[10] = new ListItem("Payroll/Compensation - Manager");
            Role[11] = new ListItem("Payroll/Compensation Executive");
            Role[12] = new ListItem("Receptionist/ Front Office Executive");
            Role[13] = new ListItem("Recruitment Manager");
            Role[14] = new ListItem("Training & Development - Head");
            Role[15] = new ListItem("Training & Development Executive");
            Role[16] = new ListItem("HR - Head");
            Role[17] = new ListItem("AVP - HR");
            Role[18] = new ListItem("VP - HR");
            Role[19] = new ListItem("GM - HR");
            Role[20] = new ListItem("Senior HR Executive");
            Role[21] = new ListItem("Assistant HR Executive");
            Role[22] = new ListItem("Recruitment Executive");
            Role[23] = new ListItem("Senior Recruitment Manager");
            Role[24] = new ListItem("Deputy Manager-HR");
            Role[25] = new ListItem("HR-Generalist");
            Role[26] = new ListItem("HR-Specialist");
            return Role;
        }
        public ListItem[] JobRoles_7()
        {
            ListItem[] Role = new ListItem[7];
            Role[0] = new ListItem("Investor Relations Manager");
            Role[1] = new ListItem("Investor PR Manager");
            Role[2] = new ListItem("Investor PR Executive");
            Role[3] = new ListItem("Senior Investor PR  Manager");
            Role[4] = new ListItem("GM - Investor Relations");
            Role[5] = new ListItem("Head - Investor Relations");
            Role[6] = new ListItem("AVP - Investor Relations");
            return Role;
        }
        public ListItem[] JobRoles_8()
        {
            ListItem[] Role = new ListItem[22];
            Role[0] = new ListItem("Database Administrator (DBA) -IT");
            Role[1] = new ListItem("Database Manager -IT");
            Role[2] = new ListItem("ERP, CRM - Functional Consultant -IT");
            Role[3] = new ListItem("ERP, CRM - Technical Consultant -IT");
            Role[4] = new ListItem("Manager-IT");
            Role[5] = new ListItem("Network Administrator");
            Role[6] = new ListItem("Manager EDP");
            Role[7] = new ListItem("Quality Assurance -IT Manager");
            Role[8] = new ListItem("Software Test Engineer");
            Role[9] = new ListItem("System Administrator");
            Role[10] = new ListItem("System Analyst/ Tech Architect -IT");
            Role[11] = new ListItem("Team Leader/ Technical Leader -IT");
            Role[12] = new ListItem("Technical Support Engineer");
            Role[13] = new ListItem("Web Master/ Web Site Manager");
            Role[14] = new ListItem("Senior Engineer -IT");
            Role[15] = new ListItem("Senior Support Engineer");
            Role[16] = new ListItem("Senior Web Master");
            Role[17] = new ListItem("Assistant Manager-IT");
            Role[18] = new ListItem("Deputy Manager-IT");
            Role[19] = new ListItem("Senior Executive-IT");
            Role[20] = new ListItem("Junior Executive-IT");
            Role[21] = new ListItem("Trainee-IT");
            return Role;
        }

        public ListItem[] JobRoles_9()
        {
            ListItem[] Role = new ListItem[13];

            Role[0] = new ListItem("Company Secretary");
            Role[1] = new ListItem("Trainee -Legal");
            Role[2] = new ListItem("Law Officer");
            Role[3] = new ListItem("Project Leader");
            Role[4] = new ListItem("Lawyer/ Attorney");
            Role[5] = new ListItem("Legal Advisor");
            Role[6] = new ListItem("Legal Assistant");
            Role[7] = new ListItem("Legal Consultant/ Solicitor");
            Role[8] = new ListItem("Legal Editor");
            Role[9] = new ListItem("Legal Head");
            Role[10] = new ListItem("Legal Services - Manager");
            Role[11] = new ListItem("Private Practitioner / Lawyer");
            Role[12] = new ListItem("Proof Reader (Law)");

            return Role;
        }

        public ListItem[] JobRoles_10()
        {
            ListItem[] Role = new ListItem[39];

            Role[0] = new ListItem("Account Manager - Direct Marketing");
            Role[1] = new ListItem("Brand Manager");
            Role[2] = new ListItem("Business Analyst");
            Role[3] = new ListItem("Business Consultant");
            Role[4] = new ListItem("Corporate Communications Manager");
            Role[5] = new ListItem("Corporate Communications Executive");
            Role[6] = new ListItem("Direct Marketing - Executive");
            Role[7] = new ListItem("Direct Marketing - Manager");
            Role[8] = new ListItem("Events/ Promotions Manager");
            Role[9] = new ListItem("Executive - Internet Marketing");
            Role[10] = new ListItem("GM-Marketing");
            Role[11] = new ListItem("GM-Business Alliances ");
            Role[12] = new ListItem("Market Research - Executive");
            Role[13] = new ListItem("Market Research - Manager");
            Role[14] = new ListItem("Marketing Manager");
            Role[15] = new ListItem("Trainee -Marketing");
            Role[16] = new ListItem("Market Research Executive");
            Role[17] = new ListItem("Market Research Manager");
            Role[18] = new ListItem("Manager - Media Buying");
            Role[19] = new ListItem("Manager - Media Planning");
            Role[20] = new ListItem("Other Advertising/ PR/ MR/DM");
            Role[21] = new ListItem("External Consultant");
            Role[22] = new ListItem("Product Manager/ Product Head");
            Role[23] = new ListItem("Public Relations - Executive");
            Role[24] = new ListItem("Telesales/Telemarketing Executive");
            Role[25] = new ListItem("Trainee - Business Development");
            Role[26] = new ListItem("VP-Marketing");
            Role[27] = new ListItem("VP-Business Alliances ");
            Role[28] = new ListItem("Senior Manager - Market Research");
            Role[29] = new ListItem("Market Research Manager");
            Role[30] = new ListItem("Executive - Media Buying");
            Role[31] = new ListItem("Executive - Media Planning");
            Role[32] = new ListItem("Other Marketing");
            Role[33] = new ListItem("GM-Business Development");
            Role[34] = new ListItem("Manager-Business Development");
            Role[35] = new ListItem("Deputy Manager-Business Development");
            Role[36] = new ListItem("Assistant Manager-Business Development");
            Role[37] = new ListItem("Senior Executive-Business Development");
            Role[38] = new ListItem("Junior Executive-Business Development");
            return Role;
        }
        public ListItem[] JobRoles_11()
        {
            ListItem[] Role = new ListItem[29];

            Role[0] = new ListItem("Operations -Head");
            Role[1] = new ListItem("Operations -GM");
            Role[2] = new ListItem("Operations Manager");
            Role[3] = new ListItem("Assistant Operations Manager");
            Role[4] = new ListItem("Senior Operations Manager");
            Role[5] = new ListItem("Operations -VP");
            Role[6] = new ListItem("Project Manager-Ops");
            Role[7] = new ListItem("Asst. Project Manager-Ops");
            Role[8] = new ListItem("Senior Project Manager-Ops");
            Role[9] = new ListItem("Asst. Manager-Ops");
            Role[10] = new ListItem("Manager-Ops");
            Role[11] = new ListItem("RCM-Asst. Manager");
            Role[12] = new ListItem("RCM-Executive");
            Role[13] = new ListItem("RCM-Manager");
            Role[14] = new ListItem("RCM-Senior Executive");
            Role[15] = new ListItem("Asst. Manager-Implementation");
            Role[16] = new ListItem("Senior Manager-Implementation");
            Role[17] = new ListItem("Manager-Implementation");
            Role[18] = new ListItem("GM-Implementation");
            Role[19] = new ListItem("Asst. Manager-Systems and Protocols");
            Role[20] = new ListItem("Senior Manager-Systems");
            Role[21] = new ListItem("Manager-Systems");
            Role[22] = new ListItem("GM-Planning");
            Role[23] = new ListItem("GM-Strategy");
            Role[24] = new ListItem("AGM-Planning");
            Role[25] = new ListItem("AGM-Strategy");
            Role[26] = new ListItem("GM-Products");
            Role[27] = new ListItem("GM-Planning and Strategy");
            Role[28] = new ListItem("Project Manager-Implementation");
            return Role;
        }

        public ListItem[] JobRoles_12()
        {
            ListItem[] Role = new ListItem[30];

            Role[0] = new ListItem("Design Engineer");
            Role[1] = new ListItem("Design Manager");
            Role[2] = new ListItem("Engineering Manager");
            Role[3] = new ListItem("Factory Head");
            Role[4] = new ListItem("Industrial Engineer");
            Role[5] = new ListItem("Product Development Executive");
            Role[6] = new ListItem("Product Development Manager");
            Role[7] = new ListItem("Production Manager");
            Role[8] = new ListItem("Project Manager-Production");
            Role[9] = new ListItem("Project Manager-Manufacturing");
            Role[10] = new ListItem("Project Manager-Maintenance");
            Role[11] = new ListItem("Service/Maintenance Supervisor");
            Role[12] = new ListItem("QA/QC Executive");
            Role[13] = new ListItem("QA/QC Manager");
            Role[14] = new ListItem("Workman/Foreman/Technician");
            Role[15] = new ListItem("Environment Engineer/Officer");
            Role[16] = new ListItem("Health-Officer");
            Role[17] = new ListItem("Health-Manager");
            Role[18] = new ListItem("Safety Officer ");
            Role[19] = new ListItem("Safety-Manager ");
            Role[20] = new ListItem("Head-Production");
            Role[21] = new ListItem("Head-Manufacturing");
            Role[22] = new ListItem("Head-Maintenance");
            Role[23] = new ListItem("Head-Regulatory Affairs");
            Role[24] = new ListItem("SBU Head");
            Role[25] = new ListItem("GM-Production");
            Role[26] = new ListItem("GM-Manufacturing");
            Role[27] = new ListItem("GM-Maintenance");
            Role[28] = new ListItem("GM-Regulatory Affairs");
            Role[29] = new ListItem("Profit Centre Head");
            return Role;
        }
        public ListItem[] JobRoles_13()
        {
            ListItem[] Role = new ListItem[17];

            Role[0] = new ListItem("Head - Procurement");
            Role[1] = new ListItem("GM - Procurement");
            Role[2] = new ListItem("Manager - Procurement");
            Role[3] = new ListItem("Assistant Manager - Procurement");
            Role[4] = new ListItem("Senior Manager - Procurement");
            Role[5] = new ListItem("VP - Procurement");
            Role[6] = new ListItem("AVP - Procurement");
            Role[7] = new ListItem("AGM - Procurement");
            Role[8] = new ListItem("GM-Materials");
            Role[9] = new ListItem("Manager-Purchase");
            Role[10] = new ListItem("Manager-Stores");
            Role[11] = new ListItem("Assistant Manager-Purchase");
            Role[12] = new ListItem("Assistant Manager-Supply Chain");
            Role[13] = new ListItem("Assistant Manager-Stores");
            Role[14] = new ListItem("In-Charge-Purchase");
            Role[15] = new ListItem("In-Charge-Stores");
            Role[16] = new ListItem("Pharmacist");
            return Role;
        }
        public ListItem[] JobRoles_14()
        {
            ListItem[] Role = new ListItem[9];

            Role[0] = new ListItem("Research Associate");
            Role[1] = new ListItem("Assitant Research Scientist");
            Role[2] = new ListItem("Assitant Scientific Manager");
            Role[3] = new ListItem("Scientific Manager");
            Role[4] = new ListItem("Senior Scientific Manager");
            Role[5] = new ListItem("Research Assistant");
            Role[6] = new ListItem("Technical Associate");
            Role[7] = new ListItem("Research Manager");
            Role[8] = new ListItem("Senior Research Scientist");

            return Role;
        }

        public ListItem[] JobRoles_15()
        {
            ListItem[] Role = new ListItem[35];

            Role[0] = new ListItem("Area Sales Manager");
            Role[1] = new ListItem("Branch Manager");
            Role[2] = new ListItem("Business Development Executive");
            Role[3] = new ListItem("Business Development Manager");
            Role[4] = new ListItem("Channel Sales Manager");
            Role[5] = new ListItem("Direct Sales Agent");
            Role[6] = new ListItem("International Business Dev. Manager");
            Role[7] = new ListItem("Key Accounts Manager");
            Role[8] = new ListItem("Medical Representative");
            Role[9] = new ListItem("National Sales Manager");
            Role[10] = new ListItem("Regional Sales Manager");
            Role[11] = new ListItem("Relationship Manager");
            Role[12] = new ListItem("Customer Accounts Manager");
            Role[13] = new ListItem("Business Analyst");
            Role[14] = new ListItem("Sales Executive");
            Role[15] = new ListItem("Sales Representative");
            Role[16] = new ListItem("Sales Promotion Manager");
            Role[17] = new ListItem("Trainee - Sales");
            Role[18] = new ListItem("Telesales/Telemarketing Executive");
            Role[19] = new ListItem("Head - Sales");
            Role[20] = new ListItem("GM - Sales");
            Role[21] = new ListItem("VP - Sales");
            Role[22] = new ListItem("AVP - Sales");
            Role[23] = new ListItem("Senior Manager - Sales");
            Role[24] = new ListItem("Senior Manager - BD");
            Role[25] = new ListItem("Senior Manager - Marketing");
            Role[26] = new ListItem("Senior Manager - Channel Sales");
            Role[27] = new ListItem("Assistant Manager - Sales");
            Role[28] = new ListItem("AGM - Sales");
            Role[29] = new ListItem("DGM - Sales");
            Role[30] = new ListItem("SVP - Sales");
            Role[31] = new ListItem("Territory  Manager - Sales");
            Role[32] = new ListItem("Lead Generator  - Sales");
            Role[33] = new ListItem("Senior Lead Generator  - Sales");
            Role[34] = new ListItem("Deputy Manager - Sales");

            return Role;
        }
        public ListItem[] JobRoles_16()
        {
            ListItem[] Role = new ListItem[24];

            Role[0] = new ListItem("Trainee-Hardware Development");
            Role[1] = new ListItem("Hardware Designer");
            Role[2] = new ListItem("Hardware Administrator");
            Role[3] = new ListItem("Project Leader-Hardware");
            Role[4] = new ListItem("Quality Assurance - Hardware");
            Role[5] = new ListItem("Hardware Test Engineer");
            Role[6] = new ListItem("System Administrator-Hardware");
            Role[7] = new ListItem("System Analyst-Hardware");
            Role[8] = new ListItem("Team Leader-Hardware");
            Role[9] = new ListItem("Technical Support Engineer-Hardware");
            Role[10] = new ListItem("Trainee-Hardware");
            Role[11] = new ListItem("Application Manager-Hardware");
            Role[12] = new ListItem("Customer Support Engineer-Hardware");
            Role[13] = new ListItem("Business Analyst-Hardware");
            Role[14] = new ListItem("Database Administrator (DBA)-Hardware");
            Role[15] = new ListItem("Database Architect/ Designer-Hardware");
            Role[16] = new ListItem("Hardware Engineer");
            Role[17] = new ListItem("Senior Hardware Engineer");
            Role[18] = new ListItem("Project Manager-Hardware");
            Role[19] = new ListItem("Assistant Hardware Engineer");
            Role[20] = new ListItem("Assistant Project Manager-Hardware");
            Role[21] = new ListItem("Assistant Project Leader-Hardware");
            Role[22] = new ListItem("Tech Architect-Hardware");
            Role[23] = new ListItem("Technical Leader-Hardware");
            return Role;
        }

        public ListItem[] JobRoles_17()
        {
            ListItem[] Role = new ListItem[62];

            Role[0] = new ListItem("Trainee-Software Development");
            Role[1] = new ListItem("Graphic Designer/ Animator");
            Role[2] = new ListItem("Network Administrator");
            Role[3] = new ListItem("Project Leader");
            Role[4] = new ListItem("Quality Assurance - Manager");
            Role[5] = new ListItem("Software Test Engineer");
            Role[6] = new ListItem("System Administrator");
            Role[7] = new ListItem("System Analyst");
            Role[8] = new ListItem("Team Leader");
            Role[9] = new ListItem("Technical Support Engineer");
            Role[10] = new ListItem("Trainee-QA");
            Role[11] = new ListItem("Web Master/ Web Site Manager");
            Role[12] = new ListItem("Customer Support Engineer");
            Role[13] = new ListItem("Business Analyst");
            Role[14] = new ListItem("Database Administrator (DBA)");
            Role[15] = new ListItem("Database Architect/ Designer");
            Role[16] = new ListItem("ERP, CRM - Functional Consultant");
            Role[17] = new ListItem("ERP, CRM - Technical Consultant");
            Role[18] = new ListItem("Software Engineer");
            Role[19] = new ListItem("Senior Software Engineer");
            Role[20] = new ListItem("Project Manager");
            Role[21] = new ListItem("Assistant Software Engineer");
            Role[22] = new ListItem("Assistant Project Manager");
            Role[23] = new ListItem("Assistant Project Leader");
            Role[24] = new ListItem("Asst. Technical Architect");
            Role[25] = new ListItem("Technical Architect");
            Role[26] = new ListItem("Senior Technical Architect");
            Role[27] = new ListItem("Chief Technical Architect");
            Role[28] = new ListItem("Principal Technical Architect");
            Role[29] = new ListItem("Chief Software Architect");
            Role[30] = new ListItem("AVP - Tech");
            Role[31] = new ListItem("Head - Tech");
            Role[32] = new ListItem("Database Architect");
            Role[33] = new ListItem("Senior Database Architect");
            Role[34] = new ListItem("Chief Database Architect");
            Role[35] = new ListItem("Principal Database Architect");
            Role[36] = new ListItem("Chief Solution Architect");
            Role[37] = new ListItem("QA Engineer");
            Role[38] = new ListItem("Senior QA Engineer");
            Role[39] = new ListItem("Application Engineer");
            Role[40] = new ListItem("Senior Application Engineer");
            Role[41] = new ListItem("Software Test Engineer");
            Role[42] = new ListItem("Asst. QA Lead");
            Role[43] = new ListItem("QA Lead");
            Role[44] = new ListItem("Senior QA Lead");
            Role[45] = new ListItem("Asst. Tech Lead");
            Role[46] = new ListItem("Senior Tech Lead");
            Role[47] = new ListItem("Tech Lead");
            Role[48] = new ListItem("Tech Writer");
            Role[49] = new ListItem("Asst. Tech Writer");
            Role[50] = new ListItem("Senior Tech Writer");
            Role[51] = new ListItem("Asst. System Analyst");
            Role[52] = new ListItem("Senior System Analyst");
            Role[53] = new ListItem("Functional Analyst");
            Role[54] = new ListItem("Asst. Functional Analyst");
            Role[55] = new ListItem("Senior Functional Analyst");
            Role[56] = new ListItem("Trainee-Software Engineer");
            Role[57] = new ListItem("Business Analyst - Technical");
            Role[58] = new ListItem("Senior Business Analyst - Technical");
            Role[59] = new ListItem("Manager-Functional");
            Role[60] = new ListItem("Project Manager-Functional");
            Role[61] = new ListItem("Project Manager-IT");
            return Role;
        }
        public ListItem[] JobRoles_18()
        {
            ListItem[] Role = new ListItem[3];
            Role[0] = new ListItem("Press Relations Manager");
            Role[1] = new ListItem("Senior Press Relations Manager");
            Role[2] = new ListItem("Press Relations Executive");
            return Role;
        }

        public ListItem[] JobRoles_19()
        {
            ListItem[] Role = new ListItem[5];
            Role[0] = new ListItem("Computer Technician");
            Role[1] = new ListItem("Power Technician");
            Role[2] = new ListItem("Radiology Machine Technician");
            Role[3] = new ListItem("Network Technician");
            Role[4] = new ListItem("Hardware Technician");

            return Role;
        }

        public ListItem[] JobRoles_20()
        {
            ListItem[] Role = new ListItem[18];

            Role[0] = new ListItem("Insurance Coordinator/helpdesk");
            Role[1] = new ListItem("Claims Validator");
            Role[2] = new ListItem("Claims Approver");
            Role[3] = new ListItem("Senior Validator");
            Role[4] = new ListItem("Senior Approver");
            Role[5] = new ListItem("Surveyor");
            Role[6] = new ListItem("Senior Surveyor");
            Role[7] = new ListItem("Policy Designer");
            Role[8] = new ListItem("Medical Officer-Health Insurance");
            Role[9] = new ListItem("Domain Specialist-Health Insurance");
            Role[10] = new ListItem("Senior Medical Officer-Health Insurance");
            Role[11] = new ListItem("Senior Domain Specialist-Health Insurance");
            Role[12] = new ListItem("Operations Manager-Health Insurance");
            Role[13] = new ListItem("Asst. Operations Manager-Health Insurance");
            Role[14] = new ListItem("Asst. Manager - Validation");
            Role[15] = new ListItem("Manager - Validation");
            Role[16] = new ListItem("Senior Manager - Validation");
            Role[17] = new ListItem("Team Lead - Domain Specialist");
            return Role;
        }

        public ListItem[] JobRoles_21()
        {
            ListItem[] Role = new ListItem[15];

            Role[0] = new ListItem("CEO");
            Role[1] = new ListItem("MD");
            Role[2] = new ListItem("Chief Information Officer");
            Role[3] = new ListItem("Director");
            Role[4] = new ListItem("Independent Director");
            Role[5] = new ListItem("President");
            Role[6] = new ListItem("CFO");
            Role[7] = new ListItem("Chief Legal Officer");
            Role[8] = new ListItem("President - HR");
            Role[9] = new ListItem("President - Technology");
            Role[10] = new ListItem("CTO");
            Role[11] = new ListItem("COO");
            Role[12] = new ListItem("Chief Marketing Officer");
            Role[13] = new ListItem("Chief Medical Officer");
            Role[14] = new ListItem("Executive Director");
            return Role;
        }

        public ListItem[] JobRoles_22()
        {
            ListItem[] Role = new ListItem[35];
            Role[0] = new ListItem("Accountant");
            Role[1] = new ListItem("Admin");
            Role[2] = new ListItem("Finance Manager");
            Role[3] = new ListItem("FrontDesk Executive");
            Role[4] = new ListItem("House Keeping Staff");
            Role[5] = new ListItem("Insurance Executive");
            Role[6] = new ListItem("IT Manager");
            Role[7] = new ListItem("Lab Clinician");
            Role[8] = new ListItem("Lab Technician");
            Role[9] = new ListItem("Nurse");
            Role[10] = new ListItem("Pharmacist");
            Role[11] = new ListItem("Ward Boy");
            Role[12] = new ListItem("Ward Manager");
            Role[13] = new ListItem("Administrative Officer");
            Role[14] = new ListItem("Business Development Executive");
            Role[15] = new ListItem("Driver");
            Role[16] = new ListItem("Front Office-Assistant");
            Role[17] = new ListItem("House Keeping Supervisor");
            Role[18] = new ListItem("HR Executive");
            Role[19] = new ListItem("IP Incharge");
            Role[20] = new ListItem("Maintenance Supervisor");
            Role[21] = new ListItem("Medical Co-ordinator & Medical Services");
            Role[22] = new ListItem("MRD Assistant");
            Role[23] = new ListItem("MRD Incharge");
            Role[24] = new ListItem("Nursing Superintendent");
            Role[25] = new ListItem("Office Assistant");
            Role[26] = new ListItem("OPD Incharge");
            Role[27] = new ListItem("Physiotherapist");
            Role[28] = new ListItem("Senior Staff Nurse");
            Role[29] = new ListItem("Staff Nurse");
            Role[30] = new ListItem("TPA Co-ordinator");
            Role[31] = new ListItem("Trainee-Nurse Assistant");
            Role[32] = new ListItem("Trainee-First AID Assistant");
            Role[33] = new ListItem("Trainee-Lab Technician");
            Role[34] = new ListItem("Trainee-Staff Nurse");
            return Role;
        }

        public ListItem[] JobRoles_23()
        {
            ListItem[] Role = new ListItem[4];
            Role[0] = new ListItem("Manager-Medical Services Planning");
            Role[1] = new ListItem("Assistant Manager-Medical Services Planning");
            Role[2] = new ListItem("Senior Executive-Medical Services Planning");
            Role[3] = new ListItem("Junior Executive-Medical Services Planning");
            return Role;
        }

        public ListItem[] JobRoles_24()
        {
            ListItem[] Role = new ListItem[5];
            Role[0] = new ListItem("GM-Operations and Strategy");
            Role[1] = new ListItem("Manager-Operations and Strategy");
            Role[2] = new ListItem("Deputy Manager-Operations and Strategy");
            Role[3] = new ListItem("Assistant Manager-Operations and Strategy");
            Role[4] = new ListItem("Senior Manager-Operations and Strategy");
            return Role;
        }

        public ListItem[] JobRoles_25()
        {
            ListItem[] Role = new ListItem[5];
            Role[0] = new ListItem("Manager-Project Coordination");
            Role[1] = new ListItem("Deputy Manager-Project Coordination");
            Role[2] = new ListItem("Assistant Manager-Project Coordination");
            Role[3] = new ListItem("Senior Executive-Project Coordination");
            Role[4] = new ListItem("Junior Executive-Project Coordination");
            return Role;
        }

        public ListItem[] JobRoles_26()
        {
            ListItem[] Role = new ListItem[5];
            Role[0] = new ListItem("Manager-Project Planning and Budget");
            Role[1] = new ListItem("Deputy Manager-Project Planning and Budget");
            Role[2] = new ListItem("Assistant Manager-Project Planning and Budget");
            Role[3] = new ListItem("Senior Executive-Project Planning and Budget");
            Role[4] = new ListItem("Junior Executive-Project Planning and Budget");
            return Role;
        }

        public ListItem[] JobRoles_27()
        {
            ListItem[] Role = new ListItem[5];
            Role[0] = new ListItem("Manager-Project Execution");
            Role[1] = new ListItem("Deputy Manager-Project Execution");
            Role[2] = new ListItem("Assistant Manager-Project Execution");
            Role[3] = new ListItem("Senior Executive-Project Execution");
            Role[4] = new ListItem("Junior Executive-Project Execution");
            return Role;
        }

        public ListItem[] JobRoles_28()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Manager-Protocols and Public Relations");
            Role[1] = new ListItem("Deputy Manager-Protocols and Public Relations");
            Role[2] = new ListItem("Assistant Manager-Protocols and Public Relations");
            Role[3] = new ListItem("Senior Manager-Protocols and Public Relations");
            Role[4] = new ListItem("Senior Executive-Protocols and Public Relations");
            Role[5] = new ListItem("Junior Executive-Protocols and Public Relations");
            return Role;
        }

        public ListItem[] JobRoles_29()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Manager-Systems Protocol and IT");
            Role[1] = new ListItem("Deputy Manager-Systems Protocol and IT");
            Role[2] = new ListItem("Assistant Manager-Systems Protocol and IT");
            Role[3] = new ListItem("Senior Manager-Systems Protocol and IT");
            Role[4] = new ListItem("Senior Executive-Systems Protocol and IT");
            Role[5] = new ListItem("Junior Executive-Systems Protocol and IT");
            return Role;
        }

        public ListItem[] JobRoles_30()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Chief Consultant-Obs and Gynae");
            Role[1] = new ListItem("Associate Consultant-Obs and Gynae");
            Role[2] = new ListItem("Consultant-Obs and Gynae");
            Role[3] = new ListItem("Junior Consultant-Obs and Gynae");
            Role[4] = new ListItem("Senior Consultant-Obs and Gynae");
            Role[5] = new ListItem("Resident Doctor-Obs and Gynae");
            return Role;
        }

        public ListItem[] JobRoles_31()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Chief Consultant-Emergency");
            Role[1] = new ListItem("Associate Consultant-Emergency");
            Role[2] = new ListItem("Consultant-Emergency");
            Role[3] = new ListItem("Junior Consultant-Emergency");
            Role[4] = new ListItem("Senior Consultant-Emergency");
            Role[5] = new ListItem("Resident Doctor-Emergency");
            return Role;
        }

        public ListItem[] JobRoles_32()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Chief Consultant-Neonatology");
            Role[1] = new ListItem("Associate Consultant-Neonatology");
            Role[2] = new ListItem("Consultant-Neonatology");
            Role[3] = new ListItem("Junior Consultant-Neonatology");
            Role[4] = new ListItem("Senior Consultant-Neonatology");
            Role[5] = new ListItem("Resident Doctor-Neonatology");
            return Role;
        }

        public ListItem[] JobRoles_33()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Chief Consultant-Anesthesia");
            Role[1] = new ListItem("Associate Consultant-Anesthesia");
            Role[2] = new ListItem("Consultant-Anesthesia");
            Role[3] = new ListItem("Junior Consultant-Anesthesia");
            Role[4] = new ListItem("Senior Consultant-Anesthesia");
            Role[5] = new ListItem("Resident Doctor-Anesthesia");
            return Role;
        }

        public ListItem[] JobRoles_34()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Chief Consultant-Dermatology");
            Role[1] = new ListItem("Associate Consultant-Dermatology");
            Role[2] = new ListItem("Consultant-Dermatology");
            Role[3] = new ListItem("Junior Consultant-Dermatology");
            Role[4] = new ListItem("Senior Consultant-Dermatology");
            Role[5] = new ListItem("Resident Doctor-Dermatology");
            return Role;
        }

        public ListItem[] JobRoles_35()
        {
            ListItem[] Role = new ListItem[5];
            Role[0] = new ListItem("Chief Dietician");
            Role[1] = new ListItem("Associate Dietician");
            Role[2] = new ListItem("Dietician");
            Role[3] = new ListItem("Junior Dietician");
            Role[4] = new ListItem("Senior Dietician");
            return Role;
        }

        public ListItem[] JobRoles_36()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Manager-Nursing");
            Role[1] = new ListItem("Nursing Supervisor");
            Role[2] = new ListItem("Staff Nurse");
            Role[3] = new ListItem("Nurse");
            Role[4] = new ListItem("Senior Nurse");
            Role[5] = new ListItem("Trainee-Nurse");
            return Role;
        }

        public ListItem[] JobRoles_37()
        {
            ListItem[] Role = new ListItem[4];
            Role[0] = new ListItem("Senior Technician-Medical");
            Role[1] = new ListItem("Junior Technician-Medical");
            Role[2] = new ListItem("Technician-Medical");
            Role[3] = new ListItem("Trainee-Technician-Medical");
            return Role;
        }

        public ListItem[] JobRoles_38()
        {
            ListItem[] Role = new ListItem[19];
            Role[0] = new ListItem("Manager-Facilities");
            Role[1] = new ListItem("Supervisor-Engineering");
            Role[2] = new ListItem("Manager-BME");
            Role[3] = new ListItem("Assistant Manager-BME");
            Role[4] = new ListItem("Senior Executive-BME");
            Role[5] = new ListItem("Electrician");
            Role[6] = new ListItem("AC Operator");
            Role[7] = new ListItem("Plumber");
            Role[8] = new ListItem("Painter");
            Role[9] = new ListItem("Gas Technician");
            Role[10] = new ListItem("Staff");
            Role[11] = new ListItem("Supervisor-Housekeeping");
            Role[12] = new ListItem("Executive House Keeping");
            Role[13] = new ListItem("Housekeeping Cleaners");
            Role[14] = new ListItem("Supervisor-Security");
            Role[15] = new ListItem("Head Guard");
            Role[16] = new ListItem("Guard");
            Role[17] = new ListItem("Driver-Valet Parking");
            Role[18] = new ListItem("Driver-Ambulance");
            return Role;
        }

        public ListItem[] JobRoles_39()
        {
            ListItem[] Role = new ListItem[6];
            Role[0] = new ListItem("Manager-F and B");
            Role[1] = new ListItem("Supervisor-Kitchen");
            Role[2] = new ListItem("Supervisor-Cafe and Canteen");
            Role[3] = new ListItem("Staff-F and B");
            Role[4] = new ListItem("Stewarts");
            Role[5] = new ListItem("Trainee-F and B");
            return Role;
        }

        public ListItem[] JobRoles_40()
        {
            ListItem[] Role = new ListItem[7];
            Role[0] = new ListItem("Manager-Retail");
            Role[1] = new ListItem("Deputy Manager-Retail");
            Role[2] = new ListItem("Assistant Manager-Retail");
            Role[3] = new ListItem("Senior Manager-Retail");
            Role[4] = new ListItem("Senior Executive-Retail");
            Role[5] = new ListItem("Junior Executive-Retail");
            Role[6] = new ListItem("Trainee-Retail");
            return Role;
        }
        public ListItem[] GetDefaultJobRoles()
        {
            ListItem[][] LIArray = new ListItem[][] { JobRoles_1(), JobRoles_2(), JobRoles_3(), JobRoles_4(), JobRoles_5(), JobRoles_6(), JobRoles_7(), JobRoles_8(), JobRoles_9(), JobRoles_10(), JobRoles_11(), JobRoles_12(), JobRoles_13(), JobRoles_14(), JobRoles_15(), JobRoles_16(), JobRoles_17(), JobRoles_18(), JobRoles_19(), JobRoles_20(), JobRoles_21(), JobRoles_22(), JobRoles_23(), JobRoles_24(), JobRoles_25(), JobRoles_26(), JobRoles_27(), JobRoles_28(), JobRoles_29(), JobRoles_30(), JobRoles_31(), JobRoles_32(), JobRoles_33(), JobRoles_34(), JobRoles_35(), JobRoles_36(), JobRoles_37(), JobRoles_38(), JobRoles_39(), JobRoles_40() };
            int LIArrCnt = LIArray.Length;
            int[] IndexArr = new int[LIArrCnt];
            int total_cnt = 0;
            int i;

            //Create Total Items Count and Start Indices
            for (i = 0; i < LIArrCnt; i++)
            {
                total_cnt = total_cnt + LIArray[i].Length;
                if (i == 0)
                {
                    IndexArr[i] = 0;
                }
                else
                {
                    IndexArr[i] = IndexArr[i - 1] + LIArray[i - 1].Length;
                }
            }

            //Merge ListITems
            ListItem[] LI = new ListItem[total_cnt];
            for (i = 0; i < LIArrCnt; i++)
            {
                LIArray[i].CopyTo(LI, IndexArr[i]);
            }

            //Remove Duplicate Items
            ArrayList AList = new ArrayList();
            for (i = 0; i < total_cnt; i++)
            {
                if (!AList.Contains(LI[i].ToString()))
                {
                    AList.Add(LI[i].ToString());
                }
            }

            //Sort items in ArrayList
            AList.Sort();
            total_cnt = AList.Count;
            LI = new ListItem[total_cnt];
            for (i = 0; i < total_cnt; i++)
            {
                LI[i] = new ListItem(Convert.ToString(AList[i]));
            }

            return LI;
        }
        #endregion
        #endregion

        public DataSet GetSpecialityData(string refNo, string hid)
        {
            DataSet ds = new DataSet();
            try
            {
                string strUrl = WebAPIURL + "api/HEM/GetSpecialityData";
                var queryParams = new Dictionary<string, string>
                 {
                     {"refNo", refNo},
                     {"hid", hid}
                 };

                string responseJson = objCommon.GetRequest(strUrl, queryParams, null);

                if (!string.IsNullOrEmpty(responseJson))
                {
                    var tables = JsonConvert.DeserializeObject<Dictionary<string, JArray>>(responseJson);

                    foreach (var kvp in tables)
                    {
                        //DataTable dt = Encryption.Tabulate(kvp.Value.ToString());
                        //dt.TableName = kvp.Key;
                        //ds.Tables.Add(dt);

                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(kvp.Value.ToString());
                        dt.TableName = kvp.Key;
                        ds.Tables.Add(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return ds;
        }

        public string CreateHospitalEmpanelment(CreateHospitalEmpanelmentHistory createHospitalEmpanelmentHistory)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/HEM/CreateHospitalEmpanelment";
                string jsonContent = JsonConvert.SerializeObject(createHospitalEmpanelmentHistory, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                strResponse = "Error: " + ex.Message;
            }
            finally
            {

            }
            return strResponse;
        }

        public DataTable GetEmpanelmentHistoryStatus(string strRefId)
        {
            DataTable dtresult = null;
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/GetEmpanelmentHistoryStatus";
                var queryParams = new Dictionary<string, string>
                {
                    {"strRefId",strRefId }
                };
                strResponse = objCommon.GetRequest(strUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }

        #region Incentive Master

        public DataTable IsIncentiveRecordExists(string Incentive_category, string Incentive_percentage, string Hospital_type)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/IsIncentiveRecordExists";
                var queryParams = new Dictionary<string, string>
                {
                    {"Incentive_category",Incentive_category },
                    {"Incentive_percentage" ,Incentive_percentage},
                    {"Hospital_type" ,Hospital_type}
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public string InsertIncentiveCategoryDetails(UpdateIncentiveScoring objincentive)
        {
            string strResponses = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/InsertIncentiveCategoryDetails";
                string jsonContent = JsonConvert.SerializeObject(objincentive, Newtonsoft.Json.Formatting.Indented);
                strResponses = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponses;
        }      
        public DataTable FillIncentiveGridView()
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/FillIncentiveGridView";
                strResponse = objCommon.GetRequest(strlUrl, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable SearchIncentiveData(string search_data)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/SearchIncentiveData";
                var queryParams = new Dictionary<string, string>
                {
                    {"search_data",search_data }
                 
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
        public DataTable FillIncentiveDetails(string inc_cat_id)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/FillIncentiveDetails";
                var queryParams = new Dictionary<string, string>
                {
                    {"inc_cat_id",inc_cat_id }

                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }

        #endregion

        public string SaveEmpanelmentSpecialityCriteria(SpecialistCriteriaInfo Criteria)
        {
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/SaveEmpanelmentSpecialityCriteria";
                string jsonContent = JsonConvert.SerializeObject(Criteria, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
                return strResponse;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string SaveEmpanelmentSpecialityUnit(SpecialistUnitInfo Unit)
        {
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/SaveEmpanelmentSpecialityUnit";
                string jsonContent = JsonConvert.SerializeObject(Unit, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
                return strResponse;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string SaveEmpanelmentSpecialityProcedure(SpecialistProcedureInfo Procedure)
        {
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/SaveEmpanelmentSpecialityProcedure";
                string jsonContent = JsonConvert.SerializeObject(Procedure, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
                return strResponse;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string SaveEmpanelmentSpecialityICU(SpecialistICUInfo ICU)
        {
            string strResponse = string.Empty;
            try
            {
                string strUrl = WebAPIURL + "api/HEM/SaveEmpanelmentSpecialityICU";
                string jsonContent = JsonConvert.SerializeObject(ICU, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strUrl, jsonContent.ToString());
                return strResponse;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable IsEmailDuplicateInBoth( string email,string userid,string mobile)
        {
            DataTable dtresult = new DataTable();
            string strResponse = string.Empty;
            try
            {
                string strlUrl = WebAPIURL + "api/HEM/IsEmailDuplicateInBoth";
                var queryParams = new Dictionary<string, string>
                {                    
                    {"email" ,email},
                    {"userid" ,userid},
                    {"mobile" ,mobile},
                };
                strResponse = objCommon.GetRequest(strlUrl, queryParams, null);
                if (!string.IsNullOrEmpty(strResponse))
                {
                    dtresult = Encryption.Tabulate(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return dtresult;
        }
    }
}
