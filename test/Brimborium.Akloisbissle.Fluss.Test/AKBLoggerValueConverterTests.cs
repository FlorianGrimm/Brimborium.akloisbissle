namespace Brimborium.Akloisbissle.Fluss;

public class AKBLoggerValueConverterTests {
    [Test]
    public async Task ConvertToStringInt() {
        AKBFlussLoggerValueConverter sut = new();
        var act = sut.ConvertToString<int>(42);
        var expected = "42";
        await Assert.That(act).IsEqualTo(expected);
    }
}