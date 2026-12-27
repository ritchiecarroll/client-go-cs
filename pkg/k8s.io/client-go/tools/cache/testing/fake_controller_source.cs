/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools.cache.testing;

using errors = errors_package;
using fmt = fmt_package;
using rand = math.rand_package;
using strconv = strconv_package;
using sync = sync_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using apierrors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using math;

partial class framework_package {

public static ж<FakeControllerSource> NewFakeControllerSource() {
    return Ꮡ(new FakeControllerSource(
        Items: new map<nnu, runtime.Object>{},
        Broadcaster: watch.NewBroadcaster(100, watch.WaitIfChannelFull)
    ));
}

public static ж<FakePVControllerSource> NewFakePVControllerSource() {
    return Ꮡ(new FakePVControllerSource(
        new FakeControllerSource(
            Items: new map<nnu, runtime.Object>{},
            Broadcaster: watch.NewBroadcaster(100, watch.WaitIfChannelFull)
        )
    ));
}

public static ж<FakePVCControllerSource> NewFakePVCControllerSource() {
    return Ꮡ(new FakePVCControllerSource(
        new FakeControllerSource(
            Items: new map<nnu, runtime.Object>{},
            Broadcaster: watch.NewBroadcaster(100, watch.WaitIfChannelFull)
        )
    ));
}

partial struct FakeControllerSource {
    internal sync.RWMutex @lock;
    public map<nnu, runtime.Object> Items;
    internal slice<watch.Event> changes;
    public ж<watch.Broadcaster> Broadcaster;
    internal nint lastRV;
    public error ListError;
}

partial struct FakePVControllerSource {
    /*embed*/ public FakeControllerSource FakeControllerSource;
}

partial struct FakePVCControllerSource {
    /*embed*/ public FakeControllerSource FakeControllerSource;
}

public partial struct nnu {
    internal @string @namespace, name;
    internal types.UID uid;
}

internal static void ResetWatch⁔(/*this*/ ж<FakeControllerSource> Ꮡf) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;
    f.Broadcaster.Shutdown();
    f.Broadcaster = watch.NewBroadcaster(100, watch.WaitIfChannelFull);
    f.changes = [];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static void Add⁔(/*this*/ ж<FakeControllerSource> Ꮡf, runtime.Object obj) {
    Ꮡf.Change(new watch.Event(Type: watch.Added, Object: obj), 1D);
}

internal static void Modify⁔(/*this*/ ж<FakeControllerSource> Ꮡf, runtime.Object obj) {
    Ꮡf.Change(new watch.Event(Type: watch.Modified, Object: obj), 1D);
}

internal static void Delete⁔(/*this*/ ж<FakeControllerSource> Ꮡf, runtime.Object lastValue) {
    Ꮡf.Change(new watch.Event(Type: watch.Deleted, Object: lastValue), 1D);
}

internal static void AddDropWatch⁔(/*this*/ ж<FakeControllerSource> Ꮡf, runtime.Object obj) {
    Ꮡf.Change(new watch.Event(Type: watch.Added, Object: obj), 0D);
}

internal static void ModifyDropWatch⁔(/*this*/ ж<FakeControllerSource> Ꮡf, runtime.Object obj) {
    Ꮡf.Change(new watch.Event(Type: watch.Modified, Object: obj), 0D);
}

internal static void DeleteDropWatch⁔(/*this*/ ж<FakeControllerSource> Ꮡf, runtime.Object lastValue) {
    Ꮡf.Change(new watch.Event(Type: watch.Deleted, Object: lastValue), 0D);
}

internal static partial nnu key⁔(/*this*/ ref FakeControllerSource f, metav1.Object accessor) {
    return new nnu(accessor.GetNamespace(), accessor.GetName(), accessor.GetUID());
}

internal static void Change⁔(/*this*/ ж<FakeControllerSource> Ꮡf, watch.Event e, float64 watchProbability) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    /* defer f.lock.Unlock() */ ᒐd1 = true;

    var (accessor, err) = meta.Accessor(e.Object);
    if (err != nil) {
        throw panic(err);
    }

    f.lastRV += 1;
    accessor.SetResourceVersion(strconv.Itoa(f.lastRV));
    f.changes = append(f.changes, e);
    var key = f.key(accessor);
    var exprᴛ1 = e.Type;
    switch (ᐧ) {
    case {} when exprᴛ1 == watch.Added || exprᴛ1 == watch.Modified: {
        f.Items[key] = e.Object;
        break;
    }
    case {} when exprᴛ1 == watch.Deleted: {
        delete(f.Items, key);
        break;
    }}

    if (rand.Float64() < watchProbability) {
        f.Broadcaster.Action(e.Type, e.Object);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡf.Ꮡlock.Unlock(); ᒐ.Run(); } }

internal static (slice<runtime.Object>, error) getListItemsLocked⁔(/*this*/ ref FakeControllerSource f) {
    var list = new slice<runtime.Object>(0, len(f.Items));
    foreach (var (_, obj) in f.Items) {
        list = append(list, obj.DeepCopyObject());
    }
    return (list, default);
}

internal static (runtime.Object, error) List⁔(/*this*/ ж<FakeControllerSource> Ꮡf, metav1.ListOptions options) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.RLock();
    /* defer f.lock.RUnlock() */ ᒐd1 = true;

    if (f.ListError != nil) {
        return (default, f.ListError);
    }

    var (list, err) = f.getListItemsLocked();
    if (err != nil) {
        return (default, err);
    }
    var listObj = Ꮡ(new v1.List());
    var errΔ1 = meta.SetList(new v1.ListжObject(listObj), list); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    (var listAccessor, err) = meta.ListAccessor(listObj.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    listAccessor.SetResourceVersion(strconv.Itoa(f.lastRV));
    return (new v1.ListжObject(listObj), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static (runtime.Object, error) List⁔(/*this*/ ж<FakePVControllerSource> Ꮡf, metav1.ListOptions options) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(FakePVControllerSource.Ꮡlock).RLock();
    /* defer f.lock.RUnlock() */ ᒐd1 = true;
    var (list, err) = f.FakeControllerSource.getListItemsLocked();
    if (err != nil) {
        return (default, err);
    }
    var listObj = Ꮡ(new v1.PersistentVolumeList());
    var errΔ1 = meta.SetList(new v1.PersistentVolumeListжObject(listObj), list); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    (var listAccessor, err) = meta.ListAccessor(listObj.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    listAccessor.SetResourceVersion(strconv.Itoa(f.lastRV));
    return (new v1.PersistentVolumeListжObject(listObj), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.of(FakePVControllerSource.Ꮡlock).RUnlock(); ᒐ.Run(); } }

internal static (runtime.Object, error) List⁔(/*this*/ ж<FakePVCControllerSource> Ꮡf, metav1.ListOptions options) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.of(FakePVCControllerSource.Ꮡlock).RLock();
    /* defer f.lock.RUnlock() */ ᒐd1 = true;
    var (list, err) = f.FakeControllerSource.getListItemsLocked();
    if (err != nil) {
        return (default, err);
    }
    var listObj = Ꮡ(new v1.PersistentVolumeClaimList());
    var errΔ1 = meta.SetList(new v1.PersistentVolumeClaimListжObject(listObj), list); if (errΔ1 != nil) {
        return (default, errΔ1);
    }
    (var listAccessor, err) = meta.ListAccessor(listObj.OrTypedNil());
    if (err != nil) {
        return (default, err);
    }
    listAccessor.SetResourceVersion(strconv.Itoa(f.lastRV));
    return (new v1.PersistentVolumeClaimListжObject(listObj), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.of(FakePVCControllerSource.Ꮡlock).RUnlock(); ᒐ.Run(); } }

internal static (watch.Interface, error) Watch⁔(/*this*/ ж<FakeControllerSource> Ꮡf, metav1.ListOptions options) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.RLock();
    /* defer f.lock.RUnlock() */ ᒐd1 = true;
    var (rc, err) = strconv.Atoi(options.ResourceVersion);
    if (err != nil) {
        return (default, err);
    }
    if (rc < f.lastRV) {
        if (len(f.changes) == 0) {
            return (default, new apierrors.StatusErrorжerror(apierrors.NewResourceExpired(fmt.Sprintf("too old resource version: %d (%d)"u8, rc, f.lastRV))));
        }

        var (oldestRV, errΔ1) = meta.NewAccessor().ResourceVersion(f.changes[0].Object);
        if (errΔ1 != nil) {
            throw panic(errΔ1);
        }
        (var oldestRC, errΔ1) = strconv.Atoi(oldestRV);
        if (errΔ1 != nil) {
            throw panic(errΔ1);
        }
        if (rc < oldestRC) {
            return (default, new apierrors.StatusErrorжerror(apierrors.NewResourceExpired(fmt.Sprintf("too old resource version: %d (%d)"u8, rc, oldestRC))));
        }

        var changes = slice<watch.Event>([]);
        foreach (var (_, c) in range(f.changes.slice(rc - oldestRC + 1))) {
            changes = append(changes, new watch.Event(Type: c.Type, Object: c.Object.DeepCopyObject()));
        }
        return f.Broadcaster.WatchWithPrefix(changes);
    } else if (rc > f.lastRV) {
        return (default, errors.New("resource version in the future not supported by this fake"));
    }
    return f.Broadcaster.Watch();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡf.Ꮡlock.RUnlock(); ᒐ.Run(); } }

internal static void Shutdown⁔(/*this*/ ж<FakeControllerSource> Ꮡf) {
    ref var f = ref Ꮡf.DerefOrNull();

    Ꮡf.Ꮡlock.Lock();
    f.Broadcaster.Shutdown();
}

} // end framework_package
