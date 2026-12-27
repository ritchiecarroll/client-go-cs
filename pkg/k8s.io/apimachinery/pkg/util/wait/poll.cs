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
using time = time_package;
using System.Runtime.CompilerServices;

partial class wait_package {

public static error PollUntilContextCancel(context.Context ctx, time.Duration interval, bool immediate, ConditionWithContextFunc condition) {
    return loopConditionUntilContext(ctx, new Backoff(Duration: interval).Timer(), immediate, false, condition);
}

public static error PollUntilContextTimeout(context.Context ctx, time.Duration interval, time.Duration timeout, bool immediate, ConditionWithContextFunc condition) { GoFrame ᒐ = default; try {
    var (deadlineCtx, deadlineCancel) = context.WithTimeout(ctx, timeout);
    var deadlineCancelʗ1 = deadlineCancel;
    defer(() => deadlineCancelʗ1(), ref ᒐ);
    return loopConditionUntilContext(deadlineCtx, new Backoff(Duration: interval).Timer(), immediate, false, condition);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static error Poll(time.Duration interval, time.Duration timeout, ConditionFunc condition) {
    return PollWithContext(context.Background(), interval, timeout, condition.WithContext());
}

public static error PollWithContext(context.Context ctx, time.Duration interval, time.Duration timeout, ConditionWithContextFunc condition) {
    return poll(ctx, false, poller(interval, timeout), condition);
}

public static error PollUntil(time.Duration interval, ConditionFunc condition, /*<-*/channel<EmptyStruct> stopCh) {
    return PollUntilWithContext(ContextForChannel(stopCh), interval, condition.WithContext());
}

public static error PollUntilWithContext(context.Context ctx, time.Duration interval, ConditionWithContextFunc condition) {
    return poll(ctx, false, poller(interval, 0), condition);
}

public static error PollInfinite(time.Duration interval, ConditionFunc condition) {
    return PollInfiniteWithContext(context.Background(), interval, condition.WithContext());
}

public static error PollInfiniteWithContext(context.Context ctx, time.Duration interval, ConditionWithContextFunc condition) {
    return poll(ctx, false, poller(interval, 0), condition);
}

public static error PollImmediate(time.Duration interval, time.Duration timeout, ConditionFunc condition) {
    return PollImmediateWithContext(context.Background(), interval, timeout, condition.WithContext());
}

public static error PollImmediateWithContext(context.Context ctx, time.Duration interval, time.Duration timeout, ConditionWithContextFunc condition) {
    return poll(ctx, true, poller(interval, timeout), condition);
}

public static error PollImmediateUntil(time.Duration interval, ConditionFunc condition, /*<-*/channel<EmptyStruct> stopCh) {
    return PollImmediateUntilWithContext(ContextForChannel(stopCh), interval, condition.WithContext());
}

public static error PollImmediateUntilWithContext(context.Context ctx, time.Duration interval, ConditionWithContextFunc condition) {
    return poll(ctx, true, poller(interval, 0), condition);
}

public static error PollImmediateInfinite(time.Duration interval, ConditionFunc condition) {
    return PollImmediateInfiniteWithContext(context.Background(), interval, condition.WithContext());
}

public static error PollImmediateInfiniteWithContext(context.Context ctx, time.Duration interval, ConditionWithContextFunc condition) {
    return poll(ctx, true, poller(interval, 0), condition);
}

internal static error poll(context.Context ctx, bool immediate, waitWithContextFunc wait, ConditionWithContextFunc condition) {
    if (immediate) {
        var (done, err) = runConditionWithCrashProtectionWithContext(ctx, condition);
        if (err != nil) {
            return err;
        }
        if (done) {
            return default;
        }
    }

    var selᴛ9 = ctx.Done();
    switch (builtin.trySelect(ᐸꟷ(selᴛ9, ꓸꓸꓸ))) {
    case 0 when selᴛ9.ꟷᐳ(out _): {
        return ErrWaitTimeout;
    }
    default: {
        return waitForWithContext(ctx, wait, condition);
    }}
}

internal static waitWithContextFunc poller(time.Duration interval, time.Duration timeout) {
    return new waitWithContextFunc([MethodImpl(MethodImplOptions.NoInlining), GoFunc("poller.func1")] (context.Context ctx) => {
        var ch = new channel<EmptyStruct>(0);

        var chʗ1 = ch;
        goǃ([GoFunc("poller.func1.1")] () => { GoFrame ᒐ = default; try {
            defer(ᴛ1 => close(ᴛ1), chʗ1, ref ᒐ);

            var tick = time.NewTicker(interval);
            var tickʗ1 = tick;
            defer(tickʗ1.Stop, ref ᒐ);

            /*<-*/channel<time.Time> after = /*<-*/channel<time.Time>.RecvOnly;
            if (timeout != 0) {
                var timer = time.NewTimer(timeout);
                after = timer.C;
                var timerʗ1 = timer;
                defer(() => timerʗ1.Stop(), ref ᒐ);
            }

            for (;;) {
                var selᴛ10 = tick.C;
                var afterᴛ1 = after;
                var selᴛ12 = ctx.Done();
                switch (select(ᐸꟷ(selᴛ10, ꓸꓸꓸ), ᐸꟷ(afterᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ12, ꓸꓸꓸ))) {
                case 0 when selᴛ10.ꟷᐳ(out _): {
                    var chᴛ1 = chʗ1.ᐸꟷ(new EmptyStruct(), ꓸꓸꓸ);
                    switch (builtin.trySelect(chᴛ1)) {
                    case 0: {
                        break;
                    }
                    default: {
                        break;
                    }}
                    break;
                }
                case 1 when afterᴛ1.ꟷᐳ(out _): {
                    return;
                }
                case 2 when selᴛ12.ꟷᐳ(out _): {
                    return;
                }}
            }
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

        return ch.AsRecvOnly();
    });
}

} // end wait_package
