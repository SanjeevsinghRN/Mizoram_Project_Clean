using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RN.CLAIM_COMMON;

namespace RN.CLAIM_MODEL
{
    public class BIS_Login_Model
    {
        #region PRIVATE FIELDS
        Login_BIS objComm_Login;
        Common objCommon;
        readonly string WebAPIURL = ConfigurationManager.AppSettings["webapi_url_core"].ToString();
        #endregion

        #region CONSTRUCTOR
        public BIS_Login_Model()
        {
            objComm_Login = new Login_BIS();
            objCommon = new Common();
        }
        #endregion
        public string BIS_InsertUpdate_LoginOTP(Login_BIS_Request_OTP objLoginOTP, string strActionType)
        {
            string strResponse = string.Empty;
            StringBuilder postData = new StringBuilder();
            try
            {
                string strURL = WebAPIURL + "api/Login/GenerateOTP";
                postData.Length = 0;
                postData.AppendUrlEncoded("LoginAs", objLoginOTP.LoginAs);
                postData.AppendUrlEncoded("MobileNumber", objLoginOTP.MobileNumber);
                postData.AppendUrlEncoded("OTPType", objLoginOTP.OTPType);


                var jsonData = new
                {
                    loginAs = objLoginOTP.LoginAs,
                    mobileNumber = objLoginOTP.MobileNumber,
                    otpType = objLoginOTP.OTPType
                };

                // Serialize the object to a JSON string
                string jsonString = JsonConvert.SerializeObject(jsonData);
                strResponse = objCommon.PostRequest_test(strURL, jsonString);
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
        public string BIS_MemberLogin(Login_BIS_Request objLogin)
        {
            string strResponse = string.Empty;
            try
            {
                string strURL = WebAPIURL + "api/Login/BISLogin";
                //string strURL = "http://localhost/WEBAPI_Core/api/Login/BISLogin"; // URL of the API
                var jsonData = new
                {
                    LoginAs = objLogin.LoginAs,
                    MobileNumber = objLogin.MobileNumber,
                    OTPType = objLogin.OTPType,
                    OTP = objLogin.OTP,
                    Captcha = objLogin.Captcha,
                    IpAddress = objLogin.IpAddress,
                    SystemInfo = objLogin.SystemInfo
                };

                // Serialize the object to a JSON string
                string jsonString = JsonConvert.SerializeObject(jsonData);

                // Pass JSON string to PostRequest method
                strResponse = objCommon.PostRequest_test(strURL, jsonString);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponse;
        }

        public string GetUserInfo(string mobileNo)
        {
            string strResponse = string.Empty;
            try
            {
                // string strURL = WebAPIURL + "api/Login/BISLogin";
                string strURL = String.Format(WebAPIURL + "api/Login/GetUserInfo");

                var queryParams = new Dictionary<string, string>{
                 { "mobileNo", mobileNo }
             };
                strResponse = objCommon.GetRequest(strURL, queryParams, null);


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strResponse;
        }
    }
}
