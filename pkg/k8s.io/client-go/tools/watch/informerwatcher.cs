/*
Copyright 2017 The Kubernetes Authors.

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

using sync = sync_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using wait = global::go.k8s.io.apimachinery.pkg.util.wait_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using Δcache = global::go.k8s.io.client_go.tools.cache_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using context = context_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;
using time = time_package;

partial class watch_package {

internal static ж<eventProcessor> newEventProcessor(channel/*<-*/<watch.Event> @out) {
    return Ꮡ(new eventProcessor(
        @out: @out,
        cond: sync.NewCond(new sync.MutexжLocker(Ꮡ(new sync.Mutex()))),
        done: new channel<EmptyStruct>(0)
    ));
}

partial struct eventProcessor {
    internal channel/*<-*/<watch.Event> @out = channel/*<-*/<watch.Event>.SendOnly;
    internal ж<sync.Cond> cond;
    internal slice<watch.Event> buff;
    internal channel<EmptyStruct> done;
}

internal static void run⁔(/*this*/ ж<eventProcessor> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    for (;;) {
        var batch = Ꮡe.takeBatch();
        e.writeBatch(batch);
        if (e.stopped()) {
            return;
        }
    }
}

internal static slice<watch.Event> takeBatch⁔(/*this*/ ж<eventProcessor> Ꮡe) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    e.cond.L.Lock();
    defer(Ꮡe.Value.cond.L.Unlock, ref ᒐ);

    while (len(e.buff) == 0 && !e.stopped()) {
        e.cond.Wait();
    }

    var batch = e.buff;
    e.buff = default;
    return batch;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static void writeBatch⁔(/*this*/ ref eventProcessor e, slice<watch.Event> events) {
    foreach (var (_, @event) in range(events)) {
        var selᴛ1 = e.@out.ᐸꟷ(@event, ꓸꓸꓸ);
        var selᴛ2 = e.done;
        switch (select(selᴛ1, ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
        case 0: {
            break;
        }
        case 1 when selᴛ2.ꟷᐳ(out _): {
            return;
        }}
    }
}

internal static void push⁔(/*this*/ ж<eventProcessor> Ꮡe, watch.Event @event) { GoFrame ᒐ = default; try {
    ref var e = ref Ꮡe.DerefOrNull();

    e.cond.L.Lock();
    defer(Ꮡe.Value.cond.L.Unlock, ref ᒐ);
    defer(Ꮡe.Value.cond.Signal, ref ᒐ);
    e.buff = append(e.buff, @event);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static bool stopped⁔(/*this*/ ref eventProcessor e) {
    var selᴛ3 = e.done;
    switch (builtin.trySelect(ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
    case 0 when selᴛ3.ꟷᐳ(out _): {
        return true;
    }
    default: {
        return false;
    }}
}

internal static void stop⁔(/*this*/ ref eventProcessor e) {
    close(e.done);
    e.cond.Signal();
}

public static (Δcache.Indexer, Δcache.Controller, watch.Interface, /*<-*/channel<EmptyStruct>) NewIndexerInformerWatcher(Δcache.ListerWatcher lw, runtime.Object objType) {
    return NewIndexerInformerWatcherWithLogger(klog.Background(), lw, objType);
}

public static partial (Δcache.Indexer, Δcache.Controller, watch.Interface, /*<-*/channel<EmptyStruct>) NewIndexerInformerWatcherWithLogger(logr.Logger logger, Δcache.ListerWatcher lw, runtime.Object objType) {
    var ch = new channel<watch.Event>(0);
    var w = watch.NewProxyWatcher(ch);
    var e = newEventProcessor(ch.AsSendOnly());

        var eʗ1 = e;

        var eʗ2 = e;

        var eʗ3 = e;
    var (indexer, informer) = Δcache.NewIndexerInformer(lw, objType, 0, new Δcache.ResourceEventHandlerFuncs(
        AddFunc: [GoFunc("NewIndexerInformerWatcherWithLogger.func1")] (any obj) => {
            eʗ1.push(new watch.Event(
                Type: watch.Added,
                Object: obj._<runtime.Object>()
            ));
        },
        UpdateFunc: [GoFunc("NewIndexerInformerWatcherWithLogger.func2")] (any old, any @new) => {
            eʗ2.push(new watch.Event(
                Type: watch.Modified,
                Object: @new._<runtime.Object>()
            ));
        },
        DeleteFunc: [GoFunc("NewIndexerInformerWatcherWithLogger.func3")] (any obj) => {
            var (staleObj, stale) = obj._<Δcache.DeletedFinalStateUnknown>(ᐧ);
            if (stale) {
                obj = staleObj.Obj;
            }

            eʗ3.push(new watch.Event(
                Type: watch.Deleted,
                Object: obj._<runtime.Object>()
            ));
        }
    ), new Δcache.Indexers(new map<@string, Δcache.IndexFunc>{}));

    var eʗ4 = e;
    goǃ(eʗ4.run);

    var doneCh = new channel<EmptyStruct>(0);
    var doneChʗ1 = doneCh;
    var eʗ5 = e;
    var informerʗ1 = informer;
    var loggerʗ1 = logger;
    var wʗ1 = w;
    goǃ([GoFunc("NewIndexerInformerWatcherWithLogger.func4")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => close(ᴛ1), doneChʗ1, ref ᒐ);
        var eʗ6 = eʗ5;
        defer(eʗ6.stop, ref ᒐ);
        var ctx = wait.ContextForChannel(wʗ1.StopChan());
        ctx = klog.NewContext(ctx, loggerʗ1);
        informerʗ1.RunWithContext(ctx);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    return (indexer, informer, new watch.ProxyWatcherжInterface(w), doneCh.AsRecvOnly());
}

} // end watch_package
