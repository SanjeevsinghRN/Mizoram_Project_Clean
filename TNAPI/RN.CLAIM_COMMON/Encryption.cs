using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RN.CLAIM_COMMON
{
    public static class Encryption
    {
        public static string EncryptString(string PlainText, string IvForKey)
        {
            string EncryptedString = string.Empty;
            byte[] EncryptedStringArray;
            string Key = "B14CA5898A4E4133KKCE2EA2315A1413";
            byte[] Iv = Encoding.UTF8.GetBytes(IvForKey);
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = Iv;
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream((Stream)ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter((Stream)cs))
                        {
                            sw.Write(PlainText);
                        }
                        EncryptedStringArray = ms.ToArray();
                    }
                }
            }
            EncryptedString = Convert.ToBase64String(EncryptedStringArray);
            return EncryptedString;
        }
        public static string DecryptString(string EncryptedText, string IvForKey)
        {
            string DecryptedString = string.Empty;
            byte[] DecryptedStringArray = Convert.FromBase64String(EncryptedText);
            byte[] Iv = Encoding.UTF8.GetBytes(IvForKey);
            string Key = "B14CA5898A4E4133KKCE2EA2315A1413";
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(Key);
                aes.IV = Iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream(DecryptedStringArray))
                {
                    using (CryptoStream cs = new CryptoStream((Stream)ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader((Stream)cs))
                        {
                            DecryptedString = sr.ReadToEnd();
                        }
                    }
                }
            }
            return DecryptedString;
        }
        public static string GenerateRandomAlphanumericString(int length = 16)
        {
            const string chars = "B14CA5898A4E4133KKCE2EA2315A1413";

            var random = new Random();
            var randomString = new string(Enumerable.Repeat(chars, length)
                                                    .Select(s => s[random.Next(s.Length)]).ToArray());
            return randomString;
        }
        public static string generateHash(string cardNumber)
        {
            var crypt = new SHA256Managed();
            string hash = String.Empty;
            byte[] crypto = crypt.ComputeHash(Encoding.ASCII.GetBytes(cardNumber));
            foreach (byte theByte in crypto)
            {
                hash += theByte.ToString("x2");
            }
            return hash.ToUpper();
        }
        public static string HashHMACHex(string hMACKey, string InputValue)
        {
            string hashHMACHex = string.Empty;
            try
            {
                ASCIIEncoding encoding = new ASCIIEncoding();
                byte[] keyByte = encoding.GetBytes(hMACKey);
                HMACSHA256 hmacsha1 = new HMACSHA256(keyByte);
                byte[] messageBytes = encoding.GetBytes(InputValue);
                byte[] hash = HashHMAC(keyByte, messageBytes);
                hashHMACHex = HashEncode(hash);
            }
            catch (Exception)
            {
                // SimpleLog.Error("Error Message: [" + ex.Message.ToString() + "]");
            }
            finally
            {
            }
            return hashHMACHex;
        }
        public static byte[] HashHMAC(byte[] key, byte[] message)
        {
            var hash = new HMACSHA256(key);
            return hash.ComputeHash(message);
        }
        public static string HashEncode(byte[] hash)
        {
            return Convert.ToBase64String(hash);
        }
        public static string DecryptString(string key, string IV, string cipherText)
        {
            byte[] buffer = Convert.FromBase64String(cipherText);
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(IV);
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor,
                    CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }

        }
        public static DataTable Tabulate(string json)
        {
            var jsonLinq = JObject.Parse(json);

            // Find the first array using Linq
            var srcArray = jsonLinq.Descendants().Where(d => d is JArray).First();
            var trgArray = new JArray();
            foreach (JObject row in srcArray.Children<JObject>())
            {
                var cleanRow = new JObject();
                foreach (JProperty column in row.Properties())
                {
                    // Only include JValue types
                    if (column.Value is JValue)
                    {
                        cleanRow.Add(column.Name, column.Value);
                    }
                }

                trgArray.Add(cleanRow);
            }

            return JsonConvert.DeserializeObject<DataTable>(trgArray.ToString());
        }
    }
}
