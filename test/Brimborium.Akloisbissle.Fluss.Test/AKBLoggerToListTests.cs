using System.Diagnostics.CodeAnalysis;

namespace Brimborium.Akloisbissle.Fluss;

public class AKBLoggerToListTests {
    [Test]
    [RequiresUnreferencedCode("IsEquivalentTo")]
    public async Task LogValueInt() {
        AKBLoggerToList sut = new();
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
