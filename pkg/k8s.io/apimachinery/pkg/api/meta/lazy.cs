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

namespace go.k8s.io.apimachinery.pkg.api;

using sync = sync_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using ꓸꓸꓸstring = variadic<@string>;

partial class meta_package {

partial struct lazyObject {
    internal Func<(RESTMapper, error)> loader;
    internal sync.Mutex @lock;
    internal bool loaded;
    internal error err;
    internal RESTMapper mapper;
}

public static RESTMapper NewLazyRESTMapperLoader(Func<(RESTMapper, error)> fn) {
    var obj = Ꮡ(new lazyObject(loader: fn));
    return new lazyObjectжRESTMapper(obj);
}

internal static error init⁔(/*this*/ ж<lazyObject> Ꮡo) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var o = ref Ꮡo.DerefOrNull();

    o.@lock.Lock();
    /* defer o.lock.Unlock() */ ᒐd1 = true;
    if (o.loaded) {
        return o.err;
    }
    (o.mapper, o.err) = o.loader();
    o.loaded = true;
    return o.err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡo.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static ResettableRESTMapper _ᴛ2ʗ = new lazyObjectжResettableRESTMapper(Ꮡ(new lazyObject()));

internal static partial (schema.GroupVersionKind, error) KindFor⁔(/*this*/ ж<lazyObject> Ꮡo, schema.GroupVersionResource resource) {
    ref var o = ref Ꮡo.DerefOrNull();

    var err = Ꮡo.init(); if (err != nil) {
        return (new schema.GroupVersionKind(), err);
    }
    return o.mapper.KindFor(resource);
}

internal static partial (slice<schema.GroupVersionKind>, error) KindsFor⁔(/*this*/ ж<lazyObject> Ꮡo, schema.GroupVersionResource resource) {
    ref var o = ref Ꮡo.DerefOrNull();

    var err = Ꮡo.init(); if (err != nil) {
        return (slice<schema.GroupVersionKind>([]), err);
    }
    return o.mapper.KindsFor(resource);
}

internal static partial (schema.GroupVersionResource, error) ResourceFor⁔(/*this*/ ж<lazyObject> Ꮡo, schema.GroupVersionResource input) {
    ref var o = ref Ꮡo.DerefOrNull();

    var err = Ꮡo.init(); if (err != nil) {
        return (new schema.GroupVersionResource(), err);
    }
    return o.mapper.ResourceFor(input);
}

internal static partial (slice<schema.GroupVersionResource>, error) ResourcesFor⁔(/*this*/ ж<lazyObject> Ꮡo, schema.GroupVersionResource input) {
    ref var o = ref Ꮡo.DerefOrNull();

    var err = Ꮡo.init(); if (err != nil) {
        return (slice<schema.GroupVersionResource>([]), err);
    }
    return o.mapper.ResourcesFor(input);
}

internal static partial (ж<RESTMapping>, error) RESTMapping⁔(/*this*/ ж<lazyObject> Ꮡo, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;
    ref var o = ref Ꮡo.DerefOrNull();

    var err = Ꮡo.init(); if (err != nil) {
        return (default, err);
    }
    return o.mapper.RESTMapping(gk, versions.ꓸꓸꓸ);
}

internal static partial (slice<ж<RESTMapping>>, error) RESTMappings⁔(/*this*/ ж<lazyObject> Ꮡo, schema.GroupKind gk, params ꓸꓸꓸstring versionsʗp) {
    var versions = versionsʗp;
    ref var o = ref Ꮡo.DerefOrNull();

    var err = Ꮡo.init(); if (err != nil) {
        return (default, err);
    }
    return o.mapper.RESTMappings(gk, versions.ꓸꓸꓸ);
}

internal static partial (@string singular, error err) ResourceSingularizer⁔(/*this*/ ж<lazyObject> Ꮡo, @string resource) {
    ref var o = ref Ꮡo.DerefOrNull();

    var errΔ1 = Ꮡo.init(); if (errΔ1 != nil) {
        return ("", errΔ1);
    }
    return o.mapper.ResourceSingularizer(resource);
}

internal static void Reset⁔(/*this*/ ж<lazyObject> Ꮡo) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var o = ref Ꮡo.DerefOrNull();

    o.@lock.Lock();
    /* defer o.lock.Unlock() */ ᒐd1 = true;
    if (o.loaded && o.err == nil) {
        MaybeResetRESTMapper(o.mapper);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡo.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

} // end meta_package
