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

namespace RN.CLAIM_MODEL
{
    public class Common_Model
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
        public Common_Model()
        {

        }
        #endregion

        public string Common_FetchAllStates(out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                List<StatesDetails> obj = new List<StatesDetails>();
                HttpClient client = new HttpClient();
                string strURL = "https://delhigw.napix.gov.in/nic/lgd/states/v1";
                var request = new HttpRequestMessage(HttpMethod.Post, strURL)
                {
                    Content = new StringContent(string.Empty) // Empty body
                };
                // Add headers
                request.Headers.Add("X-IBM-Client-Id", IBMClientId);
                request.Headers.Add("X-IBM-Client-Secret", IBMClientSecretId);
                request.Headers.Add(IBMClientId, IBMClientSecretId);
                //request.Headers.Add("Cookie", Cookies);
                var response = client.SendAsync(request).Result;
                dtresult = new DataTable();
                // Check if the response is successful
                if (response.IsSuccessStatusCode)
                {
                    // Read the response content as string synchronously
                    var jsonResponse = response.Content.ReadAsStringAsync().Result;
                    obj = JsonConvert.DeserializeObject<List<StatesDetails>>(jsonResponse);
                    // Return the response content as JS

                    dtresult = ConvertToDataTable(obj);

                    strResponse = "Success";
                }
                else
                {
                    strResponse = "Unable to fetch data";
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
        private DataTable ConvertToDataTable(List<StatesDetails> statesList)
        {
            DataTable dt = new DataTable();

            // Add columns to DataTable
            dt.Columns.Add("StateCode", typeof(int));
            dt.Columns.Add("StateNameEnglish", typeof(string));
            dt.Columns.Add("StateNameLocal", typeof(string));
            dt.Columns.Add("ShortName", typeof(string));
            dt.Columns.Add("Census2011Code", typeof(string));
            dt.Columns.Add("EffectiveDate", typeof(DateTime));
            dt.Columns.Add("LastUpdated", typeof(DateTime));
            dt.Columns.Add("MajorVersion", typeof(int));
            dt.Columns.Add("MinorVersion", typeof(int));
            dt.Columns.Add("StateOrUt", typeof(string));
            dt.Columns.Add("TransactionId", typeof(string));
            dt.Columns.Add("OperationCode", typeof(int));
            dt.Columns.Add("TransactionDescription", typeof(string));
            dt.Columns.Add("IsActive", typeof(bool));
            // Fill the DataTable with data from the list
            foreach (var state in statesList)
            {
                dt.Rows.Add(state.StateCode, state.StateNameEnglish, state.StateNameLocal, state.ShortName,
                            state.Census2011Code, state.EffectiveDate, state.LastUpdated, state.MajorVersion,
                            state.MinorVersion, state.StateOrUt, state.TransactionId, state.OperationCode,
                            state.TransactionDescription, state.IsActive);
            }

            return dt;
        }
        //public string Common_FetchAllDistricts(int iStateCode, out DataTable dtresult)
        //{
        //    string strResponse = string.Empty;
        //    try
        //    {
        //        dtresult = new DataTable();
        //        List<DistrictDetails> obj = new List<DistrictDetails>();
        //        HttpClient client = new HttpClient();
        //        //string strURL = "https://delhigw.napix.gov.in/nic/lgd/state/" + iStateCode + "/districts/v1/status/active";
        //        string strURL = LGDAPIURL+"/state/" + iStateCode + "/districts/v1/status/active";
        //        var request = new HttpRequestMessage(HttpMethod.Post, strURL)
        //        {
        //            Content = new StringContent(string.Empty) // Empty body
        //        };
        //        request.Headers.Add("X-IBM-Client-Id", IBMClientId);
        //        request.Headers.Add("X-IBM-Client-Secret", IBMClientSecretId);
        //        request.Headers.Add(IBMClientId, IBMClientSecretId);
        //        //request.Headers.Add("Cookie", Cookies);
        //        var response = client.SendAsync(request).Result;

        //        // Check if the response is successful
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var jsonResponse = response.Content.ReadAsStringAsync().Result;
        //            var serializer = new JavaScriptSerializer();
        //            ArrayList arrayList = serializer.Deserialize<ArrayList>(jsonResponse);
        //            dtresult = CreateDataTableFromJson(arrayList);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {

        //    }
        //    return strResponse;
        //}
        //public string Common_FetchAllSubDistricts(int iStateCode, out DataTable dtresult)
        //{
        //    string strResponse = string.Empty;
        //    try
        //    {
        //        dtresult = new DataTable();
        //        List<DistrictDetails> obj = new List<DistrictDetails>();
        //        HttpClient client = new HttpClient();
        //        string strURL = LGDAPIURL + "/state/" + iStateCode + "/subdistricts/v1/status/active";
        //        var request = new HttpRequestMessage(HttpMethod.Post, strURL)
        //        {
        //            Content = new StringContent(string.Empty) // Empty body
        //        };
        //        request.Headers.Add("X-IBM-Client-Id", IBMClientId);
        //        request.Headers.Add("X-IBM-Client-Secret", IBMClientSecretId);
        //        //request.Headers.Add(IBMClientId, IBMClientSecretId);
        //        //request.Headers.Add("Cookie", Cookies);
        //        var response = client.SendAsync(request).Result;

        //        // Check if the response is successful
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var jsonResponse = response.Content.ReadAsStringAsync().Result;
        //            var serializer = new JavaScriptSerializer();
        //            ArrayList arrayList = serializer.Deserialize<ArrayList>(jsonResponse);
        //            dtresult = CreateDataTableFromJson(arrayList);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {

        //    }
        //    return strResponse;
        //}
        //public string Common_FetchAllBlocks(int iStateCode, out DataTable dtresult)
        //{
        //    string strResponse = string.Empty;
        //    try
        //    {
        //        dtresult = new DataTable();
        //        List<BlockDetails> obj = new List<BlockDetails>();
        //        HttpClient client = new HttpClient();
        //        string strURL = LGDAPIURL+"/state/"+ iStateCode + "/blocks/v1/status/active";
        //        var request = new HttpRequestMessage(HttpMethod.Post, strURL)
        //        {
        //            Content = new StringContent(string.Empty) // Empty body
        //        };
        //        request.Headers.Add("X-IBM-Client-Id", IBMClientId);
        //        request.Headers.Add("X-IBM-Client-Secret", IBMClientSecretId);
        //        request.Headers.Add(IBMClientId, IBMClientSecretId);
        //        //request.Headers.Add("Cookie", Cookies);
        //        var response = client.SendAsync(request).Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var jsonResponse = response.Content.ReadAsStringAsync().Result;
        //            var serializer = new JavaScriptSerializer();
        //            ArrayList arrayList = serializer.Deserialize<ArrayList>(jsonResponse);
        //            dtresult = CreateDataTableFromJson_Block(arrayList);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {

        //    }
        //    return strResponse;
        //}
        //public string Common_FetchAllVillages(int iStateCode, out DataTable dtresult)
        //{
        //    string strResponse = string.Empty;
        //    try
        //    {
        //        dtresult = new DataTable();
        //        List<VillageDetails> obj = new List<VillageDetails>();
        //        HttpClient client = new HttpClient();
        //        string strURL = LGDAPIURL+"/state/" + iStateCode + "/villages/v1/status/active";
        //        var request = new HttpRequestMessage(HttpMethod.Post, strURL)
        //        {
        //            Content = new StringContent(string.Empty) // Empty body
        //        };
        //        request.Headers.Add("X-IBM-Client-Id", IBMClientId);
        //        request.Headers.Add("X-IBM-Client-Secret", IBMClientSecretId);
        //        request.Headers.Add(IBMClientId, IBMClientSecretId);
        //        //request.Headers.Add("Cookie", Cookies);
        //        var response = client.SendAsync(request).Result;

        //        // Check if the response is successful
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var jsonResponse = response.Content.ReadAsStringAsync().Result;
        //            var serializer = new JavaScriptSerializer();
        //            ArrayList arrayList = serializer.Deserialize<ArrayList>(jsonResponse);
        //            dtresult = CreateDataTableFromJson(arrayList);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {

        //    }
        //    return strResponse;
        //}
        public static DataTable CreateDataTableFromJson(ArrayList items)
        {
            DataTable dataTable = new DataTable();

            if (items.Count == 0) return dataTable; // Return empty DataTable if no data

            // Create columns dynamically based on the first item in the list
            var firstItem = items[0] as Dictionary<string, object>;
            foreach (var key in firstItem.Keys)
            {
                dataTable.Columns.Add(key);
            }

            // Populate DataTable with rows
            foreach (Dictionary<string, object> item in items)
            {
                DataRow row = dataTable.NewRow();
                foreach (var key in item.Keys)
                {
                    row[key] = item[key] ?? DBNull.Value; // Handle nulls
                }
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }
        public static DataTable CreateDataTableFromJson_Block(ArrayList items)
        {
            DataTable dataTable = new DataTable();

            if (items.Count == 0) return dataTable; // Return empty DataTable if no data

            // Create columns dynamically based on the first item in the list
            var firstItem = items[0] as Dictionary<string, object>;
            foreach (var key in firstItem.Keys)
            {
                if (key != "districts" && key != "villageCoverage") // Handle nested arrays separately
                {
                    dataTable.Columns.Add(key);
                }
            }
            // Explicitly add the columns for districtCode and villageCode (as they are nested)
            dataTable.Columns.Add("districtCode", typeof(int));
            dataTable.Columns.Add("villageCode", typeof(int));


            // Populate DataTable with rows
            foreach (Dictionary<string, object> item in items)
            {
                // Extract non-array fields first
                int blockCode = Convert.ToInt32(item["blockCode"]);
                string blockName = item["blockNameEnglish"].ToString();
                string effectiveDate = item["effectiveDate"].ToString();
                string isActive = item["isActive"].ToString();
                // Get the "districts" and "villageCoverage" fields (these can be arrays)
                var districts = item["districts"] as ArrayList;
                var villageCoverage = item["villageCoverage"] as ArrayList;

                // Iterate over nested arrays (districts and villageCoverage)
                foreach (var district in districts)
                {
                    var districtDict = district as Dictionary<string, object>;
                    string districtCode = districtDict["districtCode"].ToString();

                    // Similarly iterate over villages
                    foreach (var village in villageCoverage)
                    {
                        var villageDict = village as Dictionary<string, object>;
                        int villageCode = Convert.ToInt32(villageDict["villageCode"]);

                        // Create a row for each district-village combination
                        DataRow row = dataTable.NewRow();
                        row["blockCode"] = blockCode;
                        row["blockNameEnglish"] = blockName;
                        row["districtCode"] = districtCode;
                        row["villageCode"] = villageCode;
                        row["effectiveDate"] = effectiveDate;
                        row["isActive"] = isActive;
                        dataTable.Rows.Add(row);
                    }
                }
            }

            return dataTable;
        }

        //Vignesh {Converted From MasterPage}        
        public string Common_GetUserMenuList(string UserID, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL_Core + "api/MenuController/FetchUserRoles";
                var queryParams = new Dictionary<string, string>{
                        { "strUserID", UserID }
                    };
                var result = objCommon.GetRequest(strURL, queryParams, null);
                dtresult = new DataTable();
                string Resultdata = result;
                if (!string.IsNullOrEmpty(Resultdata))
                {
                    dtresult = Encryption.Tabulate(Resultdata);
                    strResponse = "success";
                }
                else
                {
                    strResponse = "Unsuccess";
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
        public string GetUserMenuListV2(string rolename,string userid)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/MenuController/GetUserMenuList?rolename={0}&userId={1}",rolename, userid);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetUserModuleDetails(string rolename, string userid)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/MenuController/GetUserModuleDetails?rolename={0}&userId={1}", rolename, userid);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetPayerProvideAffScheme(string hospcode, string payercode)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/PREAUTHController/GetHealthSchemes?virtualEntityCode={0}&payerCode={1}", hospcode, payercode);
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
                uri = string.Format(WebAPIURL + "api/TMSPreAuth/InsertPreAuthDetails");
                responseJson = objCommon.PostRequest_test(uri, PreauthDraft);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string TPAResponseNew(string jsonPayload)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMS/TPAResponseNew");
                responseJson = objCommon.PostRequest_test(uri, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string UpdatePreAuthdetails(string jsonPayload)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL + "api/TMS/UpdatePreAuthdetails");
                responseJson = objCommon.PostRequest_test(uri, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public DataSet ConvertJsonToDataSet(string json)
        {
            JObject jsonObject = JObject.Parse(json);
            DataSet dataSet = new DataSet();

            // If you have a more complex JSON structure, you can loop through nested arrays
            JArray data = (JArray)jsonObject["Data"];
            foreach (var item in data)
            {
                DataTable table = new DataTable();
                foreach (var row in item)
                {
                    foreach (var property in row.ToObject<JObject>().Properties())
                    {
                        if (!table.Columns.Contains(property.Name))
                        {
                            table.Columns.Add(property.Name);
                        }
                    }
                }

                foreach (var row in item)
                {
                    DataRow dataRow = table.NewRow();
                    foreach (var property in row.ToObject<JObject>().Properties())
                    {
                        dataRow[property.Name] = property.Value.ToString();
                    }
                    table.Rows.Add(dataRow);
                }
                dataSet.Tables.Add(table);
            }

            return dataSet;
        }

        public DataSet ConvertJsonToDataSet_old(string json)
        {
            JObject jsonObject = JObject.Parse(json);
            DataSet dataSet = new DataSet();

            // Find all JArrays in the JSON object (to support multiple tables)
            IEnumerable<JArray> dataArrays = jsonObject.Descendants().OfType<JArray>();

            foreach (var data in dataArrays)
            {
                DataTable table = new DataTable();

                // Iterate through the array and create columns dynamically based on the first item
                foreach (var item in data)
                {
                    if (item is JObject rowObject)
                    {
                        // Loop through properties to create columns for the table
                        foreach (var property in rowObject.Properties())
                        {
                            if (!table.Columns.Contains(property.Name))
                            {
                                table.Columns.Add(property.Name);
                            }
                        }

                        // Add the row data to the table
                        DataRow dataRow = table.NewRow();
                        foreach (var property in rowObject.Properties())
                        {
                            dataRow[property.Name] = property.Value.ToString();
                        }
                        table.Rows.Add(dataRow);
                    }
                    else if (item is JArray nestedArray)
                    {
                        // If item is a nested array, process each element
                        foreach (var row in nestedArray)
                        {
                            if (row is JObject nestedRowObject)
                            {
                                // Loop through properties to create columns for the table
                                foreach (var property in nestedRowObject.Properties())
                                {
                                    if (!table.Columns.Contains(property.Name))
                                    {
                                        table.Columns.Add(property.Name);
                                    }
                                }

                                // Add the row data to the table
                                DataRow dataRow = table.NewRow();
                                foreach (var property in nestedRowObject.Properties())
                                {
                                    dataRow[property.Name] = property.Value.ToString();
                                }
                                table.Rows.Add(dataRow);
                            }
                        }
                    }
                }

                // Add the table to the dataset after processing the entire array
                dataSet.Tables.Add(table);
            }

            return dataSet;
        }

        public DataTable ConvertJsonToDataTable(string json)
        {    
            // Parse JSON
            JObject jsonObject = JObject.Parse(json);
            JArray outputArray = (JArray)jsonObject["Output"];

            // Create DataTable
            DataTable dt = new DataTable();
            dt.Columns.Add("Output", typeof(string));

            // Add rows from JSON array
            foreach (var item in outputArray)
            {
                dt.Rows.Add(item.ToString());
            }
            return dt;
            // Display DataTable
            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine(row["Output"]);
            //}
        }
        public string GetEntityManageAff(string entitytype, string entitycode, string userRole,string searchKey)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/CommonController/GetEntityManageAff?entitytype={0}&entitycode={1}&userRole={2}&searchKey={3}", entitytype, entitycode, userRole, searchKey);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
       
        public string UpdateManageAffEntityNames(string jsonPayload)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/CommonController/ManageAffEntityNames");
                responseJson = objCommon.PostRequest_test(uri, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        } 
        public string DeleteManageAffEntityNames(string jsonPayload)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/CommonController/DeleteManageAffEntityNames");
                responseJson = objCommon.PostRequest_test(uri, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetAllDistrict(string StateCode, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            string uri = string.Empty;
            dtresult = new DataTable();
            try
            {
                string strURL = string.Format(WebAPIURL_Core + "api/CommonController/GetAllDistrict?StateCode={0}", StateCode);
                var result = objCommon.GetRequest(strURL);                
                dtresult = objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
                    }
                }
                else
                {
                    strResponse = "Unsuccess";
                }
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            finally
            {

            }
            return strResponse;
        }
        public string GetAllSubDistrict(string DistrictCode, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            string uri = string.Empty;
            dtresult = new DataTable();
            try
            {
                string strURL = string.Format(WebAPIURL_Core + "api/CommonController/GetAllSubDistrict?DistrictCode={0}", DistrictCode);
                var result = objCommon.GetRequest(strURL);                
                dtresult = objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
                    }
                }
                else
                {
                    strResponse = "Unsuccess";
                }
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return strResponse;
        }
        public string GetAllBlock(string DistrictCode, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            string uri = string.Empty;
            dtresult = new DataTable();
            try
            {
                string strURL = string.Format(WebAPIURL_Core + "api/CommonController/GetAllBlock?DistrictCode={0}", DistrictCode);
                var result = objCommon.GetRequest(strURL);                
                dtresult = objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
                    }
                }
                else
                {
                    strResponse = "Unsuccess";
                }
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return strResponse;
        }
        public string GetAllVillage(string SubDistrictCode, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            string uri = string.Empty;
            dtresult = new DataTable();
            try
            {
                string strURL = string.Format(WebAPIURL_Core + "api/CommonController/GetAllVillage?SubDistrictCode={0}", SubDistrictCode);
                var result = objCommon.GetRequest(strURL);                
                dtresult = objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
                    }
                }
                else
                {
                    strResponse = "Unsuccess";
                }
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return strResponse;
        }

        public string GetMasterTypeDataSet(string MasterTypeCode, string entitycode)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/CommonController/GetMasterTypeDataSet?masterTypeCode={0}&entityCode={1}", MasterTypeCode, entitycode);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetPackageProcDetails(string refno, string hid)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetPackageProcDetails?refno={0}&hid={1}", refno, hid);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string PackageProcDetails(string refno)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/PackageProcDetails?refno={0}", refno);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetSpeciality(string payerCode, string providerCode, string Treatmenttype, string govHosp)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetRoom_Speciality?payerCode={0}&providerCode={1}&type={2}&govHosp={3}", payerCode, providerCode, Treatmenttype, govHosp);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetPackageName(string specialityId, string payerCode,string providerCode, string Treatmenttype, string govHosp)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetPackageName?specialityId={0}&payerCode={1}&providerCode={2}&type={3}&govHosp={4}", specialityId, payerCode, providerCode, Treatmenttype, govHosp);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetHospType(string hospcode)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetHospitalType?hospCode={0}", hospcode);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetsubCategory(string procedureType, string procedureCode, string packageCode, string specialityId,string isGovPro)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetSubProcedure?procedureType={0}&procedureCode={1}&packageCode={2}&specialityId={3}&isGovPro={4}", procedureType, procedureCode, packageCode, specialityId, isGovPro);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string SubmitProcedure(string jsonPayload)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/SubmitProcedure");
                responseJson = objCommon.PostRequest_test(uri, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetPackageDetails(string jsonPayload)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/CommonController/GetPackageDetails");
                responseJson = objCommon.PostRequest_test(uri, jsonPayload);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetSubstratification(string muchsId, string familyId, string hospCode, string payerCode)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetSubstratification?muchsId={0}&familyId={1}&hospCode={2}&payerCode={3}", muchsId, familyId, hospCode, payerCode);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }

        public string GetStratificatonCategory(string procedureType, string procedureCode, string packageCode, string specialityId)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetStratificatonCategory?procedureType={0}&procedureCode={1}&packageCode={2}&specialityId={3}", procedureType, procedureCode, packageCode, specialityId);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public decimal ParseDecimal(string input)
        {
            decimal result;
            decimal.TryParse(input.Replace(",", "").Trim(), out result);
            return result;
        }
        public int ParseInt(string input)
        {
            int result;
            int.TryParse(input.Trim(), out result);
            return result;
        }
        public string GetProcedureRuleMapping(string procedureCode, string isGov)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetProcedureRuleMapping?procedureCode={0}&isGov={1}", procedureCode , isGov);
                responseJson = objCommon.GetRequest(uri);
            }
            catch (Exception ex)
            {
                //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
                // throw ex;
            }
            return responseJson;
        }
        public string GetFollowUptoProcedure(string MuchsId, string isGov)
        {
            string responseJson = string.Empty;
            string uri = string.Empty;
            try
            {
                uri = string.Format(WebAPIURL_Core + "api/TMSPreAuth/GetFollowUptoProcedure?MuchsId={0}&isGov={1}", MuchsId, isGov);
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
