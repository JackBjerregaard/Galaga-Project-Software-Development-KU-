namespace BreakoutTests;

using System.Threading;
using Breakout.Timers;
using NUnit.Framework;

public class LevelTimerTests {
    [Test]
    public void Countdown_DecreasesOverTime() {
        var timer = new LevelTimer(2); // 2 seconds

        Thread.Sleep(1200); // wait ~1.2 sec
        int remaining = timer.GetRemainingSeconds();

        Assert.That(remaining, Is.LessThan(2));
        Assert.That(remaining, Is.GreaterThanOrEqualTo(0));
    }

    [Test]
    public void IsExpired_ReturnsTrueWhenTimeIsUp() {
        var timer = new LevelTimer(1);
        Thread.Sleep(1100); // wait until timer should expire

        Assert.That(timer.IsExpired(), Is.True);
    }

    [Test]
    public void Pause_StopsCountdown() {
        var timer = new LevelTimer(2);

        Thread.Sleep(500);
        timer.Pause();
        int pausedRemaining = timer.GetRemainingSeconds();

        Thread.Sleep(1000); // wait while paused
        int stillPaused = timer.GetRemainingSeconds();

        Assert.That(stillPaused, Is.EqualTo(pausedRemaining));
    }

    [Test]
    public void Resume_ContinuesCountdown() {
        var timer = new LevelTimer(2);

        Thread.Sleep(500);
        timer.Pause();
        int beforeResume = timer.GetRemainingSeconds();

        Thread.Sleep(1000); // simulate being paused
        timer.Resume();
        Thread.Sleep(500); // simulate resumed

        int afterResume = timer.GetRemainingSeconds();
        Assert.That(afterResume, Is.LessThan(beforeResume));
    }

    [Test]
    public void ReduceTime_ShortensTimer() {
        var timer = new LevelTimer(5);
        timer.ReduceTime(3);

        int remaining = timer.GetRemainingSeconds();
        Assert.That(remaining, Is.LessThanOrEqualTo(2));
    }

    [Test]
    public void ReduceTime_NeverGoesBelowZero() {
        var timer = new LevelTimer(2);
        timer.ReduceTime(5); // excessive

        int remaining = timer.GetRemainingSeconds();
        Assert.That(remaining, Is.EqualTo(0));
    }
}
