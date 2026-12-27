/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using context = context_package;
using errors = errors_package;
using fmt = fmt_package;
using time = time_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using Δcache = global::go.k8s.io.client_go.tools.cache_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using ꓸꓸꓸConditionFunc = variadic<watch_package.ConditionFunc>;

partial class watch_package {

public delegate (bool, error) PreconditionFunc(Δcache.Store store);

public delegate (bool, error) ConditionFunc(watch.Event @event);

public static error ErrWatchClosed = errors.New("watch closed before UntilWithoutRetry timeout");

public static (ж<watch.Event>, error) UntilWithoutRetry(context.Context ctx, watch.Interface watcher, params ꓸꓸꓸConditionFunc conditionsʗp) { GoFrame ᒐ = default; try {
    var conditions = conditionsʗp.sslice();

    var ch = watcher.ResultChan();
    defer(watcher.Stop, ref ᒐ);
    ж<watch.Event> lastEvent = default;
    foreach (var (_, condition) in range(conditions)) {
        if (lastEvent != nil) {
            var (done, err) = condition(lastEvent.Value);
            if (err != nil) {
                return (lastEvent, err);
            }
            if (done) {
                continue;
            }
        }
ConditionSucceeded:
        for (;;) {
            var chᴛ1 = ch;
            var selᴛ11 = ctx.Done();
            switch (select(ᐸꟷ(chᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ11, ꓸꓸꓸ))) {
            case 0 when chᴛ1.ꟷᐳ(out var eventᴛ1, out var ok): {
                ref var @event = ref heap(eventᴛ1, out var Ꮡevent);
                if (!ok) {
                    return (lastEvent, ErrWatchClosed);
                }
                lastEvent = Ꮡevent;

                var (done, err) = condition(@event);
                if (err != nil) {
                    return (lastEvent, err);
                }
                if (done) {
                    goto break_ConditionSucceeded;
                }
                break;
            }
            case 1 when selᴛ11.ꟷᐳ(out _): {
                return (lastEvent, wait.ErrorInterrupted(default));
            }}
continue_ConditionSucceeded:;
        }
break_ConditionSucceeded:;
    }
    return (lastEvent, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (ж<watch.Event>, error) Until(context.Context ctx, @string initialResourceVersion, Δcache.Watcher watcherClient, params ꓸꓸꓸConditionFunc conditionsʗp) {
    var conditions = conditionsʗp;

    var (w, err) = NewRetryWatcherWithContext(ctx, initialResourceVersion, Δcache.ToWatcherWithContext(watcherClient));
    if (err != nil) {
        return (default, err);
    }

    return UntilWithoutRetry(ctx, new RetryWatcherжInterface(w), conditions.ꓸꓸꓸ);
}

public static (ж<watch.Event>, error) UntilWithSync(context.Context ctx, Δcache.ListerWatcher lw, runtime.Object objType, PreconditionFunc precondition, params ꓸꓸꓸConditionFunc conditionsʗp) { GoFrame ᒐ = default; try {
    var conditions = conditionsʗp;

    var (indexer, informer, watcher, done) = NewIndexerInformerWatcherWithLogger(klog.FromContext(ctx), lw, objType);
    var doneʗ1 = done;
    defer([GoFunc("UntilWithSync.func1")] () => {
        ᐸꟷ(doneʗ1);
    }, ref ᒐ);
    defer(watcher.Stop, ref ᒐ);

    if (precondition != nil) {
        if (!Δcache.WaitForCacheSync(ctx.Done(), new Δcache.InformerSynced(informer.HasSynced))) {
            return (default, fmt.Errorf("UntilWithSync: unable to sync caches: %w"u8, ctx.Err()));
        }

        var (doneΔ1, err) = precondition(indexer);
        if (err != nil) {
            return (default, err);
        }

        if (doneΔ1) {
            return (default, default);
        }
    }

    return UntilWithoutRetry(ctx, watcher, conditions.ꓸꓸꓸ);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

public static (context.Context, context.CancelFunc) ContextWithOptionalTimeout(context.Context parent, time.Duration timeout) {
    if (timeout < 0) {
        klog.FromContext(parent).Error(default, "Timeout for context shall not be negative");
        timeout = 0;
    }

    if (timeout == 0) {
        return context.WithCancel(parent);
    }

    return context.WithTimeout(parent, timeout);
}

} // end watch_package
