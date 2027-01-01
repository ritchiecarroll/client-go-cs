/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using context = context_package;
using math = math_package;
using sync = sync_package;
using time = time_package;
using runtime = go.k8s.io.apimachinery.pkg.util.runtime_package;
using clock = go.k8s.io.utils.clock_package;
using go.k8s.io.apimachinery.pkg.util;
using go.k8s.io.utils;

partial class wait_package {

partial struct Backoff {
    public time.Duration Duration;
    public float64 Factor;
    public float64 Jitter;
    public nint Steps;
    public time.Duration Cap;
}

internal static time.Duration Step⁔(/*this*/ ж<Backoff> Ꮡb) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (Ꮡb == nil) {
        return 0;
    }
    time.Duration nextDuration = default;
    (nextDuration, b.Duration, b.Steps) = delay(b.Steps, b.Duration, b.Cap, b.Factor, b.Jitter);
    return nextDuration;
}

internal static DelayFunc DelayFunc⁔(/*this*/ Backoff b) {
    nint steps = b.Steps;
    var duration = b.Duration;
    var cap = b.Cap;
    var factor = b.Factor;
    var jitter = b.Jitter;

    return [GoFunc("Backoff.DelayFunc.func1")] () => {
        time.Duration nextDuration = default;
        (nextDuration, duration, steps) = delay(steps, duration, cap, factor, jitter);
        return nextDuration;
    };
}

internal static Timer Timer⁔(/*this*/ Backoff b) {
    if (b.Steps > 1 || b.Jitter != 0D) {
        var evalᴛ1 = b.DelayFunc();
        var internalClockʗ1 = internalClock;
        return new variableTimerжTimer(Ꮡ(new variableTimer(@new: [GoWrapper("RealClock.NewTimer-fm", "k8s.io/utils/clock")] (time.Duration p1) => internalClockʗ1.NewTimer(p1), fn: evalᴛ1)));
    }
    if (b.Duration > 0) {
        var internalClockʗ2 = internalClock;
        return new fixedTimerжTimer(Ꮡ(new fixedTimer(@new: [GoWrapper("RealClock.NewTicker-fm", "k8s.io/utils/clock")] (time.Duration p1) => internalClockʗ2.NewTicker(p1), interval: b.Duration)));
    }
    return newNoopTimer();
}

internal static (time.Duration, time.Duration next, nint nextSteps) delay(nint steps, time.Duration duration, time.Duration cap, float64 factor, float64 jitter) {
    time.Duration next = default;

    if (steps < 1) {
        if (jitter > 0D) {
            return (Jitter(duration, jitter), duration, 0);
        }
        return (duration, duration, 0);
    }
    steps--;

    if (factor != 0D) {
        next = (time.Duration)trunc<int64>((float64)duration * factor);
        if (cap > 0 && next > cap) {
            next = cap;
            steps = 0;
        }
    } else {
        next = duration;
    }

    if (jitter > 0D) {
        duration = Jitter(duration, jitter);
    }

    return (duration, next, steps);
}

internal static partial DelayFunc DelayWithReset⁔(/*this*/ Backoff b, clock.Clock c, time.Duration resetInterval) {
    if (b.Factor <= 0D) {
        return b.DelayFunc();
    }
    if (resetInterval <= 0) {
        b.Steps = 0;
        b.Factor = 0D;
        return b.DelayFunc();
    }
    return (Ꮡ(new backoffManager(
        backoff: b,
        initialBackoff: b,
        resetInterval: resetInterval,

        clock: c,
        lastStart: c.Now(),
        timer: default
    ))).Step;
}

public static void Until(Action f, time.Duration period, /*<-*/channel<EmptyStruct> stopCh) {
    JitterUntil(f, period, 0.0D, true, stopCh);
}

public static void UntilWithContext(context.Context ctx, Action<context.Context> f, time.Duration period) {
    JitterUntilWithContext(ctx, f, period, 0.0D, true);
}

public static void NonSlidingUntil(Action f, time.Duration period, /*<-*/channel<EmptyStruct> stopCh) {
    JitterUntil(f, period, 0.0D, false, stopCh);
}

public static void NonSlidingUntilWithContext(context.Context ctx, Action<context.Context> f, time.Duration period) {
    JitterUntilWithContext(ctx, f, period, 0.0D, false);
}

public static void JitterUntil(Action f, time.Duration period, float64 jitterFactor, bool sliding, /*<-*/channel<EmptyStruct> stopCh) {
    BackoffUntil(f, NewJitteredBackoffManager(period, jitterFactor, new clock.RealClockжClock(Ꮡ(new clock.RealClock()))), sliding, stopCh);
}

public static void JitterUntilWithContext(context.Context ctx, Action<context.Context> f, time.Duration period, float64 jitterFactor, bool sliding) {
    BackoffUntilWithContext(ctx, f, NewJitteredBackoffManager(period, jitterFactor, new clock.RealClockжClock(Ꮡ(new clock.RealClock()))), sliding);
}

public static void BackoffUntil(Action f, BackoffManager backoff, bool sliding, /*<-*/channel<EmptyStruct> stopCh) {
    BackoffUntilWithContext(ContextForChannel(stopCh), [GoFunc("BackoffUntil.func1")] (context.Context _) => {
        f();
    }, backoff, sliding);
}

public static void BackoffUntilWithContext(context.Context ctx, Action<context.Context> f, BackoffManager backoff, bool sliding) {
    clock.Timer t = default;
    for (;;) {
        var selᴛ1 = ctx.Done();
        switch (builtin.trySelect(ᐸꟷ(selᴛ1, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out _): {
            return;
        }
        default: {
            break;
        }}

        if (!sliding) {
            t = backoff.Backoff();
        }

        func([GoFunc("BackoffUntilWithContext.func1")] () => { GoFrame ᒐ = default; try {
            defer(ᴛ1 => runtime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);
            f(ctx);
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();

        if (sliding) {
            t = backoff.Backoff();
        }

        var selᴛ2 = ctx.Done();
        var selᴛ3 = t.C();
        switch (select(ᐸꟷ(selᴛ2, ꓸꓸꓸ), ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
        case 0 when selᴛ2.ꟷᐳ(out _): {
            if (!t.Stop()) {
                ᐸꟷ(t.C());
            }
            return;
        }
        case 1 when selᴛ3.ꟷᐳ(out _): {
            break;
        }}
    }
}

partial struct backoffManager {
    internal Backoff backoff;
    internal Backoff initialBackoff;
    internal time.Duration resetInterval;
    internal clock.Clock clock;
    internal sync.Mutex @lock;
    internal time.Time lastStart;
    internal clock.Timer timer;
}

internal static time.Duration Step⁔(/*this*/ ж<backoffManager> Ꮡb) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var b = ref Ꮡb.DerefOrNull();

    b.@lock.Lock();
    /* defer b.lock.Unlock() */ ᒐd1 = true;

    switch (ᐧ) {
    case {} when b.resetInterval == 0: {
        b.backoff = b.initialBackoff;
        break;
    }
    case {} when b.clock.Now().Sub(b.lastStart) > b.resetInterval: {
        b.backoff = b.initialBackoff;
        b.lastStart = b.clock.Now();
        break;
    }}

    return Ꮡb.Ꮡbackoff.Step();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡb.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static clock.Timer Backoff⁔(/*this*/ ж<backoffManager> Ꮡb) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var b = ref Ꮡb.DerefOrNull();

    b.@lock.Lock();
    /* defer b.lock.Unlock() */ ᒐd1 = true;
    if (b.timer == nil) {
        var evalᴛ1 = Ꮡb.Step();
        b.timer = b.clock.NewTimer(evalᴛ1);
    } else {
        var evalᴛ2 = Ꮡb.Step();
        b.timer.Reset(evalᴛ2);
    }
    return b.timer;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡb.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static Timer Timer⁔(/*this*/ ж<backoffManager> Ꮡb) {
    ref var b = ref Ꮡb.DerefOrNull();

    return new DelayFunc(Ꮡb.Step).Timer(b.clock);
}

partial interface BackoffManager {
    clock.Timer Backoff();
}

partial struct exponentialBackoffManagerImpl {
    internal ж<Backoff> backoff;
    internal clock.Timer backoffTimer;
    internal time.Time lastBackoffStart;
    internal time.Duration initialBackoff;
    internal time.Duration backoffResetDuration;
    internal clock.Clock clock;
}

public static partial BackoffManager NewExponentialBackoffManager(time.Duration initBackoff, time.Duration maxBackoff, time.Duration resetDuration, float64 backoffFactor, float64 jitter, clock.Clock c) {
    return new exponentialBackoffManagerImplжBackoffManager(Ꮡ(new exponentialBackoffManagerImpl(
        backoff: Ꮡ(new Backoff(
            Duration: initBackoff,
            Factor: backoffFactor,
            Jitter: jitter,

            Steps: math.MaxInt32,
            Cap: maxBackoff
        )),
        backoffTimer: default,
        initialBackoff: initBackoff,
        lastBackoffStart: c.Now(),
        backoffResetDuration: resetDuration,
        clock: c
    )));
}

internal static partial time.Duration getNextBackoff⁔(/*this*/ ref exponentialBackoffManagerImpl b) {
    if (b.clock.Now().Sub(b.lastBackoffStart) > b.backoffResetDuration) {
        b.backoff.Steps = math.MaxInt32;
        b.backoff.Duration = b.initialBackoff;
    }
    b.lastBackoffStart = b.clock.Now();
    return b.backoff.Step();
}

internal static partial clock.Timer Backoff⁔(/*this*/ ref exponentialBackoffManagerImpl b) {
    if (b.backoffTimer == nil) {
        var evalᴛ1 = b.getNextBackoff();
        b.backoffTimer = b.clock.NewTimer(evalᴛ1);
    } else {
        var evalᴛ2 = b.getNextBackoff();
        b.backoffTimer.Reset(evalᴛ2);
    }
    return b.backoffTimer;
}

partial struct jitteredBackoffManagerImpl {
    internal clock.Clock clock;
    internal time.Duration duration;
    internal float64 jitter;
    internal clock.Timer backoffTimer;
}

public static BackoffManager NewJitteredBackoffManager(time.Duration duration, float64 jitter, clock.Clock c) {
    return new jitteredBackoffManagerImplжBackoffManager(Ꮡ(new jitteredBackoffManagerImpl(
        clock: c,
        duration: duration,
        jitter: jitter,
        backoffTimer: default
    )));
}

internal static time.Duration getNextBackoff⁔(/*this*/ ref jitteredBackoffManagerImpl j) {
    var jitteredPeriod = j.duration;
    if (j.jitter > 0.0D) {
        jitteredPeriod = Jitter(j.duration, j.jitter);
    }
    return jitteredPeriod;
}

internal static partial clock.Timer Backoff⁔(/*this*/ ref jitteredBackoffManagerImpl j) {
    var backoff = j.getNextBackoff();
    if (j.backoffTimer == nil) {
        j.backoffTimer = j.clock.NewTimer(backoff);
    } else {
        j.backoffTimer.Reset(backoff);
    }
    return j.backoffTimer;
}

public static error ExponentialBackoff(Backoff backoffʗp, ConditionFunc condition) {
    ref var backoff = ref heap(backoffʗp, out var Ꮡbackoff);

    while (backoff.Steps > 0) {
        var (ok, err) = runConditionWithCrashProtection(condition); if (err != nil || ok) {
            return err;
        }
        if (backoff.Steps == 1) {
            break;
        }
        time.Sleep(Ꮡbackoff.Step());
    }
    return ErrWaitTimeout;
}

public static error ExponentialBackoffWithContext(context.Context ctx, Backoff backoffʗp, ConditionWithContextFunc condition) {
    ref var backoff = ref heap(backoffʗp, out var Ꮡbackoff);

    while (backoff.Steps > 0) {
        var selᴛ4 = ctx.Done();
        switch (builtin.trySelect(ᐸꟷ(selᴛ4, ꓸꓸꓸ))) {
        case 0 when selᴛ4.ꟷᐳ(out _): {
            return ctx.Err();
        }
        default: {
            break;
        }}

        var (ok, err) = runConditionWithCrashProtectionWithContext(ctx, condition); if (err != nil || ok) {
            return err;
        }

        if (backoff.Steps == 1) {
            break;
        }

        var waitBeforeRetry = Ꮡbackoff.Step();
        var selᴛ5 = ctx.Done();
        var selᴛ6 = time.After(waitBeforeRetry);
        switch (select(ᐸꟷ(selᴛ5, ꓸꓸꓸ), ᐸꟷ(selᴛ6, ꓸꓸꓸ))) {
        case 0 when selᴛ5.ꟷᐳ(out _): {
            return ctx.Err();
        }
        case 1 when selᴛ6.ꟷᐳ(out _): {
            break;
        }}
    }

    return ErrWaitTimeout;
}

} // end wait_package
