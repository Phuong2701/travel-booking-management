using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Common.Encrypt
{
    public class Data_Encrypt
    {
       
        //mã hóa mật khẩu bằng MD5
        public string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new System.Text.StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }



        //Mã hóa có giải mã: Mã hóa RSA : Áp dụng => Cần mã hóa dữ liệu lưu trữ, dữ liệu trên đường truyền, chữ ký số, token ...
        //Ưu điểm RSA => Có mật khẩu cho giải thuật (Muối) giúp tăng tính bảo mật
        private RSACryptoServiceProvider rsa;
        public Data_Encrypt()
        {
            rsa = new RSACryptoServiceProvider(2048); // Sử dụng 2048-bit key
        }

        // Lấy Public Key để mã hóa
        public string GetPublicKey()
        {
            return rsa.ToXmlString(false); // false để chỉ lấy Public Key
        }
        // Lấy Private Key để giải mã
        public string GetPrivateKey()
        {
            return rsa.ToXmlString(true); // true để lấy cả Public và Private Key
        }

        public string EncryptData(string dataToEncrypt, string publicKey)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(publicKey); // Nạp Public Key

                // Chuyển chuỗi dữ liệu sang mảng byte
                var dataToEncryptBytes = Encoding.UTF8.GetBytes(dataToEncrypt);

                // Mã hóa dữ liệu
                var encryptedData = rsa.Encrypt(dataToEncryptBytes, false); // false để không sử dụng OAEP padding

                // Trả về chuỗi base64 của dữ liệu đã mã hóa
                return Convert.ToBase64String(encryptedData);
            }
        }

        public string DecryptData(string encryptedData, string privateKey)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKey); // Nạp Private Key

                // Chuyển dữ liệu mã hóa từ base64 thành mảng byte
                var encryptedBytes = Convert.FromBase64String(encryptedData);

                // Giải mã dữ liệu
                var decryptedBytes = rsa.Decrypt(encryptedBytes, false); // false để không sử dụng OAEP padding

                // Trả về chuỗi đã giải mã
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }

    }



}
