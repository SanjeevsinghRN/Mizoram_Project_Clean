using RN.CLAIM_COMMON;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RN.CLAIM_MODEL
{
    public class Commom_Model
    {
        public DataSet GetInboxDeatil(string entityType, string entityCode, string filterType, string filtervalue)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetInboxDeatil(entityType, entityCode, filterType, filtervalue));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetFilterInbox(string refNo, string patName, string payer, string entityCode, string status, string DisAppFromDate, string DisAppToDate, string DisAppAmntMin, string DisAppAmntMax, string RCN_Alias, string CreditedDateFrom, string CreditedDateTo, string NetAmntcreditedMin, string NetAmntcreditedMax,string entitytype, string hospname)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetFilterInbox(refNo, patName, payer, entityCode, status, DisAppFromDate, DisAppToDate, DisAppAmntMin, DisAppAmntMax, RCN_Alias, CreditedDateFrom, CreditedDateTo, NetAmntcreditedMin, NetAmntcreditedMax, entitytype, hospname));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetPieChartData(string entityType, string entityCode, string filter)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetPieChartData(entityType, entityCode, filter));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GetLineChartData(string entityType, string entityCode, string filterType)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetLineChartData(entityType, entityCode, filterType));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GetTotalCredit(string entityType, string entityCode, string filterType)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetTotalCredit(entityType, entityCode,  filterType));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

            public DataSet GetOutStanding(string entityType, string entityCode, string filterType)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetOutStanding(entityType, entityCode,  filterType));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GetCardNo(string entityCode, string entityType)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.getCardNo(entityCode,entityType));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GetCardNo_Hospital_wise(string entityCode, string entityType,string filterType="")
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.getCardNo_Hospital_wise(entityCode, entityType, filterType));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GETAAUAPAYINTDATA( string REFNO)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GETAAUAPAYINTDATA(REFNO));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public string PostRequest(string url, string PostData,string key)
        {
            var client = new HttpClient();
            var cts = new CancellationTokenSource();
            string Output = string.Empty;
            client.Timeout = TimeSpan.FromSeconds(20);           
            try
            {
                var httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
                httpWebRequest.Headers.Add("iv", key);
                //if (upwd.Count > 0)
                //{
                //    foreach (UserID_Pwd pwd in upwd)
                //    {
                //        httpWebRequest.Headers.Add(pwd.Key, pwd.value);
                //    }
                //}
                httpWebRequest.Method = "POST";
                httpWebRequest.ContentType = "application/json";
                //httpWebRequest.Headers.Add("Authorization", key);
                using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                {
                    string json = PostData;
                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                try
                {
                    var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        var result = streamReader.ReadToEnd();
                        Output = Convert.ToString(result);
                    }
                }
                catch (WebException wex)
                {
                    if (wex.Response != null) { using (var errorResponse = (HttpWebResponse)wex.Response) { using (var reader = new StreamReader(errorResponse.GetResponseStream())) { string error = reader.ReadToEnd(); Output = Convert.ToString(error); } } }
                    //throw wex;
                    // return Output;
                }
                catch (Exception ex1) 
                {

                    throw ex1;
                }
                return Output;
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {

            }
        }


        public int UpdateAquaPayRefno(string REFNO,string aquapayid)
        {
            int i = 0;
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                i= commonModel.UpdateAquaPayRefno(REFNO, aquapayid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return i;
        }
        public int UpdateStatusRefno(string REFNO, string status)
        {
            int i = 0;
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                i = commonModel.UpdatestatusRefno(REFNO, status);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return i;
        }
        public int UpdateMastercardStatus(UpdateStatus_MasterCard objip)
        {
            int i = 0;
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                i = commonModel.UpdateMasterCardStatus(objip);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return i;
        }
        public int UpdateAquaPayRequest(RNREQUEST objip)
        {
            int i = 0;
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                i = commonModel.UpdateAquaPayRequest(objip);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return i;
        }
        public int SetHospitalPayerAffList(string xml, string entityCode, string userRole, string GSTN, string MID,string LENDING_ENABLE,string LENDING_ENABLE_STATUS, string CARD1, string CARD2, string CARD3, string CARD4,string CONSENT)
        {

            int i = 0;
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();

                i = commonModel.SetHospitalPayerAffList(xml, entityCode, userRole,GSTN,MID, LENDING_ENABLE, LENDING_ENABLE_STATUS,CARD1, CARD2, CARD3, CARD4, CONSENT);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return i;
        }
        public DataSet GetHospPayerAff(string HCODE)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetHospPayerAff(HCODE));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet GetCardDeatil(string entityCode)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetCardDeatil(entityCode));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet gethospOtherDetails(string entityCode)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.gethospOtherDetails(entityCode));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GetUserAccessType(string entityCode)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetUserAccessType(entityCode));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet getLenderPayers(string entityType, string entityCode)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.getLenderPayers(entityType, entityCode));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        #region lender Approval Dashboard
        public DataSet Get_lender_Inbox(string FILTER_VALUE,string LENDERCODE)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonbol = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonbol.Get_lender_Inbox(FILTER_VALUE, LENDERCODE));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public string Update_lender_Details(string HOSPCODE, string PAYOUT, string APPROVAL_BY)
        {
            string i = "0";
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();

                i = commonModel.Update_lender_Details(HOSPCODE, PAYOUT, APPROVAL_BY);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return i;
        }
        #endregion

        public DataSet GetCardDetails(string entityCode, string entityType)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetCardDetails(entityCode, entityType));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GetHospdet_bankwise(string lender_code)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetHospdet_bankwise(lender_code));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
        public DataSet GetCarddet_entitywise(string SearchStr, string entityCode, string entitytype)
        {
            DataSet ds = new DataSet();
            try
            {
                RN.CLAIM_BOL.Common_BOL commonModel = new RN.CLAIM_BOL.Common_BOL();
                ds = Utils.DeSerialize(commonModel.GetCarddet_entitywise(SearchStr, entityCode, entitytype));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
    }
}
