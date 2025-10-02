using System.Security.Cryptography;
using System.Text;

namespace Proje_455.Helpers
{
    public static class KriptoHelper
    {
        private static readonly string desKey = "abc12345"; // 8 karakterlik key
        private static readonly string rsaPrivateKeyPath = "private.key";
        private static readonly string rsaPublicKeyPath = "public.key";

        public static string DesSifrele(string metin)
        {
            using var des = DES.Create();
            des.Key = Encoding.UTF8.GetBytes(desKey);
            des.IV = Encoding.UTF8.GetBytes(desKey);

            var veri = Encoding.UTF8.GetBytes(metin);
            using var sifreleyici = des.CreateEncryptor();
            var sifreli = sifreleyici.TransformFinalBlock(veri, 0, veri.Length);
            return Convert.ToBase64String(sifreli);
        }

        public static string DesCoz(string sifreliMetin)
        {
            using var des = DES.Create();
            des.Key = Encoding.UTF8.GetBytes(desKey);
            des.IV = Encoding.UTF8.GetBytes(desKey);

            var sifreliBytes = Convert.FromBase64String(sifreliMetin);
            using var cozucu = des.CreateDecryptor();
            var cozulmus = cozucu.TransformFinalBlock(sifreliBytes, 0, sifreliBytes.Length);
            return Encoding.UTF8.GetString(cozulmus);
        }

        public static void RsaAnahtarOlustur()
        {
            using var rsa = RSA.Create(2048);
            File.WriteAllText(rsaPrivateKeyPath, Convert.ToBase64String(rsa.ExportRSAPrivateKey()));
            File.WriteAllText(rsaPublicKeyPath, Convert.ToBase64String(rsa.ExportRSAPublicKey()));
        }

        public static string Imzala(string metin)
        {
            using var rsa = RSA.Create();
            rsa.ImportRSAPrivateKey(Convert.FromBase64String(File.ReadAllText(rsaPrivateKeyPath)), out _);

            var veri = Encoding.UTF8.GetBytes(metin);
            var imza = rsa.SignData(veri, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return Convert.ToBase64String(imza);
        }

        public static bool ImzaGecerliMi(string metin, string imzaBase64)
        {
            using var rsa = RSA.Create();
            rsa.ImportRSAPublicKey(Convert.FromBase64String(File.ReadAllText(rsaPublicKeyPath)), out _);

            var veri = Encoding.UTF8.GetBytes(metin);
            var imza = Convert.FromBase64String(imzaBase64);
            return rsa.VerifyData(veri, imza, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }
    }
}
