namespace Brimborium.Akloisbissle.Naeschig;

public class AKBNNameTests {
    [Test]
    public async Task Task1() {
        AKBNNameCache cache = new();

        var test1 = cache.Create("Test");
        var test2 = cache.Create("Test");

        var abc1 = cache.Create("Abc");
        var abc2 = cache.Create("Abc");

        await Assert.That(test1).IsSameReferenceAs(test2);
        await Assert.That(abc1).IsSameReferenceAs(abc2);
        await Assert.That(test1).IsNotSameReferenceAs(abc2);
    }
}