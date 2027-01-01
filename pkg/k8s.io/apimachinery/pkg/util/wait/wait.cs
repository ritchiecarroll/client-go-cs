/*
Copyright 2014 The Kubernetes Authors.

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
using rand = go.math.rand_package;
using sync = sync_package;
using time = time_package;
using runtime = go.k8s.io.apimachinery.pkg.util.runtime_package;
using go.k8s.io.apimachinery.pkg.util;
using go.math;

partial class wait_package {

public static readonly ж<time.Duration> ᏑForeverTestTimeout = new StaticBox<time.Duration>((time.Duration)(30000000000L));
public static ref time.Duration ForeverTestTimeout => ref ((StaticBox<time.Duration>)ᏑForeverTestTimeout).ValueSlot;

public static readonly ж</*<-*/channel<EmptyStruct>> ᏑNeverStop = new StaticBox</*<-*/channel<EmptyStruct>>(new channel<EmptyStruct>(0).AsRecvOnly());
public static ref /*<-*/channel<EmptyStruct> NeverStop => ref ((StaticBox</*<-*/channel<EmptyStruct>>)ᏑNeverStop).ValueSlot;

partial struct Group {
    internal sync.WaitGroup wg;
}

internal static void Wait⁔(/*this*/ ж<Group> Ꮡg) {
    Ꮡg.Ꮡwg.Wait();
}

internal static void StartWithChannel⁔(/*this*/ ж<Group> Ꮡg, /*<-*/channel<EmptyStruct> stopCh, Action</*<-*/channel<EmptyStruct>> f) {
    var stopChʗ1 = stopCh;
    Ꮡg.Start([GoFunc("(*Group).StartWithChannel.func1")] () => {
        f(stopChʗ1);
    });
}

internal static void StartWithContext⁔(/*this*/ ж<Group> Ꮡg, context.Context ctx, Action<context.Context> f) {
    Ꮡg.Start([GoFunc("(*Group).StartWithContext.func1")] () => {
        f(ctx);
    });
}

internal static partial void Start⁔(/*this*/ ж<Group> Ꮡg, Action f) {
    Ꮡg.Ꮡwg.Add(1);
    goǃ([GoFunc("(*Group).Start.func1")] () => { GoFrame ᒐ = default; try {
        defer(Ꮡg.Ꮡwg.Done, ref ᒐ);
        f();
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
}

public static void Forever(Action f, time.Duration period) {
    Until(f, period, NeverStop);
}

internal static Func<float64> jitterRand = rand.Float64;

public static partial time.Duration Jitter(time.Duration duration, float64 maxFactor) {
    if (maxFactor <= 0.0D) {
        maxFactor = 1.0D;
    }
    var wait = duration + ((time.Duration)trunc<int64>(jitterRand() * maxFactor * (float64)duration));
    return wait;
}

public delegate (bool done, error err) ConditionFunc();

public delegate (bool done, error err) ConditionWithContextFunc(context.Context _);

internal static ConditionWithContextFunc WithContext⁔(/*this*/ ConditionFunc cf) {
    return [GoFunc("ConditionFunc.WithContext.func1")] (context.Context _) => {
        return cf();
    };
}

public static context.Context ContextForChannel(/*<-*/channel<EmptyStruct> parentCh) {
    return new channelContext(stopCh: parentCh);
}

internal static context.Context _ᴛ1ʗ = new channelContext();

partial struct channelContext {
    internal /*<-*/channel<EmptyStruct> stopCh = /*<-*/channel<EmptyStruct>.RecvOnly;
}

internal static /*<-*/channel<EmptyStruct> Done⁔(/*this*/ channelContext c) { return c.stopCh; }
internal static error Err⁔(/*this*/ channelContext c) {
    var selᴛ14 = c.stopCh;
    switch (builtin.trySelect(ᐸꟷ(selᴛ14, ꓸꓸꓸ))) {
    case 0 when selᴛ14.ꟷᐳ(out _): {
        return context.Canceled;
    }
    default: {
        return default;
    }}
}
internal static (time.Time, bool) Deadline⁔(/*this*/ channelContext c) { return (new time.Time(), false); }
internal static any Value⁔(/*this*/ channelContext c, any key) { return default; }

internal static (bool, error) runConditionWithCrashProtection(ConditionFunc condition) { GoFrame ᒐ = default; try {
    defer(() => runtime.HandleCrash(), ref ᒐ);
    return condition();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static (bool, error) runConditionWithCrashProtectionWithContext(context.Context ctx, ConditionWithContextFunc condition) { GoFrame ᒐ = default; try {
    defer(ᴛ1 => runtime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);
    return condition(ctx);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

[GoDescriptorType(Self = typeof(Func<global::go.golib.RecvChanᴅ<EmptyStruct>, global::go.golib.RecvChanᴅ<EmptyStruct>>))] internal delegate /*<-*/channel<EmptyStruct> waitFunc(/*<-*/channel<EmptyStruct> done);

internal static waitWithContextFunc WithContext⁔(/*this*/ waitFunc w) {
    return [GoFunc("waitFunc.WithContext.func1")] (context.Context ctx) => w(ctx.Done());
}

[GoDescriptorType(Self = typeof(Func<context.Context, global::go.golib.RecvChanᴅ<EmptyStruct>>))] internal delegate /*<-*/channel<EmptyStruct> waitWithContextFunc(context.Context ctx);

internal static error waitForWithContext(context.Context ctx, waitWithContextFunc wait, ConditionWithContextFunc fn) { GoFrame ᒐ = default; try {
    var (waitCtx, cancel) = context.WithCancel(context.Background());
    defer(ᴛ0 => ᴛ0(), cancel, ref ᒐ);
    var c = wait(waitCtx);
    for (;;) {
        var cᴛ1 = c;
        var selᴛ16 = ctx.Done();
        switch (select(ᐸꟷ(cᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ16, ꓸꓸꓸ))) {
        case 0 when cᴛ1.ꟷᐳ(out var _, out var open): {
            var (ok, err) = runConditionWithCrashProtectionWithContext(ctx, fn);
            if (err != nil) {
                return err;
            }
            if (ok) {
                return default;
            }
            if (!open) {
                return ErrWaitTimeout;
            }
            break;
        }
        case 1 when selᴛ16.ꟷᐳ(out _): {
            return ErrWaitTimeout;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end wait_package
