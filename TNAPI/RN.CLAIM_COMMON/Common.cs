using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Serialization;

namespace RN.CLAIM_COMMON
{
    public class Common
    {
        public string GetRequest(string url)
        {
            string Result = string.Empty;
            HttpWebResponse response = null;
            HttpWebRequest request;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                request = (HttpWebRequest)WebRequest.Create(url);
                //request.CookieContainer = cookieContainer;
                //request.UserAgent = "Mozilla/5.0+(Windows+NT+10.0;+Win64;+x64)+AppleWebKit/537.36+(KHTML,+like+Gecko)+Chrome/70.0.3538.102+Safari/537.36";
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:76.0) Gecko/20100101 Firefox/76.0";
                var task = Task.Run(() =>
                {
                    response = (HttpWebResponse)request.GetResponse();
                    Stream dataStream = response.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    Result = reader.ReadToEnd();
                });
                if (!task.Wait(TimeSpan.FromSeconds(60)))
                {
                    throw new Exception("Timeout");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (response != null)
                    response.Close();
            }
            return Result;
        }
        public string GetRequest(
      string url,
      Dictionary<string, string> queryParams = null,
      Dictionary<string, string> headers = null)
        {
            string result = string.Empty;
            HttpWebResponse response = (HttpWebResponse)null;
            HttpWebRequest request = (HttpWebRequest)null;
            try
            {
                if (queryParams != null && queryParams.Count > 0)
                {
                    string str = string.Join("&", queryParams.Select<KeyValuePair<string, string>, string>((System.Func<KeyValuePair<string, string>, string>)(kv => Uri.EscapeDataString(kv.Key) + "=" + Uri.EscapeDataString(kv.Value))));
                    url = url + "?" + str;
                }
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)((_param1, _param2, _param3, _param4) => true);
                request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:76.0) Gecko/20100101 Firefox/76.0";
                request.Timeout = 90000;
                if (headers != null)
                {
                    foreach (KeyValuePair<string, string> header in headers)
                        request.Headers[header.Key] = header.Value;
                }
                if (!Task.Run((Action)(() =>
                {
                    response = (HttpWebResponse)request.GetResponse();
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        using (StreamReader streamReader = new StreamReader(responseStream))
                            result = streamReader.ReadToEnd();
                    }
                })).Wait(TimeSpan.FromSeconds(90.0)))
                    throw new Exception("Timeout");
            }
            catch (Exception ex)
            {
                throw new Exception("Error while sending GET request: " + ex.Message, ex);
            }
            finally
            {
                response?.Close();
            }
            return result;
        }

        public string PostRequest(string url, StringBuilder postData)
        {
            string result = string.Empty;
            WebResponse response;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                //request.CookieContainer = cookieContainer;
                request.UserAgent = "Mozilla/5.0+(Windows+NT+10.0;+Win64;+x64)+AppleWebKit/537.36+(KHTML,+like+Gecko)+Chrome/70.0.3538.102+Safari/537.36";
                request.Method = "POST";
                byte[] byteArray = Encoding.UTF8.GetBytes(postData.ToString());
                request.ContentType = "application/x-www-form-urlencoded";
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                var task = Task.Run(() =>
                {
                    response = request.GetResponse();
                    using (dataStream = response.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(dataStream);
                        result = reader.ReadToEnd();
                    }
                    response.Close();
                });
                if (!task.Wait(TimeSpan.FromSeconds(90)))
                {
                    throw new Exception("Timeout");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return result;
        }
        public string PostRequest_test(string url, string postData)
        {
            string result = string.Empty;
            WebResponse response;

            // Disable SSL certificate validation (for self-signed or untrusted certificates)
            ServicePointManager.ServerCertificateValidationCallback = (sender, cert, chain, sslPolicyErrors) => true;

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json"; // Changed to JSON
                request.UserAgent = "Mozilla/5.0+(Windows+NT+10.0;+Win64;+x64)+AppleWebKit/537.36+(KHTML,+like+Gecko)+Chrome/70.0.3538.102+Safari/537.36";

                byte[] byteArray = Encoding.UTF8.GetBytes(postData);
                request.ContentLength = byteArray.Length;

                using (Stream dataStream = request.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                }

                request.Timeout = 90000;

                // Get the response and read it
                using (WebResponse webResponse = request.GetResponse())
                using (Stream dataStream = webResponse.GetResponseStream())
                using (StreamReader reader = new StreamReader(dataStream))
                {
                    result = reader.ReadToEnd();
                }
            }
            catch (TimeoutException ex)
            {
                // Handle timeout exception
                throw new Exception("Request timed out.", ex);
            }
            catch (WebException ex)
            {
                // Handle WebException (e.g., network issues, SSL/TLS issues, etc.)
                string errorResponse = string.Empty;

                if (ex.Response != null)
                {
                    using (var errorStream = ex.Response.GetResponseStream())
                    using (var reader = new StreamReader(errorStream))
                    {
                        errorResponse = reader.ReadToEnd();
                    }
                }

                throw new Exception("An error occurred during the web request: " + ex.Message + " " + errorResponse, ex);
            }
            catch (Exception ex)
            {
                // Handle any other general exceptions
                throw new Exception("An unexpected error occurred.", ex);
            }

            return result;
        }
        public string PostRequest_Json(string url, string postData)
        {
            string result = string.Empty;
            WebResponse response;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                //request.CookieContainer = cookieContainer;
                request.UserAgent = "Mozilla/5.0+(Windows+NT+10.0;+Win64;+x64)+AppleWebKit/537.36+(KHTML,+like+Gecko)+Chrome/70.0.3538.102+Safari/537.36";
                request.Method = "POST";
                byte[] byteArray = Encoding.UTF8.GetBytes(postData.ToString());
                request.ContentType = "application/json";
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                var task = Task.Run(() =>
                {
                    response = request.GetResponse();
                    using (dataStream = response.GetResponseStream())
                    {
                        StreamReader reader = new StreamReader(dataStream);
                        result = reader.ReadToEnd();
                    }
                    response.Close();
                });
                if (!task.Wait(TimeSpan.FromSeconds(90)))
                {
                    throw new Exception("Timeout");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {

            }
            return result;
        }

        public string ConvertListToXml(List<InputData> objinput)
        {
            // Create an XmlSerializer for List<InputData>
            var serializer = new XmlSerializer(typeof(List<InputData>));

            // Create a StringWriter to hold the serialized XML string
            using (var stringWriter = new StringWriter())
            {
                // Serialize the List<InputData> to XML and write it to the StringWriter
                serializer.Serialize(stringWriter, objinput);

                // Return the resulting XML string
                return stringWriter.ToString();
            }
        }
        public string ConvertListToXmlOfAttchments(List<BIS_MemberAttachmentDetails> objinput)
        {
            string str;
            // Create an XmlSerializer for List<InputData>
            if (objinput.Count != 0)
            {
                var serializer = new XmlSerializer(typeof(List<BIS_MemberAttachmentDetails>));

                // Create a StringWriter to hold the serialized XML string
                using (var stringWriter = new StringWriter())
                {
                    // Serialize the List<InputData> to XML and write it to the StringWriter
                    serializer.Serialize(stringWriter, objinput);

                    // Return the resulting XML string
                    str = stringWriter.ToString();
                    return str;

                }
            }
            else
                return str = null;
        }
        public DataTable ConvertJsonToDataTable(string json)
        {
            JArray jarray = JArray.Parse(json);
            DataTable dataTable = new DataTable();
            try
            {
                if (jarray.Count > 0)
                {
                    foreach (JProperty property in jarray[0].ToObject<JObject>().Properties())
                        dataTable.Columns.Add(property.Name);
                    foreach (JToken jtoken in jarray)
                    {
                        DataRow row = dataTable.NewRow();
                        foreach (JProperty property in jtoken.ToObject<JObject>().Properties())
                            row[property.Name] = (object)property.Value;
                        dataTable.Rows.Add(row);
                    }
                }
            }
            catch
            {
                if (jarray.Count > 0)
                {
                    dataTable.Columns.Add("Value");

                    foreach (JToken jToken in jarray)
                    {
                        DataRow row = dataTable.NewRow();
                        row["Value"] = jToken.ToString();
                        dataTable.Rows.Add(row);
                    }
                }
            }
            return dataTable;
        }
        //public DataTable ConvertJsonToDataTable(string json)
        //{
        //    // Parse JSON
        //    JObject jsonObject = JObject.Parse(json);
        //    JArray outputArray = (JArray)jsonObject["Message"];

        //    // Create DataTable
        //    DataTable dt = new DataTable();
        //    dt.Columns.Add("Message", typeof(string));

        //    // Add rows from JSON array
        //    foreach (var item in outputArray)
        //    {
        //        dt.Rows.Add(item.ToString());
        //    }
        //    return dt;
        //    // Display DataTable
        //    //foreach (DataRow row in dt.Rows)
        //    //{
        //    //    Console.WriteLine(row["Output"]);
        //    //}
        //}
        public DataSet ConvertJsonToDataSet(string json)
        {
            DataSet dataSet = new DataSet();
            // Parse the JSON string into a JObject
            JObject jsonObject = JObject.Parse(json);

            // Iterate over each property in the JObject (which represents the JSON object)
            foreach (var property in jsonObject.Properties())
            {
                DataTable dataTable = new DataTable(property.Name);

                // Get the value of the property (which is typically an array or object)
                JArray jsonArray = (JArray)property.Value;

                // If it's an array, process it into a DataTable
                if (jsonArray != null)
                {
                    foreach (var item in jsonArray)
                    {
                        // If the item is an object, create columns dynamically
                        if (item is JObject)
                        {
                            JObject obj = (JObject)item; // Explicit cast
                            foreach (var column in obj.Properties())
                            {
                                // Create columns if they don't already exist
                                if (!dataTable.Columns.Contains(column.Name))
                                {
                                    dataTable.Columns.Add(column.Name);
                                }
                            }

                            // Add a new row for each JObject
                            DataRow dataRow = dataTable.NewRow();
                            foreach (var column in obj.Properties())
                            {
                                dataRow[column.Name] = column.Value.ToString();
                            }
                            dataTable.Rows.Add(dataRow);
                        }
                        else
                        {
                            // Handle non-object items as simple rows
                            dataTable.Rows.Add(item.ToString());
                        }
                    }
                }

                // Add the table to the DataSet
                dataSet.Tables.Add(dataTable);
            }

            return dataSet;
        }
        public string ConvertListToXmlOfMemberStatus(List<BISMembersStatus> objinput)
        {
            string str;
            // Create an XmlSerializer for List<InputData>
            if (objinput.Count != 0)
            {
                var serializer = new XmlSerializer(typeof(List<BISMembersStatus>));

                // Create a StringWriter to hold the serialized XML string
                using (var stringWriter = new StringWriter())
                {
                    // Serialize the List<InputData> to XML and write it to the StringWriter
                    serializer.Serialize(stringWriter, objinput);

                    // Return the resulting XML string
                    str = stringWriter.ToString();
                    return str;

                }
            }
            else
                return str = null;
        }
    }
    public static class myExtendions
    {
        public static void AppendUrlEncoded(this StringBuilder sb, string name, string value)
        {
            if (sb.Length != 0)
                sb.Append("&");
            sb.Append(HttpUtility.UrlEncode(name));
            sb.Append("=");
            sb.Append(HttpUtility.UrlEncode(value));
        }
    }
    public class TwoFieldData
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public string Text { get; set; }
    }
    public class ThreeFieldData
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public string Text { get; set; }
        public string Scale { get; set; }
    }
    public class FourFieldData
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public string Text { get; set; }
        public string ScaleFrom { get; set; }
        public string ScaleTo { get; set; }
    }

    public class InputData
    {
        public string Category { get;set;}
    }

    public class CommonRespose<T>
    {
        public T Data { get; set; }//generic data type used inorder to accept any kind of the data
        public CommonRespose(T data)
        {
            Data = data;
        }

        public static CommonRespose<T> Respose(T data)
        {
            return new CommonRespose<T>(data);
        }

    }
    public class StatesDetails
    {
        public int StateCode { get; set; }
        public string StateNameEnglish { get; set; }
        public string StateNameLocal { get; set; }
        public string ShortName { get; set; }
        public string Census2011Code { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime LastUpdated { get; set; }
        public int MajorVersion { get; set; }
        public int MinorVersion { get; set; }
        public string StateOrUt { get; set; }
        public string TransactionId { get; set; }
        public int OperationCode { get; set; }
        public string TransactionDescription { get; set; }
        public bool IsActive { get; set; }
    }
    public class DistrictDetails
    {
        public int DistrictCode { get; set; }
        public string DistrictNameEnglish { get; set; }
        public string DistrictNameLocal { get; set; }
        public string DistrictNameshort { get; set; }
        public int StateCode { get; set; }
        public string Census2011Code { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime LastUpdated { get; set; }
        public int MajorVersion { get; set; }
        public int MinorVersion { get; set; }
        public string TransactionId { get; set; }
        public int OperationCode { get; set; }
        public string TransactionDescription { get; set; }
        public bool IsActive { get; set; }
    }
    public class VillageDetails
    {
        public int VillageCode { get; set; }
        public string VillageNameEnglish { get; set; }
        public string VillageNameLocal { get; set; }
        public int SubDistrictCode { get; set; }
        public int StateCode { get; set; }
        public string Census2011Code { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime LastUpdated { get; set; }
        public int MajorVersion { get; set; }
        public int MinorVersion { get; set; }
        public int TransactionId { get; set; }
        public int OperationCode { get; set; }
        public string TransactionDescription { get; set; }
        public bool IsActive { get; set; }
        public string VillageStatus { get; set; }
        public string IsPesa { get; set; }
    }
    public class BlockDetails
    {
        public int BlockCode { get; set; }
        public string BlockNameEnglish { get; set; }
        public string BlockNameLocal { get; set; }
        public List<District> Districts { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime LastUpdated { get; set; }
        public int MajorVersion { get; set; }
        public int MinorVersion { get; set; }
        public int TransactionId { get; set; }
        public int OperationCode { get; set; }
        public string TransactionDescription { get; set; }
        public bool IsActive { get; set; }
        public List<VillageCodes> VillageCoverage { get; set; }
    }
    public class District
    {
        public int DistrictCode { get; set; } 
    }
    public class VillageCodes
    {
        public int VillageCode { get; set; }
    }
}
