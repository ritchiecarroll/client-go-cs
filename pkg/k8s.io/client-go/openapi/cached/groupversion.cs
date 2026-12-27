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

namespace go.k8s.io.client_go.openapi;

using context = context_package;
using sync = sync_package;
using openapi = global::go.k8s.io.client_go.openapi_package;
using global::go.k8s.io.client_go;

partial class cached_package {

partial struct groupversion {
    internal openapi.GroupVersionWithContext @delegate;
    internal sync.Mutex @lock;
    internal map<@string, docInfo> docs;
}

internal static openapi.GroupVersion _ᴛ3ʗ = new groupversionжGroupVersion(Ꮡ(new groupversion()));
internal static openapi.GroupVersionWithContext _ᴛ4ʗ = new groupversionжGroupVersionWithContext(Ꮡ(new groupversion()));

partial struct docInfo {
    internal slice<byte> data;
    internal error err;
}

internal static ж<groupversion> newGroupVersion(openapi.GroupVersionWithContext @delegate) {
    return Ꮡ(new groupversion(
        @delegate: @delegate
    ));
}

internal static (slice<byte>, error) Schema⁔(/*this*/ ж<groupversion> Ꮡg, @string contentType) {
    return Ꮡg.SchemaWithContext(context.Background(), contentType);
}

internal static (slice<byte>, error) SchemaWithContext⁔(/*this*/ ж<groupversion> Ꮡg, context.Context ctx, @string contentType) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var g = ref Ꮡg.DerefOrNull();

    var err = ctx.Err(); if (err != nil) {
        return (default, err);
    }

    g.@lock.Lock();
    /* defer g.lock.Unlock() */ ᒐd1 = true;

    var (cachedInfo, ok) = g.docs[contentType, ꟷ];
    if (!ok) {
        if (g.docs == nil) {
            g.docs = new map<@string, docInfo>();
        }

        (cachedInfo.data, cachedInfo.err) = g.@delegate.SchemaWithContext(ctx, contentType);
        g.docs[contentType] = cachedInfo;
    }

    return (cachedInfo.data, cachedInfo.err);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡg.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static partial @string ServerRelativeURL⁔(/*this*/ ref groupversion c) {
    return c.@delegate.ServerRelativeURL();
}

} // end cached_package
