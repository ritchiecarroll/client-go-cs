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
using klog = global::go.k8s.io.klog.v2.klog_package;
using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ptr = global::go.k8s.io.utils.ptr_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using logr = github.com.go_logr.logr_package;

partial class watch_package {

partial interface Interface {
    void Stop();
    /*<-*/channel<Event> ResultChan();
}

partial struct EventType /*@string*/;

public static readonly EventType Added = "ADDED"u8;
public static readonly EventType Modified = "MODIFIED"u8;
public static readonly EventType Deleted = "DELETED"u8;
public static readonly EventType Bookmark = "BOOKMARK"u8;
public static readonly EventType Error = "ERROR"u8;

public static readonly ж<int32> ᏑDefaultChanSize = new StaticBox<int32>(100);
public static ref int32 DefaultChanSize => ref ((StaticBox<int32>)ᏑDefaultChanSize).ValueSlot;

partial struct Event {
    public EventType Type;
    public Δruntime.Object Object;
}

partial struct emptyWatch /*chan Event*/;

public static Interface NewEmptyWatch() {
    var ch = new channel<Event>(0);
    close(ch);
    return ((emptyWatch)ch);
}

internal static void Stop⁔(/*this*/ emptyWatch w) {
}

internal static /*<-*/channel<Event> ResultChan⁔(/*this*/ emptyWatch w) {
    return ((channel<Event>)w).AsRecvOnly();
}

partial struct FakeWatcher {
    internal logr.Logger logger;
    internal channel<Event> result;
    internal bool stopped;
    /*embed*/ public sync_package.Mutex Mutex;
}

internal static Interface _ᴛ2ʗ = new FakeWatcherжInterface(Ꮡ(new FakeWatcher()));

public static ж<FakeWatcher> NewFake() {
    return NewFakeWithOptions(new FakeOptions());
}

public static ж<FakeWatcher> NewFakeWithChanSize(nint size, bool blocking) {
    return NewFakeWithOptions(new FakeOptions(ChannelSize: size));
}

public static ж<FakeWatcher> NewFakeWithOptions(FakeOptions options) {
    return Ꮡ(new FakeWatcher(
        logger: ptr.Deref(options.Logger, klog.Background()),
        result: new channel<Event>(options.ChannelSize)
    ));
}

partial struct FakeOptions {
    public ж<logr.Logger> Logger;
    public nint ChannelSize;
}

internal static void Stop⁔(/*this*/ ж<FakeWatcher> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(FakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    if (!f.stopped) {
        f.logger.V(4).Info("Stopping fake watcher");
        close(f.result);
        f.stopped = true;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(FakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static bool IsStopped⁔(/*this*/ ж<FakeWatcher> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(FakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    return f.stopped;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.of(FakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static void Reset⁔(/*this*/ ж<FakeWatcher> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(FakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    f.stopped = false;
    f.result = new channel<Event>(0);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(FakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static /*<-*/channel<Event> ResultChan⁔(/*this*/ ref FakeWatcher f) {
    return f.result.AsRecvOnly();
}

internal static void Add⁔(/*this*/ ref FakeWatcher f, Δruntime.Object obj) {
    f.result.ᐸꟷ(new Event(Added, obj));
}

internal static void Modify⁔(/*this*/ ref FakeWatcher f, Δruntime.Object obj) {
    f.result.ᐸꟷ(new Event(Modified, obj));
}

internal static void Delete⁔(/*this*/ ref FakeWatcher f, Δruntime.Object lastValue) {
    f.result.ᐸꟷ(new Event(Deleted, lastValue));
}

internal static void Error⁔(/*this*/ ref FakeWatcher f, Δruntime.Object errValue) {
    f.result.ᐸꟷ(new Event(Error, errValue));
}

internal static void Action⁔(/*this*/ ref FakeWatcher f, EventType action, Δruntime.Object obj) {
    f.result.ᐸꟷ(new Event(action, obj));
}

partial struct RaceFreeFakeWatcher {
    internal logr.Logger logger;
    internal channel<Event> result;
    public bool Stopped;
    /*embed*/ public sync_package.Mutex Mutex;
}

internal static Interface _ᴛ3ʗ = new RaceFreeFakeWatcherжInterface(Ꮡ(new RaceFreeFakeWatcher()));

public static ж<RaceFreeFakeWatcher> NewRaceFreeFake() {
    return NewRaceFreeFakeWithLogger(klog.Background());
}

public static ж<RaceFreeFakeWatcher> NewRaceFreeFakeWithLogger(logr.Logger logger) {
    return Ꮡ(new RaceFreeFakeWatcher(
        logger: logger,
        result: new channel<Event>(DefaultChanSize)
    ));
}

internal static void Stop⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    if (!f.Stopped) {
        f.logger.V(4).Info("Stopping fake watcher");
        close(f.result);
        f.Stopped = true;
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static bool IsStopped⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    return f.Stopped;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static void Reset⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    f.Stopped = false;
    f.result = new channel<Event>(DefaultChanSize);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static /*<-*/channel<Event> ResultChan⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    return f.result.AsRecvOnly();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static void Add⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf, Δruntime.Object obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    if (!f.Stopped) {
        var selᴛ14 = f.result.ᐸꟷ(new Event(Added, obj), ꓸꓸꓸ);
        switch (builtin.trySelect(selᴛ14)) {
        case 0: {
            return;
        }
        default: {
            throw panic(fmt.Errorf("channel full"u8));
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static void Modify⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf, Δruntime.Object obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    if (!f.Stopped) {
        var selᴛ15 = f.result.ᐸꟷ(new Event(Modified, obj), ꓸꓸꓸ);
        switch (builtin.trySelect(selᴛ15)) {
        case 0: {
            return;
        }
        default: {
            throw panic(fmt.Errorf("channel full"u8));
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static void Delete⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf, Δruntime.Object lastValue) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    if (!f.Stopped) {
        var selᴛ16 = f.result.ᐸꟷ(new Event(Deleted, lastValue), ꓸꓸꓸ);
        switch (builtin.trySelect(selᴛ16)) {
        case 0: {
            return;
        }
        default: {
            throw panic(fmt.Errorf("channel full"u8));
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static void Error⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf, Δruntime.Object errValue) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    if (!f.Stopped) {
        var selᴛ17 = f.result.ᐸꟷ(new Event(Error, errValue), ꓸꓸꓸ);
        switch (builtin.trySelect(selᴛ17)) {
        case 0: {
            return;
        }
        default: {
            throw panic(fmt.Errorf("channel full"u8));
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

internal static void Action⁔(/*this*/ ж<RaceFreeFakeWatcher> Ꮡf, EventType action, Δruntime.Object obj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Lock();
    /* defer f.Unlock() */ ᒐd1 = true;
    if (!f.Stopped) {
        var selᴛ18 = f.result.ᐸꟷ(new Event(action, obj), ꓸꓸꓸ);
        switch (builtin.trySelect(selᴛ18)) {
        case 0: {
            return;
        }
        default: {
            throw panic(fmt.Errorf("channel full"u8));
            break;
        }}
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.of(RaceFreeFakeWatcher.ᏑMutex).Unlock(); ᒐ.Run(); } }

partial struct ProxyWatcher {
    internal channel<Event> result;
    internal channel<EmptyStruct> stopCh;
    internal sync.Mutex mutex;
    internal bool stopped;
}

internal static Interface _ᴛ4ʗ = new ProxyWatcherжInterface(Ꮡ(new ProxyWatcher()));

public static ж<ProxyWatcher> NewProxyWatcher(channel<Event> ch) {
    return Ꮡ(new ProxyWatcher(
        result: ch,
        stopCh: new channel<EmptyStruct>(0),
        stopped: false
    ));
}

internal static void Stop⁔(/*this*/ ж<ProxyWatcher> Ꮡpw) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var pw = ref Ꮡpw.DerefOrNull();

    pw.mutex.Lock();
    /* defer pw.mutex.Unlock() */ ᒐd1 = true;
    if (!pw.stopped) {
        pw.stopped = true;
        close(pw.stopCh);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡpw.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static bool Stopping⁔(/*this*/ ж<ProxyWatcher> Ꮡpw) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var pw = ref Ꮡpw.DerefOrNull();

    pw.mutex.Lock();
    /* defer pw.mutex.Unlock() */ ᒐd1 = true;
    return pw.stopped;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡpw.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static /*<-*/channel<Event> ResultChan⁔(/*this*/ ref ProxyWatcher pw) {
    return pw.result.AsRecvOnly();
}

internal static /*<-*/channel<EmptyStruct> StopChan⁔(/*this*/ ref ProxyWatcher pw) {
    return pw.stopCh.AsRecvOnly();
}

partial struct MockWatcher {
    public Action StopFunc;
    public Func</*<-*/channel<Event>> ResultChanFunc;
}

internal static Interface _ᴛ5ʗ = new MockWatcherжInterface(Ꮡ(new MockWatcher()));

internal static partial void Stop⁔(/*this*/ MockWatcher mw) {
    mw.StopFunc();
}

internal static partial /*<-*/channel<Event> ResultChan⁔(/*this*/ MockWatcher mw) {
    return mw.ResultChanFunc();
}

} // end watch_package
