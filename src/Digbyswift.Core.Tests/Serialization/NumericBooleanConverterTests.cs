using Digbyswift.Core.Serialization;
using Newtonsoft.Json;
using NUnit.Framework;

namespace Digbyswift.Core.Tests.Serialization;

[TestFixture]
public class NumericBooleanConverterTests
{
    [TestCase(true, "1")]
    [TestCase(false, "0")]
    public void ReadJson_RoundTripsBoolean_WhenWrittenAsInteger(bool value, string expectedJson)
    {
        // Arrange
        var converter = new NumericBooleanConverter();

        // Act
        var json = JsonConvert.SerializeObject(value, converter);
        var result = JsonConvert.DeserializeObject<bool>(json, converter);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(json, Is.EqualTo(expectedJson));
            Assert.That(result, Is.EqualTo(value));
        }
    }

    [TestCase("\"1\"", true)]
    [TestCase("\"0\"", false)]
    [TestCase("2", false)]
    [TestCase("1.0", false)]
    public void ReadJson_PreservesExistingInterpretation_WhenValueIsNotIntegerOne(string json, bool expected)
    {
        // Arrange
        var converter = new NumericBooleanConverter();

        // Act
        var result = JsonConvert.DeserializeObject<bool>(json, converter);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }
}
