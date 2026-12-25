using System;
using System.Globalization;
using UnityEngine;

/// <summary>
/// Counts down to a free refill of lives or ammo. The start time is saved,
/// so the countdown keeps going while the game is closed.
/// </summary>
public static class Timer
{
    public const string Lives = "LivesTimer";
    public const string Ammo = "AmmoTimer";

    static readonly TimeSpan RefillTime = TimeSpan.FromMinutes(10);

    public static void Begin(string timer)
    {
        PlayerPrefs.SetString(timer, DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    /// <summary>Time left, or zero when the refill is due or the timer never started.</summary>
    public static TimeSpan Remaining(string timer)
    {
        if (!long.TryParse(PlayerPrefs.GetString(timer), out long ticks))
            return TimeSpan.Zero;

        TimeSpan elapsed = DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc);

        // The device clock was set back. Start over, so the wait is never longer than RefillTime.
        if (elapsed < TimeSpan.Zero)
        {
            Begin(timer);
            return RefillTime;
        }

        return elapsed < RefillTime ? RefillTime - elapsed : TimeSpan.Zero;
    }
}
