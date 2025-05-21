namespace Breakout.Timers;

using DIKUArcade.Timers;

public class LevelTimer : GameTimer {
    private long startTime;
    private long pauseStart;
    private long totalPaused;
    private bool isPaused;
    private int timeLimitSeconds;

    public LevelTimer(int timeLimitSeconds) {
        this.timeLimitSeconds = timeLimitSeconds;
        startTime = StaticTimer.GetElapsedMilliseconds();
        pauseStart = 0;
        totalPaused = 0;
        isPaused = false;
    }

    public void Pause() {
        if (!isPaused) {
            pauseStart = StaticTimer.GetElapsedMilliseconds();
            isPaused = true;
        }
    }

    public void Resume() {
        if (isPaused) {
            long now = StaticTimer.GetElapsedMilliseconds();
            totalPaused += now - pauseStart;
            isPaused = false;
        }
    }

    public int GetRemainingSeconds() {
        if (timeLimitSeconds <= 0)
            return 0;
        if (isPaused)
            return GetRemainingSecondsAt(pauseStart);

        long now = StaticTimer.GetElapsedMilliseconds();
        long elapsed = now - startTime - totalPaused;
        int remaining = (int) ((timeLimitSeconds * 1000 - elapsed) / 1000);
        return Math.Max(0, remaining);
    }

    public bool IsExpired() {
        return GetRemainingSeconds() <= 0;
    }

    private int GetRemainingSecondsAt(long timestamp) {
        long elapsed = timestamp - startTime - totalPaused;
        return Math.Max(0, (int) ((timeLimitSeconds * 1000 - elapsed) / 1000));
    }

    public void ReduceTime(int seconds) {
        timeLimitSeconds = Math.Max(0, timeLimitSeconds - seconds);
    }
    public void AddTime(int seconds) {
        timeLimitSeconds += seconds;
    }
}