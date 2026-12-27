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

partial struct Client {
    internal openapi.ClientWithContext @delegate;
    internal sync.Once once;
    internal map<@string, openapi.GroupVersionWithContext> result;
    internal error err;
}

internal static openapi.Client _ᴛ1ʗ = new ClientжClient(Ꮡ(new Client()));
internal static openapi.ClientWithContext _ᴛ2ʗ = new ClientжClientWithContext(Ꮡ(new Client()));

public static openapi.Client NewClient(openapi.Client other) {
    return new ClientжClient(newClient(openapi.ToClientWithContext(other)));
}

public static ж<Client> NewClientWithContext(openapi.ClientWithContext other) {
    return newClient(other);
}

internal static ж<Client> newClient(openapi.ClientWithContext other) {
    return Ꮡ(new Client(
        @delegate: other
    ));
}

internal static (map<@string, openapi.GroupVersion>, error) Paths⁔(/*this*/ ж<Client> Ꮡc) {
    var (resultWithContext, err) = Ꮡc.PathsWithContext(context.Background());
    var result = new map<@string, openapi.GroupVersion>(len(resultWithContext));
    foreach (var (key, entry) in resultWithContext) {
        result[key] = entry._<openapi.GroupVersion>();
    }
    return (result, err);
}

internal static (map<@string, openapi.GroupVersionWithContext>, error) PathsWithContext⁔(/*this*/ ж<Client> Ꮡc, context.Context ctx) {
    ref var c = ref Ꮡc.DerefOrNull();

    {
        var err = ctx.Err(); if (err != nil) {
            return (default, err);
        }
    }

    Ꮡc.Ꮡonce.Do([GoFunc("(*Client).PathsWithContext.func1")] () => {
        var (uncached, err) = Ꮡc.Value.@delegate.PathsWithContext(ctx);
        if (err != nil) {
            Ꮡc.Value.err = err;
            return;
        }

        var result = new map<@string, openapi.GroupVersionWithContext>(len(uncached));
        foreach (var (k, v) in uncached) {
            result[k] = new groupversionжGroupVersionWithContext(newGroupVersion(v));
        }
        Ꮡc.Value.result = result;
    });
    return (c.result, c.err);
}

} // end cached_package
