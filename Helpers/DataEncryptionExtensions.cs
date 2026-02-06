using System;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyKhoHangAkg.Helpers
{
    public static class DataEncryptionExtensions 
    {
        #region [Hashing Extension]

        public static string ToSHA256Hash(this string password, string? saltKey)
        {
            using var sha256 = SHA256.Create();
            byte[] encryptedSHA256 = sha256.ComputeHash(Encoding.UTF8.GetBytes(string.Concat(password, saltKey)));
            return Convert.ToBase64String(encryptedSHA256);
        }

        public static string ToSHA512Hash(this string password, string? saltKey)
        {
            using var sha512 = SHA512.Create();
            byte[] encryptedSHA512 = sha512.ComputeHash(Encoding.UTF8.GetBytes(string.Concat(password, saltKey)));
            return Convert.ToBase64String(encryptedSHA512);
        }

        public static string ToMd5Hash(this string password, string? saltKey)
        {
            using var md5 = MD5.Create();
            byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(string.Concat(password, saltKey)));
            StringBuilder sBuilder = new StringBuilder();
            foreach (byte t in data)
            {
                sBuilder.Append(t.ToString("x2"));
            }
            return sBuilder.ToString();
        }

        #endregion
    }
}
