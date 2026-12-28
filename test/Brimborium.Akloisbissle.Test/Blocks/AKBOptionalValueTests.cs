namespace Brimborium.Akloisbissle.Blocks;

public class AKBOptionalValueTests {
    [Test]
    public async Task AKBOptionalValueTest001() {
        AKBOptionalValue<int> optionalValue = new();
        await Assert.That(optionalValue.TryGetValue(out var value)).IsFalse();
        await Assert.That(value).IsEqualTo(default(int));
        await Assert.That(optionalValue.GetIsDone()).IsFalse();
        optionalValue.SetValue(42);
        await Assert.That(optionalValue.TryGetValue(out value)).IsTrue();
        await Assert.That(value).IsEqualTo(42);
        await Assert.That(optionalValue.GetIsDone()).IsFalse();
        optionalValue.SetDone();
        await Assert.That(optionalValue.TryGetValue(out value)).IsTrue();
        await Assert.That(value).IsEqualTo(42);
        await Assert.That(optionalValue.GetIsDone()).IsTrue();
        var taskDone = optionalValue.GetTaskDone();
        var result = await taskDone;
        await Assert.That(result).IsSameReferenceAs(optionalValue);
    }
}