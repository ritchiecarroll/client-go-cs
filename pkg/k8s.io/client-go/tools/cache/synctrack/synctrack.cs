/*
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools.cache;

using context = context_package;
using sync = sync_package;
using atomic = go.sync.atomic_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using go.k8s.io.apimachinery.pkg.util;
using go.sync;

partial class synctrack_package {

partial struct AsyncTracker<T> {
    internal @string name;
    internal atomic.Bool upstreamHasSynced;
    internal sync.Mutex @lock;
    internal sets.Set<T> waiting;
    internal context.Context synced;
    internal Action cancel;
}

public static ж<AsyncTracker<T>> NewAsyncTracker<T>(@string name) {
    var t = Ꮡ(new AsyncTracker<T>(
        name: name
    ));
    var (ᴛ1, ᴛ2) = context.WithCancel(context.Background());
    (t.synced, t.cancel) = (ᴛ1, (ᴛ2 is {} fnᴛ1 ? new Action(fnᴛ1) : null));
    return t;
}

internal static void Start⁔<T>(/*this*/ ж<AsyncTracker<T>> Ꮡt, T key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    key = key.ΔCopy();
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;
    if (t.waiting == nil) {
        t.waiting = sets.New<T>(key.ΔCopy());
    } else {
        t.waiting.Insert(key);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void Finished⁔<T>(/*this*/ ж<AsyncTracker<T>> Ꮡt, T key) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    key = key.ΔCopy();
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;
    if (t.waiting != nil) {
        t.waiting.Delete(key);
    }

    if (Ꮡt.upstreamHasSynced.Load() && len(t.waiting) == 0) {
        t.cancel();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void UpstreamHasSynced⁔<T>(/*this*/ ж<AsyncTracker<T>> Ꮡt) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt.upstreamHasSynced.Store(true);
    t.@lock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;
    if (len(t.waiting) == 0) {
        t.cancel();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static partial bool HasSynced⁔<T>(/*this*/ ref AsyncTracker<T> t) {
    return t.synced.Err() != nil;
}

internal static partial /*<-*/channel<EmptyStruct> Done⁔<T>(/*this*/ ref AsyncTracker<T> t) {
    return t.synced.Done();
}

internal static @string Name⁔<T>(/*this*/ ref AsyncTracker<T> t) {
    return t.name;
}

partial struct SingleFileTracker {
    internal @string name;
    internal int64 count;
    internal atomic.Bool upstreamHasSynced;
    internal context.Context synced;
    internal Action cancel;
}

public static ж<SingleFileTracker> NewSingleFileTracker(@string name) {
    var t = Ꮡ(new SingleFileTracker(
        name: name
    ));
    var (ᴛ3, ᴛ4) = context.WithCancel(context.Background());
    (t.synced, t.cancel) = (ᴛ3, (ᴛ4 is {} fnᴛ1 ? new Action(fnᴛ1) : null));
    return t;
}

internal static void Start⁔(/*this*/ ж<SingleFileTracker> Ꮡt) {
    atomic.AddInt64(Ꮡt.Ꮡcount, 1);
}

internal static partial void Finished⁔(/*this*/ ж<SingleFileTracker> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    var result = atomic.AddInt64(Ꮡt.Ꮡcount, -1);
    if (result < 0) {
        throw panic("synctrack: negative counter; this logic error means HasSynced may return incorrect value");
    }

    if (result == 0 && Ꮡt.upstreamHasSynced.Load()) {
        t.cancel();
    }
}

internal static partial void UpstreamHasSynced⁔(/*this*/ ж<SingleFileTracker> Ꮡt) {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt.upstreamHasSynced.Store(true);
    if (atomic.LoadInt64(Ꮡt.Ꮡcount) == 0) {
        t.cancel();
    }
}

internal static partial bool HasSynced⁔(/*this*/ ref SingleFileTracker t) {
    return t.synced.Err() != nil;
}

internal static partial /*<-*/channel<EmptyStruct> Done⁔(/*this*/ ref SingleFileTracker t) {
    return t.synced.Done();
}

internal static @string Name⁔(/*this*/ ref SingleFileTracker t) {
    return t.name;
}

} // end synctrack_package
