
#region Namespaces

using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using System.Web.Services.Protocols;
using System.Reflection;
using System.ComponentModel;
using Microsoft.Practices.EnterpriseLibrary.Security.Cryptography;
using Microsoft.Practices.EnterpriseLibrary.ExceptionHandling;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Newtonsoft.Json;

#endregion Namespaces

namespace RN.CLAIM_COMMON
{
    public class Utils
    {
        #region Private Variables
        private const string _CDATAREGEX = @"\<\!\[CDATA\[(?<text>[^\]]*)\]\]\>";
        private static string _COLNAME = string.Empty;
        #endregion
        public static void PerformanceLog(string Message, string UserId, bool WriteLog)
        {
            if (WriteLog)
            {
                ErrorLogger.CreateLogFile(DateTime.Now.ToString("hh.mm.ss:ffffff") + " | " + Message, ConfigurationManager.AppSettings.Get("Performance_LogPath") + "/" + UserId + "-PerformanceLog.txt", true);
            }
        }

        # region PublicMethods
        /// <summary>
        /// This method will de-serialize an XML string transmission from the web service into
        /// a dataset and return it.
        /// </summary>
        /// <param name="xmlString">The string to be converted into a DataSet.</param>
        /// <returns>A DataSet containing data parsed from the XML string.</returns>
        public static DataTable DeSerialize(string xmlString)
        {
           
            
            try
            {
                DataTable dtt = (DataTable)JsonConvert.DeserializeObject(xmlString);
                
                return dtt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                

            }
        }

        /// <summary>
        /// Serializes the current instance data to an Xml string.
        /// </summary>
        /// <returns>A string containing the Xml representation of the object.</returns>
        public static string Serialize(DataTable dt)
        {
            //StringWriter writer = null;
            string json = string.Empty;
            try
            {
                if (dt != null)
                {
                    json = JsonConvert.SerializeObject(dt);
                }
                return json;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                
            }
        }

        /// <summary>
        /// Serializes the current instance data to an Xml string.
        /// </summary>
        /// <returns>A string containing the Xml representation of the object.</returns>
        public static string GetXMLFromDataSet(DataSet dataSet)
        {
            StringWriter writer = null;
            try
            {
                writer = new StringWriter();
                dataSet.WriteXml(writer);
                writer.Close();
                return writer.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Dispose();
                    writer = null;
                }
            }
        }

        /// <summary>
        /// Serializes the current instance data to an Xml string.
        /// </summary>
        /// <returns>A string containing the Xml representation of the object.</returns>
        public static string GetXMLFromDataTable(DataTable dataTable)
        {
            StringWriter writer = null;
            try
            {
                writer = new StringWriter();
                dataTable.WriteXml(writer);
                return writer.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Dispose();
                    writer = null;
                }
            }
        }

        public static string GetXMLFromDataSet_new(DataSet dataset)
        {
            StringWriter writer = null;
            try
            {
                writer = new StringWriter();
                XmlSerializer ser = new XmlSerializer(dataset.GetType());
                ser.Serialize(writer, dataset);
                return writer.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (writer != null)
                {
                    writer.Dispose();
                    writer = null;
                }
            }
        }

        /// <summary>
        /// Exception handling method
        /// </summary>
        /// <param name="ex"></param>
        /// <returns>SoapException</returns>
        //public static SoapException SoapEx(Exception ex)
        //{
        //   // SoapException soapException = SoapExceptionHelper.GetSoapException(ex);
        //   // RN_Logger.LogMessage(SoapExceptionHelper.Unwrap(soapException));

        //    //return soapException;
        //}



        /// <summary>
        /// General Exception
        /// </summary>
        /// <param name="sex"></param>
        /// <returns>Exception</returns>
        //public static Exception GeneralException(SoapException sex)
        //{
        //    string expt = SoapExceptionHelper.Unwrap(sex);
        //    throw new Exception(expt);
        //}

        /// <summary>
        /// Forms the message by replacing the place holders with actual values
        /// </summary>
        /// <param name="message"></param>
        /// <param name="actualFields"></param>
        /// <returns></returns>
        //public static string FormatMessage(string message, string actualFields)
        //{
        //    if (message == null || actualFields == null)
        //        return "";
        //    // actualFields = actualFields.Replace(":", "");
        //    actualFields = actualFields.Trim();
        //    string field = Constants.FieldReplacePattern;
        //    string[] arrFields = actualFields.Split(new char[] { Constants.FieldSeperator });
        //    string str = "";

        //    for (int intCount = 0; intCount <= arrFields.Length - 1; intCount++)
        //    {
        //        int idx = message.IndexOf(field);

        //        if (idx > -1)
        //        {
        //            message = message.Remove(idx, field.Length);

        //            str = arrFields[intCount];
        //            message = message.Insert(idx, str);
        //        }
        //    }

        //    return message;
        //}

        /// <summary>
        /// Forms the message by replacing the place holders with actual values
        /// </summary>
        /// <param name="message"></param>
        /// <param name="actualFields"></param>
        /// <returns></returns>
        //public static string FormatMessage(string message, string field1, string field2)
        //{
        //    if (message == null || field1 == null || field2 == null)
        //        return "";

        //    string field = Constants.FieldReplacePattern;

        //    int idx = message.IndexOf(field);
        //    if (idx > -1)
        //    {
        //        message = message.Remove(idx, field.Length);
        //        message = message.Insert(idx, field1);
        //    }

        //    field = Constants.FieldReplacePattern2;

        //    idx = message.IndexOf(field);
        //    if (idx > -1)
        //    {
        //        message = message.Remove(idx, field.Length);
        //        message = message.Insert(idx, field2);
        //    }

        //    return message;
        //}

        //public static string FormatMessage(string message, string field1, string field2, string field3)
        //{
        //    if (message == null || field1 == null || field2 == null)
        //        return "";

        //    string field = Constants.FieldReplacePattern;

        //    int idx = message.IndexOf(field);
        //    if (idx > -1)
        //    {
        //        message = message.Remove(idx, field.Length);
        //        message = message.Insert(idx, field1);
        //    }

        //    field = Constants.FieldReplacePattern2;

        //    idx = message.IndexOf(field);
        //    if (idx > -1)
        //    {
        //        message = message.Remove(idx, field.Length);
        //        message = message.Insert(idx, field2);
        //    }

        //    field = Constants.FieldReplacePattern3;

        //    idx = message.IndexOf(field);
        //    if (idx > -1)
        //    {
        //        message = message.Remove(idx, field.Length);
        //        message = message.Insert(idx, field3);
        //    }

        //    return message;
        //}
        /// <summary>
        /// Returns an Object with the specified Type and whose value is equivalent to the specified object.
        /// </summary>
        /// <param name="value">An Object that implements the IConvertible interface.</param>
        /// <param name="conversionType">The Type to which value is to be converted.</param>
        /// <returns>An object whose Type is conversionType (or conversionType's underlying type if conversionType
        /// is Nullable&lt;&gt;) and whose value is equivalent to value. -or- a null reference, if value is a null
        /// reference and conversionType is not a value type.</returns>
        /// <remarks>
        /// This method exists as a workaround to System.Convert.ChangeType(Object, Type) which does not handle
        /// nullables as of version 2.0 (2.0.50727.42) of the .NET Framework. The idea is that this method will
        /// be deleted once Convert.ChangeType is updated in a future version of the .NET Framework to handle
        /// nullable types, so we want this to behave as closely to Convert.ChangeType as possible.
        /// This method was written by Peter Johnson at:
        /// http://aspalliance.com/author.aspx?uId=1026.
        /// </remarks>
        public static object ChangeType(object value, Type conversionType)
        {
            // Note: This if block was taken from Convert.ChangeType as is, and is needed here since we're
            // checking properties on conversionType below.
            if (conversionType == null)
            {
                throw new ArgumentNullException("conversionType");
            } // end if

            // If it's not a nullable type, just pass through the parameters to Convert.ChangeType

            if (conversionType.IsGenericType &&
              conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
            {
                // It's a nullable type, so instead of calling Convert.ChangeType directly which would throw a
                // InvalidCastException (per http://weblogs.asp.net/pjohnson/archive/2006/02/07/437631.aspx),
                // determine what the underlying type is
                // If it's null, it won't convert to the underlying type, but that's fine since nulls don't really
                // have a type--so just return null
                // Note: We only do this check if we're converting to a nullable type, since doing it outside
                // would diverge from Convert.ChangeType's behavior, which throws an InvalidCastException if
                // value is null and conversionType is a value type.
                if (value == null)
                {
                    return null;
                } // end if

                // It's a nullable type, and not null, so that means it can be converted to its underlying type,
                // so overwrite the passed-in conversion type with this underlying type
                NullableConverter nullableConverter = new NullableConverter(conversionType);
                conversionType = nullableConverter.UnderlyingType;
            } // end if

            // Now that we've guaranteed conversionType is something Convert.ChangeType can handle (i.e. not a
            // nullable type), pass the call on to Convert.ChangeType
            return Convert.ChangeType(value, conversionType);
        }


        /// <summary>
        /// Get string from right side
        /// </summary>
        /// <param name="param"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string Right(string myString, int length)
        {
            string result = string.Empty;
            //start at the index based on the lenght of the sting minus
            //the specified lenght and assign it a variable

            if (myString.Length < length)
            {
                result = myString;
            }
            else
            {
                result = myString.Substring(myString.Length - length, length);
            }

            //return the result of the operation
            return result;
        }

        /// <summary>
        /// This gives the encrypted data.
        /// </summary>
        public static void GetEncryptedData()
        {
            string encryptedContentsBase64 = Cryptographer.EncryptSymmetric("symmProvider", "user1");

        }

        /// <summary>
        /// GetDatabaseName
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns>string</returns>
        public static string GetDatabaseName(string connectionString)
        {
            //database name that needs to be returned
            string databaseName = null;

            // Create a new SqlConnectionStringBuilder and
            // initialize it with a few name/value pairs.
            System.Data.SqlClient.SqlConnectionStringBuilder builder =
                new System.Data.SqlClient.SqlConnectionStringBuilder(connectionString);

            // Now that the connection string has been parsed,
            // Need to get only the initial catalog.
            if (builder.InitialCatalog != null)
            {
                databaseName = builder.InitialCatalog;
            }
            else
            {
                databaseName = builder["database"].ToString();
            }

            //returning the database name.
            return databaseName;
        }

        /// <summary>
        /// Get Server Name
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns>string</returns>
        public static string GetServerName(string connectionString)
        {
            //database name that needs to be returned
            string serverName = null;

            // Create a new SqlConnectionStringBuilder and
            // initialize it with a few name/value pairs.
            System.Data.SqlClient.SqlConnectionStringBuilder builder =
                new System.Data.SqlClient.SqlConnectionStringBuilder(connectionString);

            // Now that the connection string has been parsed,
            // Need to get only the initial catalog.
            if (builder.InitialCatalog != null && builder.DataSource != null)
            {
                serverName = builder.DataSource;
            }

            //returning the database name.
            return serverName;
        }

        /// <summary>
        /// Get User Name
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns>string</returns>
        public static string GetUserName(string connectionString)
        {
            //database name that needs to be returned
            string userName = null;

            // Create a new SqlConnectionStringBuilder and
            // initialize it with a few name/value pairs.
            System.Data.SqlClient.SqlConnectionStringBuilder builder =
                new System.Data.SqlClient.SqlConnectionStringBuilder(connectionString);

            // Now that the connection string has been parsed,
            // Need to get only the initial catalog.
            if (builder.InitialCatalog != null && builder.UserID != null)
            {
                userName = builder.UserID;
            }

            //returning the database name.
            return userName;
        }

        /// <summary>
        /// Get Password
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns>string</returns>
        public static string GetPassword(string connectionString)
        {
            //database name that needs to be returned
            string password = null;

            // Create a new SqlConnectionStringBuilder and
            // initialize it with a few name/value pairs.
            System.Data.SqlClient.SqlConnectionStringBuilder builder =
                new System.Data.SqlClient.SqlConnectionStringBuilder(connectionString);

            // Now that the connection string has been parsed,
            // Need to get only the initial catalog.
            if (builder.InitialCatalog != null && builder.Password != null)
            {
                password = builder.Password;
            }

            //returning the database name.
            return password;
        }

        /// <summary>
        /// Clean up enteres text for searching purpose
        /// </summary>
        /// <param name="enteredText"></param>
        //public static string CleanUp(string enteredText)
        //{
        //    string searchValue = string.Empty;
        //    string duplicate = string.Empty;
        //    string enteredTextEndPercentRemoved = string.Empty;

        //    enteredTextEndPercentRemoved = enteredText.Trim();

        //    //Starting only * is allowed remove % from the beginning of the string            
        //    while (enteredTextEndPercentRemoved.StartsWith("%"))
        //    {
        //        enteredTextEndPercentRemoved = enteredTextEndPercentRemoved.Substring(1);
        //    }

        //    //Endings only ~ is allowed remove % from the end of the string            
        //    while (enteredTextEndPercentRemoved.EndsWith("%"))
        //    {
        //        enteredTextEndPercentRemoved = enteredTextEndPercentRemoved.Substring(0, (enteredTextEndPercentRemoved.Length - 1));
        //    }

        //    string removedText = RemoveSpecialChars(enteredTextEndPercentRemoved);
        //    removedText = removedText.Replace("--", "").Replace("'", "''");

        //    if (removedText != string.Empty)
        //    {
        //        //duplicate = RemoveDuplicate(removedText, false);
        //        searchValue = ReplaceString(removedText);

        //        if (searchValue.Trim().Length >= 1)
        //        {
        //            return searchValue;
        //        }
        //        else
        //        {
        //            //throw new CIBSInvalidParameterException("Invalid Search Criteria.");
        //        }
        //    }
        //    else
        //    {
        //        //throw new CIBSInvalidParameterException("Invalid Search Criteria.");
        //    }
        //}

        /// <summary>
        /// Makes the input string compatible for including in SQL statements
        /// </summary>
        /// <param name="inputText"></param>
        /// <returns></returns>
        public static string MakeSqlCompatible(string inputText)
        {
            string retVal = string.Empty;
            retVal = inputText.Trim().Replace("'", "''").Replace("*", "%");
            //Add more corrections if required
            return retVal;
        }

        public static string ReplaceSpecialCharacters(string inputText)
        {
            if (!String.IsNullOrEmpty(inputText))
            {
                inputText = inputText.Replace("<", "LST");
                inputText = inputText.Replace(">", "GRT");
                inputText = inputText.Replace("\"", "DBLCOD");
                inputText = inputText.Replace("'", "SNGLCOD");
                inputText = inputText.Replace("&", "AND");
                inputText = inputText.Replace("|", "PIPE");
                return inputText;
            }
            else
                return inputText;
        }

        /// <summary>
        /// Convets Enum To DataTable
        /// </summary>
        /// <param name="inputText"></param>
        /// <returns></returns>
        //public static DataTable EnumToDataTable(Enum e)
        //{
        //    Type type = e.GetType();
        //    DataTable dt = new DataTable();
        //    dt.Columns.Add(TableConstants.COLUMN_VALUE_ID, typeof(Int32));
        //    dt.Columns.Add(TableConstants.COLUMN_VALUE_DESC, typeof(String));

        //    foreach (Int32 value in Enum.GetValues(type))
        //    {
        //        Type enumType = e.GetType();
        //        FieldInfo field = enumType.GetField(Enum.GetName(enumType, value));
        //        object[] attributes = field.GetCustomAttributes(typeof(DescriptionAttribute), false);
        //        string desc = attributes.Length == 0
        //            ? value.ToString()
        //            : ((DescriptionAttribute)attributes[0]).Description;
        //        dt.Rows.Add(new object[] { value, desc });
        //    }

        //    return dt;
        //}

        public static string EnumDescription(Enum value)
        {

            FieldInfo fi = value.GetType().GetField(value.ToString());
            DescriptionAttribute[] attributes =
                (DescriptionAttribute[])fi.GetCustomAttributes(
                typeof(DescriptionAttribute),
                false);

            if (attributes != null &&
                attributes.Length > 0)
                return attributes[0].Description;
            else
                return value.ToString();

        }

        //Returns Escaped String for passed string
        public static string EncodeString(string s)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '*' || c == '%' || c == '[' || c == ']')
                    sb.Append("[").Append(c).Append("]");
                else if (c == '\'')
                    sb.Append("''");
                else
                    sb.Append(c);
            }

            return sb.ToString();
        }

        public static string EmptyIfNull(object value)
        {
            return Convert.ToString(value);
        }

        private static string DataRowToString(DataRow dr)
        {
            return dr[_COLNAME].ToString();
        }
        /// <summary>
        /// This method is to get Array Values from Datatable
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="cols"></param>
        /// <returns>Returns Dictionary,key as Column Name and Values as array of string.</returns>
        public static Dictionary<string, string[]> DataTableToArray(DataTable dt, string[] cols)
        {
            Dictionary<string, string[]> dict = new Dictionary<string, string[]>(); ;
            if (dt != null && dt.Rows.Count > 0)
            {

                DataRow[] dr = dt.Select();
                string[] strArr = null;
                foreach (string col in cols)
                {
                    _COLNAME = col;
                    strArr = Array.ConvertAll(dr, new Converter<DataRow, string>(DataRowToString));
                    dict.Add(col.ToUpper(), strArr);

                }
            }
            return dict;
        }

        public static string[] GetArrayonKey(Dictionary<string, string[]> dict, string key)
        {
            string[] nullArray = new string[1] { null };
            string[] Array;
            if (dict.TryGetValue(key.ToUpper(), out Array))
            {
                return Array;
            }
            else
            {
                return nullArray;
            }
        }

        /// <summary>
        /// This method reads XML File as Text File and returns
        /// a dataset(Handled for Special Characters also).
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns>Dataset</returns>
        ///   Exceptions:  
        ///    Invalid XML File.
        //public static DataSet GetDatasetFromXMLFile(string fileName)
        //{
        //    string strlineTemp = string.Empty;
        //    string oldValue1 = "&", oldValue2 = "<", oldValue3 = "]]";
        //    string newValue1 = "&amp;", newValue2 = "&lt;", newValue3 = "&#93;&#93;";

        //    String[] allLines = File.ReadAllLines(fileName);
        //    StringBuilder builder = new StringBuilder();
        //    foreach (string strline in allLines)
        //    {

        //        strlineTemp = strline.Trim();
        //        //If CDATA then no need to check special characters
        //        Regex regex = new Regex(_CDATAREGEX, RegexOptions.None);
        //        if (!regex.IsMatch(strlineTemp))
        //        {
        //            //First Replace all Old Values
        //            strlineTemp = strlineTemp.Replace(oldValue1, newValue1);
        //            strlineTemp = strlineTemp.Replace(oldValue2, newValue2);
        //            //Replace First and Last Encoded "&lt;" back to "<"
        //            int firstIndex = strlineTemp.IndexOf(newValue2);
        //            if (firstIndex >= 0)
        //                strlineTemp = strlineTemp.Remove(firstIndex, newValue2.Length).Insert(firstIndex, oldValue2);
        //            int lastIndex = strlineTemp.LastIndexOf(newValue2);
        //            if (lastIndex >= 0)
        //                strlineTemp = strlineTemp.Remove(lastIndex, newValue2.Length).Insert(lastIndex, oldValue2);

        //            //Check ']]>' if Not CDATA
        //            if (strlineTemp.Contains("]]>"))
        //                strlineTemp = strlineTemp.Replace(oldValue3, newValue3);
        //        }

        //        builder.Append(strlineTemp);
        //    }
        //    return DeSerialize(builder.ToString());
        //}

        //public static List<ListItem> GetPayerTypeList()
        //{

        //    ListItem obj = new ListItem();
        //    List<ListItem> objlist = new List<ListItem>();

        //    obj.Text = "Select Payer Type";
        //    obj.Value = "0";
        //    objlist.Add(obj);

        //    ListItem liOnlinePayer = new ListItem();
        //    liOnlinePayer.Text = Convert.ToString(Utils.EnumDescription(Enumerations.PayerType.OnlinePayer));
        //    liOnlinePayer.Value = Convert.ToString((int)Enumerations.PayerType.OnlinePayer);
        //    objlist.Add(liOnlinePayer);

        //    ListItem liOffLinePayer = new ListItem();
        //    liOffLinePayer.Text = Convert.ToString(Utils.EnumDescription(Enumerations.PayerType.OfflinePayer));
        //    liOffLinePayer.Value = Convert.ToString((int)Enumerations.PayerType.OfflinePayer);
        //    objlist.Add(liOffLinePayer);

        //    ListItem liOnlineWithQuiclaims = new ListItem();
        //    liOnlineWithQuiclaims.Text = Convert.ToString(Utils.EnumDescription(Enumerations.PayerType.OnlineWithQuiclaims));
        //    liOnlineWithQuiclaims.Value = Convert.ToString((int)Enumerations.PayerType.OnlineWithQuiclaims);
        //    objlist.Add(liOnlineWithQuiclaims);

        //    return objlist;
        //}

        public static DataTable CreateDataTable<T>(IEnumerable<T> list)
        {
            Type type = typeof(T);
            var properties = type.GetProperties();

            DataTable dataTable = new DataTable();
            foreach (PropertyInfo info in properties)
            {
                dataTable.Columns.Add(new DataColumn(info.Name, info.PropertyType));
            }

            foreach (T entity in list)
            {
                object[] values = new object[properties.Length];
                for (int i = 0; i < properties.Length; i++)
                {
                    values[i] = properties[i].GetValue(entity);
                }

                dataTable.Rows.Add(values);
            }

            return dataTable;
        }

        public static string SerializeObject(object obj, Type t)
        {
            XmlSerializer xmlSerail = null;
            string xml = string.Empty;
            try
            {
                xmlSerail = new XmlSerializer(t);

                var sw = new StringWriter();
                xmlSerail.Serialize(sw, obj);

                xml = sw.ToString();
            }
            catch (Exception)
            {

                //handle Exception
            }

            return xml;
        }

        #endregion PublicMethods

        #region Private Methods

        private static bool AlphabetNumeric(string value)
        {
            Regex regex = new Regex("[A-Za-z0-9]");

            if (regex.IsMatch(value))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private static string RemoveSpecialChars(string enteredText)
        {
            char[] checkValue = enteredText.ToCharArray();
            int length = enteredText.Length;
            char[] newString = new char[length];
            string newValue = string.Empty;


            for (int i = 0; i < length; i++)
            {
                if (AlphabetNumeric(checkValue[i].ToString()))
                {
                    //newString[i] = checkValue[i];
                    newValue = newValue + checkValue[i].ToString();
                }
                else if (checkValue[i] == '*' || checkValue[i] == '%' || checkValue[i] == '\'' ||
                    checkValue[i] == ' ' || checkValue[i] == '&' || checkValue[i] == '#' ||
                    checkValue[i] == '~' || checkValue[i] == '.' || checkValue[i] == '-' ||
                    checkValue[i] == '(' || checkValue[i] == ')')
                {
                    //newString[i] = checkValue[i];
                    newValue = newValue + checkValue[i].ToString();
                }
                else if (checkValue[i] == '#' && i == length - 1)
                {
                    newValue = newValue + checkValue[i].ToString();
                }
                else
                {
                    newString[i] = ' ';
                }
            }
            return newValue.Trim();
        }

        private static string RemoveDuplicate(string enteredText, bool changed)
        {
            char[] checkValue = enteredText.ToCharArray();
            int length = enteredText.Length;
            char[] newString = new char[length];
            string newValue = string.Empty;
            int flag1 = 0;
            int flag2 = 0;
            int flag3 = 0;
            int flag4 = 0;

            for (int i = 0; i < length; i++)
            {

                switch (checkValue[i])
                {
                    case '*':
                        if (flag1 == 0)
                        {
                            newValue = newValue + checkValue[i];
                            flag1 = 1;
                        }
                        break;

                    case '#':
                        if (flag2 == 0)
                        {
                            newValue = newValue + checkValue[i];
                            flag2 = 1;
                        }
                        break;

                    case '\'':
                        if (flag3 == 0)
                        {
                            newValue = newValue + checkValue[i];
                            flag3 = 1;
                        }
                        break;

                    case '%':
                        if (changed)
                        {
                            if (flag4 == 0)
                            {
                                newValue = newValue + checkValue[i];
                                flag4 = 1;
                            }
                        }
                        break;

                    default:
                        newValue = newValue + checkValue[i];
                        break;
                }
            }
            return newValue.Trim();
        }

        private static string ReplaceString(string enteredText)
        {
            //char[] value;
            int hashIndex = enteredText.IndexOf('#');
            int starIndex = enteredText.IndexOf('*');
            int length = enteredText.Length;

            if (enteredText != string.Empty)
            {
                //Commented due to issues with searching wih actual values containing #'s
                //if (hashIndex > 0)
                //{
                //    enteredText = enteredText.Replace('#', ' ');
                //}

                // If the first character is *, add a percentage symbol at the beginning
                if (starIndex == 0)
                {
                    enteredText = enteredText.Remove(0, 1);
                    enteredText = "%" + enteredText;
                }

                // If the last character is ~, remove it, else add a percentage symbol at the end
                if (enteredText.EndsWith("~"))
                {
                    enteredText = enteredText.Remove(enteredText.Length - 1, 1);
                }
                else
                {
                    enteredText = enteredText + "%";
                }

                //if (hashIndex == -1)
                //{
                //    enteredText = enteredText + '%';
                //}

                //value = enteredText.ToCharArray();

                //if (value[0] == '%' && value[1] == '%')
                //{
                //    enteredText = RemoveDuplicate(enteredText, true);
                //}
            }
            return enteredText;
        }



        #endregion Private Methods
    }
}
