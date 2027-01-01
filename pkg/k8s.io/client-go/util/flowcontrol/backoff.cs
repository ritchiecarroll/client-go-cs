/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.client_go.util;

using rand = math.rand_package;
using sync = sync_package;
using time = time_package;
using clock = go.k8s.io.utils.clock_package;
using go.k8s.io.utils;
using math;

partial class flowcontrol_package {

partial struct backoffEntry {
    internal time.Duration backoff;
    internal time.Time lastUpdate;
}

partial struct Backoff {
    /*embed*/ public sync_package.RWMutex RWMutex;
    public clock.Clock Clock;
    public Func<time.Time, time.Time, time.Duration, bool> HasExpiredFunc;
    internal time.Duration defaultDuration;
    internal time.Duration maxDuration;
    internal map<@string, ж<backoffEntry>> perItemBackoff;
    internal ж<rand.Rand> rand;
    internal float64 maxJitterFactor;
}

public static partial ж<Backoff> NewFakeBackOff(time.Duration initial, time.Duration max, clock.Clock tc) {
    return newBackoff(tc, initial, max, 0.0D);
}

public static ж<Backoff> NewBackOff(time.Duration initial, time.Duration max) {
    return NewBackOffWithJitter(initial, max, 0.0D);
}

public static partial ж<Backoff> NewFakeBackOffWithJitter(time.Duration initial, time.Duration max, clock.Clock tc, float64 maxJitterFactor) {
    return newBackoff(tc, initial, max, maxJitterFactor);
}

public static ж<Backoff> NewBackOffWithJitter(time.Duration initial, time.Duration max, float64 maxJitterFactor) {
    var clockΔ1 = new clock.RealClock();
    return newBackoff(new clock_RealClockᴠclock_Clock(clockΔ1), initial, max, maxJitterFactor);
}

internal static partial ж<Backoff> newBackoff(clock.Clock clockΔ1, time.Duration initial, time.Duration max, float64 maxJitterFactor) {
    ж<rand.Rand> random = default;
    if (maxJitterFactor > 0D) {
        random = rand.New(rand.NewSource(clockΔ1.Now().UnixNano()));
    }
    return Ꮡ(new Backoff(
        perItemBackoff: new map<@string, ж<backoffEntry>>{},
        Clock: clockΔ1,
        defaultDuration: initial,
        maxDuration: max,
        maxJitterFactor: maxJitterFactor,
        rand: random
    ));
}

internal static time.Duration Get⁔(/*this*/ ж<Backoff> Ꮡp, @string id) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.of(Backoff.ᏑRWMutex).RLock();
    /* defer p.RUnlock() */ ᒐd1 = true;
    time.Duration delay = default;
    var (entry, ok) = p.perItemBackoff[id, ꟷ];
    if (ok) {
        delay = entry.backoff;
    }
    return delay;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.of(Backoff.ᏑRWMutex).RUnlock(); ᒐ.Run(); } }

internal static void Next⁔(/*this*/ ж<Backoff> Ꮡp, @string id, time.Time eventTime) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.of(Backoff.ᏑRWMutex).Lock();
    /* defer p.Unlock() */ ᒐd1 = true;
    var (entry, ok) = p.perItemBackoff[id, ꟷ];
    if (!ok || p.hasExpired(eventTime, entry.lastUpdate, p.maxDuration)) {
        entry = p.initEntryUnsafe(id);
        var evalᴛ1 = p.jitter(entry.backoff);
        entry.backoff += evalᴛ1;
    } else {
        var delay = entry.backoff * 2;
        delay += p.jitter(entry.backoff);
        entry.backoff = min(delay, p.maxDuration);
    }
    entry.lastUpdate = p.Clock.Now();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.of(Backoff.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void Reset⁔(/*this*/ ж<Backoff> Ꮡp, @string id) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.of(Backoff.ᏑRWMutex).Lock();
    /* defer p.Unlock() */ ᒐd1 = true;
    delete(p.perItemBackoff, id);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.of(Backoff.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static bool IsInBackOffSince⁔(/*this*/ ж<Backoff> Ꮡp, @string id, time.Time eventTime) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.of(Backoff.ᏑRWMutex).RLock();
    /* defer p.RUnlock() */ ᒐd1 = true;
    var (entry, ok) = p.perItemBackoff[id, ꟷ];
    if (!ok) {
        return false;
    }
    if (p.hasExpired(eventTime, entry.lastUpdate, p.maxDuration)) {
        return false;
    }
    return p.Clock.Since(eventTime) < entry.backoff;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.of(Backoff.ᏑRWMutex).RUnlock(); ᒐ.Run(); } }

internal static bool IsInBackOffSinceUpdate⁔(/*this*/ ж<Backoff> Ꮡp, @string id, time.Time eventTime) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.of(Backoff.ᏑRWMutex).RLock();
    /* defer p.RUnlock() */ ᒐd1 = true;
    var (entry, ok) = p.perItemBackoff[id, ꟷ];
    if (!ok) {
        return false;
    }
    if (p.hasExpired(eventTime, entry.lastUpdate, p.maxDuration)) {
        return false;
    }
    return eventTime.Sub(entry.lastUpdate) < entry.backoff;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡp.of(Backoff.ᏑRWMutex).RUnlock(); ᒐ.Run(); } }

internal static void GC⁔(/*this*/ ж<Backoff> Ꮡp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.of(Backoff.ᏑRWMutex).Lock();
    /* defer p.Unlock() */ ᒐd1 = true;
    var now = p.Clock.Now();
    foreach (var (id, entry) in p.perItemBackoff) {
        if (p.hasExpired(now, entry.lastUpdate, p.maxDuration)) {
            delete(p.perItemBackoff, id);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.of(Backoff.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void DeleteEntry⁔(/*this*/ ж<Backoff> Ꮡp, @string id) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var p = ref Ꮡp.DerefOrNull();

    Ꮡp.of(Backoff.ᏑRWMutex).Lock();
    /* defer p.Unlock() */ ᒐd1 = true;
    delete(p.perItemBackoff, id);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡp.of(Backoff.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static ж<backoffEntry> initEntryUnsafe⁔(/*this*/ ref Backoff p, @string id) {
    var entry = Ꮡ(new backoffEntry(backoff: p.defaultDuration));
    p.perItemBackoff[id] = entry;
    return entry;
}

internal static time.Duration jitter⁔(/*this*/ ref Backoff p, time.Duration delay) {
    if (p.rand == nil) {
        return 0;
    }

    return (time.Duration)trunc<int64>(p.rand.Float64() * p.maxJitterFactor * (float64)delay);
}

internal static partial bool hasExpired⁔(/*this*/ ref Backoff p, time.Time eventTime, time.Time lastUpdate, time.Duration maxDuration) {
    if (p.HasExpiredFunc != nil) {
        return p.HasExpiredFunc(eventTime, lastUpdate, maxDuration);
    }
    return eventTime.Sub(lastUpdate) > maxDuration * 2;
}

} // end flowcontrol_package
