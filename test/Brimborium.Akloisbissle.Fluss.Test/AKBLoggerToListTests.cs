namespace Brimborium.Akloisbissle.Fluss;

[RequiresUnreferencedCode("IsEquivalentTo")]
public class AKBLoggerToListTests {
    [Test]
    public async Task LogValueInt() {
        AKBFlussLoggerToList sut = new();
        sut.LogValue(42, "testName", "testContextId");
        var act=sut.GetItems();
        var expected = new {
            Kind = AKBLoggerItemKind.Value,
            ConnectionPointName = "testName",
            Value = "42",
            ExecutionContextId = "testContextId"
        };
        await Assert.That(act.Single()).IsEquivalentTo(expected).WithPartialEquivalency();
    }
}
