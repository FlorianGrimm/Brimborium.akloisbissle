[assembly: TUnit.Core.NotInParallel]
namespace Brimborium.Akloisbissle.SQLAlly;

public class ConverterRowVersionTests {
    [Test]
    [TUnit.Core.Arguments("0000000000000001", 0x0000000000000001UL, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, "AAAAAAAAAAE=")]
    [TUnit.Core.Arguments("1000000000000000", 0x1000000000000000UL, 0x10, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, "EAAAAAAAAAA=")]
    [TUnit.Core.Arguments("0102030405060708", 0x0102030405060708UL, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, "AQIDBAUGBwg=")]
    [TUnit.Core.Arguments("8172635445362718", 0x8172635445362718UL, 0x81, 0x72, 0x63, 0x54, 0x45, 0x36, 0x27, 0x18, "gXJjVEU2Jxg=")]
    public async Task ConverterRowVersionTest(
        string rowVersionString,
        ulong rowVersionULong,
        byte b0,
        byte b1,
        byte b2,
        byte b3,
        byte b4,
        byte b5,
        byte b6,
        byte b7,
        string rowVersionBase64
        ) {
        
            long rowVersionLong = (long)rowVersionULong;
        byte[] rowVersionBytes = new byte[8] { b0, b1, b2, b3, b4, b5, b6, b7 };

        {
            var actualRowVersionBytesFromString = ConverterRowVersion.ConvertRowVersionBytesFromString(rowVersionString);
            await Assert.That(actualRowVersionBytesFromString).IsEquivalentTo(rowVersionBytes);
        }
        {
            var actualRowVersionULongFromString = ConverterRowVersion.ConvertRowVersionLongFromString(rowVersionString);
            await Assert.That(actualRowVersionULongFromString).IsEqualTo(rowVersionLong);
        }
        {
            var actualRowVersionULongToString = ConverterRowVersion.ConvertRowVersionLongToString(rowVersionLong);
            await Assert.That(actualRowVersionULongToString).IsEqualTo(rowVersionString);
        }
        {
            var actualRowVersionBytesFromULong = ConverterRowVersion.ConvertRowVersionBytesFromLong(rowVersionLong);
            await Assert.That(actualRowVersionBytesFromULong).IsEquivalentTo(rowVersionBytes);
        }
        {
            var actualRowVersionBytesToULong = ConverterRowVersion.ConvertRowVersionBytesToLong(rowVersionBytes);
            await Assert.That(actualRowVersionBytesToULong).IsEquivalentTo(rowVersionLong);
        }
        {
            var actualRowVersionBytesToString = ConverterRowVersion.ConvertRowVersionBytesToString(rowVersionBytes);
            await Assert.That(actualRowVersionBytesToString).IsEquivalentTo(rowVersionString);
        }
        {
            var actualRowVersionBytesToBase64 = ConverterRowVersion.ConvertRowVersionBytesToBase64(rowVersionBytes);
            await Assert.That(actualRowVersionBytesToBase64).IsEqualTo(rowVersionBase64);
        }
        {
            var actualRowVersionBytesFromBase64 = ConverterRowVersion.ConvertRowVersionBytesFromBase64(rowVersionBase64);
            await Assert.That(actualRowVersionBytesFromBase64).IsEquivalentTo(rowVersionBytes);
        }
    }

    [Test]
    [TUnit.Core.Arguments("0000000000000001", 0x0000000000000001UL, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, "AAAAAAAAAAE=")]
    [TUnit.Core.Arguments("1000000000000000", 0x1000000000000000UL, 0x10, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, "EAAAAAAAAAA=")]
    [TUnit.Core.Arguments("0102030405060708", 0x0102030405060708UL, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, "AQIDBAUGBwg=")]
    [TUnit.Core.Arguments("8172635445362718", 0x8172635445362718UL, 0x81, 0x72, 0x63, 0x54, 0x45, 0x36, 0x27, 0x18, "gXJjVEU2Jxg=")]
    public async Task TryConverterRowVersionTest(
        string rowVersionString,
        ulong rowVersionULong,
        byte b0,
        byte b1,
        byte b2,
        byte b3,
        byte b4,
        byte b5,
        byte b6,
        byte b7,
        string rowVersionBase64
        ) {
        long rowVersionLong = (long)rowVersionULong;
        byte[] rowVersionBytes = new byte[8] { b0, b1, b2, b3, b4, b5, b6, b7 };

        {
            await Assert.That(ConverterRowVersion.TryConvertRowVersionBytesFromString(rowVersionString, out var actualRowVersionBytesFromString)).IsTrue();
            await Assert.That(actualRowVersionBytesFromString).IsEquivalentTo(rowVersionBytes);
        }
        {
            await Assert.That(ConverterRowVersion.TryConvertRowVersionLongFromString(rowVersionString, out var actualRowVersionULongFromString)).IsTrue();
            await Assert.That(actualRowVersionULongFromString).IsEquivalentTo(rowVersionLong);
        }
        {
            await Assert.That(ConverterRowVersion.TryConvertRowVersionLongToString(rowVersionLong, out var actualRowVersionULongToString)).IsTrue();
            await Assert.That(actualRowVersionULongToString).IsEquivalentTo(rowVersionString);
        }
        {
            await Assert.That(ConverterRowVersion.TryConvertRowVersionBytesFromLong(rowVersionLong, out var actualRowVersionBytesFromULong)).IsTrue();
            await Assert.That(actualRowVersionBytesFromULong).IsEquivalentTo(rowVersionBytes);
        }
        {
            await Assert.That(ConverterRowVersion.TryConvertRowVersionBytesToLong(rowVersionBytes, out var actualRowVersionBytesToULong)).IsTrue();
            await Assert.That(actualRowVersionBytesToULong).IsEquivalentTo(rowVersionLong);
        }
        {
            await Assert.That(ConverterRowVersion.TryConvertRowVersionBytesToString(rowVersionBytes, out var actualRowVersionBytesToString)).IsTrue();
            await Assert.That(actualRowVersionBytesToString).IsEquivalentTo(rowVersionString);
        }
        {
            await Assert.That(ConverterRowVersion.TryConvertRowVersionBytesToBase64(rowVersionBytes, out var actualRowVersionBytesToBase64)).IsTrue();
            await Assert.That(actualRowVersionBytesToBase64).IsEquivalentTo(rowVersionBase64);
        }
        {
            await Assert.That(ConverterRowVersion.TryConvertRowVersionBytesFromBase64(rowVersionBase64, out var actualRowVersionBytesFromBase64)).IsTrue();
            await Assert.That(actualRowVersionBytesFromBase64).IsEquivalentTo(rowVersionBytes);
        }
    }
}