/*
Copyright The Kubernetes Authors.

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

using fmt = fmt_package;
using sync = sync_package;
using atomic = global::go.sync.atomic_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.klog.v2;
using global::go.sync;
using logr = github.com.go_logr.logr_package;

partial class cache_package {


partial struct informerNameRegistryᴛ1 /*dyn*/ {
    /*embed*/ public sync_package.Mutex Mutex;
    internal map<@string, ж<InformerName>> names;
}
internal static readonly ж<informerNameRegistryᴛ1> ᏑinformerNameRegistry = new StaticBox<informerNameRegistryᴛ1>(new informerNameRegistryᴛ1(
    names: new map<@string, ж<InformerName>>()
));
internal static ref informerNameRegistryᴛ1 informerNameRegistry => ref ((StaticBox<informerNameRegistryᴛ1>)ᏑinformerNameRegistry).ValueSlot;

partial struct InformerName {
    internal @string name;
    internal sync.Mutex @lock;
    internal ж<atomic.Bool> reserved;
    internal map<schema.GroupVersionResource, ж<atomic.Bool>> gvrs;
}

public static (ж<InformerName>, error) NewInformerName(@string name) { GoFrame ᒐ = default; try {
    if (name == ""u8) {
        return (default, fmt.Errorf("informer name cannot be empty"u8));
    }

    ᏑinformerNameRegistry.of(informerNameRegistryᴛ1.ᏑMutex).Lock();
    defer(ᏑinformerNameRegistry.of(informerNameRegistryᴛ1.ᏑMutex).Unlock, ref ᒐ);

    var (existing, ok) = informerNameRegistry.names[name, ꟷ]; if (ok) {
        if (existing.reserved.Load()) {
            return (default, fmt.Errorf("informer name %q is already registered"u8, name));
        }
        delete(informerNameRegistry.names, name);
    }

    var reserved = Ꮡ(new atomic.Bool());
    reserved.Store(true);

    var n = Ꮡ(new InformerName(
        name: name,
        reserved: reserved,
        gvrs: new map<schema.GroupVersionResource, ж<atomic.Bool>>()
    ));

    informerNameRegistry.names[name] = n;
    return (n, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object informerNameˢ = (@string)"informerName"u8;
internal static readonly object groupˢ = (@string)"group"u8;
internal static readonly object versionˢ = (@string)"version"u8;
internal static readonly object resourceˢ = (@string)"resource"u8;

internal static InformerNameAndResource WithResource⁔(/*this*/ ж<InformerName> Ꮡn, schema.GroupVersionResource gvr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var n = ref Ꮡn.DerefOrNull();

    if (Ꮡn == nil) {
        return new InformerNameAndResource(gvr: gvr);
    }

    n.@lock.Lock();
    /* defer n.lock.Unlock() */ ᒐd1 = true;

    var retval = new InformerNameAndResource(name: n.name, gvr: gvr, reserved: Ꮡ(new atomic.Bool()));
    if (n.reserved.Load()) {
        var (_, gvrExists) = n.gvrs[gvr, ꟷ]; if (!gvrExists) {
            retval.reserved.Store(true);
            n.gvrs[gvr] = retval.reserved;
        } else {
            klog.TODO().Error(default, "Duplicate informer registration - metrics will not be published", informerNameˢ, n.name, groupˢ, gvr.Group, versionˢ, gvr.Version, resourceˢ, gvr.Resource);
        }
    }
    return retval;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡn.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void Release⁔(/*this*/ ж<InformerName> Ꮡn) { GoFrame ᒐ = default; try {
    ref var n = ref Ꮡn.DerefOrNull();

    if (Ꮡn == nil) {
        return;
    }

    n.@lock.Lock();
    defer(Ꮡn.Ꮡlock.Unlock, ref ᒐ);

    foreach (var (_, reserved) in n.gvrs) {
        reserved.Store(false);
    }

    n.gvrs = new map<schema.GroupVersionResource, ж<atomic.Bool>>();

    n.reserved.Store(false);

    ᏑinformerNameRegistry.of(informerNameRegistryᴛ1.ᏑMutex).Lock();
    defer(ᏑinformerNameRegistry.of(informerNameRegistryᴛ1.ᏑMutex).Unlock, ref ᒐ);
    delete(informerNameRegistry.names, n.name);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static @string Name⁔(/*this*/ ж<InformerName> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    if (Ꮡn == nil) {
        return "";
    }
    return n.name;
}

partial struct InformerNameAndResource {
    internal @string name;
    internal schema.GroupVersionResource gvr;
    internal ж<atomic.Bool> reserved;
}

internal static bool Reserved⁔(/*this*/ InformerNameAndResource n) {
    if (n.reserved == nil) {
        return false;
    }
    return n.reserved.Load();
}

internal static @string Name⁔(/*this*/ InformerNameAndResource n) {
    return n.name;
}

internal static schema.GroupVersionResource GroupVersionResource⁔(/*this*/ InformerNameAndResource n) {
    return n.gvr;
}

public static void ResetInformerNamesForTesting() {
    ᏑinformerNameRegistry.of(informerNameRegistryᴛ1.ᏑMutex).Lock();
    var names = new slice<ж<InformerName>>(0, len(informerNameRegistry.names));
    foreach (var (_, name) in informerNameRegistry.names) {
        names = append(names, name);
    }
    ᏑinformerNameRegistry.of(informerNameRegistryᴛ1.ᏑMutex).Unlock();

    foreach (var (_, name) in range(names)) {
        name.Release();
    }
}

} // end cache_package
