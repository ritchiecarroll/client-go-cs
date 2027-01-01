namespace go.github.com.mxk.go_flowrate;

using math = math_package;
using sync = sync_package;
using time = time_package;

partial class flowrate_package {

partial struct Monitor {
    internal sync.Mutex mu;
    internal bool active;
    internal time.Duration start;
    internal int64 bytes;
    internal int64 samples;
    internal float64 rSample;
    internal float64 rEMA;
    internal float64 rPeak;
    internal float64 rWindow;
    internal int64 sBytes;
    internal time.Duration sLast;
    internal time.Duration sRate;
    internal int64 tBytes;
    internal time.Duration tLast;
}

public static ж<Monitor> New(time.Duration sampleRate, time.Duration windowSize) {
    sampleRate = clockRound(sampleRate); if (sampleRate <= 0) {
        sampleRate = 5 * clockRate;
    }
    if (windowSize <= 0) {
        windowSize = 1 * time.Second;
    }
    ref var now = ref heap<time.Duration>(clock(), out var Ꮡnow);
    return Ꮡ(new Monitor(
        active: true,
        start: now,
        rWindow: windowSize.Seconds(),
        sLast: now,
        sRate: sampleRate,
        tLast: now
    ));
}

internal static nint Update⁔(/*this*/ ж<Monitor> Ꮡm, nint n) {
    ref var m = ref Ꮡm.DerefOrNull();

    m.mu.Lock();
    m.update(n);
    m.mu.Unlock();
    return n;
}

internal static (nint, error) IO⁔(/*this*/ ж<Monitor> Ꮡm, nint n, error err) {
    return (Ꮡm.Update(n), err);
}

internal static int64 Done⁔(/*this*/ ж<Monitor> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    m.mu.Lock();
    var now = m.update(0); if (m.sBytes > 0) {
        m.reset(now);
    }
    m.active = false;
    m.tLast = 0;
    var n = m.bytes;
    m.mu.Unlock();
    return n;
}

internal static time.Duration timeRemLimit => /* 999*time.Hour + 59*time.Minute + 59*time.Second */ 3599999000000000;

partial struct Status {
    public bool Active;
    public time.Time Start;
    public time.Duration Duration;
    public time.Duration Idle;
    public int64 Bytes;
    public int64 Samples;
    public int64 InstRate;
    public int64 CurRate;
    public int64 AvgRate;
    public int64 PeakRate;
    public int64 BytesRem;
    public time.Duration TimeRem;
    public Percent Progress;
}

internal static Status Status⁔(/*this*/ ж<Monitor> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    m.mu.Lock();
    var now = m.update(0);
    var evalᴛ1 = clockToTime(m.start);
    var evalᴛ2 = round(m.rPeak);
    var evalᴛ3 = percentOf((float64)m.bytes, (float64)m.tBytes);
    var s = new Status(
        Active: m.active,
        Start: evalᴛ1,
        Duration: m.sLast - m.start,
        Idle: now - m.tLast,
        Bytes: m.bytes,
        Samples: m.samples,
        PeakRate: evalᴛ2,
        BytesRem: m.tBytes - m.bytes,
        Progress: evalᴛ3
    );
    if (s.BytesRem < 0) {
        s.BytesRem = 0;
    }
    if (s.Duration > 0) {
        var rAvg = (float64)s.Bytes / s.Duration.Seconds();
        s.AvgRate = round(rAvg);
        if (s.Active) {
            s.InstRate = round(m.rSample);
            s.CurRate = round(m.rEMA);
            if (s.BytesRem > 0) {
                var tRate = 0.8D * m.rEMA + 0.2D * rAvg; if (tRate > 0D) {
                    var ns = (float64)s.BytesRem / tRate * 1e9D;
                    if (ns > (float64)timeRemLimit) {
                        ns = (float64)timeRemLimit;
                    }
                    s.TimeRem = clockRound((time.Duration)trunc<int64>(ns));
                }
            }
        }
    }
    m.mu.Unlock();
    return s;
}

internal static nint /*n*/ Limit⁔(/*this*/ ж<Monitor> Ꮡm, nint want, int64 rate, bool block) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (want < 1 || rate < 1) {
        return want;
    }
    m.mu.Lock();

    var limit = round((float64)rate * m.sRate.Seconds());
    if (limit <= 0) {
        limit = 1;
    }

    var now = m.update(0); if (block) {
        while (m.sBytes >= limit && m.active) {
            now = Ꮡm.waitNextSample(now);
        }
    }

    limit -= m.sBytes; if (limit > (int64)want || !m.active) {
        limit = (int64)want;
    }
    m.mu.Unlock();

    if (limit < 0) {
        limit = 0;
    }
    return (nint)limit;
}

internal static void SetTransferSize⁔(/*this*/ ж<Monitor> Ꮡm, int64 bytes) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (bytes < 0) {
        bytes = 0;
    }
    m.mu.Lock();
    m.tBytes = bytes;
    m.mu.Unlock();
}

internal static time.Duration /*now*/ update⁔(/*this*/ ref Monitor m, nint n) {
    time.Duration now = default;

    if (!m.active) {
        return now;
    }
    now = clock(); if (n > 0) {
        m.tLast = now;
    }
    m.sBytes += (int64)n;
    var sTime = now - m.sLast; if (sTime >= m.sRate) {
        var t = sTime.Seconds();
        m.rSample = (float64)m.sBytes / t; if (m.rSample > m.rPeak) {
            m.rPeak = m.rSample;
        }

        if (m.samples > 0) {
            var w = math.Exp(-t / m.rWindow);
            m.rEMA = m.rSample + w * (m.rEMA - m.rSample);
        } else {
            m.rEMA = m.rSample;
        }
        m.reset(now);
    }
    return now;
}

internal static void reset⁔(/*this*/ ref Monitor m, time.Duration sampleTime) {
    m.bytes += m.sBytes;
    m.samples++;
    m.sBytes = 0;
    m.sLast = sampleTime;
}

internal static time.Duration waitNextSample⁔(/*this*/ ж<Monitor> Ꮡm, time.Duration now) {
    ref var m = ref Ꮡm.DerefOrNull();

    time.Duration minWait = /* 5 * time.Millisecond */ 5000000;
    var current = m.sLast;

    while (m.sLast == current && m.active) {
        var d = current + m.sRate - now;
        m.mu.Unlock();
        if (d < minWait) {
            d = minWait;
        }
        time.Sleep(d);
        m.mu.Lock();
        now = m.update(0);
    }
    return now;
}

} // end flowrate_package
