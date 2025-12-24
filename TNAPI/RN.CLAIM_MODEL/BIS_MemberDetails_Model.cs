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
using System.Reflection;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_MODEL
{
    public class BIS_MemberDetails_Model
    {
        #region PRIVATE FIELDS
        Login_BIS objComm_Login = new Login_BIS();
        Common objCommon = new Common();
        readonly string WebAPIURL = ConfigurationManager.AppSettings["webapi_url_core"].ToString();
        #endregion

        #region CONSTRUCTOR
        //public BIS_MemberDetails_Model()
        //{

        //}
        #endregion

        public List<TwoFieldData> BIS_Get_Category_Details(string objInput)
        {
            string strResponse = string.Empty;
            StringBuilder postData = new StringBuilder();
            List<TwoFieldData> charList = new List<TwoFieldData>();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/CommonController/GETDataByTwoFields");
                postData.Length = 0;
                postData.AppendUrlEncoded("name", objInput);
                strResponse = objCommon.PostRequest_Json(strURL, objInput);
                //string responseCode = objResponse["ResponseCode"].ToString();
                if (strResponse != "")
                {
                    charList = JsonConvert.DeserializeObject<List<TwoFieldData>>(strResponse);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return charList;
        }
        public string BIS_ValidateMemberDetails_Create(List<BIS_MemberRegistrationDetails> objMemberDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/ValidateMemberDetails_Create");
                string jsonContent = JsonConvert.SerializeObject(objMemberDetails, Newtonsoft.Json.Formatting.Indented);

                //postData.Length = 0;
                //postData.AppendUrlEncoded("Member_Seq_ID", objMemberDetails.Member_Seq_ID);
                //postData.AppendUrlEncoded("Member_Registration_no", objMemberDetails.Member_Registration_no);
                //postData.AppendUrlEncoded("Member_Name", objMemberDetails.Member_Name);
                //postData.AppendUrlEncoded("FatherSpouse_Name", objMemberDetails.FatherSpouse_Name);
                //postData.AppendUrlEncoded("Gender", objMemberDetails.Gender);
                //postData.AppendUrlEncoded("Relation", objMemberDetails.Relation);
                //postData.AppendUrlEncoded("Mobile_no", objMemberDetails.Mobile_no);
                //postData.AppendUrlEncoded("Aadhar_no", objMemberDetails.Aadhar_no);
                //postData.AppendUrlEncoded("Family_ID", objMemberDetails.Family_ID);
                //postData.AppendUrlEncoded("Ration_Card_Type", objMemberDetails.Ration_Card_Type);
                //postData.AppendUrlEncoded("Beneficiary_Type", objMemberDetails.Beneficiary_Type);
                //postData.AppendUrlEncoded("Source_Type", objMemberDetails.Source_Type);
                //postData.AppendUrlEncoded("State_ID", objMemberDetails.State_ID);
                //postData.AppendUrlEncoded("District_ID", objMemberDetails.District_ID);
                //postData.AppendUrlEncoded("Block_ID", objMemberDetails.Block_ID);
                //postData.AppendUrlEncoded("Village_ID", objMemberDetails.Village_ID);
                //postData.AppendUrlEncoded("Member_Address", objMemberDetails.Member_Address);
                //postData.AppendUrlEncoded("Member_Address1", objMemberDetails.Member_Address1);
                //postData.AppendUrlEncoded("Member_Address2", objMemberDetails.Member_Address2);
                //postData.AppendUrlEncoded("PinCode", objMemberDetails.PinCode);
                //postData.AppendUrlEncoded("Verification_Date", objMemberDetails.Verification_Date.ToString());
                //postData.AppendUrlEncoded("Expiry_Dates", objMemberDetails.Expiry_Dates.ToString());
                //postData.AppendUrlEncoded("Verification_Mode", objMemberDetails.Verification_Mode);
                //postData.AppendUrlEncoded("PMJAY_ID", objMemberDetails.PMJAY_ID);
                //postData.AppendUrlEncoded("ABHA_ID", objMemberDetails.ABHA_ID);
                //postData.AppendUrlEncoded("MUHCS_ID", objMemberDetails.MUHCS_ID);
                //postData.AppendUrlEncoded("Premium_Paid", objMemberDetails.Premium_Paid);
                //postData.AppendUrlEncoded("Designation", objMemberDetails.Designation);
                //postData.AppendUrlEncoded("Date_of_Appointment", objMemberDetails.Date_of_Appointment.ToString());
                //postData.AppendUrlEncoded("Pay_Level", objMemberDetails.Pay_Level);
                //postData.AppendUrlEncoded("Insurance_wallet", objMemberDetails.Insurance_wallet);
                //postData.AppendUrlEncoded("Approved_By_ISA", objMemberDetails.Approved_By_ISA);
                //postData.AppendUrlEncoded("Approved_Date_ISA", objMemberDetails.Approved_Date_ISA.ToString());
                //postData.AppendUrlEncoded("Approved_By_SHA", objMemberDetails.Approved_By_SHA);
                //postData.AppendUrlEncoded("Approved_Date_SHA", objMemberDetails.Approved_Date_SHA.ToString());
                //postData.AppendUrlEncoded("IPNO", objMemberDetails.IPNO);
                //postData.AppendUrlEncoded("Created_by", objMemberDetails.Created_by);
                //postData.AppendUrlEncoded("Created_Date", objMemberDetails.Created_Date.ToString());
                //postData.AppendUrlEncoded("IsVarifyied", objMemberDetails.IsVarifyied);
                //postData.AppendUrlEncoded("actiontype", "insert");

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
        public string BIS_Update_BlocklistMembers(List<BISMembersStatus> lstDetails )
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/BlockBISMemberDetails");
                string jsonContent = JsonConvert.SerializeObject(lstDetails, Newtonsoft.Json.Formatting.Indented);              
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent);                            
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

        public string BIS_Update_EnableOrDisAbleMembers(List<BISMembersStatus> lstDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/BISEnableOrDisableMembers");
                string jsonContent = JsonConvert.SerializeObject(lstDetails, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent);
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
        public string BIS_InsertUpdate_MemberDetails(List<BIS_MemberRegistrationDetails> objMemberDetails, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertBISMemberDetails");
                string jsonContent = JsonConvert.SerializeObject(objMemberDetails, Newtonsoft.Json.Formatting.Indented);
                //postData.Length = 0;
                //postData.AppendUrlEncoded("Member_Seq_ID", objMemberDetails.Member_Seq_ID);
                //postData.AppendUrlEncoded("Member_Registration_no", objMemberDetails.Member_Registration_no);
                //postData.AppendUrlEncoded("Member_Name", objMemberDetails.Member_Name);
                //postData.AppendUrlEncoded("FatherSpouse_Name", objMemberDetails.FatherSpouse_Name);
                //postData.AppendUrlEncoded("Gender", objMemberDetails.Gender);
                //postData.AppendUrlEncoded("Relation", objMemberDetails.Relation);
                //postData.AppendUrlEncoded("Mobile_no", objMemberDetails.Mobile_no);
                //postData.AppendUrlEncoded("Aadhar_no", objMemberDetails.Aadhar_no);
                //postData.AppendUrlEncoded("Family_ID", objMemberDetails.Family_ID);
                //postData.AppendUrlEncoded("Ration_Card_Type", objMemberDetails.Ration_Card_Type);
                //postData.AppendUrlEncoded("Beneficiary_Type", objMemberDetails.Beneficiary_Type);
                //postData.AppendUrlEncoded("Source_Type", objMemberDetails.Source_Type);
                //postData.AppendUrlEncoded("State_ID", objMemberDetails.State_ID);
                //postData.AppendUrlEncoded("District_ID", objMemberDetails.District_ID);
                //postData.AppendUrlEncoded("Block_ID", objMemberDetails.Block_ID);
                //postData.AppendUrlEncoded("Village_ID", objMemberDetails.Village_ID);
                //postData.AppendUrlEncoded("Member_Address", objMemberDetails.Member_Address);
                //postData.AppendUrlEncoded("Member_Address1", objMemberDetails.Member_Address1);
                //postData.AppendUrlEncoded("Member_Address2", objMemberDetails.Member_Address2);
                //postData.AppendUrlEncoded("PinCode", objMemberDetails.PinCode);
                //postData.AppendUrlEncoded("Verification_Date", objMemberDetails.Verification_Date.ToString());
                //postData.AppendUrlEncoded("Expiry_Dates", objMemberDetails.Expiry_Dates.ToString());
                //postData.AppendUrlEncoded("Verification_Mode", objMemberDetails.Verification_Mode);
                //postData.AppendUrlEncoded("PMJAY_ID", objMemberDetails.PMJAY_ID);
                //postData.AppendUrlEncoded("ABHA_ID", objMemberDetails.ABHA_ID);
                //postData.AppendUrlEncoded("MUHCS_ID", objMemberDetails.MUHCS_ID);
                //postData.AppendUrlEncoded("Premium_Paid", objMemberDetails.Premium_Paid);
                //postData.AppendUrlEncoded("Designation", objMemberDetails.Designation);
                //postData.AppendUrlEncoded("Date_of_Appointment", objMemberDetails.Date_of_Appointment.ToString());
                //postData.AppendUrlEncoded("Pay_Level", objMemberDetails.Pay_Level);
                //postData.AppendUrlEncoded("Insurance_wallet", objMemberDetails.Insurance_wallet);
                //postData.AppendUrlEncoded("Approved_By_ISA", objMemberDetails.Approved_By_ISA);
                //postData.AppendUrlEncoded("Approved_Date_ISA", objMemberDetails.Approved_Date_ISA.ToString());
                //postData.AppendUrlEncoded("Approved_By_SHA", objMemberDetails.Approved_By_SHA);
                //postData.AppendUrlEncoded("Approved_Date_SHA", objMemberDetails.Approved_Date_SHA.ToString());
                //postData.AppendUrlEncoded("IPNO", objMemberDetails.IPNO);
                //postData.AppendUrlEncoded("Created_by", objMemberDetails.Created_by);
                //postData.AppendUrlEncoded("Created_Date", objMemberDetails.Created_Date.ToString());
                //postData.AppendUrlEncoded("IsVarifyied", objMemberDetails.IsVarifyied);
                //postData.AppendUrlEncoded("actiontype", "insert");

                strResponse = objCommon.PostRequest_Json(strURL, jsonContent);
                //dtresult = Encryption.Tabulate(strResponse);
                dtresult = objCommon.ConvertJsonToDataTable(strResponse);
                if (dtresult.Rows.Count > 0)
                {
                    strResponse = "success";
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
        public string BIS_Get_MemberRationCard_Details(string RationCardNumber, string AadharNumber, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchMemberNFSADetails?FamilyId={0}&AadharNumber={1}", RationCardNumber, AadharNumber);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult=objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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
        public string BIS_Get_MemberRationCard_Details_SAST(string Cardno, string IsAadharRationCard, out DataTable dtresult)
        {
            object data = string.Empty;
            string HashedMAc = string.Empty;
            string ClientCode = ConfigurationManager.AppSettings["Kutumba_ClientID"].ToString();
            string HMac_Key = ConfigurationManager.AppSettings["HMac_Key"].ToString();
            string Kutumba_AES_KEY = ConfigurationManager.AppSettings["Kutumba_AES_KEY"].ToString();
            string Kutumba_IV_KEY = ConfigurationManager.AppSettings["Kutumba_IV_KEY"].ToString();
            string URL = ConfigurationManager.AppSettings["Kutumba_URL"].ToString();
            string FinalHashedMAc = string.Empty;
            BIS_MemberRationCardDetails KutumbaMembers = new BIS_MemberRationCardDetails();
            dtresult = new DataTable();
            string msg = string.Empty;
            if (IsAadharRationCard.Equals("A"))
            {
                string hashedAadhar = Encryption.generateHash(Cardno);
                HashedMAc = ClientCode + "___" + hashedAadhar + "_";
                KutumbaMembers.RC_Number = "";

                KutumbaMembers.Aadhar_No = hashedAadhar;
                KutumbaMembers.UIDType = "1";
            }
            else
            {
                HashedMAc = ClientCode + "__" + Cardno + "__";
                KutumbaMembers.RC_Number = Cardno;
                KutumbaMembers.Aadhar_No = "";
                KutumbaMembers.UIDType = "0";
            }
            FinalHashedMAc = Encryption.HashHMACHex(HMac_Key, HashedMAc);

            KutumbaMembers.DeptID = "";
            KutumbaMembers.BenID = "";
            KutumbaMembers.ClientCode = ClientCode;
            KutumbaMembers.HashedMac = FinalHashedMAc;
            KutumbaMembers.APIVersion = "1.0";
            KutumbaMembers.IsPhotoRequired = "1";
            KutumbaMembers.Member_ID = "";
            KutumbaMembers.Mobile_No = "";
            KutumbaMembers.Request_ID = "0123456789";


            try
            {
                // string  RequestJson = null;
                object RequestJson = Newtonsoft.Json.JsonConvert.SerializeObject(KutumbaMembers);
                HttpWebRequest myWebRequest = (HttpWebRequest)WebRequest.Create(URL);
                myWebRequest.Method = "post";
                myWebRequest.Timeout = 180000;
                myWebRequest.ContentType = "application/json";
                myWebRequest.Accept = "application/json";
                const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
                const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
                ServicePointManager.SecurityProtocol = Tls12;
                using (var streamWriter = new StreamWriter(myWebRequest.GetRequestStream()))
                {
                    streamWriter.Write(RequestJson);
                }
                // myWebRequest.ContentLength = 0;            
                WebResponse response = myWebRequest.GetResponse();
                string responseData = new StreamReader(response.GetResponseStream()).ReadToEnd();
                BIS_MemberRationCardDetails_Response APIResponse = JsonConvert.DeserializeObject<BIS_MemberRationCardDetails_Response>(responseData);
                string Resultdata = APIResponse.EncResultData;
                if (!string.IsNullOrEmpty(Resultdata))
                {
                    string DecryptData = Encryption.DecryptString(Kutumba_AES_KEY, Kutumba_IV_KEY, Resultdata);

                    dtresult = Encryption.Tabulate(DecryptData);
                    if (dtresult != null && dtresult.Rows.Count > 0)
                    {
                        if (dtresult.Rows.Count > 0)
                        {
                            DataColumnCollection columns = dtresult.Columns;
                            if (columns.Contains("ErrorInfo"))
                            {
                                if (dtresult.Rows[0]["ErrorInfo"].ToString() != null)
                                {
                                    msg = dtresult.Rows[0]["ErrorInfo"].ToString();
                                    //MessageLBL.Text = msg;
                                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('" + msg + "' );", true);
                                    //return;
                                }
                            }
                            foreach (DataRow row in dtresult.Rows)
                            {
                                //string y = "A";
                                string y = "P";
                                string status = row["Kutumba_ID_status"].ToString();
                                if (y == status)
                                {
                                    row["Kutumba_ID_status"] = "Active";
                                }
                                else
                                {
                                    row["Kutumba_ID_status"] = "In Active";
                                }
                                dtresult.AcceptChanges();
                            }
                            Boolean columnExists = dtresult.Columns.Contains("MBR_DOB");
                            if (!columnExists)
                            {
                                dtresult.Columns.Add("MBR_DOB");
                            }
                            msg = APIResponse.StatusText.ToString();
                        }
                        else
                        {
                            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('NO Record Found !!' );", true);
                            msg = "NO Record Found !!";
                        }
                    }
                    else
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('NO Record Found !!' );", true);
                        msg = "NO Record Found !!";
                    }
                }
                else
                {
                    msg = APIResponse.StatusText.ToString();
                }
            }
            catch (Exception ex)
            {
                msg = "There seems to be an Exception.  !!" + ex.ToString();
            }
            finally
            {
            }
            return msg;
        }
        //public string generateHash(string cardNumber)
        //{
        //    var crypt = new SHA256Managed();
        //    string hash = String.Empty;
        //    byte[] crypto = crypt.ComputeHash(Encoding.ASCII.GetBytes(cardNumber));
        //    foreach (byte theByte in crypto)
        //    {
        //        hash += theByte.ToString("x2");
        //    }
        //    return hash.ToUpper();
        //}
        //public string HashHMACHex(string hMACKey, string InputValue)
        //{
        //    string hashHMACHex = string.Empty;
        //    try
        //    {
        //        ASCIIEncoding encoding = new ASCIIEncoding();
        //        byte[] keyByte = encoding.GetBytes(hMACKey);
        //        HMACSHA256 hmacsha1 = new HMACSHA256(keyByte);
        //        byte[] messageBytes = encoding.GetBytes(InputValue);
        //        byte[] hash = HashHMAC(keyByte, messageBytes);
        //        hashHMACHex = HashEncode(hash);
        //    }
        //    catch (Exception ex)
        //    {
        //        // SimpleLog.Error("Error Message: [" + ex.Message.ToString() + "]");
        //    }
        //    finally
        //    {
        //    }
        //    return hashHMACHex;
        //}
        //public byte[] HashHMAC(byte[] key, byte[] message)
        //{
        //    var hash = new HMACSHA256(key);
        //    return hash.ComputeHash(message);
        //}
        //public string HashEncode(byte[] hash)
        //{
        //    return Convert.ToBase64String(hash);
        //}
        //public string DecryptString(string key, string IV, string cipherText)
        //{
        //    byte[] buffer = Convert.FromBase64String(cipherText);
        //    using (Aes aes = Aes.Create())
        //    {
        //        aes.Key = Encoding.UTF8.GetBytes(key);
        //        aes.IV = Encoding.UTF8.GetBytes(IV);
        //        ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        //        using (MemoryStream memoryStream = new MemoryStream(buffer))
        //        {
        //            using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor,
        //            CryptoStreamMode.Read))
        //            {
        //                using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
        //                {
        //                    return streamReader.ReadToEnd();
        //                }
        //            }
        //        }
        //    }

        //}
        //public DataTable Tabulate(string json)
        //{
        //    var jsonLinq = JObject.Parse(json);

        //    // Find the first array using Linq
        //    var srcArray = jsonLinq.Descendants().Where(d => d is JArray).First();
        //    var trgArray = new JArray();
        //    foreach (JObject row in srcArray.Children<JObject>())
        //    {
        //        var cleanRow = new JObject();
        //        foreach (JProperty column in row.Properties())
        //        {
        //            // Only include JValue types
        //            if (column.Value is JValue)
        //            {
        //                cleanRow.Add(column.Name, column.Value);
        //            }
        //        }

        //        trgArray.Add(cleanRow);
        //    }

        //    return JsonConvert.DeserializeObject<DataTable>(trgArray.ToString());
        //}
        public string BIS_Fetch_RedoEkyc_Members(string entitycode, string EnrollmentID, string MemberID, string RationCardNo, string MembName, int Gender, string Mobile, int District, int Taluk, int Village, string PinCode, string SearchAll, string BeneficiaryType, string BeneficiaryMobile, string SearchBy, String SearchValue, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchRedoKYC_Members" +
                    "?entitycode={0}&EnrollmentID={1}&MemberID={2}&RationCardNo={3}&MembName={4}&Gender={5}&Mobile={6}&District={7}&Taluk={8}&Village={9}" +
                    "&PinCode={10}&SearchAll={11}&BeneficiaryType={12}&BeneficiaryMobile={13}&SearchBy={14}&SearchValue={15}",entitycode,EnrollmentID,MemberID
                    ,RationCardNo,MembName,Gender,Mobile,District,Taluk,Village,PinCode,SearchAll,BeneficiaryType,BeneficiaryMobile,SearchBy,SearchValue);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult=objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if(dtresult.Rows.Count>0)
                    {
                        strResponse = "Success";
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
        public string BIS_Fetch_MembersVerification(string entitycode, string EnrollmentID, string MemberID, string RationCardNo, string MembName, int Gender, string Mobile, int District, int Taluk, int Village, string PinCode, string SearchAll, string BeneficiaryType, string BeneficiaryMobile,string SearchBy, string SearchValue, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchMembersVerification" +
                    "?entitycode={0}&EnrollmentID={1}&MemberID={2}&RationCardNo={3}&MembName={4}&Gender={5}&Mobile={6}&District={7}&Taluk={8}&Village={9}" +
                    "&PinCode={10}&SearchAll={11}&BeneficiaryType={12}&BeneficiaryMobile={13}&SearchBy={14}&SearchValue={15}", entitycode, EnrollmentID, MemberID
                    , RationCardNo, MembName, Gender, Mobile, District, Taluk, Village, PinCode, SearchAll, BeneficiaryType, BeneficiaryMobile, SearchBy, SearchValue);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult= objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if(dtresult.Rows.Count>0)
                    {
                        strResponse = "Success";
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
        public string BIS_Fetch_BlocklistMembers(string entitycode, string SearchBy, string SearchValue, int Dist_Vilag, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchBlocklistMembers" +
                    "?entitycode={0}&SearchBy={1}&SearchValue={2}&Dist_Vilag={3}", entitycode, SearchBy, SearchValue, Dist_Vilag);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult = objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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
        public string BIS_Fetch_AuditMembersDetails(string entitycode, string EnrollmentID, string MemberID, string RationCardNo, string MembName, int Gender, string Mobile, int District, int Taluk, int Village, string PinCode, string Muhcsid, string BeneficiaryType, string BeneficiaryMobile,string SearchBy, String SearchValue, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchAuditMembersDetails" +
                    "?entitycode={0}&EnrollmentID={1}&MemberID={2}&RationCardNo={3}&MembName={4}&Gender={5}&Mobile={6}&District={7}&Taluk={8}&Village={9}" +
                    "&PinCode={10}&MUHSID={11}&BeneficiaryType={12}&BeneficiaryMobile={13}&SearchBy={14}&SearchValue={15}", entitycode, EnrollmentID, MemberID
                    , RationCardNo, MembName, Gender, Mobile, District, Taluk, Village, PinCode, Muhcsid, BeneficiaryType, BeneficiaryMobile, SearchBy, SearchValue);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult=objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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

        public bool BIS_CheckRationCardInMUCHS(string strCardId, string strCardType)
        {
            bool bRationCard = false;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FindUserWithrationCard?cardId={0}&cardType={1}", strCardId, strCardType);
                var result = objCommon.GetRequest(strURL);
                if (!string.IsNullOrEmpty(result))
                {
                    if (result.ToLower().Contains("true"))
                    {
                        bRationCard = true;
                    }
                    else if (result.ToLower().Contains("false"))
                    {
                        bRationCard = false;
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

            return bRationCard;
        }
        public string BIS_Submit_Member_Verification(List<BIS_MemberRegistrationDetails> objMemberDetails)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertBISMemberDetails");
                string jsonContent = JsonConvert.SerializeObject(objMemberDetails, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent);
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

        public string BIS_Fetch_Government_Regular_DataAPI(string strGovernmentID, string strAadhaarNumber, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchGovEmployeeDetails?GovId={0}&AadharId={1}", strGovernmentID, strAadhaarNumber);
                var result = objCommon.GetRequest(strURL);                
                dtresult = new DataTable();
                dtresult = objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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
        public string BIS_Fetch_Government_ProTemp_DataAPI(string strGovernmentID, string strAadhaarNumber, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchGovMusterEmployeeDetails?GovId={0}&AadharId={1}", strGovernmentID, strAadhaarNumber);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult= objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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
        public string BIS_Fetch_Pensioner_DataAPI(string strGovernmentID, string strAadhaarNumber, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchPensionerDetails?GovId={0}&AadharId={1}", strGovernmentID, strAadhaarNumber);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult=objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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
        public string BIS_Fetch_MemberAadhaarorPMJAY_DataAPI(string MemberRegNo, string MemberAadhaarNo, string strType, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchMemberAadhaarOrPMJAYDetails?MemberRegNo={0}&MemberAadhaarNo={1}&DetailsType={2}", MemberRegNo, MemberAadhaarNo, strType);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult=objCommon.ConvertJsonToDataTable(result) ;
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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
        public string BIS_Fetch_WeightageDetails_DataAPI(string strRegistrationNumber, out decimal dPercentage)
        {
            string strResponse = string.Empty;
            dPercentage = 0;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/DataValidationWithAadharDetails?registrationNumber={0}", strRegistrationNumber);
                var result = objCommon.GetRequest(strURL);
                if (!string.IsNullOrEmpty(result))
                {
                    JObject jsonObject = JObject.Parse(result);
                    var filtered_response = jsonObject.Properties().Where(kv => kv.Name.Contains("Message")).ToDictionary(kv => kv.Name, kv => kv.Value);
                    foreach (var item in filtered_response)
                    {
                        strResponse = item.Value.ToString();
                    }
                    var filtered_percentage = jsonObject.Properties().Where(kv => kv.Name.Contains("Percentage")).ToDictionary(kv => kv.Name, kv => kv.Value);
                    foreach (var item in filtered_percentage)
                    {
                        dPercentage = Convert.ToDecimal(item.Value);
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
        public string BIS_Fetch_WeightageDetails_DataAPI_RedoKYC(string strRegistrationNumber, out decimal dPercentage)
        {
            string strResponse = string.Empty;
            dPercentage = 0;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/DataValidationForRedoEKYC?registrationNumber={0}", strRegistrationNumber);
                var result = objCommon.GetRequest(strURL);
                if (!string.IsNullOrEmpty(result))
                {
                    JObject jsonObject = JObject.Parse(result);
                    var filtered_response = jsonObject.Properties().Where(kv => kv.Name.Contains("Message")).ToDictionary(kv => kv.Name, kv => kv.Value);
                    foreach (var item in filtered_response)
                    {
                        strResponse = item.Value.ToString();
                    }
                    var filtered_percentage = jsonObject.Properties().Where(kv => kv.Name.Contains("Percentage")).ToDictionary(kv => kv.Name, kv => kv.Value);
                    foreach (var item in filtered_percentage)
                    {
                        dPercentage = Convert.ToDecimal(item.Value);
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
     
        public string BIS_Create_Members_FromEnrollment(InsertDataToMemberDetails objMemberDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertDataToMemberDetailsBasedOnAction");
                string jsonContent = JsonConvert.SerializeObject(objMemberDetails, Newtonsoft.Json.Formatting.Indented);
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
        public string BIS_Create_Members_FromEnrollment_for_RedoEKYC(InsertDataToMemberDetails objMemberDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertDataToMemberDetailsBasedOnActionForRedoEkyc");
                string jsonContent = JsonConvert.SerializeObject(objMemberDetails, Newtonsoft.Json.Formatting.Indented);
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


        public string BIS_FetchMembersTransaction(string userId, string strEnrollmentID, string MemberID, string strRationCardNo, string strMembName, int intGender, string strMobile, int intDistrict, int intTaluk, int intVillage, string strPinCode, int intLevel, string strStatus, string strSearchBy, string strSearchValue, out DataSet DsResult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchMembersTransaction" +
                    "?UserId={0}&EnrollmentID={1}&MemberID={2}&RationCardNo={3}&MembName={4}&Gender={5}&Mobile={6}&District={7}&Taluk={8}&Village={9}" +
                    "&PinCode={10}&Level={11}&status={12}&SearchBy={13}&SearchValue={14}", userId, strEnrollmentID, MemberID
                    , strRationCardNo, strMembName, intGender, strMobile, intDistrict, intTaluk, intVillage, strPinCode, intLevel, strStatus, strSearchBy, strSearchValue);
                var result = objCommon.GetRequest(strURL);
                DsResult = new DataSet();
                DsResult = objCommon.ConvertJsonToDataSet(result);
                //if (!string.IsNullOrEmpty(result))
                //{
                //    ApiResponse apiResponse = JsonConvert.DeserializeObject<ApiResponse>(result);

                //    if (apiResponse?.Data != null)
                //    {
                //        foreach (var tableKey in apiResponse.Data.Keys)
                //        {
                //            var dataTable = new DataTable(tableKey);
                //            if (apiResponse.Data[tableKey].Count > 0)
                //            {
                //                var firstRow = apiResponse.Data[tableKey][0];
                //                foreach (var column in firstRow.Keys)
                //                {
                //                    dataTable.Columns.Add(column);
                //                }
                //                foreach (var row in apiResponse.Data[tableKey])
                //                {
                //                    var dataRow = dataTable.NewRow();
                //                    foreach (var column in row)
                //                    {
                //                        dataRow[column.Key] = column.Value ?? DBNull.Value;
                //                    }
                //                    dataTable.Rows.Add(dataRow);
                //                }
                //            }
                //            dtresult.Tables.Add(dataTable);
                //        }
                //    }
                //}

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

        public string BIS_Insert_BISApproval_Details(List<BIS_MemberApprovalDetails> objAppDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertBISApprovalDetails");
                string jsonContent = JsonConvert.SerializeObject(objAppDetails, Newtonsoft.Json.Formatting.Indented);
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
        public string BIS_FetchMasterAttachmentDetails(string strCategoryType, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchMasterAttachmentDetails?CategoryType={0}", strCategoryType);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult=objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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

        public string BIS_FetchBeneficiaryCategoryType(string strMobileNember, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchBeneficiaryCategoryType?strMobileNumber={0}", strMobileNember);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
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
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }

        public string BIS_Insert_Member_Payment_Details(BIS_MEMBER_PAYMENT_DETAILS objPaymentDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertBisMemberPaymentDetails");
                string jsonContent = JsonConvert.SerializeObject(objPaymentDetails, Newtonsoft.Json.Formatting.Indented);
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
        public string BIS_FetchMemberAttachmentDetails(string MemberberRegistrationNumber, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchBISMemberAttachmentDetails?MemberRegistrationNumber={0}", MemberberRegistrationNumber);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult=objCommon.ConvertJsonToDataTable(result);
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
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }
        public string BIS_FetchMemberPaymentDetails(string strRefID, string strAadhaarNo, string strFamilyID, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchMemberPaymentDetails?strRefID={0}&strAadhaarNo={1}&strFamilyID={2}", strRefID, strAadhaarNo, strFamilyID);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult=objCommon.ConvertJsonToDataTable(result);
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
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }
        public string BIS_AssignCase(string userId, string userRole, int intLevel, string strStatus, out DataSet DsResult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/BIS_AssignCase?UserID={0}&USerRole={1}&Level={2}&status={3}", userId, userRole, intLevel, strStatus);
                var result = objCommon.GetRequest(strURL);
                DsResult = new DataSet();
                DsResult = objCommon.ConvertJsonToDataSet(result);
                // Initialize DataSet
                //if (!string.IsNullOrEmpty(result))
                //{
                //    // Deserialize the JSON response into ApiResponse object
                //    ApiResponse apiResponse = JsonConvert.DeserializeObject<ApiResponse>(result);

                //    // Check if the "Data" contains tables
                //    if (apiResponse?.Data != null)
                //    {
                //        foreach (var tableKey in apiResponse.Data.Keys)
                //        {
                //            // Create a DataTable for each table
                //            var dataTable = new DataTable(tableKey);

                //            // Add columns to DataTable based on the first row of data
                //            if (apiResponse.Data[tableKey].Count > 0)
                //            {
                //                var firstRow = apiResponse.Data[tableKey][0];
                //                foreach (var column in firstRow.Keys)
                //                {
                //                    dataTable.Columns.Add(column);
                //                }

                //                // Add rows to DataTable
                //                foreach (var row in apiResponse.Data[tableKey])
                //                {
                //                    var dataRow = dataTable.NewRow();
                //                    foreach (var column in row)
                //                    {
                //                        dataRow[column.Key] = column.Value ?? DBNull.Value;
                //                    }
                //                    dataTable.Rows.Add(dataRow);
                //                }
                //            }

                //            // Add the DataTable to DataSet
                //            dtresult.Tables.Add(dataTable);
                //        }
                //    }
                //}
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
        public string FetchPendingcount(int intLevel, string userRole)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchPendingcount?Level={0}&userRole={1}", intLevel, userRole);
                var result = objCommon.GetRequest(strURL);
                if (!string.IsNullOrEmpty(result))
                {
                    strResponse = result;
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
        public string BIS_AllocatedCase(string userId, string userRole, int intLevel, string strStatus, out DataSet DsResult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/BIS_AllocatedCase?UserID={0}&USerRole={1}&Level={2}&status={3}", userId, userRole, intLevel, strStatus);

                // Get the response from the API
                var result = objCommon.GetRequest(strURL);
                DsResult = new DataSet();
                DsResult=objCommon.ConvertJsonToDataSet(result);
                // Initialize DataSet
                //if (!string.IsNullOrEmpty(result))
                //{
                //    // Deserialize the JSON response into ApiResponse object
                //    ApiResponse apiResponse = JsonConvert.DeserializeObject<ApiResponse>(result);

                //    // Check if the "Data" contains tables
                //    if (apiResponse?.Data != null)
                //    {
                //        foreach (var tableKey in apiResponse.Data.Keys)
                //        {
                //            // Create a DataTable for each table
                //            var dataTable = new DataTable(tableKey);

                //            // Add columns to DataTable based on the first row of data
                //            if (apiResponse.Data[tableKey].Count > 0)
                //            {
                //                var firstRow = apiResponse.Data[tableKey][0];
                //                foreach (var column in firstRow.Keys)
                //                {
                //                    dataTable.Columns.Add(column);
                //                }

                //                // Add rows to DataTable
                //                foreach (var row in apiResponse.Data[tableKey])
                //                {
                //                    var dataRow = dataTable.NewRow();
                //                    foreach (var column in row)
                //                    {
                //                        dataRow[column.Key] = column.Value ?? DBNull.Value;
                //                    }
                //                    dataTable.Rows.Add(dataRow);
                //                }
                //            }

                //            // Add the DataTable to DataSet
                //            dtresult.Tables.Add(dataTable);
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponse;
        }
        public string BIS_RenewalEnrollment(string Member_Registration_Id ,DateTime RenewalDate)
        {
            string strResponse = string.Empty;
            StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/BISRenewalEnrollment?MemberRegistrationId={0}&RenewalDate={1}", Member_Registration_Id, RenewalDate);
                var result = objCommon.GetRequest(strURL);
                if (!string.IsNullOrEmpty(result))
                {
                    strResponse = result;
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
        public string UploadMemberPhoto(MemberPhotoUpload objMemberPhoto)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/UploadMemberPhoto");
                string jsonContent = JsonConvert.SerializeObject(objMemberPhoto, Newtonsoft.Json.Formatting.Indented);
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
        public string InsertOrUpdatePolicyDetails(PolicyMaster policyDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertOrUpdatePolicyDetails");
                string jsonContent = JsonConvert.SerializeObject(policyDetails, Newtonsoft.Json.Formatting.Indented);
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
        public string FetchPolicyDetails(string PolicyCode, out DataSet dsresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchPolicyDetails" +
                    "?PolicyCode={0}", PolicyCode);
                var result = objCommon.GetRequest(strURL);
                dsresult = new DataSet();
                dsresult = objCommon.ConvertJsonToDataSet(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dsresult.Tables.Count > 0)
                    {
                        strResponse = "Success";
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
        public string InsertMemberAttachmentDetails(BIS_MemberAttachmentDetails_eKYC AttachmentDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertMemberAttachmentDetails");
                string jsonContent = JsonConvert.SerializeObject(AttachmentDetails, Newtonsoft.Json.Formatting.Indented);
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
        public string UpdateMemberRegistrationDetails(BIS_MemberRegistrationDetails MemberDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/UpdateMemberRegistrationDetails");
                string jsonContent = JsonConvert.SerializeObject(MemberDetails, Newtonsoft.Json.Formatting.Indented);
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
        public string ValidateMemberRegistrationDetails(string MemberID, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/ValidateMemberRegistrationDetails?MemberID={0}", MemberID);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult = objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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
        //public string InsertOrUpdatePolicyMaster(PolicyMaster policyDetails)
        //{
        //    string strResponse = string.Empty;
        //    //StringBuilder postData = new StringBuilder();
        //    try
        //    {
        //        string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertOrUpdatePolicyMaster");
        //        string jsonContent = JsonConvert.SerializeObject(policyDetails, Newtonsoft.Json.Formatting.Indented);
        //        strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());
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
        //public string InsertOrUpdatePolicyPricing(PolicyPricing pricingDetails)
        //{
        //    string strResponse = string.Empty;
        //    //StringBuilder postData = new StringBuilder();
        //    try
        //    {
        //        string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertOrUpdatePolicyPricing");
        //        string jsonContent = JsonConvert.SerializeObject(pricingDetails, Newtonsoft.Json.Formatting.Indented);
        //        strResponse = objCommon.PostRequest_Json(strURL, jsonContent.ToString());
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
        public string InsertBISBeneficiaryTypeChange(List<BIS_MemberRegistrationDetails> objMemberDetails, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertBISBeneficiaryTypeChange");
                string jsonContent = JsonConvert.SerializeObject(objMemberDetails, Newtonsoft.Json.Formatting.Indented);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent);
                dtresult = objCommon.ConvertJsonToDataTable(strResponse);
                if (dtresult.Rows.Count > 0)
                {
                    strResponse = "success";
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
        public string InsertUpdateBISBeneficiaryTypeChangesDetails(InsertDataToMemberDetails objMemberDetails)
        {
            string strResponse = string.Empty;
            //StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/InsertUpdateBISBeneficiaryTypeChangesDetails");
                string jsonContent = JsonConvert.SerializeObject(objMemberDetails, Newtonsoft.Json.Formatting.Indented);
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
        public string BIS_BeneficiaryTransaction(string userId, string strEnrollmentID, string MemberID, string strRationCardNo, string strMembName, int intGender, string strMobile, int intDistrict, int intTaluk, int intVillage, string strPinCode, int intLevel, string strStatus, string strSearchBy, string strSearchValue, out DataSet DsResult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchBeneficiaryTransaction" +
                    "?UserId={0}&EnrollmentID={1}&MemberID={2}&RationCardNo={3}&MembName={4}&Gender={5}&Mobile={6}&District={7}&Taluk={8}&Village={9}" +
                    "&PinCode={10}&Level={11}&status={12}&SearchBy={13}&SearchValue={14}", userId, strEnrollmentID, MemberID
                    , strRationCardNo, strMembName, intGender, strMobile, intDistrict, intTaluk, intVillage, strPinCode, intLevel, strStatus, strSearchBy, strSearchValue);
                var result = objCommon.GetRequest(strURL);
                DsResult = new DataSet();
                DsResult = objCommon.ConvertJsonToDataSet(result);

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
        public string BIS_ValidateSelfEkycVerification(string strRegistrationNumber)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/ValidateSelfEkycVerification?registrationNumber={0}", strRegistrationNumber);
                var result = objCommon.GetRequest(strURL);
                if (!string.IsNullOrEmpty(result))
                {
                    JObject jsonObject = JObject.Parse(result);
                    var filtered_response = jsonObject.Properties().Where(kv => kv.Name.Contains("Status")).ToDictionary(kv => kv.Name, kv => kv.Value);
                    foreach (var item in filtered_response)
                    {
                        strResponse = item.Value.ToString();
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
        public string ValidatePolicyDetails(string PolicyCode, string PolicyYear)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/ValidatePolicyDetails?PolicyCode={0}&PolicyYear={1}", PolicyCode, PolicyYear);
                var result = objCommon.GetRequest(strURL);
                if (!string.IsNullOrEmpty(result))
                {
                    JObject jsonObject = JObject.Parse(result);
                    var filtered_response = jsonObject.Properties().Where(kv => kv.Name.Contains("Status")).ToDictionary(kv => kv.Name, kv => kv.Value);
                    foreach (var item in filtered_response)
                    {
                        strResponse = item.Value.ToString();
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
        public string GetPolicyPremiumDetails(string PolicyCode, string CategoryType, string PeriodYear, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/GetPolicyPremiumDetails?PolicyCode={0}&CategoryType={1}&PeriodYear={2}", PolicyCode, CategoryType, PeriodYear);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
                dtresult = objCommon.ConvertJsonToDataTable(result);
                if (!string.IsNullOrEmpty(result))
                {
                    if (dtresult.Rows.Count > 0)
                    {
                        strResponse = "Success";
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

        public string FetchBeneficiaryMemberRegistrationDetails(string strRefID, out DataTable dtresult)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/FetchBeneficiaryMemberRegistrationDetails?strRefID={0}", strRefID);
                var result = objCommon.GetRequest(strURL);
                dtresult = new DataTable();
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
                throw ex;
            }
            finally
            {

            }
            return strResponse;
        }
        public string VerifyUserByRefernceNo(string SourceType, string ReferenceNumber)
        {
            string strResponse = string.Empty;
            StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = string.Format(WebAPIURL + "api/BISRegistrationController/VerifyUserByRefernceNo?SourceType={0}&ReferenceNumber={1}", SourceType, ReferenceNumber);
                var result = objCommon.GetRequest(strURL);
                if (!string.IsNullOrEmpty(result))
                {
                    strResponse = result;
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

        //public string CheckAadhaarExistence(string aadhaar)
        //{
        //    string strResponse = string.Empty;
        //    try
        //    {
        //        string strURL = string.Format(WebAPIURL + "api/CommonController/CheckAadhaarExistence?aadhaarNo={0}", aadhaar);
        //        strResponse = objCommon.GetRequest(strURL);
               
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

        public string ValidateMemberFields(ValidationRequest request)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/CommonController/ValidateMemberFields";
                string jsonContent = JsonConvert.SerializeObject(request, Formatting.None);
                strResponse = objCommon.PostRequest_Json(strURL, jsonContent);
            }
            catch (Exception ex)
            {
                throw; // avoid 'throw ex;' to preserve stack trace
            }
            return strResponse;
        }

    }

    public class ApiResponse
    {
        public Dictionary<string, List<Dictionary<string, object>>> Data { get; set; }
        public string Message { get; set; }
    }
}
