namespace Brimborium.Akloisbissle.Blocks;

public class AKBCronTests {
    [Test]
    public async Task AKBCronEveryTimeSpanTest001() {
        var cronWaitTime = new AKBCronWaitTime(
            DateTimeOffset.UnixEpoch.AddMinutes(15), 
            DateTimeOffset.UnixEpoch);
        var cronEveryTimeSpan = new AKBCronEveryTimeSpan(
            TimeSpan.FromMinutes(60));
        var waitTime = cronEveryTimeSpan.GetWaitTime(cronWaitTime);
        await Assert.That(waitTime).IsEqualTo(TimeSpan.FromMinutes(45));
    }

    [Test]
    public async Task AKBCronDailyAtTest001() {
        var cronWaitTime = new AKBCronWaitTime(
            DateTimeOffset.UnixEpoch.AddHours(11),
            DateTimeOffset.UnixEpoch);
        var cronEveryTimeSpan = new AKBCronDailyAt(
            TimeSpan.FromHours(12));
        var waitTime = cronEveryTimeSpan.GetWaitTime(cronWaitTime);
        await Assert.That(waitTime).IsEqualTo(TimeSpan.FromHours(1));
    }

    [Test]
    public async Task AKBCronDailyAtTest002() {
        var cronWaitTime = new AKBCronWaitTime(
            DateTimeOffset.UnixEpoch.AddHours(13),
            DateTimeOffset.UnixEpoch);
        var cronEveryTimeSpan = new AKBCronDailyAt(
            TimeSpan.FromHours(12));
        var waitTime = cronEveryTimeSpan.GetWaitTime(cronWaitTime);
        await Assert.That(waitTime).IsEqualTo(TimeSpan.FromHours(23));
    }

    [Test]
    public async Task AKBCronTest001() {
        using AKBCollectionDisposable collectionDisposable = new();
        using AKBCron<int> cron = new(
            getWaitTime: (cronWaitTime) => TimeSpan.FromMilliseconds(1),
            timeProvider: default,
            name: nameof(cron),
            options: new AKBCronOptions { MinimalWaitTime = TimeSpan.FromMicroseconds(1), MaximalWaitTime = TimeSpan.FromMilliseconds(1) }
            );
        AKBResultSinkList<int> sink = new("sink");
        AKBLoggerToList akbLogger = new();
        AKBExecutionContext executionContext = new([akbLogger]);
        collectionDisposable.ConnectTo(cron.NextCron, sink);

        await cron.ProcessValue(AKBCronItem<int>.EnableItem(1), executionContext, CancellationToken.None).ConfigureAwait(false);
        await Task.Delay(TimeSpan.FromMilliseconds(10)).ConfigureAwait(false);
        await cron.ProcessValue(AKBCronItem<int>.DisableItem(), executionContext, CancellationToken.None).ConfigureAwait(false);

        await cron.ProcessValue(AKBCronItem<int>.EnableItem(2), executionContext, CancellationToken.None).ConfigureAwait(false);
        await Task.Delay(TimeSpan.FromMilliseconds(10)).ConfigureAwait(false);

        await cron.ProcessDone(false, executionContext, CancellationToken.None);

        await Assert.That(sink.TryGetValue(out var list)).IsTrue();
        _ = list ?? throw new NullReferenceException("batches is null");
        var list1 = list.Where(i => i == 1).ToList();
        var list2 = list.Where(i => i == 2).ToList();
        await Assert.That(list1).Count().IsGreaterThan(2);
        await Assert.That(list2).Count().IsGreaterThan(2);
    }
}
