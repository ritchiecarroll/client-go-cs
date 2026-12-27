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

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using sync = sync_package;
using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class watch_package {

partial struct FullChannelBehavior /*num:nint*/;

public static FullChannelBehavior WaitIfChannelFull => /* iota */ 0;
public static FullChannelBehavior DropIfChannelFull => 1;

internal static UntypedInt incomingQueueLength => 25;

partial struct Broadcaster {
    internal map<int64, ж<broadcasterWatcher>> watchers;
    internal int64 nextWatcher;
    internal sync.WaitGroup distributing;
    internal sync.Mutex incomingBlock;
    internal channel<Event> incoming;
    internal channel<EmptyStruct> stopped;
    internal nint watchQueueLength;
    internal FullChannelBehavior fullChannelBehavior;
}

public static partial ж<Broadcaster> NewBroadcaster(nint queueLength, FullChannelBehavior fullChannelBehavior) {
    var m = Ꮡ(new Broadcaster(
        watchers: new map<int64, ж<broadcasterWatcher>>{},
        incoming: new channel<Event>(incomingQueueLength),
        stopped: new channel<EmptyStruct>(0),
        watchQueueLength: queueLength,
        fullChannelBehavior: fullChannelBehavior
    ));
    m.Ꮡdistributing.Add(1);
    var mʗ1 = m;
    goǃ(mʗ1.loop);
    return m;
}

public static partial ж<Broadcaster> NewLongQueueBroadcaster(nint queueLength, FullChannelBehavior fullChannelBehavior) {
    var m = Ꮡ(new Broadcaster(
        watchers: new map<int64, ж<broadcasterWatcher>>{},
        incoming: new channel<Event>(queueLength),
        stopped: new channel<EmptyStruct>(0),
        watchQueueLength: queueLength,
        fullChannelBehavior: fullChannelBehavior
    ));
    m.Ꮡdistributing.Add(1);
    var mʗ1 = m;
    goǃ(mʗ1.loop);
    return m;
}

internal static readonly @string internalRunFunctionMarker = "internal-do-function"u8;

internal delegate void functionFakeRuntimeObject();

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ functionFakeRuntimeObject obj) {
    return schema.EmptyObjectKind;
}
internal static Δruntime.Object DeepCopyObject⁔(/*this*/ functionFakeRuntimeObject obj) {
    if (obj == nil) {
        return default;
    }
    return new functionFakeRuntimeObjectᴠObject(obj);
}

internal static void blockQueue⁔(/*this*/ ж<Broadcaster> Ꮡm, Action f) { GoFrame ᒐ = default; try {
    ref var m = ref Ꮡm.DerefOrNull();

    m.incomingBlock.Lock();
    defer(Ꮡm.ᏑincomingBlock.Unlock, ref ᒐ);
    var selᴛ1 = m.stopped;
    switch (builtin.trySelect(ᐸꟷ(selᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        return;
    }
    default: {
        break;
    }}
    ref var wg = ref heap(new sync.WaitGroup(), out var Ꮡwg);
    Ꮡwg.Add(1);
    m.incoming.ᐸꟷ(new Event(
        Type: internalRunFunctionMarker,
        Object: new functionFakeRuntimeObjectᴠObject(new functionFakeRuntimeObject([GoFunc("(*Broadcaster).blockQueue.func1")] () => { GoFrame ᒐ = default; try {
            defer(Ꮡwg.Done, ref ᒐ);
            f();
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }))
    ));
    Ꮡwg.Wait();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static (Interface, error) Watch⁔(/*this*/ ж<Broadcaster> Ꮡm) {
    ref var w = ref heap<ж<broadcasterWatcher>>(out var Ꮡw);
    Ꮡm.blockQueue([GoFunc("(*Broadcaster).Watch.func1")] () => {
        ref var id = ref heap<int64>(Ꮡm.Value.nextWatcher, out var Ꮡid);
        Ꮡm.Value.nextWatcher++;
        Ꮡw.ValueSlot = Ꮡ(new broadcasterWatcher(
            result: new channel<Event>(Ꮡm.Value.watchQueueLength),
            stopped: new channel<EmptyStruct>(0),
            id: id,
            m: Ꮡm
        ));
        Ꮡm.Value.watchers[id] = Ꮡw.ValueSlot;
    });
    if (w == nil) {
        return (default, fmt.Errorf("broadcaster already stopped"u8));
    }
    return (new broadcasterWatcherжInterface(w), default);
}

internal static (Interface, error) WatchWithPrefix⁔(/*this*/ ж<Broadcaster> Ꮡm, slice<Event> queuedEvents) {
    ref var w = ref heap<ж<broadcasterWatcher>>(out var Ꮡw);
    var queuedEventsʗ1 = queuedEvents;
    Ꮡm.blockQueue([GoFunc("(*Broadcaster).WatchWithPrefix.func1")] () => {
        ref var id = ref heap<int64>(Ꮡm.Value.nextWatcher, out var Ꮡid);
        Ꮡm.Value.nextWatcher++;
        nint length = Ꮡm.Value.watchQueueLength;
        nint n = len(queuedEventsʗ1) + 1; if (n > length) {
            length = n;
        }
        Ꮡw.ValueSlot = Ꮡ(new broadcasterWatcher(
            result: new channel<Event>(length),
            stopped: new channel<EmptyStruct>(0),
            id: id,
            m: Ꮡm
        ));
        Ꮡm.Value.watchers[id] = Ꮡw.ValueSlot;
        foreach (var (_, e) in range(queuedEventsʗ1)) {
            Ꮡw.ValueSlot.result.ᐸꟷ(e);
        }
    });
    if (w == nil) {
        return (default, fmt.Errorf("broadcaster already stopped"u8));
    }
    return (new broadcasterWatcherжInterface(w), default);
}

internal static void stopWatching⁔(/*this*/ ж<Broadcaster> Ꮡm, int64 id) {
    Ꮡm.blockQueue([GoFunc("(*Broadcaster).stopWatching.func1")] () => {
        var (w, ok) = Ꮡm.Value.watchers[id, ꟷ];
        if (!ok) {
            return;
        }
        delete(Ꮡm.Value.watchers, id);
        close(w.result);
    });
}

internal static void closeAll⁔(/*this*/ ref Broadcaster m) {
    foreach (var (_, w) in m.watchers) {
        close(w.result);
    }
    m.watchers = new map<int64, ж<broadcasterWatcher>>{};
}

internal static error Action⁔(/*this*/ ж<Broadcaster> Ꮡm, EventType action, Δruntime.Object obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    m.incomingBlock.Lock();
    /* defer m.incomingBlock.Unlock() */ ᒐd1 = true;
    var selᴛ2 = m.stopped;
    switch (builtin.trySelect(ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
    case 0 when selᴛ2.ꟷᐳ(out _): {
        return fmt.Errorf("broadcaster already stopped"u8);
    }
    default: {
        break;
    }}

    m.incoming.ᐸꟷ(new Event(action, obj));
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.DerefOrNull().incomingBlock.Unlock(); ᒐ.Run(); } }

internal static (bool, error) ActionOrDrop⁔(/*this*/ ж<Broadcaster> Ꮡm, EventType action, Δruntime.Object obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var m = ref Ꮡm.DerefOrNull();

    m.incomingBlock.Lock();
    /* defer m.incomingBlock.Unlock() */ ᒐd1 = true;

    var selᴛ3 = m.stopped;
    switch (builtin.trySelect(ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
    case 0 when selᴛ3.ꟷᐳ(out _): {
        return (false, fmt.Errorf("broadcaster already stopped"u8));
    }
    default: {
        break;
    }}

    var selᴛ4 = m.incoming.ᐸꟷ(new Event(action, obj), ꓸꓸꓸ);
    switch (builtin.trySelect(selᴛ4)) {
    case 0: {
        return (true, default);
    }
    default: {
        return (false, default);
    }}
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡm.DerefOrNull().incomingBlock.Unlock(); ᒐ.Run(); } }

internal static void Shutdown⁔(/*this*/ ж<Broadcaster> Ꮡm) {
    Ꮡm.blockQueue([GoFunc("(*Broadcaster).Shutdown.func1")] () => {
        close(Ꮡm.Value.stopped);
        close(Ꮡm.Value.incoming);
    });
    Ꮡm.Ꮡdistributing.Wait();
}

internal static void loop⁔(/*this*/ ж<Broadcaster> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    foreach (var @event in m.incoming) {
        if (@event.Type == ((EventType)internalRunFunctionMarker)) {
            @event.Object._ᶠ<Δruntime.Object, functionFakeRuntimeObject>()();
            continue;
        }
        m.distribute(@event);
    }
    m.closeAll();
    Ꮡm.Ꮡdistributing.Done();
}

internal static void distribute⁔(/*this*/ ref Broadcaster m, Event @event) {
    if (m.fullChannelBehavior == DropIfChannelFull) {
        foreach (var (_, w) in m.watchers) {
            var selᴛ5 = w.result.ᐸꟷ(@event, ꓸꓸꓸ);
            var selᴛ6 = w.stopped;
            switch (builtin.trySelect(selᴛ5, ᐸꟷ(selᴛ6, ꓸꓸꓸ))) {
            case 0: {
                break;
            }
            case 1 when selᴛ6.ꟷᐳ(out _): {
                break;
            }
            default: {
                break;
            }}
        }
    } else {
        foreach (var (_, w) in m.watchers) {
            var selᴛ7 = w.result.ᐸꟷ(@event, ꓸꓸꓸ);
            var selᴛ8 = w.stopped;
            switch (select(selᴛ7, ᐸꟷ(selᴛ8, ꓸꓸꓸ))) {
            case 0: {
                break;
            }
            case 1 when selᴛ8.ꟷᐳ(out _): {
                break;
            }}
        }
    }
}

partial struct broadcasterWatcher {
    internal channel<Event> result;
    internal channel<EmptyStruct> stopped;
    internal sync.Once stop;
    internal int64 id;
    internal ж<Broadcaster> m;
}

internal static /*<-*/channel<Event> ResultChan⁔(/*this*/ ref broadcasterWatcher mw) {
    return mw.result.AsRecvOnly();
}

internal static void Stop⁔(/*this*/ ж<broadcasterWatcher> Ꮡmw) {
    Ꮡmw.Ꮡstop.Do([GoFunc("(*broadcasterWatcher).Stop.func1")] () => {
        close(Ꮡmw.Value.stopped);
        Ꮡmw.Value.m.stopWatching(Ꮡmw.Value.id);
    });
}

} // end watch_package
