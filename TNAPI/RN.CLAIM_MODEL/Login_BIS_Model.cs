//using RN.CLAIM_BOL;
//using RN.CLAIM_COMMON;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Runtime.Caching;
//using System.Text;
//using System.Threading.Tasks;

//namespace RN.CLAIM_MODEL
//{
//    public class Login_BIS_Model
//    {
//        public Login login;
//        private readonly MemoryCache _cache = MemoryCache.Default;
//        public Login_BIS_Model()
//        {
//            login = new Login();
//        }
        
//        public bool SendOTP(Login_BIS_Request_OTP login_BIS_Request_OTP)
//        {
//            bool OtpSent;
//            try
//            {
//                UserDetails userdetails = login.GetUserByMobileNumber(login_BIS_Request_OTP.MobileNumber);
//                string transtype = "PREAUTH";
//                string ResTpaStatus = "LOGIN";
//                OtpSent = generateOTP(userdetails.EntityCode, transtype, ResTpaStatus, userdetails.UserId, userdetails.MobileNumber, userdetails.Email, login_BIS_Request_OTP.OTPType);
//                return OtpSent;
//            }
//            catch (Exception ex)
//            {
//                throw ex;
//            }
//            finally
//            {
//                login = null;
//            }

//        }

//        public UserDetails GetUserdetails(Login_BIS_Request login_BIS_Request)
//        {
//            try
//            {
//                UserDetails user = login.GetUserByMobileNumber(login_BIS_Request.MobileNumber);
//                return user;
//            }
//            catch(Exception ex)
//            {
//                throw ex;
//            }
//            finally
//            {
//                login = null;
//            }
//        }
//        public bool ValidateUser(Login_BIS_Request login_BIS_Request)
//        {
//            bool isUserValidated = false;
//            try
//            {
//                UserDetails user = GetUserdetails(login_BIS_Request);
//                if (user != null)
//                {
//                    string cacheKey = "OTP_" + login_BIS_Request.MobileNumber;
//                    object str = GetCacheValue(cacheKey);
//                    if (str == null)
//                    {
//                        return isUserValidated;
//                    }
//                    if (str.ToString() == login_BIS_Request.OTP)
//                    {
//                        isUserValidated = true;
//                        return isUserValidated;

//                    }
//                    login.UpdateFailedAttempt(user.FailedAttempts.ToString(), user.UserId);
//                    return isUserValidated;

//                }
//                else
//                {
//                    return isUserValidated;
//                }
//            }
//            catch(Exception ex)
//            {
//                throw ex;
//            }
//            finally
//            {
//                login = null;
//            }
//        }

//        public object GetCacheValue(string cacheKey)
//        {
//            try
//            {
//                return _cache.Get(cacheKey);
//            }
//            catch(Exception ex)
//            {
//                throw ex;
//            }
//            finally
//            {
//                login = null;
//            }
//        }
//        public bool generateOTP(string payercode, string TranType, string ResTPAStatus, string userid, string MobileNo, string Email, string OTPType)
//        {
//            bool OTPsent = false;
//            try
//            {
//                string numbers = "1234567890";
//                int length = 6;
//                string otp = string.Empty;
//                for (int i = 0; i < length; i++)
//                {
//                    string number = string.Empty;
//                    do
//                    {
//                        int index = new Random().Next(0, numbers.Length);
//                        number = numbers.ToCharArray()[index].ToString();
//                    } while (otp.IndexOf(number) != -1);
//                    otp += number;
//                }
//                CreateCache(otp, MobileNo, TimeSpan.FromMinutes(10),userid);

//                string mstpacode = string.Empty;
//                DataTable smsContentDt = new DataTable();
//                int smsLang = 0;
//                SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
//                smsContentDt = objSMSEmailFooterMsgBAL.getSMSContent(payercode, TranType, ResTPAStatus);
//                if (smsContentDt.Rows.Count > 0)
//                {
//                    if (smsContentDt.Rows[0][2] != null)
//                    {
//                        smsLang = Convert.ToInt16(smsContentDt.Rows[0][2]);
//                        switch (smsLang)
//                        {
//                            case 1:
//                                OTPsent = SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Email, OTPType, Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
//                                break;
//                            case 2:
//                                OTPsent = SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Email, OTPType, Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
//                                break;
//                            case 3:
//                                OTPsent = SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Email, OTPType, Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
//                                OTPsent = SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Email, OTPType, Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
//                                break;
//                            case 4:
//                                OTPsent = SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Email, OTPType, Convert.ToString(smsContentDt.Rows[0][0]), "UNICODE");
//                                break;
//                            default:
//                                break;
//                        }
//                    }
//                }
//            }
//            catch(Exception ex)
//            {
//                throw ex;
//            }
//            return OTPsent;


//        }

//        public void CreateCache(string OTP, string mobilenumber, TimeSpan expiration,string userid)
//        {
//            try
//            {
//                string cacheKey = "OTP_" + mobilenumber;
//                _cache.Set(cacheKey, OTP, DateTimeOffset.Now.Add(expiration));
//                login.UpdateGeneratedOTP(OTP, userid);
//            }
//            catch(Exception ex)
//            {
//                throw ex;
//            }
//            finally
//            {
//                login = null;
//            }
//        }

//        public void UpdateUserActivation(string userid)
//        {
//            try
//            {
//                login.UpdateUserActivation(userid);

//            }
//            catch(Exception ex)
//            {
//                throw ex;
//            }
//            finally
//            {
//                login = null;
//            }
//        }
//        private bool SendSMS(string entitycode, string userid, string ResTPAStatus, string refno, string pname, string pMobile, string trantype, string email, string OTPType, string smsContent, string msgLang)
//        {
//            bool OTPSent;

//            try
//            {
//                string enableStatus = "N";
//                MasterTypeBal objMasterTypeBAL = new MasterTypeBal();
//                string tpacode = objMasterTypeBAL.GetMasterTypeDataSet("SMSD", "HSPRINT");
//                if (Convert.ToString(tpacode).Equals(entitycode))
//                {
//                    enableStatus = "Y";
//                }
//                DataTable dt = new DataTable();
//                SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
//                string status = "Unsend";
//                string response = string.Empty;
//                System.Text.StringBuilder sb = new System.Text.StringBuilder(smsContent);
//                sb.Replace("<OTP>", pname);
//                if (OTPType.ToLower() == "m")
//                {
//                    OTPSent = objSMSEmailFooterMsgBAL.SMSGenToMobile(pMobile, Convert.ToString(sb), "HSprint");

//                }
//                else
//                {
//                    OTPSent = objSMSEmailFooterMsgBAL.SMSGenToemail(email, Convert.ToString(sb), email);

//                }
//                String seqNo = objSMSEmailFooterMsgBAL.InsertSMSAuditTrail(entitycode, refno, pMobile, Convert.ToString(sb), status, userid, ResTPAStatus, trantype, response, enableStatus, msgLang);
//            }
//            catch (Exception ex)
//            {
//                throw ex;

//            }
//            return OTPSent;
//        }
//    }
//}
