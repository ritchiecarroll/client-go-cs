/*
Copyright 2019 The Kubernetes Authors.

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

using sync = sync_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class runtime_package {

partial struct equivalentResourceRegistry {
    internal Func<schema.GroupResource, @string> keyFunc;
    internal map<@string, map<@string, slice<schema.GroupVersionResource>>> resources;
    internal map<schema.GroupVersionResource, map<@string, schema.GroupVersionKind>> kinds;
    internal map<schema.GroupResource, @string> keys;
    internal sync.RWMutex mutex;
}

internal static EquivalentResourceMapper _ᴛ12ʗ = new equivalentResourceRegistryжEquivalentResourceMapper(((ж<equivalentResourceRegistry>)nil));
internal static EquivalentResourceRegistry _ᴛ13ʗ = new equivalentResourceRegistryжEquivalentResourceRegistry(((ж<equivalentResourceRegistry>)nil));

public static EquivalentResourceRegistry NewEquivalentResourceRegistry() {
    return new equivalentResourceRegistryжEquivalentResourceRegistry(Ꮡ(new equivalentResourceRegistry()));
}

public static EquivalentResourceRegistry NewEquivalentResourceRegistryWithIdentity(Func<schema.GroupResource, @string> keyFunc) {
    return new equivalentResourceRegistryжEquivalentResourceRegistry(Ꮡ(new equivalentResourceRegistry(keyFunc: keyFunc)));
}

internal static slice<schema.GroupVersionResource> EquivalentResourcesFor⁔(/*this*/ ж<equivalentResourceRegistry> Ꮡr, schema.GroupVersionResource resource, @string subresource) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.Ꮡmutex.RLock();
    /* defer r.mutex.RUnlock() */ ᒐd1 = true;
    var evalᴛ1 = resource.GroupResource();
    return r.resources[r.keys[evalᴛ1]][subresource];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.Ꮡmutex.RUnlock(); ᒐ.Run(); } }
internal static schema.GroupVersionKind KindFor⁔(/*this*/ ж<equivalentResourceRegistry> Ꮡr, schema.GroupVersionResource resource, @string subresource) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.Ꮡmutex.RLock();
    /* defer r.mutex.RUnlock() */ ᒐd1 = true;
    return r.kinds[resource][subresource];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.Ꮡmutex.RUnlock(); ᒐ.Run(); } }
internal static void RegisterKindFor⁔(/*this*/ ж<equivalentResourceRegistry> Ꮡr, schema.GroupVersionResource resource, @string subresource, schema.GroupVersionKind kind) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    Ꮡr.Ꮡmutex.Lock();
    /* defer r.mutex.Unlock() */ ᒐd1 = true;
    if (r.kinds == nil) {
        r.kinds = new map<schema.GroupVersionResource, map<@string, schema.GroupVersionKind>>{};
    }
    if (r.kinds[resource] == nil) {
        r.kinds[resource] = new map<@string, schema.GroupVersionKind>{};
    }
    r.kinds[resource].Set(subresource, kind);

    @string key = "";
    var gr = resource.GroupResource();
    if (r.keyFunc != nil) {
        key = r.keyFunc(gr);
    }
    if (key == ""u8) {
        key = gr.String();
    }

    if (r.keys == nil) {
        r.keys = new map<schema.GroupResource, @string>{};
    }
    r.keys[gr] = key;

    if (r.resources == nil) {
        r.resources = new map<@string, map<@string, slice<schema.GroupVersionResource>>>{};
    }
    if (r.resources[key] == nil) {
        r.resources[key] = new map<@string, slice<schema.GroupVersionResource>>{};
    }
    r.resources[key].Set(subresource, append(r.resources[key][subresource], resource));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡr.Ꮡmutex.Unlock(); ᒐ.Run(); } }

} // end runtime_package
