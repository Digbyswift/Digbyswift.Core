using System.Security.Cryptography;
using System.Text;

namespace Digbyswift.Core.Extensions.Encryption;

public static class RsaExtensions
{
    /// <summary>
    /// Encrypts text using the supplied XML public key and OAEP-SHA256 padding.
    /// </summary>
    public static string RSAEncrypt(this string text, string publicKeyXml)
    {
        var bytesToEncrypt = Encoding.UTF8.GetBytes(text);

        using var rsaProvider = CreateRsa();
        rsaProvider.FromXmlString(publicKeyXml);

        return Convert.ToBase64String(rsaProvider.Encrypt(bytesToEncrypt, RSAEncryptionPadding.OaepSHA256));
    }

    /// <summary>
    /// Decrypts text using the supplied XML private key and OAEP-SHA256 padding.
    /// </summary>
    public static string RSADecrypt(this string encryptedText, string privateKeyXml)
    {
        var encryptedBytes = Convert.FromBase64String(encryptedText);

        using var rsaProvider = CreateRsa();
        rsaProvider.FromXmlString(privateKeyXml);

        return Encoding.UTF8.GetString(rsaProvider.Decrypt(encryptedBytes, RSAEncryptionPadding.OaepSHA256));
    }

    private static RSA CreateRsa()
    {
        var rsa = RSA.Create();
#if NET48
        // The .NET Framework default provider does not support OAEP with SHA-256.
        if (rsa is RSACryptoServiceProvider)
        {
            rsa.Dispose();
            return new RSACng();
        }
#endif
        return rsa;
    }
}
