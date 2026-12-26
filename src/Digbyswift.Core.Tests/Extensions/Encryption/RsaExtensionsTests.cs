using System.Security.Cryptography;
using Digbyswift.Core.Extensions.Encryption;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Extensions.Encryption;

[TestFixture]
public class RsaExtensionsTests
{
    [TestCase("Test message")]
    [TestCase("Café and 東京")]
    public void RSAEncrypt_RoundTripsWithRSADecrypt_WhenKeysMatch(string plaintext)
    {
        // Arrange
        using var key = RSA.Create();
        key.KeySize = 2048;

        // Act
        var ciphertext = plaintext.RSAEncrypt(key.ToXmlString(false));
        var result = ciphertext.RSADecrypt(key.ToXmlString(true));

        // Assert
        Assert.That(result, Is.EqualTo(plaintext));
    }
}
