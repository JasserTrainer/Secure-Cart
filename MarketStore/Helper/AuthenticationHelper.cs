using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System;
using Aspose.Email.Clients;
using System.Diagnostics;
using Aspose.Email;
using Aspose.Email.Clients.Smtp;
using System.IO;

namespace SecureCart.Helper
{
    
    public static class AuthenticationHelper
    {
        public static string CombineEncrypt(string message)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Convert.FromBase64String("ZjhB8UyBMFWHrZCkD5Iqc4YhBQxdh36NLHyw8fLH6Bs=");
                aesAlg.IV = Convert.FromBase64String("GoBjeVVqByIjAP6TRJPzrA==");

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                byte[] encryptedData;

                using (var msEncrypt = new System.IO.MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new System.IO.StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(message);
                        }
                        encryptedData = msEncrypt.ToArray();
                    }
                }
                return DesEncrypt(Convert.ToBase64String(encryptedData));
            }
        }

        public static string CombineDecrypt(string encryptedBase64)
        {
            string desTextDecribted = DesDecrypt(encryptedBase64);
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Convert.FromBase64String("ZjhB8UyBMFWHrZCkD5Iqc4YhBQxdh36NLHyw8fLH6Bs=");
                aesAlg.IV = Convert.FromBase64String("GoBjeVVqByIjAP6TRJPzrA==");

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                byte[] decryptedData;

                using (var msDecrypt = new System.IO.MemoryStream(Convert.FromBase64String(desTextDecribted)))
                {
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (var srDecrypt = new System.IO.StreamReader(csDecrypt))
                        {
                            decryptedData = Encoding.UTF8.GetBytes(srDecrypt.ReadToEnd());
                        }
                    }
                }
                return (Encoding.UTF8.GetString(decryptedData));
            }
        }

        public static string DesEncrypt([FromQuery] string message)
        {
            try
            {
                // Convert string message to byte array
                byte[] bytesToEncrypt = Encoding.UTF8.GetBytes(message);

                // Generate DES key and IV (Initialization Vector)
                byte[] key = Encoding.UTF8.GetBytes("abcdefgh");
                byte[] IV = Encoding.UTF8.GetBytes("12345678");

                // Create DES encryptor
                using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                {
                    des.Key = key;
                    des.IV = IV;

                    // Encrypt the byte array
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        using (CryptoStream cryptoStream = new CryptoStream(memoryStream, des.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cryptoStream.Write(bytesToEncrypt, 0, bytesToEncrypt.Length);
                            cryptoStream.FlushFinalBlock();
                            byte[] encryptedBytes = memoryStream.ToArray();

                            // Convert the encrypted byte array to Base64 string
                            string encryptedMessage = Convert.ToBase64String(encryptedBytes);
                            return (encryptedMessage);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed Encryption");
            }
        }

        public static string DesDecrypt([FromQuery] string encryptedMessage)
        {
            try
            {
                // Convert Base64 string to byte array
                byte[] encryptedBytes = Convert.FromBase64String(encryptedMessage);

                // Generate DES key and IV (Initialization Vector)
                byte[] key = Encoding.UTF8.GetBytes("abcdefgh");
                byte[] IV = Encoding.UTF8.GetBytes("12345678");

                // Create DES decryptor
                using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                {
                    des.Key = key;
                    des.IV = IV;

                    // Decrypt the byte array
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        using (CryptoStream cryptoStream = new CryptoStream(memoryStream, des.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cryptoStream.Write(encryptedBytes, 0, encryptedBytes.Length);
                            cryptoStream.FlushFinalBlock();
                            byte[] decryptedBytes = memoryStream.ToArray();

                            // Convert the decrypted byte array back to string
                            string decryptedMessage = Encoding.UTF8.GetString(decryptedBytes);
                            return decryptedMessage;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Decryption failed: {ex.Message}");
            }
        }


        public static string Sha1( string data)
        {
            using (var sha1 = new SHA1Managed())
            {
                byte[] hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
        public static string Sha256( string data)
        {
            using (var sha256 = new SHA256Managed())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
        public static string Sha384( string data)
        {
            using (var sha384 = new SHA384Managed())
            {
                byte[] hash = sha384.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
        public static string Sha512( string data)
        {
            using (var sha512 = new SHA512Managed())
            {
                byte[] hash = sha512.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
        public static string GetMd5Hash(MD5 md5Hash, string input)
        {
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }
        public static void SendOtpViaEmail(string email, string code)
        {
            // Create a new instance of MailMessage class
            MailMessage message = new MailMessage();

            // Set subject of the message, body and sender information
            message.Subject = "Verficiation Code";
            message.Body = "Use this Following Code  \n " + code + "\nto Confirm Your Opertaion Kindly Remindrer it's valid for 4 minutes since now";
            message.From = new MailAddress("Bisho232323@outlook.com", "Market Store", false);
            // Add To recipients and CC recipients
            message.To.Add(new MailAddress(email, "Recipient 1", false));

            // Create an instance of SmtpClient class
            SmtpClient client = new SmtpClient();

            // Specify your mailing Host, Username, Password, Port # and Security option
            client.Host = "smtp.office365.com";
            client.Username = "Bisho232323@outlook.com";
            client.Password = "Z3160@Bisho";
            client.Port = 587;
            client.SecurityOptions = SecurityOptions.SSLExplicit;
            try
            {
                // Send this email
                client.Send(message);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }


        }
    }
}
