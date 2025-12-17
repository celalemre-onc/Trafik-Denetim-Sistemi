using System.Security.Cryptography;
using System.Text;

namespace Proje455_1.Helpers
{
    public static class EncryptionHelper
    {
        // --- DES AYARLARI ---
        private static readonly byte[] DesKey = Encoding.ASCII.GetBytes("BLGM455K");
        private static readonly byte[] DesIV = Encoding.ASCII.GetBytes("12345678");

        // --- RSA AYARLARI ---
        public static string PrivateKey { get; private set; }
        public static string PublicKey { get; private set; }

        static EncryptionHelper()
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                try
                {
                    PrivateKey = rsa.ToXmlString(true);
                    PublicKey = rsa.ToXmlString(false);
                }
                finally
                {
                    rsa.PersistKeyInCsp = false;
                }
            }
        }

        // DES Şifreleme
        public static string EncryptWithDES(string plainText)
        {
            using (DES des = DES.Create())
            {
                des.Key = DesKey;
                des.IV = DesIV;

                byte[] inputByteArray = Encoding.UTF8.GetBytes(plainText);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(DesKey, DesIV), CryptoStreamMode.Write))
                    {
                        cs.Write(inputByteArray, 0, inputByteArray.Length);
                        cs.FlushFinalBlock();
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        // DES Çözme
        public static string DecryptWithDES(string cipherText)
        {
            using (DES des = DES.Create())
            {
                des.Key = DesKey;
                des.IV = DesIV;

                byte[] inputByteArray = Convert.FromBase64String(cipherText);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(DesKey, DesIV), CryptoStreamMode.Write))
                    {
                        cs.Write(inputByteArray, 0, inputByteArray.Length);
                        cs.FlushFinalBlock();
                        return Encoding.UTF8.GetString(ms.ToArray());
                    }
                }
            }
        }

        // RSA İmzalama (GÜNCELLENDİ: HashAlgorithmName kullanıldı)
        public static string SignData(string message)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(PrivateKey);
                byte[] data = Encoding.UTF8.GetBytes(message);

                // DEĞİŞİKLİK: CryptoConfig yerine modern kullanım
                // "halg" parametresi yerine HashAlgorithmName kullanıyoruz.
                byte[] signature = rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

                return Convert.ToBase64String(signature);
            }
        }

        // RSA Doğrulama (GÜNCELLENDİ: HashAlgorithmName kullanıldı)
        public static bool VerifyData(string message, string signatureBase64)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(PublicKey);
                byte[] data = Encoding.UTF8.GetBytes(message);
                byte[] signature = Convert.FromBase64String(signatureBase64);

                // DEĞİŞİKLİK: CryptoConfig yerine modern kullanım
                return rsa.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
        }
    }
}