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
using fmt = fmt_package;
using sync = sync_package;

partial class waitgroup_package {

partial interface RateLimiter {
    error Wait(context.Context ctx);
}

public delegate (RateLimiter, context.Context, context.CancelFunc) RateLimiterFactoryFunc(nint count);

partial struct RateLimitedSafeWaitGroup {
    internal sync.WaitGroup wg;
    internal RateLimiter limiter;
    internal context.Context stopCtx;
    internal sync.Mutex mu;
    internal bool wait;
    internal nint count;
}

internal static error Add⁔(/*this*/ ж<RateLimitedSafeWaitGroup> Ꮡwg, nint delta) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var wg = ref Ꮡwg.DerefOrNull();

    wg.mu.Lock();
    /* defer wg.mu.Unlock() */ ᒐd1 = true;

    if (wg.wait && delta > 0) {
        return fmt.Errorf("add with positive delta after Wait is forbidden"u8);
    }
    Ꮡwg.Ꮡwg.Add(delta);
    wg.count += delta;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡwg.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static void Done⁔(/*this*/ ж<RateLimitedSafeWaitGroup> Ꮡwg) { GoFrame ᒐ = default; try {
    ref var wg = ref Ꮡwg.DerefOrNull();

    ref var limiter = ref heap<RateLimiter>(out var Ꮡlimiter);
    func([GoFunc("(*RateLimitedSafeWaitGroup).Done.func1")] () => { GoFrame ᒐ = default; try {
        Ꮡwg.Value.mu.Lock();
        defer(Ꮡwg.Ꮡmu.Unlock, ref ᒐ);

        Ꮡwg.Value.count -= 1;
        if (Ꮡwg.Value.wait) {
            Ꮡlimiter.ValueSlot = Ꮡwg.Value.limiter;
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();

    defer(Ꮡwg.Ꮡwg.Done, ref ᒐ);
    if (limiter != nil) {
        limiter.Wait(wg.stopCtx);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial (nint, nint, error) Wait⁔(/*this*/ ж<RateLimitedSafeWaitGroup> Ꮡwg, RateLimiterFactoryFunc limiterFactory) { GoFrame ᒐ = default; try {
    ref var wg = ref Ꮡwg.DerefOrNull();

    if (limiterFactory == nil) {
        return (0, 0, fmt.Errorf("rate limiter factory must be specified"u8));
    }

    ref var cancel = ref heap<context.CancelFunc>(out var Ꮡcancel);
    nint countNow = default, countAfter = default;
    func([GoFunc("(*RateLimitedSafeWaitGroup).Wait.func1")] () => { GoFrame ᒐ = default; try {
        Ꮡwg.Value.mu.Lock();
        defer(Ꮡwg.Ꮡmu.Unlock, ref ᒐ);

        (Ꮡwg.Value.limiter, Ꮡwg.Value.stopCtx, Ꮡcancel.ValueSlot) = limiterFactory(Ꮡwg.Value.count);
        countNow = Ꮡwg.Value.count;
        Ꮡwg.Value.wait = true;
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();

    defer(ᴛ0 => ᴛ0(), Ꮡcancel.ValueSlot, ref ᒐ);
    var waitDoneCh = new channel<EmptyStruct>(0);
    var waitDoneChʗ1 = waitDoneCh;
    goǃ([GoFunc("(*RateLimitedSafeWaitGroup).Wait.func2")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => close(ᴛ1), waitDoneChʗ1, ref ᒐ);
        Ꮡwg.Ꮡwg.Wait();
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    error err = default;
    var selᴛ1 = wg.stopCtx.Done();
    var waitDoneChᴛ1 = waitDoneCh;
    switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(waitDoneChᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        err = wg.stopCtx.Err();
        break;
    }
    case 1 when waitDoneChᴛ1.ꟷᐳ(out _): {
        break;
    }}

    func([GoFunc("(*RateLimitedSafeWaitGroup).Wait.func3")] () => { GoFrame ᒐ = default; try {
        Ꮡwg.Value.mu.Lock();
        defer(Ꮡwg.Ꮡmu.Unlock, ref ᒐ);

        countAfter = Ꮡwg.Value.count;
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } })();
    return (countNow, countAfter, err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end waitgroup_package
