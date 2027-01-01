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
using sync = sync_package;
using time = time_package;
using clock = go.k8s.io.utils.clock_package;
using go.k8s.io.utils;

partial class wait_package {

public delegate time.Duration DelayFunc();

internal static Timer Timer⁔(/*this*/ DelayFunc fn, clock.Clock c) {
    return new variableTimerжTimer(Ꮡ(new variableTimer(fn: fn, @new: c.NewTimer)));
}

internal static error Until⁔(/*this*/ DelayFunc fn, context.Context ctx, bool immediate, bool sliding, ConditionWithContextFunc condition) {
    var internalClockʗ1 = internalClock;
    return loopConditionUntilContext(ctx, new variableTimerжTimer(Ꮡ(new variableTimer(fn: fn, @new: [GoWrapper("RealClock.NewTimer-fm", "k8s.io/utils/clock")] (time.Duration p1) => internalClockʗ1.NewTimer(p1)))), immediate, sliding, condition);
}

internal static DelayFunc Concurrent⁔(/*this*/ DelayFunc fn) {
    ref var @lock = ref heap(new sync.Mutex(), out var Ꮡlock);
    return [GoFunc("DelayFunc.Concurrent.func1")] () => { GoFrame ᒐ = default; try {
        Ꮡlock.Lock();
        defer(Ꮡlock.Unlock, ref ᒐ);
        return fn();
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } };
}

} // end wait_package
